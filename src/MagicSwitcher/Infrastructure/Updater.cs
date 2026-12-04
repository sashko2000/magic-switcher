using System.Diagnostics;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text.Json;

namespace MagicSwitcher.Infrastructure;

/// <summary>A newer release on GitHub.</summary>
internal sealed record UpdateInfo(Version Version, string PageUrl, string? MsiUrl, string? MsiName, string? Sha256, long MsiSize);

/// <summary>
/// Updates from GitHub releases: asks the GitHub API for the latest release, downloads its MSI, checks the SHA-256
/// that GitHub publishes for every release file, and starts the installer. The installer upgrades in place and asks
/// for administrator rights itself (UAC), so the user sees what is installed and agrees to it.
/// </summary>
internal static class Updater
{
    private const string Repository = "sashko2000/magic-switcher";
    private const string LatestReleaseApi = $"https://api.github.com/repos/{Repository}/releases/latest";
    private const string DownloadPrefix = $"https://github.com/{Repository}/releases/download/";

    private static readonly HttpClient Http = CreateClient();

    public static string DownloadDirectory { get; } = Path.Combine(Path.GetTempPath(), "MagicSwitcher-update");

    public static string InstallLogPath { get; } = Path.Combine(Path.GetTempPath(), "MagicSwitcher-update.log");

    /// <summary>Whether this copy was installed by the MSI (portable copies from the zip cannot update themselves).</summary>
    public static bool CanInstall => Service.ServiceInstaller.RunsFromInstallDirectory;

    public static Version CurrentVersion { get; } = Version.TryParse(AppInfo.Version, out var v) ? v : new Version(0, 0, 0);

    /// <summary>The latest release if it is newer than this copy; null if not, or if GitHub cannot be reached.</summary>
    public static async Task<UpdateInfo?> CheckAsync(CancellationToken ct = default)
    {
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, LatestReleaseApi);
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));
            using var response = await Http.SendAsync(request, ct);
            if (!response.IsSuccessStatusCode)
            {
                Log.Info($"Update check: GitHub answered {(int)response.StatusCode}");
                return null;
            }

            await using var stream = await response.Content.ReadAsStreamAsync(ct);
            using var json = await JsonDocument.ParseAsync(stream, cancellationToken: ct);
            var root = json.RootElement;
            string tag = root.GetProperty("tag_name").GetString() ?? "";
            if (!Version.TryParse(tag.TrimStart('v', 'V'), out var latest))
            {
                Log.Info($"Update check: cannot read the version of release '{tag}'");
                return null;
            }

            if (latest <= CurrentVersion)
            {
                Log.Info($"Update check: {AppInfo.Version} is the latest version");
                return null;
            }

            string page = root.TryGetProperty("html_url", out var url) ? url.GetString() ?? "" : "";
            string? msiUrl = null, msiName = null, sha256 = null;
            long size = 0;
            foreach (var asset in root.GetProperty("assets").EnumerateArray())
            {
                string name = asset.GetProperty("name").GetString() ?? "";
                if (!name.EndsWith(".msi", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                msiName = name;
                msiUrl = asset.GetProperty("browser_download_url").GetString();
                size = asset.TryGetProperty("size", out var s) ? s.GetInt64() : 0;
                // "sha256:<hex>", computed by GitHub when the file was uploaded.
                if (asset.TryGetProperty("digest", out var digest) && digest.GetString() is { } d
                    && d.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase))
                {
                    sha256 = d["sha256:".Length..].ToLowerInvariant();
                }

                break;
            }

            Log.Info($"Update check: version {latest} is available (installer: {msiName ?? "none"}, checksum: {(sha256 is null ? "none" : "yes")})");
            return new UpdateInfo(latest, page, msiUrl, msiName, sha256, size);
        }
        catch (Exception ex) when (ex is not OperationCanceledException || !ct.IsCancellationRequested)
        {
            Log.Info($"Update check failed: {ex.GetType().Name}: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// Downloads the installer and checks its SHA-256. Returns the path of the checked file; throws if the file cannot
    /// be downloaded or does not match (then nothing is left on disk).
    /// </summary>
    public static async Task<string> DownloadAsync(UpdateInfo update, CancellationToken ct = default)
    {
        if (update.MsiUrl is null || update.MsiName is null)
        {
            throw new InvalidOperationException("The release has no installer.");
        }

        if (update.Sha256 is null)
        {
            throw new InvalidOperationException("GitHub published no checksum for the installer.");
        }

        if (!update.MsiUrl.StartsWith(DownloadPrefix, StringComparison.Ordinal)
            || update.MsiName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
        {
            throw new InvalidOperationException($"Unexpected installer address: {update.MsiUrl}");
        }

        DeleteDownloads();
        Directory.CreateDirectory(DownloadDirectory);
        string path = Path.Combine(DownloadDirectory, update.MsiName);
        Log.Info($"Downloading {update.MsiUrl}");
        try
        {
            using (var response = await Http.GetAsync(update.MsiUrl, HttpCompletionOption.ResponseHeadersRead, ct))
            {
                response.EnsureSuccessStatusCode();
                await using var source = await response.Content.ReadAsStreamAsync(ct);
                await using var file = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None);
                await source.CopyToAsync(file, ct);
            }

            string actual;
            await using (var file = File.OpenRead(path))
            {
                actual = Convert.ToHexStringLower(await SHA256.HashDataAsync(file, ct));
            }

            if (!string.Equals(actual, update.Sha256, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidDataException($"The downloaded installer does not match its checksum (expected {update.Sha256}, got {actual}).");
            }

            Log.Info($"Downloaded {update.MsiName} ({new FileInfo(path).Length} bytes), checksum matches");
            return path;
        }
        catch
        {
            TryDelete(path);
            throw;
        }
    }

    /// <summary>
    /// Starts the installer as the current user: Windows Installer asks for administrator rights itself, and the app
    /// it starts at the end runs without them. Returns msiexec's exit code once it ends (1602: the user said no),
    /// unless the installer closes this app first.
    /// </summary>
    public static async Task<int> InstallAsync(string msiPath)
    {
        var start = new ProcessStartInfo("msiexec.exe")
        {
            UseShellExecute = false,
            ArgumentList = { "/i", msiPath, "/passive", "/norestart", "/l*v", InstallLogPath },
        };
        Log.Info($"Starting the installer: msiexec /i \"{msiPath}\" /passive /norestart (log: {InstallLogPath})");
        using var process = Process.Start(start) ?? throw new InvalidOperationException("msiexec did not start.");
        await process.WaitForExitAsync();
        Log.Info($"Installer ended -> {process.ExitCode}");
        return process.ExitCode;
    }

    /// <summary>Removes installers downloaded earlier.</summary>
    public static void DeleteDownloads()
    {
        try
        {
            if (Directory.Exists(DownloadDirectory))
            {
                Directory.Delete(DownloadDirectory, recursive: true);
            }
        }
        catch (Exception ex)
        {
            Log.Info($"Cannot remove old downloads: {ex.Message}");
        }
    }

    private static void TryDelete(string path)
    {
        try
        {
            File.Delete(path);
        }
        catch
        {
            // best effort
        }
    }

    private static HttpClient CreateClient()
    {
        var client = new HttpClient { Timeout = TimeSpan.FromMinutes(5) };
        client.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("MagicSwitcher", AppInfo.Version));
        return client;
    }
}
