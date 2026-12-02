# Changelog

What's new in Swoosh. Newest changes are at the top.

## 0.1.89 - December 1, 2026

- Improved mouse-HUD snap responsiveness by coalescing redundant per-move HUD redraws and skipping costly foreground-forcing calls when the target window is already foreground.
- Polished Snapping settings alignment and spacing, including Cloud/Remote wheel toggles under Mouse middle-button HUD, so toggles line up consistently and text no longer crowds nearby controls.

## 0.1.88 - December 1, 2026

- Promoted Cloud PC remote-wheel input from env-var-only to a first-class Settings toggle under Snapping > Mouse middle-button HUD, with a matching direction-invert toggle.
- Added a runtime safety gate so remote-wheel mode only auto-enables from settings when Swoosh is running in a remote session, preventing non-cloud PCs from changing behavior.
- Kept `SWOOSH_REMOTE_WHEEL` and `SWOOSH_REMOTE_WHEEL_INVERT` as explicit diagnostics overrides.

## 0.1.87 - December 1, 2026

- Improved remote-wheel continuity in Cloud PC mode: after one snap commits, a new direction can now re-arm immediately on the same target without requiring finger lift, while same-direction wheel tail is still suppressed to prevent accidental repeat snaps.

## 0.1.86 - December 1, 2026

- Fixed remote-wheel gesture chaining in Cloud PC mode. A wheel-gesture burst now locks to the first armed target window and commits at most one snap until the gesture goes idle, preventing follow-on snaps to windows revealed behind the moved target.

## 0.1.85 - December 1, 2026

- Further tuned Cloud PC remote-wheel input for lower latency and clearer feedback: reduced trigger threshold, added a short per-gesture cooldown to avoid bursty repeated snaps, fixed HUD anchoring so the chip appears at the real cursor location, and lengthened wheel-snap HUD visibility.

## 0.1.84 - December 1, 2026

- Tuned experimental Cloud PC wheel-input mode for usability: direction now defaults to natural-scroll inversion (`SWOOSH_REMOTE_WHEEL_INVERT=0` disables it), wheel trigger threshold is lower for faster response, and snap feedback overlays are shown briefly so target previews are visible.

## 0.1.83 - December 1, 2026

- Added an experimental Cloud PC remote-input mode (set `SWOOSH_REMOTE_WHEEL=1`) that maps remoted wheel deltas over a window titlebar to snap actions, so host trackpad swipes can drive Swoosh even when Precision Touchpad HID is not forwarded into the session.

## 0.1.82 - December 1, 2026

- Improved mouse-HUD responsiveness on lower-core/virtualized PCs by trimming per-move work in the middle-button gesture path, reducing dead-zone friction, and revealing the HUD window immediately when DPI state already matches.

## 0.1.81 - December 1, 2026

- Made release artifact naming explicit by channel: installer binaries now include `-admin-` and portable zips include `-nonadmin-`, so it's clear which build requires elevation and which one does not.
- Fixed first-run onboarding repeatedly appearing when the tutorial window is dismissed. Closing the window now marks onboarding as completed.
- Improved the "no Precision Touchpad" startup warning for mouse-only workflows: when Mouse middle-button HUD is enabled, that warning is now suppressed.

## 0.1.80 - December 1, 2026

- Added a dedicated non-admin portable release channel for both x64 and ARM64. Portable zip artifacts are now published from a standard as-invoker build (no UIAccess), so they run without local administrator rights.
- Kept the installer channel UIAccess-enabled for full elevated-window control. Installer artifacts continue to be built from the Program Files/UIAccess publish path.

## 0.1.79 - November 10, 2026

- Removed thirds snapping, its gesture tile and modifier selector, and the sensitivity slider that only adjusted the thirds grid. Existing mouse-HUD activation, halves, quarters, and move-to-display settings are preserved.
- The existing Mouse middle-button HUD now lets you select one activation: Middle button or Shift/Ctrl/Alt + left button. All choices use the same HUD and aim-and-release behavior; only the selected trigger is enabled. Captured left-click gestures wait for the real button-up event, avoiding premature cancellation from asynchronous button-state checks, and holding the button no longer times out after eight seconds. The activation modifier does not also trigger move-to-display.

## September 2026

- Added support for Windows Precision Touchpads using serial/hybrid multi-touch reporting (common on ELAN and other vendors adhering to the Microsoft PTP specification), allowing multi-finger gestures to work reliably across split reports.
- New "Snap Assist" in Settings under Snapping, off by default. When you turn it on, snapping a window into a half, quarter, or third shows the remaining empty space tiled with your other open windows as live thumbnails (the same kind of preview behind Alt+Tab), so one click fills it — just like Windows 11's built-in Snap Assist. Each empty zone gets its own small overlay so filling one quarter doesn't dismiss the others; picking a window, pressing Esc, or clicking away all behave the way you'd expect, and the overlay's blur/tint follows your light or dark HUD theme. Correctly targets the right monitor even when the window you pick is currently sitting on a different one.

## June 2026

- Polished the Apps compatibility page: selected apps now show a count and removable pill row, Installed and Running are separate picker views, currently running apps can be selected for portable apps without Start Menu shortcuts, the Additional apps helper explains manual process names, and the app list stays anchored to the bottom of the page as the Settings window grows.
- New Apps page in Settings for app compatibility rules. If an app uses its titlebar for its own gestures, such as a browser with scrollable tabs, you can search installed apps with icons and enable compatibility for that app. Listed apps can either ignore Swoosh completely or require a selected modifier key before Swoosh arms over their titlebars. If that modifier overlaps another enabled Swoosh modifier, Settings gently warns you without blocking the choice.
- The Mouse HUD is now middle-button only and non-capturing. Settings now shows a single Mouse middle-button HUD toggle, and Swoosh observes the middle button without swallowing normal mouse clicks.
- Fixed follow-up issues in the new Mouse middle-button HUD: a fail-safe clears the mouse HUD if Windows ever misses a release event, and virtual-desktop/app-switch commits are now deferred out of the low-level mouse hook so Windows accepts the COM call. This makes mouse press-and-hold virtual desktop moves behave like the touchpad hold gesture.
- New optional "Mouse middle-button HUD" in Settings under Snapping. If you use a mouse instead of the touchpad, turn it on, hold the middle mouse button over a titlebar, move toward a snap direction, and release to drop the window into that zone. Holding still first opens the same hold HUDs as the touchpad path, so you can move windows across virtual desktops, switch apps, or hold the Move to display modifier to show the physical monitor map. The mouse HUD reuses the same snap overlays, per-gesture toggles, minimize/close chooser, focus handoff, and HUD appearance settings as touchpad gestures.
- Fixed the mouse HUD test path so its overlay reliably clears after release and minimize hands keyboard focus to the visible window under the cursor.
- Fixed the Snapping gesture cards clipping labels such as "Swipe up" and "Swipe left/right" at the bottom.

- Fixed the installer failing to launch Swoosh after installing or updating, showing "Unable to execute file ... CreateProcess failed; code 740. The requested operation requires elevation." Because Swoosh now runs with UIAccess (so it can control elevated windows), Windows only allows it to be started through the shell, not the way the installer was launching it. The installer now launches Swoosh the same way the Start menu does, so it opens correctly after setup and after a silent in-app update. If you hit this error, click OK and start Swoosh from the Start menu once; installs and updates from this version on launch on their own.

- The "Five-finger gestures" toggle now sits under its own "Five-finger gestures" heading in Settings, instead of under the "Two-finger resize" heading where it first appeared.
- New "Five-finger gestures" toggle in Settings under Snapping.It is a single switch for all five-finger gestures: the five-finger drag to free-move a window, the spread or pinch to free-resize it, and the five-finger tap to center it. Turn it off to disable all of them at once, which helps if your touchpad occasionally misreads a five-finger touch. On by default, so the gestures work as before unless you turn it off.
- New optional "Switch apps instead of desktops", off by default.In Settings under Virtual desktops and displays, you can turn this on to repurpose the hold-and-swipe gesture as an app switcher. Hold a window then swipe and the HUD shows your open apps as a row of icon tiles (up to five at a time, scrolling to reveal more as you keep swiping), with the selected app highlighted and its title beneath. Release to focus that app. The chosen app takes over the exact size and location of the window you were holding, so it replaces it in place (a maximized window stays maximized); minimized apps are restored first. The tiles bloom open the same way the virtual-desktop strip does, and the gesture commits on release so focus is never stolen mid-swipe. While this is on, the hold-and-swipe no longer moves windows between virtual desktops. Off unless you enable it.
- Swoosh can now snap, move, and resize windows that run as administrator (elevated), such as an admin PowerShell, Terminal, or Registry Editor. Previously Windows blocked a normal-privilege app from controlling elevated windows, so gestures did nothing while the cursor was over one. The installed, signed build now runs with UIAccess, which grants just this cross-privilege window control without running Swoosh itself as administrator and without any extra prompts. This applies to the signed release installed in Program Files; behavior for non-elevated windows is unchanged.
- New optional "Create a new desktop on overflow", off by default.In Settings under Virtual desktops and displays, you can turn it on so that holding a window and swiping past your last (rightmost) virtual desktop creates a brand new desktop and moves the window there, instead of stopping at the edge. When it is on, the desktop mini-map HUD always shows a dimmed ghost tile with a "+" at the right end so you can see there is room to create one; as you aim onto it the tile lights up and the "+" turns bright white to signal that releasing will create the new desktop. It works in both the live step-through and the aim-and-release desktop move modes, and creates exactly one new desktop even if you over-swipe. Off unless you enable it, so the default hold-and-swipe behavior is unchanged.
- New optional two-finger resize, off by default.In Settings under Snapping (Two-finger resize), you can turn on "Resize width with two fingers" and/or "Resize height with two fingers". When on, spreading two fingers apart over a titlebar grows the window along that axis only (horizontal for width, vertical for height) and pinching together shrinks it, live and clamped to the visible monitor. While either is enabled the two-finger pinch no longer maximizes; swipe up still does. Both stay off unless you enable them, so the default pinch-to-maximize is unchanged.
- The five-finger resize no longer grows a window past the edges of the visible monitor; it now stays within the work area as it expands.
- Fixed the snap HUD briefly flashing when you start a five-finger resize. Placing five fingers (which begins as two) no longer flashes the two-finger HUD before the resize takes over.
- Swiping up on a window that is already maximized now restores it to its previous size and location, the same as double-clicking its title bar, instead of doing nothing. The live preview, the on-screen HUD, and the snap overlay all show the restored size and location while you swipe.
- The Settings window now opens a bit larger by default, so more of each page is visible without resizing.
- Swoosh now catches unexpected errors instead of disappearing silently.An unhandled error is written to a crash log next to the diagnostics report, the tray app keeps running, and you get a one-time notification pointing you at "Report a problem".
- New "Report a problem" item in the tray menu and in Settings (Home, under Startup and troubleshooting). It opens a pre-filled GitHub issue with your touchpad/system diagnostics attached, so beta problems can be looked into with one click.
- New "Restore defaults" button in Settings (Home, under Startup and troubleshooting) resets every setting to its original value after a confirmation. The small per-setting reset icons next to each slider have been removed in favor of this single app-wide reset.
- New "Snap speed" slider in Settings under Snapping (below Animate window snaps). It controls how fast windows glide into place, from fast to smooth, and the on-screen HUD fill and preview ghost glide at the same speed so everything stays in sync.
- Polished cancelling the swipe-down chooser. Swiping back up now slides the minimize/close options up and fades them out (mirroring the way they drop in), instead of vanishing instantly. If you had aimed a snap zone before dipping into the chooser (a brief pause on the preview), cancelling returns the HUD to that zone so you can keep swiping elsewhere from there; a quick straight-down summon simply fades back to neutral. Cancelling never accidentally maximizes the window.
- The "Swipe-down deliberateness" slider now works in every mode and actually gates the action. It is no longer greyed out when Swipe down is set to Minimize, and the threshold is now applied when the swipe is released, not just to the live preview, so raising it really does require a longer, more deliberate downward pull before the window minimizes or closes (and lowering it makes a quick flick enough). Previously the slider had little effect in Minimize mode.
- Fixed in-app updates not relaunching Swoosh after a silent install. The installer's launch step was skipped during the silent update, so an updated Swoosh stayed closed until you started it again. Silent updates now relaunch the app automatically once the new version is in place. (This takes effect for updates installed with this version or later.)
- New "Swipe down" action. In Settings under Snapping (Snap behavior), you can now set what a downward swipe does: minimize the window (the default), close it, or "Let me choose". With "Let me choose", swiping down drops a small picker out below the window with two options, minimize on the left and a red close button on the right; lean toward one to pick it, or swipe back up to cancel and keep gesturing. A new "Swipe-down deliberateness" slider sets how far down you must pull before it engages, so an incidental downward motion during other gestures won't trigger it. The Gestures grid tile and the first-run tutorial both show the new minimize/close picker.
- In-app updates now install silently and in place. When you update an installed copy, Swoosh downloads the signed installer, applies it with a single permission prompt, and relaunches itself, instead of opening the download page. If the in-app update can't start, it now tells you and falls back to the download page rather than failing quietly. Portable builds still open the download page.
- The system tray menu now has a "Check for updates" item, and shows an "Update to ..." item at the top whenever a newer version is available so you can update right from the tray.
- Fixed a case where an installed Swoosh could open a different version of its Settings window than the tray app itself (only seen on machines that also had the source repo). An installed build now always opens its own matching Settings.
- New first-run tutorial.The first time you launch Swoosh, a short visual walkthrough shows each touchpad gesture and what it does: snapping to halves and corners, maximizing, resizing with five fingers, and switching virtual or physical desktops. It follows your Windows light or dark theme. You can replay it any time from the Swoosh tray menu (Show tutorial) or from Settings under Home (Startup and troubleshooting).
- New "Phantom contact filtering" toggle in Settings under Home (Startup and troubleshooting).It's on by default and filters out stuck firmware contacts that some touchpads report. If gestures behave erratically on your device, turning it off lets you check whether this filter is the cause.
- New "Copy diagnostics" button in Settings under Home (Startup and troubleshooting).It copies a touchpad and system report (app version, OS, architecture, and the detected Precision Touchpad layout) to your clipboard. Paste it into a GitHub issue if gestures aren't working so the problem can be diagnosed.
- Swoosh now warns you at startup if it can't find a Windows Precision Touchpad, instead of silently doing nothing. External mice and older (non-precision) touchpads aren't supported.
- New "Share Swoosh" card in Settings under About.Copy the link with one click, open the native Windows share sheet, or post straight to X, LinkedIn, or Reddit with a ready-made message.
- Fixed the custom overlay color picker being laggy when dragging quickly through colors. The picker now updates instantly while you drag and only saves once you release, so a fast drag is smooth.
- New touchpad demo overlay for screen recordings and demos.Turn it on in Settings under Appearance to show a polished on-screen touchpad with your live finger movements, comet trails that gently fade out, a finger-count pill, and a caption naming the active gesture (for example "Snap left" or "Move to display"). It is draggable and always on top, so you can frame it in a corner while you record. This replaces the old plain touchpad debug overlay.
- Switching pages in the Settings app now has a smooth slide-up-and-fade transition, matching the Windows 11 Settings app.
- Fixed the toggle switches in Settings sitting too far from the right edge of each row. They now line up flush at the right.
- You can now choose a custom overlay highlight color.In Settings under Appearance, the Overlay color row has a new palette swatch after the presets that opens a color picker with a click-and-drag color field, a hue bar, a live preview, and a hex box for entering an exact value. The selected color fills the swatch so it is easy to see at a glance.
- The Settings app has a refreshed look.The General page is now a Home page with the Swoosh logo, status chips, and grouped cards, and every section (Snapping, Appearance, Updates, About) now uses consistent section headers and leading icons. The window also has a sensible minimum size and adapts its header as you resize, so text no longer jumbles when the window gets narrow.
- You can now support Swoosh's development. Settings under About has a Support card with GitHub Sponsors and Buy Me a Coffee links, and the repository has a Sponsor button.
- New "HUD fade-out" slider in Settings under Appearance: control how long the gesture HUD takes to fade away when a gesture ends (0.10 to 1.50 s, default 0.36 s). Raise it to make the HUD linger and fade more slowly.
- The slider settings now show their range as fixed labels on each end and a reset button to return to the default, and the value no longer shifts the slider as you drag.
- The system tray menu now follows your Windows light/dark setting instead of always being dark.
- The gesture HUD's highlight color now updates live when you change your Windows accent color, without needing to restart Swoosh.
- The move-to-display HUD now shows the current monitor in solid color at rest, matching the desktop strip and snap HUD.
- The lifetime swoosh count in Settings now updates instantly while the Settings window is open.
- New "Desktop switch hold delay" slider in Settings under Snapping: control how long you hold before the virtual-desktop switcher appears (0.10 to 1.00 s, default 0.30 s). It works independently of the cancel timeout now, so a longer hold delay no longer gets cancelled early.
- The Snapping settings are now grouped into sections (Gestures, Snap behavior, Virtual desktops and displays) so the longer list is easier to scan.
- The virtual-desktop reveal is smoother and snappier. The desktop strip now holds still while your fingers rest (instead of drifting with the cursor), no longer flashes the full strip for a frame before animating, and starts appearing a bit sooner after you begin holding.
- New "HUD size" option in Settings under Appearance: choose Normal (the default) or Large for the gesture HUD.
- The gesture HUD can now use a light background. In Settings under Appearance, the new "HUD background" option offers Dark, Light, or Follow system (which matches the Windows light/dark setting and updates on your next gesture when you change it). The highlight color is unchanged.
- Consolidated the two "Move to display" settings into one. A single dropdown now offers Off, Shift, Ctrl, or Alt, so you pick whether it is on and which key engages it in one place.
- Fixed the first gesture after a cold start sometimes being misread as a move to another virtual desktop. On the first launch the input thread could briefly stall while warming up, which made a quick swipe look like a press-and-hold. Swoosh now ignores that startup stall, so your first swipe snaps the window as expected.
- New "Preview destination desktop" option (on by default): when you move a window to another virtual desktop (hold then swipe), the HUD now highlights the desktop the window will land on as you aim, and the move commits when you drop instead of switching live as your fingers sweep. Swipe farther to target a further desktop, so you can send a window straight from desktop 1 to desktop 3 in a single motion. Turn it off to keep the live step-by-step ratchet that switches as you go.
- Snapping with live preview is cleaner: the window no longer does a small refresh or re-glide at the moment you set it. The live preview already places the window during the swipe, so committing the gesture just leaves it there.
- Performance: the touchpad decoder no longer formats and writes a diagnostic line to disk on every frame during a gesture, and no longer allocates and copies the raw report buffer per frame. Gesture input is lighter on CPU and produces no garbage on the hot path. Detailed per-frame input logging is still available for bug reports by setting the SWOOSH_LOG environment variable to 1 before launching.
- New "Move cursor with window" setting (off by default): after a snap, the cursor follows the window to the same relative spot it was grabbed at, so the middle of the titlebar stays under the cursor in the window's new position.
- Fixed a black flash in newly revealed areas when growing a window with the five-finger resize. Resizes now repaint properly instead of expanding ahead of the app's redraw.

- Fixed the version shown in Settings reading 0.1.0 on installed and released builds. It now reads the real build version, which also means installed builds correctly check for updates on startup again.
- Swooshing a window that wasn't in focus now brings it to the front. Previously it would snap into place but stay hidden behind other windows; now it's reliably raised and activated (with live preview, it comes forward as soon as it starts moving).
- Swoosh now has a proper signed Windows installer: `SwooshSetup-<arch>.exe` installs to Program Files with a Start Menu shortcut and a clean uninstaller (which also tidies up the sign-in entry). It offers a "Start Swoosh when I sign in to Windows" checkbox that the app picks up as its launch-at-login setting. The portable zip is still available for no-install use.
- Installed builds can now update themselves: choosing "update" downloads and runs the new signed installer, which closes Swoosh, updates in place, and relaunches it. Portable builds still open the releases page.
- New "Live window preview" option (off by default): as you swipe, the real window glides to the target zone instead of showing the translucent overlay, so you preview on the actual app. Esc puts it back.
- New "Grid spacing" slider (0–10px): leave a consistent gap around snapped windows, or keep it at 0 for flush, edge-to-edge snapping.
- New "Cancel timeout" slider (default 0.8s): rest your fingers still to drop the window into the current zone, or press Esc to cancel and put it back where it started.
- The HUD now fades out smoothly when you finish, drop, or cancel a gesture instead of vanishing instantly.
- The virtual-desktop strip now unfolds out of the current desktop (kept under your cursor) rather than blooming from the middle, and the active desktop stays put as you step through them.
- Swoosh has an app icon now — a soft blue screen with a window snapped and floating over its left half. It shows up in the system tray, the taskbar, File Explorer, the download, and the sign-in (run) entry instead of the generic blank icon.
- The Settings "What's new" section now links to the full changelog on GitHub instead of rendering an abbreviated copy inline.
- "Start with Windows" now self-heals: if you move or update Swoosh, it re-points its sign-in entry at the new location the first time you run it from there, so launch-at-login keeps working without re-toggling the setting.
- Windows now track your fingers more tightly during a free-move: the move is handed off to the window's own thread instead of waiting on heavy apps to repaint, so they no longer trail behind fast motion.
- The snap HUD is easier to read: a darker, more solid backdrop keeps the highlighted zone visible with any accent colour (including grey) and over light or busy wallpapers.
- Fixed the Settings window's minimize, maximize, and close buttons showing as black in dark mode — they now reliably match the current theme on first open.
- Swoosh now runs as a single instance: launching it again (for example when the sign-in entry fires while it's already open) quietly focuses the existing app instead of stacking a second tray icon.
- Start Swoosh automatically when you sign in to Windows — toggle it on the General settings page.
- Track your lifetime swooshes: a running tally of every snap, move, and gesture now lives at the bottom of the Settings navigation pane.
- Touch sensitivity now starts at a lighter default so gestures register more easily out of the box.
- Overlay colour swatches no longer turn grey when you hover them, and they stay clearly visible in dark mode with a subtle outline; the selected swatch ring now adapts to light and dark themes.
- The Settings window's minimize, maximize, and close buttons now match the current theme instead of disappearing.
- Fixed dark-mode readability: gesture descriptions and changelog text are now properly visible instead of rendering near-black.
- The virtual-desktop HUD now unfolds smoothly: it starts as the single current desktop and the other desktops slide out from the centre and fade in, instead of popping from one square to many.
- Turn individual snap gestures on or off from the Snapping settings. Each one is a clickable window-shape tile (Maximize, Halves, Quarters, Minimize, Center, and the thirds grid) that greys out when disabled.
- Move a window to another monitor: hold Alt (configurable) and swipe, with a monitor-map HUD showing where it will land.
- New system tray menu with a clean dark theme, even spacing, and a smooth hover highlight.
- The tray menu no longer closes unexpectedly while you move the mouse across it.
- Settings now sync instantly between the tray app and the Settings window.
- "What's new" notes are now shown right here in Settings.

## May 2026

- Pinch out to go fullscreen, pinch in to restore.
- Snap to thirds and corners with a held modifier key.
- Snap animation, a touchpad debug overlay, and automatic update checks.
- WinUI 3 Settings window with General, Snapping, Appearance, and Updates pages.
