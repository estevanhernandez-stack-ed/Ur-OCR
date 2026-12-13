# Changelog

## 0.5.1 — 2026-12-13

### Fixed

- **Dry run stays on after a restart.** It used to turn off every time Ur OCR started, including when RoRoRo restarted the plugin for an update, so triggers you were only testing started pressing keys again. Dry run is now saved, and the header shows "Dry run" from the moment the window opens. (#15)
- **The crash log names the real version.** The log header and the exe read 0.0.0 on every build. They now carry the release version. (#17)
- **A save can't crash Ur OCR.** On Windows, replacing a file that was written a moment before can fail briefly while antivirus or the indexer still holds it. Saves now retry for about a second. If an edit still can't be saved, Ur OCR logs it and keeps the edit, instead of closing.

## 0.5.0 — 2026-12-13

### Fixed

- **Trigger edits now survive a restart.** Before, only adding, deleting and re-picking a region wrote `triggers.json`. Unchecking Enabled, renaming, or changing the action, macro, keybind, cooldown or Account-aware changed the running trigger, then reverted on restart. A trigger you switched off came back armed and pressed its key again. Every field in the edit panel now saves as you change it, and the trigger list follows a rename. (#13, #14)

### Added

- **Follows the RoRoRo theme live.** Ur OCR paints with the host's active theme and repaints when you switch themes in RoRoRo. It falls back to the 626 Labs palette when RoRoRo isn't running.
- **Crash diagnostics.** A rolling log at `%LOCALAPPDATA%\626Labs\rororo-ur-ocr\logs\ur-ocr.log` records each start, startup steps, and any crash. A startup watchdog reports a hang that throws nothing. The tray menu gains **Open log folder**.
- **New icon**, matching the rest of the RoRoRo plugin family.

### Changed

- Licensed under Apache-2.0, with a NOTICE file.
- Built against `ROROROblox.PluginContract` 0.3.0.

### Known issue

- Dry run turns off when Ur OCR restarts. (#15)

## 0.4.0 — 2026-07-03

### Added

- **Window-anchored trigger regions.** A trigger's watch region can now anchor to the alt window's client area instead of a fixed screen spot. It follows whichever alt is in the foreground (watching the same relative UI on each alt) and scales with the window's size, so moving or resizing the Roblox window no longer breaks detection — no re-pick needed. New triggers picked over an alt default to window-anchored; regions picked over a non-alt window stay screen-absolute, as do all pre-0.4 triggers (they migrate to schema v2 as `screen`, non-breaking). The Ur-OCR counterpart to Ur Task v0.4.0's window awareness.
- **Delete triggers.** Each row in the trigger list has a ✕ to remove that trigger.

### Fixed

- **Edge picks now anchor.** Pick-time anchoring used a center-only test, so a region drawn near a window's edge fell back to screen-absolute. It now anchors to the alt window the region overlaps most, so any region drawn over or straddling a game window becomes window-anchored.
- **The live match meter follows the alt you last focused.** It previewed against the first running alt regardless of focus, so window-anchored triggers looked like they "didn't adapt" when you focused a different alt — even though the running trigger always re-anchored correctly. The preview now matches what the trigger does.
- Themed the color picker, keybind-confirm, and Settings dialogs (were default white — `Window` subclasses don't inherit the app theme).
- Macro picker refreshes on open (no restart needed to see a newly-recorded macro); themed the dropdown, column headers, and toasts; clarified the cooldown field.
