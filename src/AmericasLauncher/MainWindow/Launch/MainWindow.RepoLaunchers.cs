// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using AmericasLauncher.Controls;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Play > Launchers > Add launcher (and Play > MP > Add MP launcher) > From a repository: a runner's own launcher or a
/// multiplayer launcher installed from
/// its GitHub repository's newest release. Nothing is built in: the player pastes the repository they trust, sees who
/// published the release and accepts it, and from then on only releases by that publisher, matching the SHA-256 it
/// published, are installed (Services/RepoLauncherRelease.cs). Update in the card's ··· menu installs a newer release.
/// </summary>
public partial class MainWindow
{
    /// <summary>What a launcher's card shows while it is being installed or updated, by launcher id.</summary>
    private readonly Dictionary<string, string> _repoLauncherStage = new();

    private static string RepoLauncherFolder(CustomLauncher launcher) => RunnerService.ReleaseDir(RepoLauncherRelease.Profile(launcher));

    private static string RepoLauncherVersion(CustomLauncher launcher) =>
        File.Exists(launcher.Path) ? RunnerService.ReadRelease(RepoLauncherRelease.Profile(launcher))?.Tag ?? "" : "";

    /// <summary>The Add launcher choice: true = from a repository, false = a program on this PC, null = cancelled.</summary>
    private async Task<bool?> AskLauncherSourceAsync(bool multiplayer)
    {
        bool? result = null;
        var win = NewDialog(multiplayer ? "Add MP launcher" : "Add launcher", 520, 0);
        var repo = new Button { Content = "From a repository…", Theme = Dialogs.Theme("PatriotBlueButton"), Padding = new Thickness(16, 8), IsDefault = true, Margin = new Thickness(0, 0, 8, 0) };
        var file = new Button { Content = "A program on this PC…", Theme = Dialogs.Theme("SecondaryButton"), Padding = new Thickness(16, 8), Margin = new Thickness(0, 0, 8, 0) };
        var cancel = new Button { Content = "Cancel", Theme = Dialogs.Theme("SecondaryButton"), Padding = new Thickness(16, 8), IsCancel = true };
        repo.Click += (_, _) => { result = true; win.Close(); };
        file.Click += (_, _) => { result = false; win.Close(); };
        cancel.Click += (_, _) => win.Close();
        win.Content = DialogLayout(new Control[]
        {
            Txt((multiplayer ? "For a multiplayer project (a free-roam server's launcher or client). " : "") +
                "From a repository (GitHub or git.gtahub.st): paste the address of the launcher's official repository (copy it from the " +
                "project's own page, not from a re-upload). The launcher installs its newest release only after checking " +
                "the file against the SHA-256 its publisher put out, and later updates only from that same publisher."),
            Txt("A program on this PC: any program, tool or script you already have. Nothing is checked."),
        }, repo, file, cancel);
        await Dialogs.ShowAsync(win, this);
        return result;
    }

    /// <summary>
    /// Asks for the repository (or takes a suggestion's, <paramref name="repoText"/>), shows who published its newest
    /// release, and installs it once the player accepts. <paramref name="name"/>: the card's name, else the repository's.
    /// </summary>
    private async Task AddRepoLauncherAsync(bool multiplayer, string? repoText = null, string? name = null)
    {
        var text = repoText ?? await AskRepoAsync();
        if (text == null) return;
        if (RepoLauncherRelease.ParseRepo(text) is not { } repo)
        {
            await LocBox.Show("That is not a repository address. Use owner/name for GitHub, or the full address, such as https://git.gtahub.st/owner/name.",
                LaunchersCaption, MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        var key = repo.ToString();   // owner/name on GitHub, host/owner/name elsewhere
        var label = RepoLauncherRelease.Label(repo);
        if (_config.Launchers.FirstOrDefault(l => string.Equals(l.Repo, key, StringComparison.OrdinalIgnoreCase)) is { } existing)
        {
            await LocBox.Show($"{key} is already on {(existing.Multiplayer ? "MP" : "Launchers")} as {existing.Name}. Use Update in its ··· menu.",
                LaunchersCaption, MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var release = await NewestRepoLauncherReleaseAsync(repo);
        if (release == null) return;
        var byOwner = RepoLauncherRelease.PublishedByOwner(release, repo);
        var publishers = string.Join(" and ", release.Publishers);
        var size = release.Asset.Size > 0 ? $" ({release.Asset.Size / 1048576.0:0.#} MB)" : "";
        var message =
            $"Install {repo.Name} from {label}?\n\n" +
            $"Release {release.Tag}{(release.Prerelease ? " (pre-release)" : "")}: {release.Asset.Name}{size}\n" +
            $"Published by: {publishers}\n" +
            $"Checked against: {RepoLauncherRelease.HashSource(release)}\n\n" +
            (byOwner
                ? $"{publishers} owns this repository.\n\n"
                : $"Careful: the release was not published by {repo.Owner}, the repository's owner. That is normal for a " +
                  $"project run by an organisation or a team, but make sure {publishers} really works on it.\n\n") +
            $"If you go on, the launcher remembers {publishers} as {repo.Name}'s publisher: an update published by anyone " +
            "else will be refused. A matching SHA-256 shows the file is the one they released, not that the program is safe; " +
            "only add launchers from projects you trust.";
        if (await LocBox.Show(message, LaunchersCaption, MessageBoxButton.YesNo, byOwner ? MessageBoxImage.Question : MessageBoxImage.Warning)
            != MessageBoxResult.Yes)
            return;

        var launcher = new CustomLauncher
        {
            Id = CustomLauncher.NewId(), Name = name ?? repo.Name, Repo = key, Publishers = release.Publishers.ToList(), Multiplayer = multiplayer,
        };
        _config.Launchers ??= new();
        _config.Launchers.Add(launcher);
        _configService.Save(_config);
        RenderCustomLauncherCards();
        await InstallRepoLauncherAsync(launcher, release);
    }

    private async Task<string?> AskRepoAsync()
    {
        var box = new TextBox
        {
            Watermark = "owner/name, or https://git.gtahub.st/owner/name", MaxLength = 200, Background = Hex("#131823"),
            Foreground = Hex("#F8FAFC"), CaretBrush = Hex("#F8FAFC"), BorderBrush = Hex("#2E3A52"), Padding = new Thickness(10, 8), FontSize = 13
        };
        string? result = null;
        var win = NewDialog("Add launcher from a repository", 520, 0);
        var ok = new Button { Content = "Continue", Theme = Dialogs.Theme("PatriotBlueButton"), Padding = new Thickness(22, 8), IsDefault = true, Margin = new Thickness(0, 0, 8, 0) };
        var cancel = new Button { Content = "Cancel", Theme = Dialogs.Theme("SecondaryButton"), Padding = new Thickness(18, 8), IsCancel = true };
        ok.Click += (_, _) => { result = box.Text?.Trim(); win.Close(); };
        cancel.Click += (_, _) => win.Close();
        box.KeyDown += (_, e) => { if (e.Key == Key.Enter) { e.Handled = true; result = box.Text?.Trim(); win.Close(); } };
        win.Content = DialogLayout(new Control[]
        {
            Txt("The launcher's official repository, on GitHub or git.gtahub.st. Copy it from the project's own page or announcement."),
            box,
        }, ok, cancel);
        win.Opened += (_, _) => box.Focus();
        await Dialogs.ShowAsync(win, this);
        return string.IsNullOrEmpty(result) ? null : result;
    }

    /// <summary>The newest release with a Windows zip or exe, or null after telling the player why there is none.</summary>
    private async Task<RepoLauncherRelease.Info?> NewestRepoLauncherReleaseAsync(RepoAddress repo)
    {
        string? why;
        try
        {
            using var limit = new CancellationTokenSource(TimeSpan.FromSeconds(20));
            using var request = new System.Net.Http.HttpRequestMessage(System.Net.Http.HttpMethod.Get, RepoLauncherRelease.ReleasesApi(repo));
            request.Headers.UserAgent.ParseAdd("AmericasLauncher");
            request.Headers.Accept.ParseAdd("application/vnd.github+json");
            using var response = await SharedHttp.SendAsync(request, limit.Token);
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync(limit.Token);
                if (RepoLauncherRelease.Newest(json, repo) is { } release) return release;
                why = $"{RepoLauncherRelease.Label(repo)} has no release with a Windows zip or exe to install.";
            }
            else why = response.StatusCode == System.Net.HttpStatusCode.NotFound
                ? $"{RepoLauncherRelease.Label(repo)} was not found."
                : repo.IsGitHub ? $"GitHub answered {(int)response.StatusCode}. It allows 60 requests an hour without a sign-in; try again later."
                : $"{repo.Host} answered {(int)response.StatusCode}. Try again later.";
        }
        catch (Exception ex) when (ex is System.Net.Http.HttpRequestException or OperationCanceledException or IOException or System.Text.Json.JsonException)
        {
            why = $"{repo.Host} could not be reached: " + ex.Message;
        }
        await LocBox.Show(why, LaunchersCaption, MessageBoxButton.OK, MessageBoxImage.Warning);
        return null;
    }

    private void SetRepoLauncherStage(CustomLauncher launcher, string? stage) => Avalonia.Threading.Dispatcher.UIThread.Post(() =>
    {
        if (stage == null) _repoLauncherStage.Remove(launcher.Id);
        else _repoLauncherStage[launcher.Id] = stage;
        RenderCustomLauncherCards();
    });

    /// <summary>
    /// Install / Update: the newest release (or <paramref name="release"/>, read just now), refused unless its publisher is
    /// the one the player accepted, the file is the repository's own download and it matches the SHA-256 they published.
    /// </summary>
    private async Task InstallRepoLauncherAsync(CustomLauncher launcher, RepoLauncherRelease.Info? release = null)
    {
        if (_repoLauncherStage.ContainsKey(launcher.Id) || RepoLauncherRelease.ParseRepo(launcher.Repo) is not { } repo) return;
        SetRepoLauncherStage(launcher, "Checking its newest release…");
        if (LaunchConsoleExpander is { } console) console.IsExpanded = true;
        try
        {
            release ??= await NewestRepoLauncherReleaseAsync(repo);
            if (release == null) return;
            if (RepoLauncherRelease.PublisherProblem(release, launcher.Publishers) is { } problem)
            {
                Log("[!!] " + launcher.Name + ": " + problem);
                await LocBox.Show(problem, launcher.Name, MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!RepoLauncherRelease.IsOwnDownload(release.Asset.Url, repo, release.Tag))
            {
                Log($"[!!] {launcher.Name}: {release.Asset.Name} is not a download of {RepoLauncherRelease.Label(repo)}'s own release. Not installed.");
                await LocBox.Show($"{release.Asset.Name} does not come from {RepoLauncherRelease.Label(repo)}'s own release, so it was not installed.",
                    launcher.Name, MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var profile = RepoLauncherRelease.Profile(launcher);
            if (RunnerService.ReadRelease(profile) is { Active: true } current && File.Exists(launcher.Path)
                && string.Equals(current.Tag, release.Tag, StringComparison.OrdinalIgnoreCase))
            {
                Log($"[ok] {launcher.Name} {release.Tag} is installed and is the newest. Nothing was downloaded.");
                return;
            }
            var expected = await RepoLauncherRelease.ExpectedHashesAsync(SharedHttp, release, repo);
            if (expected.Length == 0)
            {
                var none = $"{launcher.Name} {release.Tag} was not installed: its release gives no SHA-256 from {string.Join(" or ", release.Publishers)} " +
                           "(no digest from the server and no SHA256SUMS file they uploaded), so the file cannot be checked.";
                Log("[!!] " + none);
                await LocBox.Show(none, launcher.Name, MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            Log($"{launcher.Name} {release.Tag}: published by {string.Join(", ", release.Publishers)}; checking against {RepoLauncherRelease.HashSource(release)}.");
            SetRepoLauncherStage(launcher, $"Installing {release.Tag}…");
            var ok = await _runners.InstallReleaseAsync(profile, new GitHubReleases.Release(release.Tag, release.Prerelease, release.Asset),
                ReleaseHttp, Log, verify: (file, ct) => RepoLauncherRelease.VerifyFileAsync(file, expected, release.Asset.Name, ct));
            if (ok && RunnerService.ReadRelease(profile) is { } installed)
            {
                var root = RunnerService.ReleaseDir(profile);
                launcher.Path = Path.Combine(root, RepoLauncherRelease.PickProgram(root, installed.Exe));
                _configService.Save(_config);
                Log($"[ok] {launcher.Name} {release.Tag} is installed and matched its SHA-256. Open launcher starts {Path.GetFileName(launcher.Path)}.");
            }
            else
            {
                const string why = "The download did not finish or did not match its published SHA-256. The runner console says why.";
                await LocBox.Show($"{launcher.Name} was not installed. {why}", launcher.Name, MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException
            or System.Net.Http.HttpRequestException or OperationCanceledException)
        {
            Log($"[!!] {launcher.Name} was not installed: {ex.Message}");
        }
        finally
        {
            SetRepoLauncherStage(launcher, null);
        }
    }
}
