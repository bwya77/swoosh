using System.IO;

namespace Swoosh.Settings;

/// <summary>Keyboard modifiers available for configurable shortcuts.</summary>
public enum GridModifier
{
    Shift,
    Ctrl,
    Alt,
}

/// <summary>How Swoosh behaves over apps listed in <see cref="AppSettings.AppCompatibilityProcessNames"/>.</summary>
public enum AppCompatibilityMode
{
    /// <summary>Never arm gestures over listed apps.</summary>
    Exclude,
    /// <summary>Only arm gestures over listed apps while the chosen compatibility modifier is held.</summary>
    RequireModifier,
}

public static class AppCompatibility
{
    public static readonly string[] DefaultProcessNames = Array.Empty<string>();

    public static IReadOnlyList<string> ParseProcessList(string text) =>
        text.Split(new[] { '\r', '\n', ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(NormalizeProcessName)
            .Where(static name => name.Length > 0)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

    public static string NormalizeProcessName(string processName)
    {
        string name = Path.GetFileName(processName.Trim().Trim('"')).Trim();
        if (name.Length == 0) return string.Empty;
        if (!name.Contains('.')) name += ".exe";
        return name.ToLowerInvariant();
    }

    public static string FormatProcessList(IEnumerable<string> processNames) =>
        string.Join(Environment.NewLine, processNames
            .Select(NormalizeProcessName)
            .Where(static name => name.Length > 0)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Order(StringComparer.OrdinalIgnoreCase));
}

/// <summary>Backdrop theme for the gesture HUD (snap chip, desktop strip, monitor map).</summary>
public enum HudTheme
{
    Dark,
    Light,
    System,
}

/// <summary>On-screen size of the gesture HUD.</summary>
public enum HudSize
{
    Normal,
    Large,
}

/// <summary>What a downward swipe does (when the down gesture is enabled).</summary>
public enum SwipeDownMode
{
    /// <summary>Minimize the window (the default, classic behavior).</summary>
    Minimize,
    /// <summary>Close the window.</summary>
    Close,
    /// <summary>Show a chooser HUD; lean left to minimize or right to close.</summary>
    Choose,
}

/// <summary>User-facing, persisted application settings (serialized to JSON).</summary>
public sealed class AppSettings
{
    /// <summary>Master switch for all touchpad gestures.</summary>
    public bool GesturesEnabled { get; set; } = true;

    /// <summary>Swipe up (or pinch out) to fill the screen.</summary>
    public bool MaximizeEnabled { get; set; } = true;

    /// <summary>Swipe left or right to snap to that half.</summary>
    public bool HalvesEnabled { get; set; } = true;

    /// <summary>Swipe diagonally to snap to that quarter.</summary>
    public bool QuartersEnabled { get; set; } = true;

    /// <summary>Swipe down to minimize the window.</summary>
    public bool MinimizeEnabled { get; set; } = true;

    /// <summary>What a downward swipe does when the down gesture is enabled: minimize (default),
    /// close, or show a chooser to pick between minimize and close.</summary>
    public SwipeDownMode SwipeDownAction { get; set; } = SwipeDownMode.Minimize;

    /// <summary>How deliberate a downward swipe must be before the down-action (close/choose)
    /// engages, as a fraction of touchpad travel. Higher means the user must pull further down,
    /// so incidental downward motion during other gestures won't trigger minimize/close.
    /// Clamped to a sane range at apply time.</summary>
    public double SwipeDownThreshold { get; set; } = 0.15;

    /// <summary>Master switch for all five-finger gestures: five-finger drag to free-move, the
    /// expand/pinch free resize, and the five-finger tap to center. When off, five-finger touches
    /// are ignored. The five-finger tap-to-center also requires <see cref="CenterEnabled"/>.</summary>
    public bool FiveFingerEnabled { get; set; } = true;

    /// <summary>Five-finger tap to center the window without resizing it.</summary>
    public bool CenterEnabled { get; set; } = true;

    /// <summary>When enabled, spreading two fingers apart horizontally resizes the window's width
    /// only (move together to shrink). Replaces the two-finger pinch-to-maximize while either this
    /// or <see cref="ResizeVerticalEnabled"/> is on; maximize stays available via swipe-up.</summary>
    public bool ResizeHorizontalEnabled { get; set; } = false;

    /// <summary>When enabled, spreading two fingers apart vertically resizes the window's height
    /// only (move together to shrink). Replaces the two-finger pinch-to-maximize while either this
    /// or <see cref="ResizeHorizontalEnabled"/> is on; maximize stays available via swipe-up.</summary>
    public bool ResizeVerticalEnabled { get; set; } = false;

    /// <summary>Show the polished touchpad demo overlay (presentation mode for recordings).</summary>
    public bool DemoOverlay { get; set; } = false;

    /// <summary>Apply firmware phantom-contact rejection (default on). A diagnostic kill-switch:
    /// turn it off only if a touchpad's gestures behave erratically, to test whether the
    /// rejection heuristics are the cause.</summary>
    public bool PhantomRejection { get; set; } = true;

    /// <summary>Whether the first-run welcome/tutorial has been completed. Shown once on the
    /// first launch; can be replayed from the tray menu.</summary>
    public bool OnboardingCompleted { get; set; } = false;

    /// <summary>Animate window moves with an ease-out glide instead of snapping instantly.</summary>
    public bool AnimateSnaps { get; set; } = true;

    /// <summary>How long the window-move glide takes, in seconds (when AnimateSnaps is on). The
    /// HUD fill and preview ghost glides match this so they feel in sync. Clamped at apply time.</summary>
    public double SnapAnimationSeconds { get; set; } = 0.22;

    /// <summary>When true, holding the move-to-display modifier during a two-finger swipe
    /// sends the window to the adjacent physical monitor instead of snapping.</summary>
    public bool MonitorMoveEnabled { get; set; } = true;

    /// <summary>Which modifier key engages move-to-display (Swish defaults to Alt).</summary>
    public GridModifier MonitorMoveModifier { get; set; } = GridModifier.Alt;

    /// <summary>Process names where Swoosh should avoid interfering with app-native titlebar
    /// gestures, such as scrollable browser tabs. Names are normalized as executable names.</summary>
    public List<string> AppCompatibilityProcessNames { get; set; } =
        AppCompatibility.DefaultProcessNames.ToList();

    /// <summary>Whether listed apps are excluded entirely or require a modifier to arm Swoosh.</summary>
    public AppCompatibilityMode AppCompatibilityMode { get; set; } = AppCompatibilityMode.Exclude;

    /// <summary>Modifier that allows Swoosh to arm over listed apps when compatibility mode is
    /// <see cref="AppCompatibilityMode.RequireModifier"/>.</summary>
    public GridModifier AppCompatibilityModifier { get; set; } = GridModifier.Ctrl;

    /// <summary>Use the current Windows accent color for the snap overlay highlight.</summary>
    public bool OverlayUseAccent { get; set; } = true;

    /// <summary>Backdrop theme for the gesture HUD (snap chip, desktop strip, monitor map).
    /// Dark (default), Light, or System to follow the Windows app light/dark setting. The
    /// highlight color is unchanged.</summary>
    public HudTheme HudBackground { get; set; } = HudTheme.Dark;

    /// <summary>On-screen size of the gesture HUD. Large renders it bigger than the
    /// default Normal size.</summary>
    public HudSize HudSize { get; set; } = HudSize.Normal;

    /// <summary>Start Swoosh automatically when you sign in to Windows.</summary>
    public bool LaunchAtLogin { get; set; } = false;

    /// <summary>Custom overlay highlight color (hex #RRGGBB) used when not following the accent.</summary>
    public string OverlayColor { get; set; } = "#0A84FF";

    /// <summary>Gap in logical pixels left between a snapped window and the work-area edges
    /// and its neighbours (0 = flush, Swish-style; up to 10).</summary>
    public int GridSpacing { get; set; } = 0;

    /// <summary>Seconds of resting (fingers still) before an in-progress gesture cancels
    /// itself. Pressing Esc cancels immediately. 0 disables the rest-timeout.</summary>
    public double CancelTimeoutSeconds { get; set; } = 0.9;

    /// <summary>When true, the actual window moves live to the target zone as you swipe
    /// (instead of showing the translucent zone overlay), so you preview on the real app.
    /// Esc restores the window to where it started.</summary>
    public bool LivePreview { get; set; } = false;

    /// <summary>When true, after a snap the cursor follows the window to the same relative
    /// spot it was grabbed at (for example the middle of the titlebar stays under the
    /// cursor in the window's new position). Off by default.</summary>
    public bool MoveCursor { get; set; } = false;

    /// <summary>Enable the mouse HUD independently of touchpad input. The persisted name is
    /// retained for compatibility with the original middle-button trigger.</summary>
    public bool MouseMiddleButtonHudEnabled { get; set; } = false;

    /// <summary>Mouse HUD activation: null selects the middle button; a modifier selects
    /// that modifier + left button instead. Only the selected trigger is enabled.</summary>
    public GridModifier? MouseHudModifier { get; set; }

    /// <summary>Experimental remote-session input mode: treat remoted wheel deltas over a
    /// titlebar as snap gestures when Precision Touchpad HID is unavailable. Runtime also
    /// requires the app to be running in a remote session.</summary>
    public bool RemoteWheelEnabled { get; set; } = false;

    /// <summary>Invert remote wheel gesture direction mapping. On by default to match natural-
    /// scrolling trackpads commonly used through remoting clients.</summary>
    public bool RemoteWheelInvert { get; set; } = true;

    /// <summary>When true, a virtual-desktop move (hold then swipe) previews the destination
    /// desktop: the strip HUD highlights the desktop the window will jump to as you aim across
    /// it (a longer swipe targets a further desktop), and the move commits on release rather
    /// than switching live as the fingers sweep. On by default.</summary>
    public bool PreviewDesktopDestination { get; set; } = true;

    /// <summary>When true, holding a window then swiping no longer moves it between virtual
    /// desktops; instead the HUD shows your open apps and swiping changes focus to the selected
    /// app so you can work in it (like Alt+Tab driven by the hold-swipe gesture). Off by default.</summary>
    public bool AppSwitchOnHold { get; set; } = false;

    /// <summary>When true, holding then swiping past the last (rightmost) virtual desktop creates a
    /// new desktop and moves the window there, instead of stopping at the edge. Off by default.</summary>
    public bool CreateDesktopOnOverflow { get; set; } = false;

    /// <summary>Seconds two fingers must rest (near-still) before the press-and-hold
    /// virtual-desktop switcher engages and its HUD appears. Range about 0.1 to 1.0s.</summary>
    public double DesktopHoldDelaySeconds { get; set; } = 0.3;

    /// <summary>How long the gesture HUD takes to fade out when a gesture ends, in seconds.
    /// Higher values make the HUD linger and fade more slowly. Range about 0.1 to 1.5s.</summary>
    public double HudFadeOutSeconds { get; set; } = 0.36;

    /// <summary>When true, snapping a window into a half/quarter zone shows a Windows
    /// 11-style "Snap Assist" overlay over the remaining empty space listing your other open
    /// windows, so one click fills it — just like the built-in Snap layouts overlay. Off by
    /// default.</summary>
    public bool SnapAssistEnabled { get; set; } = false;

    public AppSettings Clone()
    {
        var clone = (AppSettings)MemberwiseClone();
        clone.AppCompatibilityProcessNames = AppCompatibilityProcessNames.ToList();
        return clone;
    }
}
