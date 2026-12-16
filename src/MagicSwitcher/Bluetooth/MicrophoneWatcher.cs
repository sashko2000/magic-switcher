using MagicSwitcher.Infrastructure;
using Windows.Devices.Bluetooth;
using Windows.Devices.Enumeration;

namespace MagicSwitcher.Bluetooth;

/// <summary>
/// Notices a Bluetooth speaker or headset that is connected with its Hands-Free profile enabled but provides no
/// microphone to Windows ("Connected audio" instead of "Connected mic, audio"). Covers every connected audio device,
/// not only the ones selected in settings.
/// <para>
/// The microphone endpoint appears a few seconds after the device connects, so a device counts as having lost it only
/// when it is missing in three checks in a row. Each loss is reported once: again only after the microphone came back
/// or the device reconnected.
/// </para>
/// </summary>
internal sealed class MicrophoneWatcher
{
    // Three checks 30 s apart: the device has been connected without a microphone for at least a minute. Two were too
    // few: a speaker that was just turned on got "repaired" while it was still connecting.
    private const int MissesToReport = 3;

    private readonly Dictionary<ulong, int> _misses = [];
    private readonly Dictionary<ulong, SavedDevice> _lost = [];
    private HashSet<ulong> _connected = []; // audio devices with Hands-Free that were connected at the previous check
    private readonly HashSet<ulong> _nudged = []; // their Hands-Free was restarted during this connection

    /// <summary>
    /// Found by the last check: devices that connected since the check before and have no microphone yet. Windows
    /// sometimes loads the Hands-Free driver but never finishes the Hands-Free connection with the device; restarting
    /// that profile alone brings the microphone in two seconds. Each device is listed once per connection.
    /// </summary>
    public IReadOnlyList<SavedDevice> JustConnectedWithoutMicrophone { get; private set; } = [];

    /// <summary>Devices currently known to be without their microphone.</summary>
    public IReadOnlyCollection<SavedDevice> Lost => _lost.Values;

    /// <summary>Checks the connected audio devices. Returns the ones whose microphone was found lost just now.</summary>
    public async Task<IReadOnlyList<SavedDevice>> CheckAsync()
    {
        var (connected, missing) = await FindAsync();
        var found = new List<SavedDevice>();

        _nudged.IntersectWith(connected); // a device that disconnected gets a fresh start
        JustConnectedWithoutMicrophone = missing
            .Where(m => !_connected.Contains(m.Key) && !_nudged.Contains(m.Key))
            .Select(m => m.Value)
            .ToList();
        _connected = connected;

        foreach (ulong address in _misses.Keys.Where(a => !missing.ContainsKey(a)).ToList())
        {
            _misses.Remove(address);
            if (_lost.Remove(address, out var back))
            {
                Log.Info($"[{back.DisplayName}] the microphone is back (or the device disconnected)");
            }
        }

        foreach (var (address, device) in missing)
        {
            int count = _misses.GetValueOrDefault(address) + 1;
            _misses[address] = count;
            if (count == MissesToReport)
            {
                Log.Info($"[{device.DisplayName}] connected with Hands-Free enabled, but Windows has no microphone for it");
                _lost[address] = device;
                found.Add(device);
            }
        }

        return found;
    }

    /// <summary>After a repair attempt: count from the start, but do not report the same loss again.</summary>
    public void Restart()
    {
        foreach (ulong address in _misses.Keys.Where(a => !_lost.ContainsKey(a)).ToList())
        {
            _misses.Remove(address);
        }
    }

    public void Clear()
    {
        _misses.Clear();
        _lost.Clear();
        _connected.Clear();
        JustConnectedWithoutMicrophone = [];
    }

    /// <summary>Its Hands-Free profile is being restarted: do not offer it again during this connection.</summary>
    public void MarkNudged(ulong address) => _nudged.Add(address);

    /// <summary>Whether the device is connected with Hands-Free enabled and still has no microphone.</summary>
    public static async Task<bool> IsWithoutMicrophoneAsync(ulong address) => (await FindAsync()).Missing.ContainsKey(address);

    /// <summary>Connected audio devices with Hands-Free enabled, and those of them without a microphone.</summary>
    private static async Task<(HashSet<ulong> Connected, Dictionary<ulong, SavedDevice> Missing)> FindAsync()
    {
        var result = new Dictionary<ulong, SavedDevice>();
        var withHandsFree = new HashSet<ulong>();
        try
        {
            string selector = BluetoothDevice.GetDeviceSelectorFromConnectionStatus(BluetoothConnectionStatus.Connected);
            var connected = await DeviceInformation.FindAllAsync(selector).AsTask().WaitAsync(TimeSpan.FromSeconds(10));
            foreach (var info in connected)
            {
                SavedDevice saved;
                using (var device = await BluetoothDevice.FromIdAsync(info.Id).AsTask().WaitAsync(TimeSpan.FromSeconds(5)))
                {
                    if (device is null || device.ClassOfDevice.MajorClass != BluetoothMajorClass.AudioVideo
                        || device.ConnectionStatus != BluetoothConnectionStatus.Connected)
                    {
                        continue;
                    }

                    saved = new SavedDevice
                    {
                        Address = device.BluetoothAddress,
                        Name = string.IsNullOrWhiteSpace(device.Name) ? info.Name : device.Name,
                    };
                }

                // Hands-Free turned off in the device's properties is the user's choice, not a lost microphone.
                var installed = await Task.Run(() => NativeBluetooth.TryGetInstalledServices(saved.Address));
                if (installed is null || !NativeBluetooth.HasMicrophoneProfile(installed))
                {
                    continue;
                }

                withHandsFree.Add(saved.Address);

                // A microphone disabled in the Sound settings still has its endpoint: that is not a loss either.
                if (await AudioEndpoints.HasMicrophoneAsync(saved, includeDisabled: true) == false)
                {
                    result[saved.Address] = saved;
                }
            }
        }
        catch (Exception ex)
        {
            Log.Info($"Microphone watch failed: {ex.GetType().Name}: {ex.Message}");
        }

        return (withHandsFree, result);
    }
}
