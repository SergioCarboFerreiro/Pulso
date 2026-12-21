namespace Pulso.Sdk;

/// <summary>Icon names recognized by the Pulso v1 client. No artwork is bundled.</summary>
public static class PulsoIcons
{
    /// <summary>Available identifiers, for example "folder-open", "play" and "volume-2".</summary>
    public static IReadOnlyList<string> All { get; } = Array.AsReadOnly<string>(
    [
        "align-left", "app-window", "archive", "arrow-down", "arrow-down-left", "arrow-left",
        "arrow-left-right", "arrow-right", "arrow-up", "arrow-up-right", "audio-lines", "audio-waveform",
        "battery-charging", "bell", "bluetooth", "bold", "book-open", "box",
        "cable", "calculator", "calendar", "camera", "cast", "check",
        "chevron-down", "chevron-right", "circle-alert", "circle-check", "circle-dot", "circle-help",
        "circle-pause", "circle-play", "circle-plus", "circle-power", "circle-small", "circle-stop",
        "clapperboard", "clipboard", "clipboard-list", "clock", "cloud", "code-xml",
        "coffee", "columns-2", "copy", "cpu", "crop", "database",
        "download", "ellipsis-vertical", "external-link", "eye", "eye-off", "fast-forward",
        "file", "file-code", "file-search", "file-text", "files", "folder",
        "folder-closed", "folder-open", "folder-search", "frame", "fullscreen", "gamepad-2",
        "git-branch", "globe", "grip-vertical", "hard-drive", "headphones", "heart",
        "house", "image", "images", "italic", "key-round", "keyboard",
        "keyboard-music", "laptop", "layers", "layout-dashboard", "layout-grid", "layout-panel-top",
        "library-big", "lightbulb", "link", "list-filter", "list-music", "lock-keyhole",
        "mail", "maximize", "maximize-2", "menu", "message-circle", "messages-square",
        "mic", "mic-off", "minimize-2", "minus", "monitor", "monitor-down",
        "monitor-smartphone", "monitor-up", "moon", "mouse", "mouse-pointer-2", "mouse-pointer-click",
        "move", "music", "notebook-pen", "package", "paintbrush", "palette",
        "panel-left", "panel-right", "panel-top", "panels-top-left", "pause", "pen-line",
        "pencil", "phone", "play", "play-circle", "plug", "plus",
        "pointer", "power", "printer", "radio", "redo-2", "refresh-cw",
        "repeat", "rewind", "rocket", "rotate-ccw", "save", "scan-line",
        "scissors", "search", "send", "server", "settings", "shield-check",
        "shuffle", "skip-back", "skip-forward", "sliders-horizontal", "smartphone", "sparkles",
        "square-dashed-mouse-pointer", "square-stack", "square-terminal", "star", "sticky-note", "sun",
        "sun-medium", "switch-camera", "table-2", "terminal", "text-select", "timer",
        "trash-2", "trophy", "tv", "underline", "undo", "undo-2",
        "unplug", "user", "users", "video", "volume-1", "volume-2",
        "volume-x", "wand-sparkles", "wifi", "wifi-high", "wifi-off", "wrench",
        "x", "zap",
    ]);

    internal static readonly HashSet<string> Valid = new(All, StringComparer.Ordinal);
}
