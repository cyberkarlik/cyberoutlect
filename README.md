# cyberoutlect

Switch between speakers and headphones from the Windows system tray. Pick an output and cyberoutlect sets it as the default for media, system sounds, and voice calls. It unmutes that output and mutes the others without changing their volume levels.

**[Download cyberoutlect.exe](https://github.com/cyberkarlik/cyberoutlect/releases/latest/download/cyberoutlect.exe)** · [Release notes](https://github.com/cyberkarlik/cyberoutlect/releases) · [Report an issue](https://github.com/cyberkarlik/cyberoutlect/issues)

Windows 11 x64 · .NET Framework 4.8 · English and Russian · No installer

| Dark mode | Light mode |
|:---:|:---:|
| <img src="docs/menu-dark.png" width="420" alt="The tray menu with USB headphones active and Bluetooth and wired speakers muted"> | <img src="docs/menu-light.png" width="420" alt="The same playback devices in light mode"> |

## Get started

1. Save `cyberoutlect.exe` somewhere you plan to keep it and run it.
2. Click the cat wearing headphones in the system tray. If you can't see it, check the hidden icons next to the clock. Running the EXE again also opens the menu.
3. Click an output name. A check mark shows the default output. A crossed-out speaker means the device is muted.
4. To start the app automatically when you sign in, turn on the switch at the bottom left.

The menu refreshes each time you open it. Click outside to dismiss all windows, or press **Esc** to close the current one. The app leaves microphone settings alone.

## Language

The app starts in Russian on Russian-language Windows and in English elsewhere. Click **English** or **Русский** at the bottom of the menu to switch immediately. The app remembers your choice. Device names from Windows and your custom labels are preserved.

## Organize your outputs

| Action | How it works |
|---|---|
| Rename | Click the pencil or press **F2**. The name changes only in cyberoutlect. Hover over the row to see the Windows name. |
| Hide | Right-click a row and choose **Hide from list**. Hiding an output leaves playback unchanged. Hidden devices still get muted when you select another output. |
| Restore | Click **Hidden** in the top right. Restore one device or all of them. A disconnected device will reappear when it reconnects. |
| Undo | After switching, use the undo arrow above the startup switch to restore the previous output and mute settings. Undo is available until you quit. |

## Appearance

Click **Theme** next to the app name. **Follow Windows** follows Windows app mode and adjusts the system accent for contrast. Choose **Custom palette** to edit the colors. Choose the accent, background, card, or text color, then drag in the picker or enter a six-digit HEX value. The preview updates as you edit.

| Follow Windows or choose a theme | Customize the palette |
|:---:|:---:|
| <img src="docs/themes.png" width="320" alt="Windows sync, custom colors, and four preset themes"> | <img src="docs/palette.png" width="408" alt="Color picker with a hue slider, HEX input, and live device preview"> |

## If you hear no sound

- In your game, player, or chat app, select the system default output. An app pinned to a specific device may keep playing to a muted output.
- If the same speakers are connected by both cable and Bluetooth, select the matching input on the speakers. Windows controls where the PC sends audio. The speaker's input selector determines which signal it plays.
- Check the selected device's volume. A setting of zero stays at zero. If you connected or disconnected hardware, reopen the tray menu and select the output again.

## Build and test

Run these commands in PowerShell from the repository root on Windows x64 with .NET Framework 4.8.

```powershell
.\build.cmd
.\test.cmd
```

The build uses the .NET Framework C# compiler, generates the multi-size icon, and produces `cyberoutlect.exe`. No package downloads are needed. The tests use simulated audio endpoints and temporary test values in the current user's registry. They leave the real playback devices unchanged.

## Settings and removal

Language, names, hidden devices, and colors are stored locally under `HKEY_CURRENT_USER\Software\ZvukTray`. To remove the app, turn off startup, choose the power button at the bottom right, and delete the EXE. The last output and mute settings stay in effect after the app exits.

Created by [Cyberkarlik](https://github.com/cyberkarlik).
