# Swoosh

[![Build & Release](https://github.com/bwya77/swoosh/actions/workflows/release.yml/badge.svg)](https://github.com/bwya77/swoosh/actions/workflows/release.yml)
[![Tests](https://github.com/bwya77/swoosh/actions/workflows/tests.yml/badge.svg)](https://github.com/bwya77/swoosh/actions/workflows/tests.yml)
[![CodeQL](https://github.com/bwya77/swoosh/actions/workflows/codeql.yml/badge.svg)](https://github.com/bwya77/swoosh/actions/workflows/codeql.yml)
[![OpenSSF Scorecard](https://api.securityscorecards.dev/projects/github.com/bwya77/swoosh/badge)](https://securityscorecards.dev/viewer/?uri=github.com/bwya77/swoosh)
[![Latest release](https://img.shields.io/github/v/release/bwya77/swoosh?sort=semver)](https://github.com/bwya77/swoosh/releases/latest)
[![Downloads](https://img.shields.io/github/downloads/bwya77/swoosh/total)](https://github.com/bwya77/swoosh/releases)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue)](LICENSE)
![Platform](https://img.shields.io/badge/platform-Windows%2010%20%2F%2011-0078D6)
[![Sponsor](https://img.shields.io/badge/sponsor-%E2%9D%A4-db61a2?logo=githubsponsors)](https://github.com/sponsors/bwya77)

Swoosh brings macOS Swish style window management to Windows. Hover your cursor
over a window's titlebar, then use simple Precision Touchpad gestures or the
optional mouse-button HUD to snap, move, and resize it. Inspired by the macOS app
[Swish](https://highlyopinionated.co/swish/).

## See it in action

Two fingers on your touchpad, and the window goes where you swipe.

| | |
| :---: | :---: |
| ![Snap to a half](docs/media/snap-right.gif) | ![Maximize](docs/media/maximize.gif) |
| **Swipe to snap to a half** | **Swipe up to maximize** |
| ![Snap to a corner](docs/media/snap-corner.gif) | ![Resize with five fingers](docs/media/resize.gif) |
| **Swipe diagonally for a corner** | **Spread five fingers to resize** |
| ![Switch desktops](docs/media/desktops.gif) | ![Minimize or close](docs/media/swipe-down.gif) |
| **Hold, then swipe to change desktops** | **Swipe down to minimize or close** |

These are the same animations from the in-app tutorial, which runs on first launch
and can be replayed any time from the Swoosh tray menu.

## Install

Download the latest build from the
[Releases page](https://github.com/bwya77/swoosh/releases/latest).

**Installer (recommended).** Run the signed installer. It installs to Program
Files, adds a Start Menu shortcut, can start with Windows, and updates itself.

- `SwooshSetup-<version>-admin-win-arm64.exe` for ARM64 devices (Surface Pro X,
  Surface Pro 9 5G, and similar)
- `SwooshSetup-<version>-admin-win-x64.exe` for everything else

**Portable (no install, non-admin).** Unzip and run `Swoosh.exe`.

- `Swoosh-<version>-nonadmin-win-arm64.zip` or `Swoosh-<version>-nonadmin-win-x64.zip`

Portable builds run without admin rights. They do not use UIAccess, so they cannot
control elevated/admin windows. For that, use the signed installer build.

You do not need to install .NET. The runtime is bundled. Everything is code
signed, and each release ships `SHA256SUMS.txt` plus a signed build provenance
bundle. See [Security and privacy](#security-and-privacy).

## Gestures

Every gesture starts with your cursor over a window's titlebar. A preview shows
where the window will go. Lift your fingers to drop it there, or press Esc to
cancel.

Two-finger swipe:

| Swipe          | Action              |
| -------------- | ------------------- |
| Left or Right  | Snap to that half   |
| Up             | Maximize            |
| Down           | Minimize            |
| Diagonal       | Snap to that quarter|

A few more:

- Mouse-only mode: in Settings > Snapping, turn on Mouse middle-button HUD.
  Select Middle button or a shortcut such as Ctrl + left button (only one is active).
  Hold the selected trigger over a titlebar, move toward a snap direction, and
  release to drop the window. Hold still first to show the virtual
  desktop/app-switcher HUD, or hold the move-to-display modifier to show the
  physical monitor map.
- Cloud PC experimental input: in Settings > Snapping > Mouse middle-button HUD,
  turn on **Cloud/Remote trackpad wheel mode** to treat wheel gestures over a
  titlebar as snap actions (useful when host trackpad swipes are remoted as
  wheel deltas instead of Precision Touchpad HID input). This mode only runs in
  remote sessions. **Invert remote wheel direction** is on by default for
  natural-scrolling clients. Advanced override env vars still work:
  `SWOOSH_REMOTE_WHEEL` and `SWOOSH_REMOTE_WHEEL_INVERT`.
- Pinch out to go fullscreen, pinch in to restore.
- Hold two fingers, then swipe to move the window to another monitor or virtual
  desktop.
- Optionally, switch apps instead of desktops: enable it in Settings and the
  hold-then-swipe shows your open apps in the HUD, and releasing focuses the one
  you pick, dropping it into the held window's size and place.
- Hold Alt (configurable) and swipe to send the window to the next display.
- Five-finger drag to free move the window with fine control.
- Five-finger tap to center the window on its monitor.

Swooshing a window always brings it to the front. For exactly how each gesture
works, see the [deep dive](docs/deep-dive.md).

### Keyboard fallback

PowerToys FancyZones already uses `Win+Arrow`, so Swoosh uses `Ctrl+Alt+Shift`:

- `Ctrl+Alt+Shift+Left/Right` for the left or right half
- `Ctrl+Alt+Shift+Up/Down` for maximize or minimize
- `Ctrl+Alt+Shift+U/I/J/K` for the four quarters

The hotkey acts on the window under your cursor.

## Settings

Open Settings from the tray icon. You can:

- Turn gestures on or off, including each snap gesture individually.
- Turn on Start with Windows.
- Adjust grid spacing and the cancel timeout.
- Turn on live preview, where the real window moves as you swipe instead of a
  translucent overlay.
- Turn on Mouse middle-button HUD for mouse-only snapping, choosing Middle button or modifier + left button.
- Use the Apps page to search installed apps and add compatibility rules for
  titlebar-heavy apps. You can pick installed apps, running portable apps, or
  enter a process name manually; listed apps can either ignore Swoosh gestures
  or require a modifier key before Swoosh arms over their titlebars.
- Switch apps instead of desktops, so the hold-then-swipe gesture flips through
  your open apps and focuses the one you pick.
- Pick the overlay color or follow your Windows accent color.
- Check for updates and read the changelog.

## Security and privacy

Swoosh is a local tool, built to be easy to trust.

- No telemetry and no data collection. The only network call is an optional
  update check against GitHub.
- Signed releases using Azure Trusted Signing (verified publisher).
- Every release includes `SHA256SUMS.txt` and a signed SLSA provenance bundle.
- CI runs CodeQL, OpenSSF Scorecard, and Dependabot, plus unit tests on every
  change.

To verify a download or report a vulnerability, see [SECURITY.md](SECURITY.md).
For how signing is set up, see [SIGNING.md](SIGNING.md).

## Build from source

```powershell
dotnet build Swoosh.csproj -c Debug
dotnet run -c Debug --project Swoosh.csproj
```

Full developer setup, project layout, and tests are in
[CONTRIBUTING.md](CONTRIBUTING.md).

## Learn more

- [Deep dive](docs/deep-dive.md): how the gestures and touchpad decoding work.
- [Contributing](CONTRIBUTING.md): build, test, and submit changes.
- [Changelog](CHANGELOG.md)
- [Security policy](SECURITY.md) and [code signing](SIGNING.md)

## Support

Swoosh is free and open source. If it makes your day a little smoother,
you can support its development:

- [GitHub Sponsors](https://github.com/sponsors/bwya77)
- [Buy Me a Coffee](https://buymeacoffee.com/bwya77)

## Notes

Swish is a trademark of its owner. Swoosh is an independent, clean-room
reimplementation of the interaction concept for Windows, released under the
[MIT License](LICENSE).
