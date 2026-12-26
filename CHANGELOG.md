# Changelog

## 0.5.4 - startup verification resilience

- Normalize shortcut paths and resolve long path names; use the current process executable path.
- Verify target, working directory, ownership and arguments in one read with a bounded retry after saving.
- Extend isolated probes to paths containing spaces, #, Unicode, and direct executable links.
- Actual startup link verified after launching the updated EXE from a relocated folder.
- No change to audio wake logic.

## 0.5.3 - portable startup repair

- Automatically refresh the existing owned Startup shortcut after launching the portable EXE from a new path.
- No new entry when opted out; no changes to Task Manager startup approval or unrelated shortcuts.
- Isolated probe verifies actual file move, target and working directory, idempotency, opt-out and foreign-link protection.
- Same audio wake logic as 0.5.2.

## 0.5.2 — optional startup

- Optional Start with Windows checkbox, per-user Startup shortcut.
- Shortcut target is the portable executable itself; remove/recreate after moving.
- Returning to Auto conditionally restores routes changed by manual modes.
- Expanded FAQ and release description. No changes to wake timing.

## 0.5.1 — source release candidate

- Separated minimal AirPods Wake source from earlier experiment project.
- System display language selected automatically; 14 languages; English fallback.
- Portable x64 build and read-only logic/localization probes.
- Same 250 ms wake algorithm as v0.5; no change to default Auto behavior.

## 0.5 — tested prototype

- Replace continuous HFP output with a short, one-shot silent pulse.
- Automatic activation by active AirPods microphone session.
- No permission reset, device disable, or Windows Settings window.
- Auto does not alter playback defaults; explicit Talk/Music routes remain.
- Successful ChatGPT and WhatsApp message/call tests on the reference PC.

Previous experimental versions (continuous silent render, reset of audio endpoint and permission UI) are retained privately in the original project history, not part of the clean release.
