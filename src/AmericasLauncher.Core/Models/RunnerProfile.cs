// SPDX-License-Identifier: GPL-2.0-only
using System.ComponentModel;
using System.Text.Json.Serialization;

namespace AmericasLauncher.Models;

public enum RunnerHealthState
{
    NotInstalled,
    UpToDate,
    UpdateAvailable,
    Broken,
    Installed    // present on disk, but no update result is available
}

public sealed class Dependency
{
    [JsonPropertyName("name")] public string Name { get; set; } = "";

    /// <summary>winget package id, e.g. "Git.Git".</summary>
    [JsonPropertyName("wingetId")] public string WingetId { get; set; } = "";

    /// <summary>"command:&lt;exe&gt;" (found via PATH) or "vsbuildtools".</summary>
    [JsonPropertyName("check")] public string Check { get; set; } = "";

    /// <summary>Optional installer arguments passed through winget's --override.</summary>
    [JsonPropertyName("wingetOverride")] public string? WingetOverride { get; set; }
}

/// <summary>One recommended environment variable of a runner, with what it does.</summary>
public sealed class RecommendedSetting
{
    [JsonPropertyName("name")] public string Name { get; set; } = "";
    [JsonPropertyName("value")] public string Value { get; set; } = "";
    [JsonPropertyName("desc")] public string Description { get; set; } = "";
}

/// <summary>The settings a runner's own project recommends for one kind of graphics card.</summary>
public sealed class RecommendedPreset
{
    [JsonPropertyName("summary")] public string Summary { get; set; } = "";

    /// <summary>Arguments added after the runner's own launch arguments.</summary>
    [JsonPropertyName("args")] public string Args { get; set; } = "";

    [JsonPropertyName("env")] public List<RecommendedSetting> Env { get; set; } = new();
}

public sealed class RunnerProfile : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    private RunnerHealthState _healthState = RunnerHealthState.NotInstalled;

    [JsonIgnore]
    public RunnerHealthState HealthState
    {
        get => _healthState;
        set
        {
            if (_healthState == value) return;
            _healthState = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(HealthState)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(StatusColor)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsHealthInstalled)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(StatusLabel)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(BadgeColor)));
        }
    }

    /// <summary>The health state in words, for the badge on the Runners page.</summary>
    [JsonIgnore]
    public string StatusLabel => HealthState switch
    {
        RunnerHealthState.UpToDate => "Up to date",
        RunnerHealthState.UpdateAvailable => "Update available",
        RunnerHealthState.Broken => "Broken",
        RunnerHealthState.Installed => "Installed",
        _ => "Not installed"
    };

    /// <summary><see cref="StatusColor"/>, but a grey that can be read on a dark card for Not Installed.</summary>
    [JsonIgnore]
    public string BadgeColor => HealthState == RunnerHealthState.NotInstalled ? "#64748B" : StatusColor;

    /// <summary>False while the runner is not installed (the card hides its launch-options button).</summary>
    [JsonIgnore]
    public bool IsHealthInstalled => HealthState != RunnerHealthState.NotInstalled;

    [JsonIgnore]
    public string StatusColor => HealthState switch
    {
        RunnerHealthState.Installed => "#94A3B8",
        RunnerHealthState.UpToDate => "#4ADE80",        // Green: Color.Success in the theme
        RunnerHealthState.Broken => "#F87171",          // Red: Color.Danger in the theme
        RunnerHealthState.UpdateAvailable => "#F0C850", // Yellow: Color.Warning in the theme
        _ => "#0F172A"                                  // Black (Not Installed)
    };
    [JsonPropertyName("id")] public string Id { get; set; } = "";

    private string _name = "";

    [JsonPropertyName("name")]
    public string Name
    {
        get => _name;
        set
        {
            if (_name == value) return;
            _name = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Name)));
        }
    }

    /// <summary>A user-added runner, including the three legacy settings slots.</summary>
    [JsonIgnore]
    public bool IsCustom => Id.StartsWith("custom", StringComparison.OrdinalIgnoreCase);
    /// <summary>Starred on the Launch page (from AppConfig.FavoriteRunnerIds; set when the list is built).</summary>
    private bool _isFavorite;

    [JsonIgnore]
    public bool IsFavorite
    {
        get => _isFavorite;
        set
        {
            if (_isFavorite == value) return;
            _isFavorite = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsFavorite)));
        }
    }

    /// <summary>The "Add Custom Runner" entry at the end of the Launch list: not a runner, never selected.</summary>
    public const string AddCustomItemId = "__add_custom";

    [JsonIgnore] public bool IsAddItem => Id == AddCustomItemId;

    /// <summary>
    /// Darner, FoxHound and ReVIctory: they come as a release, so the generic runner code (git, build, launch) skips
    /// them. Darner is installed, started and set up by its own page (Launch > Darner) and is listed on Launch too;
    /// FoxHound and ReVIctory have no page and are handled on the Launch page alone.
    /// </summary>
    [JsonIgnore] public bool IsPageRunner => Id.Equals("nvidia", StringComparison.OrdinalIgnoreCase)
        || Id.Equals("foxhound", StringComparison.OrdinalIgnoreCase)
        || Id.Equals("revictory", StringComparison.OrdinalIgnoreCase)
        || Id.Equals("minixs", StringComparison.OrdinalIgnoreCase);

    /// <summary>Who made it, shown after the name on the Launch page ("  by ..."). Empty for most runners.</summary>
    [JsonIgnore] public string Author { get; set; } = "";

    /// <summary>Shows a "New" badge beside the name on the Launch page.</summary>
    [JsonPropertyName("isNew")] public bool IsNew { get; set; }
    private string _gitUrl = "";

    [JsonPropertyName("gitUrl")]
    public string GitUrl
    {
        get => _gitUrl;
        set
        {
            value ??= "";
            if (_gitUrl == value) return;
            _gitUrl = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(GitUrl)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(HasGitUrl)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(RepoLabel)));
        }
    }

    [JsonIgnore] public bool HasGitUrl => !string.IsNullOrWhiteSpace(GitUrl);

    /// <summary>Optional image URL for the Runners and Launch cards.</summary>
    [JsonPropertyName("iconUrl")] public string IconUrl { get; set; } = "";

    /// <summary>The repository without scheme and ".git" ("github.com/owner/name"), shown on the Runners page.</summary>
    [JsonIgnore]
    public string RepoLabel
    {
        get
        {
            var url = (GitUrl ?? "").Trim();
            if (url.Length == 0) return "";
            var scheme = url.IndexOf("://", StringComparison.Ordinal);
            if (scheme >= 0) url = url[(scheme + 3)..];
            if (url.EndsWith(".git", StringComparison.OrdinalIgnoreCase)) url = url[..^4];
            return url.TrimEnd('/');
        }
    }
    [JsonPropertyName("branch")] public string? Branch { get; set; }
    [JsonPropertyName("dependencies")] public List<Dependency> Dependencies { get; set; } = new();

    /// <summary>Commands run (via cmd.exe) inside the cloned source folder.</summary>
    [JsonPropertyName("buildCommands")] public List<string> BuildCommands { get; set; } = new();

    /// <summary>Path of the built executable, relative to the source folder.</summary>
    [JsonPropertyName("exe")] public string Exe { get; set; } = "";

    /// <summary>Recommended settings by graphics card: "amd", "nvidia", or "both" when the project names no difference.</summary>
    [JsonPropertyName("recommended")] public Dictionary<string, RecommendedPreset> Recommended { get; set; } = new();

    /// <summary>The preset for the chosen graphics card ("amd" or "nvidia"); the "both" preset when there is no card-specific one.</summary>
    public RecommendedPreset? PresetFor(string gpu) =>
        Recommended.TryGetValue(gpu, out var p) ? p : Recommended.TryGetValue("both", out var b) ? b : null;

    /// <summary>The card the runner is best with, from its "Best with ..." note; AMD when unknown.</summary>
    [JsonIgnore] public string DefaultGpu =>
        (Notes ?? "").Contains("Nvidia", StringComparison.OrdinalIgnoreCase) ? "nvidia" : "amd";
   
    /// <summary>Arguments for the built executable. Supports {gameFolder} and {gameExe}.</summary>
    [JsonPropertyName("launchArgs")] public string LaunchArgs { get; set; } = "";

    /// <summary>
    /// A custom runner that is a fork of a runner the launcher knows ("vodka", "vodka-rdna"; "" for none) starts like it:
    /// with its settings, saves, mods, upscalers and Streamline, and its gear opens that runner's settings page (RunnerBase).
    /// </summary>
    [JsonPropertyName("basedOn")] public string BasedOn { get; set; } = "";

    /// <summary>True when the runner can choose between Xbox Series S and Series X (all VIctory forks and XCL).</summary>
    [JsonIgnore] public bool SupportsConsole => UsesConsoleEnv || LaunchArgs.Contains("--execute");

    /// <summary>XCL picks the console from the XCL_DEVICE_TYPE environment variable; VIctory forks use --console.</summary>
    [JsonIgnore] public bool UsesConsoleEnv => string.Equals(Id, "xcl", StringComparison.OrdinalIgnoreCase);

    [JsonPropertyName("notes")] public string? Notes { get; set; }

    /// <summary>
    /// Set while the Runners page lists this custom runner as a runner the launcher lists (VODKA Linux): its description.
    /// Shown instead of <see cref="Notes"/>, never saved, so the user's runner is not changed.
    /// </summary>
    [JsonIgnore] public string? ListedDescription { get; set; }

    /// <summary>The text under the name on the Runners page.</summary>
    [JsonIgnore] public string? CardNotes => ListedDescription ?? Notes;

    public override string ToString() => Name;
}
