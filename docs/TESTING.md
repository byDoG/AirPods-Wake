# Beta test checklist

Do not change drivers or privacy permissions to test AirPods Wake. Pair normally. Stop older versions before launching.

| Test | v0.5 original result | v0.5.1 localization build |
| --- | --- | --- |
| Build / startup / session logic | Passed | Build and read-only probes |
| ChatGPT desktop dictation | Passed | Live test pending |
| WhatsApp voice message | Passed | Live test pending |
| WhatsApp two-way call | Passed | Live test pending |
| Stereo music resumes after call | Passed | Live test pending |
| Put earbuds in case, remove and repeat | Not verified | Pending |
| Unplug/replug adapter, change USB port | Not verified for app | Pending |
| Sleep/resume, multiple AirPods | Not verified | Pending |
| Explicit Talk/Music modes, manual profile change | Not verified in v0.5 | Pending |
| Other Windows builds, adapters, headsets | Not verified | Pending |

### How to report a problem

Include Windows version/build, adapter make/model and USB VID/PID (not device serial/MAC), AirPods model and firmware (not serial number), affected application, and what happens in Stereo versus Hands-Free. In Auto, check if there is an actual voice signal and whether music resumes after releasing the session. Do not send microphone recordings, personal contacts, credentials, or Bluetooth addresses.

### Release gate

- [x] Tested original v0.5 on one PC with real dictation and two-way call.
- [x] Source package retains same tested wake mechanism.
- [x] v0.5.2 localized build tested after reboot with voice input and Stereo return.
- [ ] Confirm headset reconnect behavior (not a blocker for experimental beta).
- [x] MIT license and public beta publication approved by the owner.
- [ ] Optional: testers on different hardware.
## 0.5.2 update

The user confirmed v0.5.1 launches and exercised manual mode behavior. The v0.5.2 build passed 14-language/20-label validation, the wake logic probe, and a Shell shortcut test that created, verified and deleted a temporary .lnk in the build folder. No shortcut was added to the real Startup folder during the probe. The user confirmed that v0.5.2 starts after a real Windows reboot, voice input works, and Stereo returns. Headset reconnect remains unverified.

## 0.5.3 update

The isolated shortcut probe moved a real copy of the executable to a new folder, repaired target and working directory, checked idempotency, verified no opt-in creation, and checked foreign-link protection. The actual user Startup folder was not modified during the test. After the user started v0.5.3, the actual existing Startup link was read back and confirmed to target the running v0.5.3 executable with the correct working directory. Moving the live user EXE to another folder and rebooting has not yet been tested.

## 0.5.4 update

After relocating v0.5.3 to another volume, the user saw a shortcut verification warning. Read-back confirmed the real shortcut correctly targeted the running executable and working directory. Repeated isolated checks using the relocated target passed; the transient warning was not reproduced. v0.5.4 uses normalized long paths, one combined shortcut snapshot and bounded verification retries. The expanded isolated tests and existing audio/localization probes passed. The user confirmed v0.5.4 worked after launching from the relocated folder; read-back verified the actual Startup link pointed to the running v0.5.4 EXE with the correct working directory. Reboot after this update remains unverified.
