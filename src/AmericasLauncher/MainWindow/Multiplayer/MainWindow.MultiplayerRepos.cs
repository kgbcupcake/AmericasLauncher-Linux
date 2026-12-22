// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Edit repository on the SixM, AmericasM and VI:MP pages: the repository each one installs and updates from (GitHub,
/// or a Forgejo server such as git.gtahub.st) is the player's to change when a project moves, kept in the settings
/// (SixMRepo, AmericasMRepo, VimpRepo; empty for the default). Downloads still pass the same checks: only that repository's own release files, against the SHA-256
/// its release publishes.
/// </summary>
public partial class MainWindow
{
    /// <summary>Points the three launchers at the repositories in the settings.</summary>
    private void ApplyMultiplayerRepos()
    {
        SixMPackage.Repo = RepoAddress.OrDefault(_config.SixMRepo, SixMPackage.DefaultRepo);
        AmericasMPackage.Repo = RepoAddress.OrDefault(_config.AmericasMRepo, AmericasMPackage.DefaultRepo);
        VimpPackage.Repo = RepoAddress.OrDefault(_config.VimpRepo, VimpPackage.DefaultRepo);
    }

    /// <summary>The page's GitHub link, naming the repository when it is not the default.</summary>
    private static void ShowRepoLink(TextBlock? link, RepoAddress repo, RepoAddress defaultRepo)
    {
        if (link == null) return;
        // The default shows only its site (GitHub, git.gtahub.st); a repository the player set shows in full.
        link.Text = repo == defaultRepo ? (repo.IsGitHub ? "GitHub" : repo.Host) + " ↗" : (repo.IsGitHub ? "GitHub: " : "") + repo + " ↗";
        ToolTip.SetTip(link, repo.PageUrl);
    }

    internal async void SixMEditRepo_Click(object? sender, RoutedEventArgs e)
    {
        if (await EditRepoAsync("SixM", SixMPackage.Repo, SixMPackage.DefaultRepo) is not { } repo) return;
        _config.SixMRepo = repo == SixMPackage.DefaultRepo ? "" : repo.ToString();
        SaveRepoChoice();
        _sixmLatest = null;
        _sixmAutoChecked = false;
        _sixmNote = null;
        UpdateSixMPage();
    }

    internal async void AmericasMEditRepo_Click(object? sender, RoutedEventArgs e)
    {
        if (await EditRepoAsync("AmericasM", AmericasMPackage.Repo, AmericasMPackage.DefaultRepo) is not { } repo) return;
        _config.AmericasMRepo = repo == AmericasMPackage.DefaultRepo ? "" : repo.ToString();
        SaveRepoChoice();
        _americasmLatest = null;
        _americasmNote = null;
        UpdateAmericasMPage();
    }

    internal async void VimpEditRepo_Click(object? sender, RoutedEventArgs e)
    {
        if (await EditRepoAsync("VI:MP", VimpPackage.Repo, VimpPackage.DefaultRepo) is not { } repo) return;
        _config.VimpRepo = repo == VimpPackage.DefaultRepo ? "" : repo.ToString();
        SaveRepoChoice();
        _vimpLatest = null;
        _vimpNote = null;
        UpdateVimpPage();
    }

    private void SaveRepoChoice()
    {
        _configService.Save(_config);
        ApplyMultiplayerRepos();
    }

    /// <summary>
    /// Asks for <paramref name="title"/>'s repository: a GitHub or Forgejo URL. Returns it (the default after Reset),
    /// or null on Cancel.
    /// </summary>
    private async Task<RepoAddress?> EditRepoAsync(string title, RepoAddress current, RepoAddress defaultRepo)
    {
        var box = new TextBox
        {
            Text = current.PageUrl, Watermark = "https://github.com/owner/repository", MaxLength = 300,
            Theme = Dialogs.Theme("ModernTextBox"), Margin = new Thickness(0, 0, 0, 8),
        };
        var error = Txt("", 12, "#F87171");
        error.IsVisible = false;
        var body = new StackPanel();
        body.Children.Add(Txt(string.Format(Localizer.T("The repository {0} is installed and updated from: on GitHub, or on a Forgejo or Gitea server such as git.gtahub.st. Change it when the project moves."), title)));
        body.Children.Add(Txt(Localizer.T("Repository URL")));
        body.Children.Add(box);
        body.Children.Add(Txt(string.Format(Localizer.T("Default: {0}"), defaultRepo.PageUrl), 11.5, "#94A3B8"));
        body.Children.Add(Txt(Localizer.T("Only use a repository you trust: the launcher installs what its releases contain. Downloads are still checked against the SHA-256 that repository publishes."), 11.5, "#FBBF24"));
        body.Children.Add(error);

        RepoAddress? result = null;
        var win = NewDialog(string.Format(Localizer.T("{0} repository"), title), 520, 0);
        win.SizeToContent = SizeToContent.Height;
        var save = new Button { Content = Localizer.T("Save"), Theme = Dialogs.Theme("PatriotBlueButton"), Padding = new Thickness(18, 8), IsDefault = true };
        var reset = new Button { Content = Localizer.T("Reset to default"), Theme = Dialogs.Theme("SecondaryButton"), Padding = new Thickness(18, 8), Margin = new Thickness(8, 0, 0, 0) };
        var cancel = new Button { Content = Localizer.T("Cancel"), Theme = Dialogs.Theme("SecondaryButton"), Padding = new Thickness(18, 8), IsCancel = true, Margin = new Thickness(8, 0, 0, 0) };
        reset.IsEnabled = current != defaultRepo;
        save.Click += (_, _) =>
        {
            if (RepoAddress.Parse(box.Text) is not { } repo)
            {
                error.Text = Localizer.T("That isn't a repository address. Enter one such as https://github.com/owner/repository or https://git.gtahub.st/owner/repository.");
                error.IsVisible = true;
                return;
            }
            result = repo;
            win.Close();
        };
        reset.Click += (_, _) =>
        {
            result = defaultRepo;
            win.Close();
        };
        cancel.Click += (_, _) => win.Close();
        win.Content = DialogLayout([body], save, reset, cancel);
        await win.ShowDialog(this);
        return result;
    }
}
