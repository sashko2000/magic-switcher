# MagicSwitcher

**Apple Magic Keyboard on Windows, done right.** A small tray app for people who share one Magic Keyboard between a
Windows PC and a Mac, an iPad, a phone or another PC:

- **takes the keyboard back in one click**: click **Connect** in the tray and turn the keyboard off and on — it is paired
  again within seconds, without the Windows dialog and without turning off Bluetooth on the other device;
- **makes it type on the Windows sign-in screen**, even right after another device used it: Magic Keyboard keeps the
  pairing key of only one host, and the optional background service pairs it again by itself;
- **installs Apple's keyboard driver** for the Fn key (Fn+Backspace = Delete, media keys) and adds **Fn Lock**:
  Fn+Esc switches the top row between F-keys and media keys;
- **remaps keys of the Apple keyboard only** (Caps Lock, Control, Option, Command, Shift) — your other keyboards stay
  as they are;
- **shows the battery level** of the keyboard in the tray and warns when it runs low.

It also helps with Bluetooth audio:

- **notices a speaker or headset that lost its microphone** (“Connected audio” instead of “Connected mic, audio”) and
  brings it back in one click, or automatically;
- **Restart Windows audio** (tray menu → Troubleshooting): when sound or the microphone stops working everywhere and
  otherwise only a reboot would help.

And, as an experimental extra, it is a **one-click reconnector for other Bluetooth devices** paired with Windows: other
multi-host keyboards and mice (Logitech, Keychron, Microsoft…), speakers and headphones, with their battery level.

Tested with Apple Magic Keyboard A2450 (2021); the Fn driver supports Magic Keyboard 2015–2021.

<p align="center">
  <img src="docs/tray-menu.png" alt="Tray menu: Magic Keyboard with its battery level, Restore the microphone of a speaker, Troubleshooting submenu" width="551">
</p>

<p align="center">
  <img src="docs/settings.png" alt="Settings, Keyboard tab: the keyboard, restore at startup and sign-in, Apple driver, top row keys, key remapping, background service" width="700">
</p>

## Download

From the [Releases](../../releases) page get either:

- **`MagicSwitcher-<version>-win-x64.msi`** — the installer. It installs the app to `Program Files\MagicSwitcher`, adds a
  Start menu shortcut, installs the background service, starts the app and makes it start with Windows. To update,
  just run the newer `.msi`: it replaces the installed version, and your settings are kept. Uninstall it in
  Windows Settings → Apps;
- **`MagicSwitcher-<version>-win-x64.zip`** — the portable version: unzip the `MagicSwitcher` folder anywhere and run
  `MagicSwitcher.exe` in it; the background service is installed from the settings.

No .NET runtime is needed for either.

### Windows or your antivirus may warn about it

The app is **not code-signed** yet, so Windows SmartScreen may warn on the first start (**More info → Run anyway**),
and an antivirus may flag the download: a new, unsigned program that does what this one does looks suspicious to
heuristics. What it does, and why:

- a **low-level keyboard hook** — to remap keys and switch the top row of the Apple keyboard only (nothing is recorded
  or sent anywhere);
- a **Windows service running as LocalSystem** — to pair the keyboard again before you sign in; a helper it starts
  in your session so remapping also works in administrator windows; a display-only status line it shows on the
  sign-in and lock screens while the keyboard does not work; and, only if you mark a macro for those screens, a helper
  that types that macro's text there;
- **downloads Apple's Boot Camp update from Apple's servers** and installs the keyboard driver from it — only when you
  click **Install driver**;
- **asks GitHub once a day for the latest release** of MagicSwitcher (can be turned off in the settings) and, only when
  you click to install it, downloads its installer from GitHub.

The app makes no other network connections and collects no data. All the source code is here, and the release archives
are built from it by GitHub Actions (`.github/workflows/release.yml`). If your antivirus flags a release, please open
an issue with the detection name.

## Quick start with Magic Keyboard

1. Pair the keyboard with Windows once (Settings → Bluetooth & devices → Add device; turn the keyboard off and on
   to make it visible).
2. Start `MagicSwitcher.exe`, open **Settings** from the tray icon and choose your keyboard on the **Keyboard** tab.
3. Keep **Restore at startup and sign-in** checked. The installer has already installed the background service; with
   the portable version click **Install service** (one administrator confirmation).
4. Optionally, in **Apple Magic Keyboard**, click **Install driver**, choose the **top row** behavior and remap keys.
5. Click **Save**.

From then on:

- to use the keyboard here after another device, click **Connect “Magic Keyboard”** in the tray menu (or double-click
  the icon) and turn the keyboard off and on (if it was only asleep, pressing a key is enough);
- after a restart, or when the PC is locked: if the keyboard stayed with this PC, just press a key; if another device
  used it meanwhile, turn it off and on. No dialog, even before you sign in.

## How it compares to the alternatives

| | MagicSwitcher | Apple's Boot Camp driver alone | [Magic Utilities](https://magicutilities.net/) | [PowerToys Keyboard Manager](https://learn.microsoft.com/windows/powertoys/keyboard-manager) | AutoHotkey + [AutoHotInterception](https://github.com/evilC/AutoHotInterception) |
|---|---|---|---|---|---|
| Price | free, open source (MIT) | free, proprietary | paid license per device (one or two years), 28-day trial | free, open source | free, open source |
| Fn key (Fn+Backspace = Delete, media keys) | yes — installs Apple's driver for you | yes, but you have to extract and install it yourself | yes | no | no |
| Fn Lock (F-keys ↔ media keys) | Fn+Esc; F1/F2 always need Fn | registry setting, keyboard restart | yes | — | — |
| Remap keys of the Apple keyboard **only** | yes, no extra driver | no | modifier keys can be remapped | no: applies to all keyboards | yes, with a third-party kernel driver (Interception) and your own script |
| Remapping in administrator windows | yes, with the background service | — | not checked | only if PowerToys runs as administrator | yes |
| Keyboard taken by a Mac, iPad or phone: pair again without the Windows dialog, also on the sign-in screen | **yes** | no | not something its documentation describes | no | no |
| Battery level in the tray, low battery warning | yes | no | yes | no | no |
| Other Apple devices (Magic Mouse, Magic Trackpad), USB-C and numeric keypad models, Eject key | no | partly | yes | — | — |

In short:

- **Magic Utilities** is a polished commercial product that covers more Apple hardware (mouse, trackpad, newer keyboard
  models). If you need those, it is the better choice. MagicSwitcher is free and open source, and focuses on what
  people who share one Magic Keyboard between a PC and other devices run into: getting the keyboard back quickly
  and typing on the sign-in screen.
- **PowerToys Keyboard Manager** and a registry `Scancode Map` remap keys on every keyboard at once, so a laptop keyboard
  or a second keyboard changes too.
- **AutoHotInterception** can do per-keyboard remapping and much more, but needs a kernel driver and a script.

Limits of MagicSwitcher to know about: it is tested with one keyboard model (Magic Keyboard A2450, 2021); the Fn driver
supports Magic Keyboard 2015–2021; remapping and Fn Lock do not work on the sign-in and lock screens; the app is not
code-signed yet. The comparison reflects the products' own documentation as of November 2026 — corrections are welcome.

## Sign-in screen and switching back: the background service

Some multi-host keyboards — Apple Magic Keyboard in particular — keep the pairing key of only one host. After the
keyboard was used with a phone or another computer, it rejects this PC until it is paired again, and Windows asks
for confirmation in a dialog. Before you sign in there is nobody to answer it, so the keyboard simply does not type.

The optional Windows service fixes that. Install it in **Settings → Background service → Install service**
(one administrator confirmation) and check **Restore at startup and sign-in** for the keyboard. The service:

- reacts to events: Windows startup, sign-in, unlock, wake from sleep, the display turning on, and **Connect** in the tray;
- first gives the keyboard time to reconnect by itself (10 seconds after startup or wake, 5 seconds after the other
  events, none for **Connect**), then watches it for up to 10 minutes;
- while Windows still has the key, the service **tests that key** every few seconds instead of guessing: it opens an
  RFCOMM connection that requires authentication. A keyboard has no RFCOMM service, so the connection fails either way
  and the pairing is not touched, but what is left tells the cases apart:
  - nothing answers — the keyboard is asleep, off or busy with the other host; a sleeping keyboard reconnects by itself
    when you press a key;
  - the link stays up — the key is accepted: the keyboard is yours and merely idle (after a restart it does not connect
    until a key is pressed). Nothing is changed;
  - Windows drops the link at once, while the same connection without authentication stays up — the key is rejected:
    another host took the keyboard;
- key rejected and you clicked **Connect**: the service removes the old pairing, pairs again with bonding
  (`BluetoothAuthenticateDeviceEx`), answers the pairing request itself (`BluetoothRegisterForAuthenticationEx`) so no
  dialog appears, and enables the HID service. Waiting for Windows to drop the rejected key would take too long: the
  keyboard accepts a new pairing only for a short while after it is turned on. From **Connect** to typing takes about
  15 seconds;
- key rejected and nobody asked (startup, sign-in, wake): the service only says so on the sign-in screen — “was used
  by another device, turn it off and on” — and keeps the pairing. When the keyboard is turned on again, the next key
  test makes it ask for a new pairing, and that request is the proof: the service then pairs anew as above. Nothing
  is removed on the strength of one test;
- the test means something only on a fresh link (for several seconds after any connection Windows reuses the link and
  does not authenticate again), so tests are at least 15 seconds apart;
- it never reinstalls the HID service of a keyboard that may be asleep: the failed first HID connection would make
  Windows delete a good pairing;
- keeps watching until the keyboard has worked for a minute without interruption;
- **tells you what is going on** on the sign-in and lock screens, where the tray icon cannot: a small status line at
  the bottom of the screen says “not connected — press any key; if it does not connect within a few seconds, turn it off and on”,
  “pairing… keep it on” or “connected”. Without it you cannot tell whether to switch the keyboard again or to wait.
  The line is display only (it takes no keyboard or mouse input) and appears only while the keyboard does not work;
- never knocks outside these events: when you hand the keyboard to a phone on purpose, it is left alone. Every event,
  the keyboard state and the service's decision are written to the service log.

After another host used the keyboard, turn it off and on once: it accepts a new host only shortly after it is turned
on.

> 🔒 Automatic confirmation skips the pairing code check. The service confirms only devices you selected and only while
> it is restoring them after one of the events above; at any other time Windows asks as usual.

The service also performs the actions that need administrator rights for the tray app (reinstalling device services,
the Apple keyboard driver), so the app itself runs without them. It is installed to
`%ProgramFiles%\MagicSwitcher` and runs as LocalSystem: a service must not start an executable that a normal user
could replace. After updating the portable app, use **Update service** in the settings (the installer does that itself). Tested with Apple Magic Keyboard (A2450).

## Fn key and top row

On its own, Windows ignores the Fn key of Apple keyboards, so Fn+Backspace (Delete) and the media keys on the
top row do not work. Apple's Boot Camp keyboard driver fixes that, and the app can install it for you:
**Settings → Apple Magic Keyboard → Install driver**. The section is shown only when a supported Magic Keyboard
(2015–2021) is paired with the computer or the driver is already installed.

- The driver is **not shipped with the app**: it is Apple's proprietary software. The app downloads the official
  Boot Camp 6.1.14 update from Apple's servers, verifies its SHA-256, extracts the keyboard driver
  (`AppleKeyboardMagic2`, version 6.1.8086.4, which knows the 2021 keyboards, e.g. A2450) and installs it with
  `pnputil`. An internet connection and administrator rights are required. Apple's Boot Camp license terms apply.
- **Top row keys** (“Fn Lock”): F-keys or media keys without Fn. **Fn+Esc** switches at any time, and the tray shows
  which mode is on. The driver itself always stays in its default mode (media keys; F-keys with Fn); MagicSwitcher
  swaps the keys of the Apple keyboard in your session: the media keys become F7–F12 (the keyboard's consumer-control
  HID report arrives just before the media key and tells which keyboard it came from), and the Spotlight and dictation
  keys, which the driver sends as Win+S and Win+C, become F4 and F5. F3 and F6 are F-keys in both modes.
  **F1 and F2 always need Fn**: the driver keeps the brightness keys to itself, and Windows never sees them.
- Why not the driver's own setting (`OSXFnBehavior`)? Versions up to 1.3 switched it, but the driver reads it only when
  the keyboard starts, so every change meant restarting the keyboard (which could leave it without input after sleep),
  the driver's installer resets it whenever Windows installs the keyboard again, and in its F-keys mode the driver can
  lose the release of Delete pressed as **Fn+Backspace** — after Ctrl+Option+Fn+Backspace no keyboard types on the
  sign-in screen. On the sign-in and lock screens the top row sends media keys.
- The lock key (top right on 2021 models) is not handled by the driver.
- To remove the driver: Device Manager → the keyboard (“Apple Keyboard”) → Uninstall device → check
  “Attempt to remove the driver for this device”, then reconnect the keyboard.

## Remapping keys of the Apple keyboard only

**Settings → Apple Magic Keyboard → Remap keys…** changes what Caps Lock, Shift, Control, Option and Command send
(e.g. right Command → Delete, Caps Lock → Ctrl) on Apple keyboards only — other keyboards are not affected, unlike a
`Scancode Map` in the registry, which changes all keyboards. Works over Bluetooth and USB.

Besides single keys, a key can send **Screen snip (Win+Shift+S)**: unlike Print Screen, which Windows ignores while a
window started as administrator has the focus, that shortcut opens the Snipping Tool everywhere.

How: a low-level keyboard hook can replace keys but does not know which keyboard sent them; raw input knows the device
but arrives about a millisecond later, and not at all for a key the hook swallowed (measured with `tools/InputProbe`).
So a remapped key goes through first, and as soon as raw input reports that it came from an Apple keyboard the app takes
it back (with a neutral “mask” key, so a lone Win or Alt does not open a menu) and presses the replacement; repeats and
the release are replaced right away. With the background service the remapper runs as LocalSystem in your session, so it
also works in windows started as administrator; without the service it runs in the tray app and not in those windows.
It does not work on the sign-in and lock screens. If you used a `Scancode Map` for the same keys, remove it.

## Macros of the Apple keyboard

**Settings → Apple Magic Keyboard → Macros…**: a key of the Apple keyboard, alone or with modifiers, types a text — a
user name, an e-mail address, a phrase. `{TAB}`, `{ENTER}`, `{ESC}` and `{BACKSPACE}` in the text press those keys;
everything else is typed as it is, whatever the keyboard layout. Other keyboards do not trigger macros.

- **Keys**: F3 and F6 can be used alone (they are the function keys that reach Windows as plain keys from an Apple
  keyboard in either top row mode); a letter or a digit needs Control, Option or Command.
- **Where it works**: in Windows after you sign in, on the sign-in and lock screens too, or **only** on the sign-in and
  lock screens (the background service runs a helper on those screens). Typical use: a PC that does not show the last
  user — F3, only on the sign-in screen, types the user name and Tab, you type the PIN or password yourself, and in
  Windows F3 stays F3.
- **No passwords.** The text is stored as plain text, and a password that a program can type before you sign in would
  have to be readable by the machine without you — that is no protection. So macros are for things that are not secret.

How the keyboard is told apart: the hook sees the key before raw input names its keyboard, but raw input has reported
every earlier key, so “the keyboard that typed last” is known. If that was the Apple keyboard, the key is swallowed and
the macro runs; otherwise the key goes through, and the macro runs a moment later if raw input says it did come from
the Apple keyboard.

## The tray menu

- **Your keyboard**: its name and battery level with a check mark while it works here; **Connect “Name”** in bold when it
  does not (double-clicking the icon does the same; otherwise a double click opens the settings).
- **Restore the microphone of “Name”**: appears only while a speaker or headset is connected without its microphone.
- **Install version X**: appears only while a newer version is available (see [Updates](#updates)).
- **Other devices**: the devices checked on the experimental tab, if any.
- **Troubleshooting**: reconnect the keyboard anyway, **Restart Windows audio**, **Check for updates**, the logs.

## Battery level

If a connected device reports its battery level, it is shown in the menu item
(“Magic Keyboard — battery 80%”) and in the tray icon tooltip. Sources, in order:

1. The value Windows shows in Settings → Bluetooth & devices (Hands-Free speakers and headsets, many BLE devices).
2. The standard GATT Battery Service for BLE devices.
3. The device's HID reports: standard Battery Strength / Absolute State Of Charge usages and Apple's
   report `0x90` — this is how the battery of Apple Magic Keyboard is read (other Apple Bluetooth devices
   that use the same report should work too, but have not been tested).

When the level drops to the configured threshold (15% by default, 0 turns it off), a notification is shown.

## Sound stopped working everywhere: Restart Windows audio

On some laptops the audio driver occasionally gets stuck: the speakers, the microphone and Bluetooth audio stop working
at once (on Intel Smart Sound laptops Bluetooth audio goes through the same audio DSP), turning the speaker off and on does
not help, and a reboot does. **Restart Windows audio** (tray menu → **Troubleshooting**) restarts the Windows audio services
(`AudioEndpointBuilder`, `Audiosrv` and the services that depend on them) and, while they are stopped, the audio DSP's
Bluetooth devices (“Intel Smart Sound Technology for Bluetooth Audio / LE Audio”: when that path gets stuck, a speaker's
microphone does not come back even after reconnecting all its audio profiles). Then it reconnects the selected speakers
and headsets that are connected. It goes through the background service (no prompt) or asks for a UAC confirmation.

### A speaker or headset that loses its microphone

Sometimes a Bluetooth speaker or headset stays connected but Windows shows it as “Connected audio” instead of
“Connected mic, audio”: the microphone is gone and reconnecting the device does not bring it back. MagicSwitcher checks
every connected Bluetooth audio device (selected in settings or not) twice a minute. When one has Hands-Free enabled but
no microphone, you get a notification: click it, or choose **Restore the microphone of “Name”** in the tray menu (it is
the same action as **Restart Windows audio**).

**Settings → General** has two options: *Notify when a Bluetooth speaker or headset loses its microphone* (on by default)
and *Restore the microphone automatically* (off by default: restarting audio interrupts sound in all apps for a few
seconds, also during a call; it needs the background service). A device counts as having lost its microphone after a
minute without one, and it is repaired automatically at most once in 15 minutes (or again after you turn the device off
and on): when the repair does not help, the tray menu item stays for another try.

Often the microphone is missing right after the device connects: Windows loads the device's Hands-Free driver but does
not finish the Hands-Free connection with it, and never tries again (seen with different speakers and headphones, with
Intel's or Microsoft's Bluetooth audio driver). So when a device connects without a microphone, MagicSwitcher waits
15 seconds and, if the microphone is still not there, restarts only that device's Hands-Free profile: the microphone
appears in a couple of seconds, music keeps playing, and Windows audio is not restarted. This happens once per
connection, needs the background service, and not while an app records from a microphone.

No automatic repair during a call: while any app records from a microphone (Teams, Zoom, a browser — Windows keeps
this for its microphone privacy indicator), the repair waits, and after the app lets the microphone go it waits 30 more
seconds, because the device then switches back from Hands-Free and may come back by itself. Choosing **Restore the
microphone** or **Restart Windows audio** yourself during a call asks first.

## Other devices and how connecting works

1. On the **Other devices (experimental)** tab of the settings, check any paired devices (the list comes from Windows: Classic and BLE): other multi-host
   keyboards, speakers, headphones, mice.
2. Each of them gets an item under **Other devices** in the tray icon menu:
   - **Connect “Name”** if the device is not connected to this PC;
   - **Reconnect “Name”** with a check mark if it is connected.
3. When you click the item:
   - **Classic (BR/EDR), not connected**:
     1. An uncached SDP query makes the adapter page the device.
     2. If that is not enough, the device's standard profiles are reinstalled
        (`BluetoothSetServiceState` disable → enable), and Windows initiates the connection again.
   - **Classic, already connected**: only the services selected for the device are reinstalled
     (by default HID for keyboards/mice and all audio profiles — A2DP, Hands-Free, Headset, AVRCP — for speakers
     and headsets: re-enabling only Hands-Free while A2DP keeps the device connected often does not bring the
     microphone back). This is the same as “Disconnect → Connect” in Windows Settings. Each service takes about 3 seconds.
   - **BLE**: `GattSession.MaintainConnection = true` plus an uncached GATT query.
     The public Windows API offers no way to force-disconnect an active BLE connection.
4. The app waits until the connection has held steadily for a few seconds and shows a notification.
   For a speaker or headset it also checks that the microphone (the Hands-Free capture endpoint) is back; if the device
   came back with audio only, all audio profiles are reconnected once more, and if the microphone is still missing,
   the notification says so.

> ⚠️ The result depends on the device firmware. Many multi-channel keyboards (Logitech MX Keys/K380/K780, Keychron,
> Microsoft, etc.) accept an incoming connection from a host paired on another channel and switch over by themselves.
> Apple Magic Keyboard has a single channel and needs to be paired again after another host: that is what the
> background service does. Some only listen on the active channel; those cannot be
> switched from software at all. Speakers that support only one connection at a time may also refuse
> until they are disconnected from the other computer.

Without the service, the app does not pair devices: it works with devices that are already paired with Windows.
For keyboards marked **Restore at startup and sign-in**, the service also handles the case where another host
took the keyboard over (see above), and the tray's **Connect** goes through the service.

## Settings

- **Keyboard** tab: your keyboard and **Restore at startup and sign-in**; the Apple driver, **top row** mode and
  **key remapping**; the **background service** (install, update or remove).
- **General** tab: language, low battery warning threshold, notifications, start with Windows, and what to do when a
  speaker or headset loses its microphone (notify; restore automatically), and checking for updates.
- **Other devices (experimental)** tab: other devices to show in the tray menu for a one-click reconnect, the
  **services to reconnect** for each Classic device (Automatic, or a manual selection) and the connection timeout.

## Languages

The UI is available in English, Russian and Ukrainian. By default the Windows display language is used
(English if it is not supported). The language can be changed in **Settings**.

Strings live in `src/MagicSwitcher/Localization/Strings*.resx`. To add a language, copy `Strings.resx`
to `Strings.<culture>.resx` (e.g. `Strings.de.resx`), translate the values and add the language to
`AppLanguage.Supported` and to `SatelliteResourceLanguages` in the `.csproj`.

## Requirements

- Windows 10 2004 (19041) or Windows 11
- .NET 10 SDK, Visual Studio 2026 / Rider / `dotnet` CLI
- The device must be **paired beforehand** with each computer (on its own channel for multi-host keyboards).
  Install the app on every computer you want to pull the keyboard to.
- NuGet restores the only third-party dependency, [SharpCompress](https://github.com/adamhathcock/sharpcompress)
  (MIT), used to extract Apple's driver package.

## Build and run

```powershell
dotnet build -c Release
dotnet run --project src/MagicSwitcher

# Publish to a folder (requires the .NET 10 Desktop Runtime)
dotnet publish src/MagicSwitcher -c Release -r win-x64 --self-contained false -o publish

# Or fully self-contained (this is how the releases are built: a folder, not a single-file exe)
dotnet publish src/MagicSwitcher -c Release -r win-x64 --self-contained true -o publish
```

## Administrator rights

The app runs without administrator rights. The actions that need them — reinstalling device services
(`BluetoothSetServiceState` may return `ERROR_ACCESS_DENIED`), installing the Apple keyboard driver and restarting
Windows audio — go through the background service when it is installed. Without the service, the app asks for a UAC
confirmation when Windows denies an action.

## Updates

A minute after start and then once a day MagicSwitcher asks GitHub for the latest release. When there is a newer one,
you get one notification and a bold **Install version X** item at the top of the tray menu; nothing is installed until
you click one of them. Then the app downloads the release's `.msi`, checks it against the SHA-256 that GitHub
publishes for every release file (a file that does not match is deleted, and nothing is installed) and starts it:
Windows asks for administrator rights, and the installer upgrades in place — settings, pairings and the service stay,
and the new version starts by itself. The installer's log is `%TEMP%\MagicSwitcher-update.log`.

A copy started from the `.zip` cannot update itself: the item opens the release page instead. **Settings → General →
Check for updates once a day** turns the check off; **Troubleshooting → Check for updates** checks right away.

Updates are not installed silently by the background service on purpose: the app is not code-signed yet, so only the
download over HTTPS and GitHub's checksum vouch for the file, and a program running as LocalSystem should not install
something on that alone.

## Upgrading from Bluetooth Switcher

Before 1.2 the app was called **Bluetooth Switcher**. On the first start, MagicSwitcher copies its settings from
`%AppData%\BluetoothSwitcher` and moves the **Start with Windows** entry. Bluetooth Switcher 1.0 ran elevated through
a Task Scheduler task: MagicSwitcher removes it (one UAC confirmation). Installing the MagicSwitcher service removes an
older Bluetooth Switcher service.

## Releasing

Pushing a version tag builds the app on GitHub Actions and publishes a release with the installer and the archive
(`.github/workflows/release.yml`); the version is taken from the tag:

```powershell
git tag v1.5.10
git push origin v1.5.10
```

The installer is a WiX project (`installer/`, MSI). To build it locally:

```powershell
dotnet publish src/MagicSwitcher -c Release -r win-x64 --self-contained true -p:DebugType=none -o publish\MagicSwitcher
dotnet build installer -c Release -p:Version=1.5.10 -p:AppDir="$PWD\publish\MagicSwitcher"
```

The service is not described in the MSI tables: the installer calls `MagicSwitcher.exe --install-service` and
`--uninstall-service`, the same code the portable version uses.

## Files

| Path | Purpose |
|---|---|
| `%AppData%\MagicSwitcher\settings.json` | settings (selected devices and services, timeout, language, battery threshold) |
| `%AppData%\MagicSwitcher\log.txt` | log (tray menu → **Troubleshooting** → **Open log**) |
| `%ProgramFiles%\MagicSwitcher\` | the service's copy of the app |
| `%ProgramData%\MagicSwitcher\service.json` | devices the service restores, remapped keys |
| `%ProgramData%\MagicSwitcher\top-row.txt` | top row mode (Fn Lock): F-keys or media keys |
| `%ProgramData%\MagicSwitcher\service-log.txt` | service log (tray menu → **Troubleshooting** → **Open service log**) |
| `%ProgramData%\MagicSwitcher\remap-log.txt` | log of the key remapper started by the service |
| `%ProgramData%\MagicSwitcher\signin-log.txt` | log of the macro helper on the sign-in and lock screens |
| `%ProgramData%\MagicSwitcher\status.txt`, `overlay-log.txt` | what the status line on the sign-in screen shows, and its log |

## Project structure

```
src/MagicSwitcher/
├─ Program.cs                     — entry point: tray app, service (--service), elevated helpers
├─ Bluetooth/
│  ├─ BluetoothManager.cs         — device enumeration and reconnect logic
│  ├─ DeviceStatusMonitor.cs      — tracks ConnectionStatus for the menu
│  ├─ AudioEndpoints.cs           — does a speaker or headset have its microphone
│  ├─ MicrophoneWatcher.cs        — notices connected audio devices that lost it
│  ├─ MicrophoneUse.cs            — which apps record from a microphone now (no repair during a call)
│  ├─ NativeBluetooth.cs          — P/Invoke to bthprops.cpl (service reinstall)
│  ├─ NativeBluetooth.Pairing.cs  — pairing without the Windows dialog
│  ├─ NativeBluetooth.LinkKey.cs  — does the device still accept the stored link key
│  ├─ BatteryReader.cs            — battery level: Windows property, BLE GATT
│  ├─ HidBatteryReader.cs         — battery level from HID reports (incl. Apple)
│  ├─ HidNative.cs                — shared hid.dll interop, HID collection lookup
│  └─ Models.cs
├─ Infrastructure/                — settings, log, autostart, UAC, updates from GitHub (Updater.cs)
├─ Service/
│  ├─ ServiceHost.cs              — Windows service plumbing (SCM, sign-in/unlock/wake/display events)
│  ├─ BluetoothService.cs         — the service: commands from the tray app
│  ├─ PairingGuard.cs             — restores keyboards, re-pairs and confirms pairing requests
│  ├─ ServicePipe.cs              — named pipe protocol between the tray app and the service
│  ├─ ServiceInstaller.cs         — installs to Program Files, registers / removes the service
│  ├─ PrivilegedActions.cs        — admin actions: through the service, or with UAC
│  ├─ RemapHelper.cs              — runs the key remapper as SYSTEM in the user's session
│  ├─ StatusOverlay.cs            — status line on the sign-in and lock screens (KeyboardStatus.cs: what it shows)
│  └─ WindowsAudio.cs             — restarts the audio services and Intel Smart Sound Bluetooth audio
├─ Keyboard/
│  ├─ AppleKeyboardDriver.cs      — downloads/installs Apple's keyboard driver, Fn mode
│  ├─ KeyRemapper.cs              — remaps keys of Apple keyboards only (hook + raw input), Fn Lock
│  ├─ AppleTopRow.cs              — top row mode shared by the remapper, the service and the tray
│  ├─ KeyRemapper.Macros.cs       — macros: a key of the Apple keyboard types a text (KeyMacro.cs)
│  └─ KeyMapping.cs
├─ Localization/                  — Strings*.resx (en/ru/uk), language selection
└─ UI/
   ├─ TrayApplicationContext.cs   — tray icon and menu
   ├─ SettingsForm.cs             — settings window
   ├─ KeyRemapForm.cs             — key remapping dialog
   ├─ MacroForm.cs                — macros dialog
   └─ TrayIconFactory.cs          — icon drawn at runtime
tools/InputProbe/                 — logs the order of keyboard hook, raw input and HID reports (used to design the remapper)
tools/KeyProbe/                   — tests whether a paired keyboard still accepts the stored link key
installer/                        — the MSI installer (WiX)
```

## License

[MIT](LICENSE). Apple's Boot Camp keyboard driver is not part of this project: it is downloaded from Apple on demand
and is covered by Apple's own license terms.

## Support the project

If you find the app useful, you can [buy the author a coffee ☕](https://buymeacoffee.com/sashko2000).
