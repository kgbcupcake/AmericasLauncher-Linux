// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using Avalonia.Controls;
using Avalonia.Threading;
using AmericasLauncher.Controls;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Install local mod with a ZIP of ZBGC's Real Miami Suite (Real Brands VI and the others: installer/setup.json, bin and
/// SHA256SUMS.txt). Its own installer is a PowerShell window that Wine cannot show, so the launcher installs it the same
/// way (Services/RealFloridaSetup.cs), after checking the ZIP against the creator's GitHub release and every file
/// against its SHA256SUMS.txt.
/// </summary>
public partial class MainWindow
{
    private async Task InstallRealFloridaPackAsync(string build, Button? button, string path)
    {
        if (_localModBusy.Contains(build)) return;
        var title = RunnerTitle(build);
        if (await LocalRunnerAsync(build) is not { } runner) return;
        _localModBusy.Add(build);
        var content = button?.Content;
        if (button != null) button.IsEnabled = false;
        void Note(string text) => Dispatcher.UIThread.Post(() =>
        {
            if (button != null) button.Content = text;
        });
        try
        {
            Note(Localizer.T("Checking the ZIP..."));
            var (plan, zipSha) = await Task.Run(() => (RealFloridaSetup.Read(path), RealFloridaSetup.FileSha(path)));
            var setup = plan.Setup;
            CnfLog($"{setup.Title} {setup.Version}: {Path.GetFileName(path)} SHA-256 {zipSha}; {plan.Items.Count} files, all listed in its SHA256SUMS.txt.");

            // Which repository is the creator's: PortWatch's listing of the mod.
            Note(Localizer.T("Checking the creator's release..."));
            PortwatchMod? mod = null;
            try
            {
                var catalog = _installedModsCatalog ?? await new PortwatchClient().FetchAsync(CancellationToken.None);
                mod = catalog.Mods.FirstOrDefault(m => m.Host == "github.com" && (m.Name.Equals(setup.Title, StringComparison.OrdinalIgnoreCase)
                    || m.Id.Equals(Slug(setup.Title), StringComparison.OrdinalIgnoreCase) || m.Id.Equals(Slug(setup.Id), StringComparison.OrdinalIgnoreCase)));
            }
            catch (Exception ex) when (ex is IOException or System.Net.Http.HttpRequestException or InvalidDataException
                                          or System.Text.Json.JsonException or TaskCanceledException) { /* not listed: said below */ }
            var author = mod == null ? null : await RealFloridaSetup.AuthorCheckAsync(SharedHttp, mod.Repo, zipSha);
            if (author is { Matches: false })
            {
                CnfLog($"[!!] {setup.Title}: {author.Text}");
                await LocBox.Show(author.Text + "\n\n" + Localizer.T("It was not installed."), title, MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var origin = author != null
                ? "✓ " + author.Text
                : (mod == null
                      ? string.Format(Localizer.T("The launcher could not find {0} in the PortWatch catalog, so it cannot tell whose release this ZIP is."), setup.Title)
                      : string.Format(Localizer.T("The launcher could not reach github.com/{0} to compare this ZIP with the creator's release (offline, or GitHub's request limit)."), mod.Repo))
                  + " " + Localizer.T("Every file is still checked against the ZIP's SHA256SUMS.txt, but that only shows the ZIP is complete, not who made it.");
            var newer = author?.Newest is { } newest && !string.Equals(newest.TrimStart('v'), setup.Version.TrimStart('v'), StringComparison.OrdinalIgnoreCase)
                ? "\n\n" + string.Format(Localizer.T("A newer release is out: {0}, on github.com/{1}/releases."), newest, author.Repo) : "";
            var parts = string.Join("\n", setup.Parts.Where(p => !p.Elsewhere).Select(p => $"  • {p.Name} ({p.Count} files, {p.Bytes / (1024 * 1024)} MB)"));
            var ask = string.Format(Localizer.T("Install {0} {1} into {2}?"), setup.Title, setup.Version, title) + "\n\n" + parts + "\n\n" + origin + newer + "\n\n"
                + Localizer.T("Close the game first. The files go into the runner's mods and scripts folders; Real Miami Radio stays off.") + "\n\n"
                + Localizer.T("Only install mods from creators you trust. Mods can run code when you start the runner.");
            if (await LocBox.Show(ask, title, MessageBoxButton.YesNo, author != null ? MessageBoxImage.Question : MessageBoxImage.Warning) != MessageBoxResult.Yes) return;

            var root = Path.GetDirectoryName(runner.Exe)!;
            var game = _config.GameFolder;
            var (files, folders, notes) = await Task.Run(() => RealFloridaSetup.Install(path, plan, root, game, text => Note(Localizer.T(text))));
            try
            {
                PortwatchInstalls.Add(new(mod?.Id ?? "local:" + setup.Id, setup.Title, build, runner.Name,
                    $"{setup.Version} (own installer)", DateTimeOffset.Now, files, folders, Asset: Path.GetFileName(path),
                    ImageUrl: mod is { ImageUrl.Length: > 0 } ? mod.ImageUrl : null));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { /* installed; only the record is missing */ }
            CnfLog($"{setup.Title} {setup.Version} installed into {root}: {files.Count} files, each matching its SHA256SUMS.txt.");
            foreach (var n in notes) CnfLog($"{setup.Title}: {n}");
            await LocBox.Show(string.Format(Localizer.T("{0} {1} is installed into {2}: {3} files, each checked against its SHA-256."), setup.Title, setup.Version, title, files.Count)
                + (notes.Count > 0 ? "\n\n" + string.Join("\n", notes) : "") + "\n\n" + Localizer.T("Start the game to see everything."),
                title, MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException or InvalidOperationException
                                      or System.Text.Json.JsonException)
        {
            await LocBox.Show(Localizer.T("The mod was not installed:") + " " + ex.Message, title, MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        finally
        {
            _localModBusy.Remove(build);
            if (button != null)
            {
                button.Content = content;
                button.IsEnabled = true;
            }
            RefreshRunnerModCards();
        }
    }

    /// <summary>"Real Brands VI" → "real-brands-vi", as PortWatch names its mods.</summary>
    private static string Slug(string text) =>
        System.Text.RegularExpressions.Regex.Replace(text.ToLowerInvariant(), "[^a-z0-9]+", "-").Trim('-');
}
