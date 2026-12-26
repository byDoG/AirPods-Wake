# Technical investigation / Техническое исследование

## Scope and evidence

This investigation concerns capture-only HFP silence on a tested Windows 10 19045 x64 PC, AirPods Pro generation 1 (A2084 / 6F21), and LinQ BLV50 (BARROT USB 33FA:0001). It does not establish a universal AirPods defect or identify the exact faulty driver instruction.

- Windows normally pairs the headset and exposes Stereo (A2DP) and Hands-Free endpoints. Stereo is suppressed during HFP capture (expected for Bluetooth Classic).
- Without a render stream, an active capture session and SCO CONNECTED event are present but the microphone signal is zero. This also happens in the Windows Recording tab, ChatGPT Classic and WhatsApp.
- User-mode WASAPI silent HFP render restores useful input. A preliminary continuous-silence workaround was later replaced with one-shot priming.
- Clean monitoring confirmed: capture session created, SCO connected, capture ACTIVE, HFP render inactive; after cancelling dictation, SCO disconnected and capture inactive; Stereo resumed. This proves normal teardown can work, independent of the capture-only defect.
- Both HFP endpoints expose 8 kHz mono 16-bit device PCM; Stereo is 44.1 kHz. PCM format is not proof of the negotiated over-the-air codec.
- An older USB 0A12:0001 REV_7558 controller gave faint noise, not voice. That ID/revision may belong to a CSR clone and is not a proven independent healthy control.

## The decisive six-stage test

The existing Windows Recording session remained active. Only the aggregate numerical endpoint peak was observed; no capture stream or samples were acquired by the probe.

| Stage | HFP render | Samples > 0.001 | Max peak |
| --- | --- | ---: | ---: |
| A | No initialized output | 0/56 | 0 |
| B | Initialized, not started | 0/57 | 0 |
| C | Started, silent buffers | 63/65 | 0.3519 |
| D | Stopped, not released | 57/57 | 0.5790 |
| E | Restarted | 65/65 | 0.3369 |
| F | Stopped and released | 56/56 | 0.3853 |

Closing and reopening Recording restored the failure. A later 250 ms Start/Stop/Release pulse produced 97/97 above-threshold peak observations during the following 12 seconds (baseline 0/32). After release, only the user's Recording capture was active, with no active HFP render. The pulse is enough on the tested machine. The minimum universally sufficient duration is unknown.

## Driver review (read only)

All four binaries were validly signed by Microsoft:
- BthHfAud.sys 10.0.19041.5794: Hands-Free audio / AVStream pin processing; table imports include KsPinAttemptProcessing, KsPinGetLeadingEdgeStreamPointer, KsStreamPointerClone, KsStreamPointerAdvanceOffsets.
- BthHfEnum.sys 10.0.19041.5794: HFP enumerator/control; imports btampm and WDF.
- BTHUSB.SYS and bthport.sys 10.0.19041.3636: USB and Bluetooth transport stack.
- bth.inf package 10.0.19041.5848. HFP INF 10.0.19041.5794 explicitly binds BTHHFENUM\\BthHFPAudio to SCO over HCI (in-band).
- HFP INF default timestamps: CloseChannelTimeoutMS=2000, LastIrpTimeoutMS=250, SleepBeforeOpenTimeoutMS=600, SleepAfterOpenTimeoutMS=1000, EnterActiveMode=1. These were inspected only, not modified.
- Capture effects registration uses Microsoft MsApoFxProxy discovery APO CLSID 889C03C8-ABAD-4004-BF0A-BC7BB825E166, not evidence of a third-party voice processing effect.

Official public debug symbol metadata, for the exact driver versions:
- BthHFAud.pdb: 64FB94E9F1DE1E0E10D7B8B0B4ED04A61.
- BthHFEnum.pdb: 2047C6053624AAA05544FC661B5F40521.
- bthusb.pdb: 8592B405C8575BD239E0E32DE7E8683C1.
- bthport.pdb: 9592ACCF1AE3F7F0AE00D2CD3A01BFA51.

BthHFAud public symbol names include `ScoStreamOpen`, `ScoStreamDereference`, `CPcmPin::PinSetDeviceState`, `CPcmPin::PinProcess`, `AV_ProcessPcm`, `AV_ProcessPcm_Completion`, `AV_FlushPcm`, `KickThePin`, `PendThePin`, and `StreamStatusUpdateCompleted`. They suggest a possible pin/PCM queue initialization or resume problem; function names do not prove control flow or fault location. USB transport/controller and firmware interactions remain possible. No Microsoft binary or symbol file is redistributed here.

## Discarded approaches

- Driver reinstall/replacement did not solve the observed problem.
- Endpoint disable/enable pulse was verified but apps could reopen capture immediately.
- Direct temporary registry consent change did not release an active session; the actual Windows privacy UI toggle did, but it affects all apps and requires UI. These reset mechanisms were removed from the current source.
- Exclusive PCM16 8 kHz WASAPI initialization (no Start or audio capture) succeeded but preemption of a stuck session was not validated.
- An unrelated G435 proprietary dongle investigation proved radio pairing, not audio transport, and was abandoned in favor of Windows Bluetooth. It is not part of this app.

## Next investigations (optional)

A/B USB ETW header-only counters before/after render start could distinguish missing IN requests from controller errors. No audio payload collection is necessary. A known-good controller or the same devices under another OS would help isolate the cause. The tested workaround does not require either diagnostic to run.

## Primary references

- [Bluetooth Classic Audio — Microsoft](https://learn.microsoft.com/windows-hardware/drivers/bluetooth/bluetooth-classic-audio)
- [HFP device connection](https://learn.microsoft.com/windows-hardware/drivers/audio/hfp-device-connection)
- [BRB_SCO_TRANSFER](https://learn.microsoft.com/en-us/windows-hardware/drivers/ddi/bthddi/ns-bthddi-_brb_sco_transfer)
- [Restarting Processing in AVStream](https://learn.microsoft.com/en-us/windows-hardware/drivers/stream/restarting-processing-in-avstream)
- [Microsoft Public Symbol Server](https://learn.microsoft.com/en-us/windows-hardware/drivers/debugger/microsoft-public-symbols)
- [Implementing Audio Processing Objects](https://learn.microsoft.com/en-us/windows-hardware/drivers/audio/implementing-audio-processing-objects)
- [USB ETW trace headers](https://learn.microsoft.com/en-us/windows-hardware/drivers/usbcon/how-to-capture-a-usb-event-trace)
- [WASAPI exclusive streams](https://learn.microsoft.com/windows/win32/coreaudio/exclusive-mode-streams)
- [Independent IPolicyConfig interface reference](https://github.com/LizardByte/Sunshine/blob/master/src/platform/windows/PolicyConfig.h)
