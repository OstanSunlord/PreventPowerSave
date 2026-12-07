# PreventPowerSave

A Windows desktop application that prevents your screen from locking and the system from entering power-save mode. Built on .NET Framework 4.7.2 (WinForms) and uses the Windows API `SetThreadExecutionState` under the hood.

Originally created to work around policy-enforced screen lock timeouts.

## Requirements

- Windows 10 or later
- [.NET Framework 4.7.2 Runtime](https://dotnet.microsoft.com/en-us/download/dotnet-framework/net472) (already included in Windows 10 1803+)

## Installation

Build the installer from source (see [Build](#build)) and then:

1. Run `publish/PreventPowerSave.Setup.exe`
2. Accept the license and select **Install** — an older version is removed and a running copy is closed first
3. Select **Launch**, or start **Prevent PowerSave** from the Start menu

Running the same setup again offers **Repair** and **Uninstall**. `PreventLockScreenSetup.msi` can still be installed on its own.

## Features

- **Timed or Endless mode** — run for a configured interval (minutes) or indefinitely
- **AFK prevention** — sends a 1-pixel mouse jiggle every 30 seconds when idle for ~4.5 minutes, keeping Teams and similar apps from marking you as away
- **Time scheduler** — define hour-based time slots when power-save prevention should activate automatically
- **System tray or window mode** — run as a compact system tray icon or a standard window
- **Windows 11 look** — Fluent-style windows with rounded corners, toggle switches, settings cards, icons, a live countdown and a themed title bar; sharp on high-DPI and mixed-DPI monitors
- **Light / Dark / Follow Windows theme** — follows the Windows app theme and accent colour by default, and switches live when Windows does
- **Toast notifications** — Windows toast notification on start and stop events
- **Run on startup** — optional registry entry to launch with Windows
- **Global hotkey** — `Ctrl+Alt+S` toggles start/stop from anywhere
- **Persistent configuration** — settings saved to `%APPDATA%\PreventPowerSaveApp\Config.xml`

## Build

**Prerequisites for building:**

- Visual Studio 2022 with the **.NET desktop development** workload
- [WiX Toolset v3.11](https://github.com/wixtoolset/wix3/releases) (only needed to build the installer)

Open `PreventPowerSave.sln` in Visual Studio 2022 and build, or use MSBuild from the command line:

```powershell
# Build the app only
msbuild PreventPowerSaveApp\PreventPowerSaveApp.csproj /t:Restore;Build /p:Configuration=Release

# Build the app + MSI + setup.exe
msbuild PreventPowerSave.Bundle\PreventPowerSave.Bundle.wixproj /p:Configuration=Release /p:Platform=x86
```

The setup project automatically builds the app first and then runs `heat.exe` to harvest the `bin\Release` output into `AppFiles.wxs` (generated, not in git) before linking the MSI. The MSI version is the app's `AssemblyVersion` in `Properties\AssemblyInfo.cs` — bump it for each release.

Installing a new MSI removes the old version first (also when the version is unchanged), closes a running Prevent PowerSave before replacing files, and starts the app when the install finishes.

- App output: `PreventPowerSaveApp\bin\Release\PreventPowerSave.exe`
- MSI output: `publish\PreventLockScreenSetup.msi`
- Setup output: `publish\PreventPowerSave.Setup.exe` — a WiX Burn bundle around the MSI, built in Release only. Only "Prevent PowerSave" is listed in Apps.

## Troubleshooting

**Toast notifications do not appear**
The app uses Windows toast notifications. Make sure notifications are not disabled for the app in Windows Settings → System → Notifications.

**The app does not start with Windows**
The run-on-startup option writes to the registry (`HKCU\SOFTWARE\Microsoft\Windows\CurrentVersion\Run`). If your machine has group policy restrictions on this key the setting will have no effect.

**Global hotkey (Ctrl+Alt+S) does not work**
Another application may already have registered the same hotkey. Try closing other apps or check your keyboard shortcut manager software.

**"Could not load file or assembly" error on launch**
The .NET Framework 4.7.2 runtime is missing. Download and install it from [Microsoft's website](https://dotnet.microsoft.com/en-us/download/dotnet-framework/net472) and try again.

## Configuration Options

| Setting | Description |
|---|---|
| Interval | Duration in minutes (used when Endless mode is off) |
| Endless mode | Runs until manually stopped; progress bar switches to marquee style |
| AFK prevention | Jiggle mouse when idle > 4.5 min to prevent Teams away status |
| Theme | Use Windows setting (default), Light or Dark |
| Run on startup | Adds/removes registry entry under `HKCU\...\Run` |
| Run in system tray | Start minimized to tray instead of showing a window |
| Scheduler | Hour-based time slots for automatic activation |

## System Tray Menu

| Item | Action |
|---|---|
| Header (app name) | Opens the status window (a single left-click on the tray icon does the same) |
| Start | Starts power-save prevention (timed or endless, as configured) |
| Stop | Stops power-save prevention |
| Schedule… | Opens the scheduler dialog |
| Settings… | Opens the settings dialog |
| Exit | Stops and closes the app |
