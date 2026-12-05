using MagicSwitcher.Infrastructure;
using MagicSwitcher.Localization;

namespace MagicSwitcher.UI;

/// <summary>
/// Updates: a minute after start and then once a day the tray asks GitHub for the latest release. A newer version gets
/// a bold menu item and one notification; it is installed only when the user clicks (the MSI asks for UAC itself).
/// A copy from the zip cannot update itself: the item opens the release page instead.
/// </summary>
internal sealed partial class TrayApplicationContext
{
    private static readonly TimeSpan UpdateCheckInterval = TimeSpan.FromDays(1);
    private readonly System.Windows.Forms.Timer _updateTimer = new() { Interval = (int)TimeSpan.FromMinutes(1).TotalMilliseconds };
    private DateTime _updateCheckedAt = DateTime.MinValue;
    private UpdateInfo? _update;
    private bool _updating;

    private void StartUpdateChecks()
    {
        Updater.DeleteDownloads(); // left from the previous update
        _updateTimer.Tick += async (_, _) =>
        {
            _updateTimer.Interval = (int)TimeSpan.FromHours(1).TotalMilliseconds;
            if (_settings.CheckForUpdates && DateTime.UtcNow - _updateCheckedAt >= UpdateCheckInterval)
            {
                await CheckForUpdatesAsync(manual: false);
            }
        };
        _updateTimer.Start();
    }

    private async Task CheckForUpdatesAsync(bool manual)
    {
        if (_updating)
        {
            return;
        }

        _updateCheckedAt = DateTime.UtcNow;
        var update = await Updater.CheckAsync();
        if (update is null)
        {
            if (manual)
            {
                Notify(Strings.UpdateTitle, Strings.UpdateNone(AppInfo.Version), ToolTipIcon.Info, force: true);
            }

            return;
        }

        bool changed = _update?.Version != update.Version;
        _update = update;
        if (changed)
        {
            RebuildMenu();
        }

        string version = update.Version.ToString();
        if (manual || _settings.UpdateNotifiedVersion != version)
        {
            _settings.UpdateNotifiedVersion = version;
            TrySaveSettings();
            Notify(Strings.UpdateTitle,
                Updater.CanInstall ? Strings.UpdateAvailable(version) : Strings.UpdateAvailablePortable(version),
                ToolTipIcon.Info, force: true, onClick: () => _ = InstallUpdateAsync());
        }
    }

    /// <summary>The bold item at the top of the menu while a newer version is available.</summary>
    private ToolStripMenuItem? CreateUpdateItem()
    {
        if (_update is null)
        {
            return null;
        }

        if (_updating)
        {
            return new ToolStripMenuItem(Strings.TrayUpdating(_update.Version)) { Enabled = false };
        }

        var item = new ToolStripMenuItem(
            Updater.CanInstall ? Strings.TrayInstallUpdate(_update.Version) : Strings.TrayDownloadUpdate(_update.Version),
            null, async (_, _) => await InstallUpdateAsync());
        item.Font = new Font(item.Font, FontStyle.Bold);
        return item;
    }

    private async Task InstallUpdateAsync()
    {
        if (_update is null || _updating)
        {
            return;
        }

        // The item may be a day old: install what is the latest now (a newer release may have come out meanwhile).
        if (await Updater.CheckAsync() is { } latest && latest.Version >= _update.Version)
        {
            _update = latest;
            _updateCheckedAt = DateTime.UtcNow;
        }

        var update = _update;

        if (!Updater.CanInstall || update.MsiUrl is null || update.Sha256 is null)
        {
            if (Updater.CanInstall)
            {
                Log.Info("Update: the release has no installer with a checksum, opening the release page");
            }

            OpenReleasePage(update);
            return;
        }

        _updating = true;
        RebuildMenu();
        try
        {
            string msi = await Updater.DownloadAsync(update);
            // The installer closes this app (and starts the new version) once the user agrees in the UAC prompt.
            int exitCode = await Updater.InstallAsync(msi);
            switch (exitCode)
            {
                case 0 or 3010:
                    break;
                case 1602: // the user said no to UAC or cancelled
                    Log.Info("Update: cancelled by the user");
                    break;
                default:
                    Notify(Strings.NotifyFailed, Strings.UpdateFailed(new System.ComponentModel.Win32Exception(exitCode).Message),
                        ToolTipIcon.Warning, force: true, onClick: () => OpenLog(Updater.InstallLogPath));
                    break;
            }
        }
        catch (Exception ex)
        {
            Log.Error("Update failed", ex);
            Notify(Strings.NotifyFailed, Strings.UpdateFailed(ex.Message), ToolTipIcon.Warning, force: true,
                onClick: () => OpenReleasePage(update));
        }
        finally
        {
            _updating = false;
            RebuildMenu();
        }
    }

    private static void OpenReleasePage(UpdateInfo update)
    {
        try
        {
            if (update.PageUrl.StartsWith("https://github.com/", StringComparison.OrdinalIgnoreCase))
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(update.PageUrl) { UseShellExecute = true });
            }
        }
        catch (Exception ex)
        {
            Log.Error("Failed to open the release page", ex);
        }
    }
}
