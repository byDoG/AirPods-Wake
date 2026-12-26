# AirPods Wake

> Smile and wave. Your AirPods mic is awake.

A tiny Windows tray utility that wakes the Bluetooth Hands-Free microphone when an app starts a voice session, then gets out of the way.

[Русский](README.ru.md) · [Technical investigation](docs/DIAGNOSIS.md) · [Test matrix](docs/TESTING.md) · [FAQ](docs/FAQ.md)

## Why it exists

On some Windows 10 systems, AirPods connect correctly and the Hands-Free microphone is selected, but recording produces silence until the Hands-Free output is also started. AirPods Wake detects a new active microphone session and briefly opens a silent output stream (250 ms), then stops and releases it. Windows handles the rest. No constant silent stream is needed on the tested configuration.

**This is a user-mode workaround, not a modified Bluetooth driver.** It does not record audio, change microphone privacy settings, disable devices, terminate other apps, or send telemetry. No installer is needed.

## Download

Download the portable Windows x64 beta from [GitHub Releases](https://github.com/byDoG/AirPods-Wake/releases). No installation required. The executable is unsigned; the source is available to inspect and build.

## How to use

1. Pair AirPods normally using Windows Bluetooth settings.
2. Select AirPods Stereo for normal playback, and AirPods Hands-Free as the default communications output and microphone.
3. Run the portable EXE. The tray icon appears; **Auto** is selected by default.
4. Use the microphone in a voice app. When the app releases its Hands-Free session, Windows can resume Stereo.

Click either mouse button on the tray icon:
- **Auto** — activates the microphone on demand; does not change Windows playback defaults.
- **Talk** — explicitly routes playback to Hands-Free, useful for games and calls that use the normal playback endpoint.
- **Music** — selects Stereo; if an external app still holds Hands-Free, finish that voice session.
- **Start with Windows** — optional per-user Startup shortcut. Check to create it, uncheck to remove it. After moving the EXE, launch it once from the new location to refresh its existing shortcut automatically. See [FAQ](docs/FAQ.md).
- **Exit** — stop the helper and conditionally restore output defaults changed by its manual modes.

The UI follows the Windows display language. Available: English, Russian, Ukrainian, Italian, German, French, Spanish, Portuguese, Polish, Turkish, Japanese, Korean, Simplified Chinese and Traditional Chinese. Unsupported languages fall back to English. Translators can add entries to `src/Localization.cs`.

## Tested

| Setup or scenario | Result |
| --- | --- |
| Windows 10 x64 build 19045; AirPods Pro first generation (A2084, firmware 6F21); LinQ BLV50 USB Bluetooth controller (33FA:0001) | Verified |
| ChatGPT desktop dictation, automatic Stereo return | Passed on v0.5 |
| WhatsApp desktop voice message | Passed on v0.5 |
| Two-way WhatsApp call, automatic Stereo return | Passed on v0.5 |
| Reconnect after sleep, other adapters, Windows 11, other AirPods models | Not yet verified |

Bluetooth Classic Hands-Free is mono on Windows 10; this utility cannot provide high-quality stereo and microphone simultaneously. The utility has been tested on one hardware configuration and is experimental.

## Build from source

On Windows with the in-box .NET Framework 4.x compiler, open PowerShell in this folder and run:

```powershell
.\Build.ps1
```

The build produces `bin/AirPods_Wake_v0.5.4.exe` and an icon preview, then runs read-only logic and localization probes. No third-party packages are required. v0.5.1 starts normally on the test PC; v0.5.2 adds optional startup and restores manual output routing when returning to Auto. v0.5.2 was confirmed after reboot with voice input and Stereo return. v0.5.3 adds automatic shortcut repair; the isolated relocation probe passed, the existing Startup link was verified to update to v0.5.3 on launch. v0.5.4 improves shortcut verification after relocating to paths on another volume; the running EXE and actual link were verified after the update. Audio behavior is unchanged.

## Privacy and limitations

Auto queries audio-session state and starts a short silent **output** stream; it never creates a microphone capture client or reads microphone samples. Manual output routing uses the internal Windows IPolicyConfig interface; it is not publicly supported and may fail on different Windows versions. If another program keeps its voice session open, AirPods Wake will not forcibly terminate it.

AirPods is a trademark of Apple Inc. This is an independent utility, not affiliated with Apple, Microsoft, or Logitech.

Released under the [MIT License](LICENSE). Contributions and hardware test reports are welcome.
