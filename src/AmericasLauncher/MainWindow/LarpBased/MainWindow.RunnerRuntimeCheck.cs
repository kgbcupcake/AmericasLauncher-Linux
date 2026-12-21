// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using Avalonia;
using Avalonia.Controls;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Runner settings > Runtime files for the runners that bring their runtimes in their own zip (Larpcity, the original
/// CNF, Gimzzy, VIctory - Bogdy, Larp More Better): no installer, but a check of which runtime files are in the runner's
/// folder, so a missing DLSS or FSR (the black-screen case of CnfService.UpscalerProblem) shows before Play.
/// VODKA and MiniXS keep their installers (MainWindow.Runtime.cs).
/// </summary>
public partial class MainWindow
{
    /// <summary>The runtime files a larp runner can use: what each is for, and the file that shows it is there.</summary>
    private static readonly (string Label, string File, string Use)[] RunnerRuntimeFiles =
    [
        ("Direct3D 12 Agility SDK", "D3D12Core.dll", "the Direct3D 12 runtime the runner was built for"),
        ("NVIDIA DLSS", "nvngx_dlss.dll", "DLSS upscaling (NVIDIA RTX)"),
        ("NVIDIA DLSS frame generation", "nvngx_dlssg.dll", "DLSS frame generation (RTX 40 and newer)"),
        ("NVIDIA Streamline", "sl.interposer.dll", "the Streamline frame generation backend"),
        ("AMD FidelityFX (FSR)", "amd_fidelityfx_loader_dx12.dll", "FSR upscaling and frame generation"),
        ("Intel XeSS", "libxess.dll", "XeSS upscaling"),
        ("SDL3", "SDL3.dll", "controllers"),
    ];

    private void ShowRuntimeFilesCheck()
    {
        var folder = CnfFolderPath;
        var name = CnfRunnerName;
        var found = FindRuntimeFiles(folder);
        var body = new List<Control>();
        foreach (var (label, file, use) in RunnerRuntimeFiles)
        {
            var there = found.TryGetValue(file, out var path);
            var card = new StackPanel { Spacing = 4 };
            card.Children.Add(new TextBlock
            {
                Text = Localizer.T(label).ToUpperInvariant(), FontSize = 10, FontWeight = Avalonia.Media.FontWeight.Bold,
                Foreground = Hex(there ? "#2DD4BF" : "#94A3B8"),
            });
            card.Children.Add(Txt(there
                ? $"There: {Win(Path.GetRelativePath(folder, path!))}. Used for {use}."
                : $"Not in {name}'s folder. Only needed for {use}.", 12.5, "#E2E8F0"));
            body.Add(CnfToolOptionCard(card));
        }
        var buttons = new StackPanel { Orientation = Avalonia.Layout.Orientation.Horizontal, Spacing = 8 };
        var open = CnfToolActionButton("Open folder");
        open.Click += (_, _) => OpenFolder(folder);
        var back = CnfToolActionButton("Back to runner settings");
        back.Click += (_, _) => CnfToolDetailPanel.IsVisible = false;
        buttons.Children.Add(open);
        buttons.Children.Add(back);
        body.Add(buttons);
        ShowCnfToolPage("Runtime files · " + name,
            $"{name} brings its runtime files in its own zip. This shows which are in its folder; to restore a missing one, install {name} again from the Install menu.",
            body);
    }

    /// <summary>The runtime files under the runner's folder (its saves, caches and logs left out), by file name.</summary>
    private static Dictionary<string, string> FindRuntimeFiles(string folder)
    {
        var found = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (!Directory.Exists(folder)) return found;
        var wanted = RunnerRuntimeFiles.Select(r => r.File).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var skip = new[] { "data", "cache", "logs", "mods" };
        var pending = new Stack<(string Dir, int Depth)>();
        pending.Push((folder, 0));
        while (pending.Count > 0)
        {
            var (dir, depth) = pending.Pop();
            try
            {
                foreach (var file in Directory.EnumerateFiles(dir))
                    if (wanted.Contains(Path.GetFileName(file))) found.TryAdd(Path.GetFileName(file), file);
                if (depth < 4)
                    foreach (var sub in Directory.EnumerateDirectories(dir))
                        if (!(depth == 0 && skip.Contains(Path.GetFileName(sub), StringComparer.OrdinalIgnoreCase))) pending.Push((sub, depth + 1));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        }
        return found;
    }
}
