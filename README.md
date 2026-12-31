<div align="center">

<img src="docs/images/banner.svg" alt="Americas Launcher for Linux" width="100%">

<br>

**[Download](https://github.com/kgbcupcake/AmericasLauncher-Linux/releases/latest)** &nbsp;·&nbsp;
**[Install](#install)** &nbsp;·&nbsp;
**[First start](#first-start)** &nbsp;·&nbsp;
**[Report a bug](https://github.com/kgbcupcake/AmericasLauncher-Linux/issues/new/choose)** &nbsp;·&nbsp;
**[Original (Windows)](https://github.com/isaac-btw/AmericasLauncher)**

<br>

[![Release](https://img.shields.io/github/v/release/kgbcupcake/AmericasLauncher-Linux?style=flat-square&color=ff3d8b&label=release)](https://github.com/kgbcupcake/AmericasLauncher-Linux/releases/latest)
[![Downloads](https://img.shields.io/github/downloads/kgbcupcake/AmericasLauncher-Linux/total?style=flat-square&color=ff9a3c)](https://github.com/kgbcupcake/AmericasLauncher-Linux/releases)
[![Linux x86-64](https://img.shields.io/badge/Linux-x86--64-2ef2c4?style=flat-square&logo=linux&logoColor=white)](#will-it-work-on-my-pc)
[![.NET 10](https://img.shields.io/badge/.NET-10-7d6c85?style=flat-square&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/download)
[![License: GPL-3.0](https://img.shields.io/badge/license-GPL--3.0-e0367c?style=flat-square)](LICENSE)
[![Ko-fi](https://img.shields.io/badge/Ko--fi-support-ffc93c?style=flat-square&logo=kofi&logoColor=white)](https://ko-fi.com/marie25710)

</div>

Americas Launcher sets up, builds, and starts Xbox Series X|S (GDK) compatibility runners on Linux. It is a native app that builds supported runners on Linux and starts them through Proton. This is the Linux fork of [Americas Launcher](https://github.com/isaac-btw/AmericasLauncher) by isaac-btw.

> [!IMPORTANT]
> Only use the launcher with games you legally own and unpack on your own PC. Americas Launcher does not include, download, or distribute games, keys, or console SDK files.

<table align="center" border="1" cellpadding="8" cellspacing="0">
  <tr>
    <th align="center"></th>
    <th align="center">Windows</th>
    <th align="center">Linux <sub>(this repository)</sub></th>
  </tr>
  <tr>
    <th align="center">Status</th>
    <td align="center"><img src="https://img.shields.io/badge/status-working-2ef2c4?style=flat-square" alt="status: working"></td>
    <td align="center"><img src="https://img.shields.io/badge/status-working-2ef2c4?style=flat-square" alt="status: working"></td>
  </tr>
  <tr>
    <th align="center">Repository</th>
    <td align="center"><a href="https://github.com/isaac-btw/AmericasLauncher">isaac-btw/AmericasLauncher</a></td>
    <td align="center"><a href="https://github.com/kgbcupcake/AmericasLauncher-Linux">kgbcupcake/AmericasLauncher-Linux</a></td>
  </tr>
</table>

## Contents

<table width="100%" border="1" cellpadding="12" cellspacing="0">
<tr>
<td valign="top" width="50%">

**🚀 Get started**

[Features](#features)<br>
[Screenshots](#screenshots)<br>
[Install](#install) · [Download safely](#download-safely)<br>
[What you need](#what-you-need)<br>
[First start](#first-start)

</td>
<td valign="top" width="50%">

**🧭 The pages**

[Home](#home-1) · [Play](#play-1) · [Runner settings](#runner-settings)<br>
[Profiles, Save, and Backups](#profiles-save-and-backups)<br>
[Mods, Installed, and Folders](#mods-installed-and-folders)<br>
[GTAHub](#gtahub) · [Port Status](#port-status)<br>
[Manage runners](#manage-runners) · [Settings](#settings)

</td>
</tr>
<tr>
<td valign="top" width="50%">

**📖 Reference**

[How to use](#how-to-use)<br>
[Will it work on my PC?](#will-it-work-on-my-pc)<br>
[Troubleshooting](#troubleshooting)<br>
[Where things are stored](#where-things-are-stored)<br>
[Building from source](#building-from-source)

</td>
<td valign="top" width="50%">

**💜 Project**

[License](#license)<br>
[Disclaimer](#disclaimer)<br>
[Report a bug](https://github.com/kgbcupcake/AmericasLauncher-Linux/issues/new/choose)

</td>
</tr>
</table>

## Features

- **Native Linux app:** a desktop interface for managing supported launchers, community runners, game settings, and mods.
- **AppImage and install script:** download one portable file or add the launcher to your application menu with the installer.
- **Play pages:** **Games** plays each game you add with the runner you pick, **Runners** lists your runners and the community's from PortWatch, and **MP** and **Launchers** hold the multiplayer and runner launchers you add.
- **Pick your own runners:** the launcher has no fixed runner list to wait on. Inspect any runner PortWatch knows in **Manage runners**, put the ones you want on **Play > Runners**, or add any runner repository yourself, then install, configure, and play it with Quality, Balanced, and Performance presets.
- **Home dashboard:** review recent sessions, launcher health checks, monthly playtime, and updates that need action.
- **Mods catalog:** browse Portwatch, search by name or creator, filter by category and runner, review compatibility reports, import mods you downloaded, and update installed mods. VISE package mods install as one folder.
- **Signed updates:** the launcher checks every update's signature before installing it, and Settings can install any released version or follow release candidates.
- **Add to Steam:** add a Steam shortcut that starts the launcher or a runner.
- **Save and mod tools:** keep a separate save profile per runner, open save folders, manage backups, view installed mods, and work with runner mod folders.
- **Proton support:** choose and manage Proton versions, prepare DXC, and start Windows runners through umu-launcher.
- **Runner checks and reports:** review setup checks and save a report with system information and recent logs for issue reports.
- **Optional game tools:** use GameMode, gamescope, lsfg-vk frame generation, and ReShade.
- **GTAHub and Port Status:** search the community's repositories, and follow progress and milestones reported by Portwatch VI.

## Screenshots

### Home

![Americas Launcher Home page](docs/images/home.png)

### Play

![Americas Launcher Play page](docs/images/launch.png)

### Mods

![Americas Launcher Mods page](docs/images/mods.png)

## Install

### Download safely

Americas Launcher Linux is published in **two places only**:

- **GitHub:** [github.com/kgbcupcake/AmericasLauncher-Linux/releases](https://github.com/kgbcupcake/AmericasLauncher-Linux/releases)
- **GTAHub mirror:** [git.gtahub.st/googlebing/AmericasLauncher_Linux/releases](https://git.gtahub.st/googlebing/AmericasLauncher_Linux/releases)

There is **no website** for this launcher. A site, search result, video link or Discord post that offers it anywhere else is not from us, even if it looks the same. Fake launcher downloads that steal passwords are going around (see [this report](https://github.com/isaac-btw/AmericasLauncher/issues/1279)).

From v2.2.18, every release is signed with the project's key, and the launcher checks that signature before it installs an update. To check your first download as well, use the install script below: it verifies the signature before installing anything. Each release also lists the SHA-256 of its files in `SHA256SUMS`.

Never run commands that someone posts in an issue or a chat as a "fix". Only run the commands in this README.

There are two recommended ways to install the launcher.

### AppImage

1. Download `AmericasLauncher-<version>-x86_64.AppImage` from the [latest release](https://github.com/kgbcupcake/AmericasLauncher-Linux/releases/latest).
2. Make it executable in your file manager, or run `chmod +x AmericasLauncher-*-x86_64.AppImage`.
3. Start the AppImage.

The AppImage updates itself when the folder containing it is writable. It does not add itself to the application menu; Gear Lever or AppImageLauncher can manage that.

### Install script

The install script downloads the latest release, checks its signature and checksum, installs it under `~/.local/opt/americas-launcher`, and adds **Americas Launcher** to your application menu. It needs no `sudo` and no .NET SDK.

```bash
curl -fsSL https://raw.githubusercontent.com/kgbcupcake/AmericasLauncher-Linux/avalonia-port/scripts/install-linux.sh | bash -s -- --release
```

To uninstall, run `scripts/install-linux.sh --uninstall`. Your settings and runner files are kept. Close the launcher before installing over it.

### Arch Linux: OpenSSL 3

The bundled .NET runtime needs OpenSSL 1.1 or 3. If the launcher exits immediately on Arch Linux, install `openssl-3`:

```bash
sudo pacman -S openssl-3
```

## What you need

| Requirement | Why it is needed |
|---|---|
| Linux x86-64 desktop | The launcher is published for 64-bit Linux. |
| Vulkan-capable graphics driver | Proton uses Vulkan to run D3D12 games. Use a current NVIDIA driver or Mesa driver for AMD/Intel. |
| Unpacked game files | Set the folder containing your own game files and executable. |
| Several GB free disk space | Runner builds and shader caches need space. |
| Internet connection | Needed to download the launcher, runners, Proton builds, and mod files. |

Runner builds use Git, Rust, Clang, LLD, and umu-launcher. The launcher adds Rust's Windows target and cargo-xwin when needed for the first build.

| Tool | Fedora | Debian / Ubuntu | Arch |
|---|---|---|---|
| Git | `sudo dnf install git` | `sudo apt install git` | `sudo pacman -S git` |
| Rust | `sudo dnf install rustup` then `rustup-init` | [Install rustup](https://rustup.rs) | `sudo pacman -S rustup` |
| Clang and LLD | `sudo dnf install clang lld` | `sudo apt install clang lld` | `sudo pacman -S clang lld` |
| umu-launcher | `sudo dnf install umu-launcher` | [umu-launcher](https://github.com/Open-Wine-Components/umu-launcher) | `sudo pacman -S umu-launcher` |

GameMode, gamescope, and lsfg-vk are optional. Building Rust-only mods also needs Rust's Windows GNU target and MinGW-w64. Installing VISE for VISE mods needs `python3`. WebView2 setup for Homestead and the Windows launchers you add needs `cabextract`, 7-Zip, or `bsdtar`. The launcher reports optional tools when a feature needs them.

Opening a custom Windows launcher from Play > Launchers automatically prepares Microsoft WebView2 if it is missing. On Linux, it downloads the Fixed Version runtime into the selected Wine prefix and passes its location to the launcher; on Windows, it runs Microsoft's Evergreen installer silently. The first setup needs internet access (the Linux runtime is about 450 MB); subsequent launches reuse the runtime. Download or installation failures stop the launch and allow another attempt with Open launcher.

## First start

On the very first start, a short welcome setup walks you through these steps.

1. Open **Settings > Linux**. Select a Proton version (or keep **Newest GE-Proton**), then press **Download DXC** if DXC is not installed. Accept Microsoft's license for the Windows build components when prompted.
2. Set the game folder and executable in **Settings > Game**, or use **Find game**. Select the folder containing the unpacked game files, not a Wine prefix created by Lutris, Bottles, or Steam.
3. Open **Play > Runners** and press **Manage runners**. Inspect the runners, tick **Show on Launch** for the ones you want, and press **Save selection**. Their cards appear on **Play > Runners**, where **Install / Update** installs them.

The first game start can take several minutes while shaders are prepared. Later starts reuse the shader cache.

## How to use

1. **Set up your game.** Open **Settings > Game** and select the game folder and executable, or use **Find game**.
2. **Prepare Proton.** Open **Settings > Linux**, choose a Proton version, and install DXC if the launcher check asks for it.
3. **Choose a runner.** On **Play > Runners**, press **Manage runners**. It lists every runner PortWatch knows, with its rank, score, status, testers, and repository. Search or filter by **All**, **On Launch**, or **Supported**, tick **Show on Launch** on the runners you want, and press **Save selection**. To use a repository of your own, press **Add runner** under **More > Manage runners**. Multiplayer launchers are under **Play > MP**.
4. **Install and play.** On **Play > Runners**, a runner's card has **View repository** and **Install / Update** (**Install** on a runner that isn't one of yours yet, which adds it for you); once installed, it shows **Play**. A runner whose repository publishes a Windows release zip or exe, on GitHub or on a Forgejo or Gitea site such as git.gtahub.st, is downloaded ready-made and checked against the SHA-256 its publisher lists; otherwise it is compiled from source. While it installs, **Stop install** on its card or in the runner console stops it. Its **···** menu also has **Settings**, **Update runner**, **Uninstall runner**, and **Remove from Launch page**. Follow progress in the runner console.
5. **Browse mods.** Open **Mods**, select a mod, choose a runner, and review the compatibility reports before installing.
6. **Review sessions and health.** Home shows recent play activity and setup health; use the full checks when an item needs attention.

To start a runner straight from a desktop shortcut or a Steam entry, pass `--launch <runner>` (for example `--launch vodka`). `--console s` or `--console x` picks the Series S or Series X console, and `--profile <name>` starts a saved play profile. The launcher steps aside while the game runs.

## Reference

### Home

Home is a dashboard for the launcher and your recent play activity:

- **Recent sessions** lists recent runs and when they ended.
- **Launcher health** summarizes setup checks, shows items that need attention, and links to all checks.
- **Playtime this month** shows total time, session count, activity, and the last session.
- **Updates needing action** lists detected runner or installed-mod updates and links to those views.

### Play

**Play** has four pages:

- **Games** lists the games you added. Press **Add game** and select the game's `.exe`; its name is read from the game's own files, and you choose the runner that plays it. List a game again to play it with another runner.
- **Runners**: **Your runners** shows the runners you already have; right-click a card to install, update, or remove it. Below them, **Community runners** shows the runners you picked in **Manage runners**, with filters for support, installed, and GPU, search, and a **Refresh** control. **Manage runners** lists every PortWatch runner to inspect (rank, score, status, testers, and repository); tick **Show on Launch** to give a runner a card here. Cards show PortWatch rankings, compatibility reports, tester counts, and FPS when available, and offer **View repository**, **Install / Update** or **Play**, and **Update repository** to point the card at another repository. The **Runner console** at the bottom shows runner output.
- **MP** holds the multiplayer launchers you add; none is built in. **Add MP launcher** works exactly like **Add launcher** below: from the project's official GitHub repository (checked, with its publisher remembered) or a program on this PC. On Linux, a Windows launcher's **···** menu has **Set up PowerShell in Wine** for launchers that run their steps as PowerShell scripts.
- **Launchers** holds the launchers you add; none is built in. **Add launcher** offers two ways:
  - **From a GitHub repository**: paste the launcher's official repository (`owner/name` or its `https://github.com/...` address, copied from the project's own page). The launcher shows its newest release, the file, and the GitHub account that published it, and says whether that account owns the repository. If you accept, it downloads the file and installs it only if it is that repository's own release download and matches the SHA-256 its publisher put out (GitHub's digest of the uploaded file, or a `SHA256SUMS` file uploaded by the same account). A release with neither is refused. The publisher you accepted is remembered: **Update** in the card's **···** menu refuses a release published or uploaded by any other account. A match shows the file is the one they released, not that the program is safe, so only add projects you trust.
  - **A program on this PC**: any launcher, tool or script you already have. Nothing is checked.

  A Windows `.exe` runs through Proton, with WebView2 set up first. **Remove from Launchers** deletes a repository launcher's folder; a program you picked stays where it is. Your own launchers are experimental.

Only one game runs at a time: while it runs, Play is locked and a **Now Playing** bar shows the runner.

### Runner settings

You choose your runners yourself: pick them from PortWatch in **Manage runners** on **Play > Runners**, or add any repository with **Add runner** under **More > Manage runners**. A new runner doesn't need a launcher update first. The launcher itself only offers **VODKA** and **VODKA Linux** (Linux only, under **More > Manage runners > Available to add**). Runners are installed, updated, and played from **Play > Runners**; **Settings** in a runner card's **···** menu opens its settings, which show:

- **Install**, update, uninstall, and **Open folder** beside its GitHub link.
- **Presets:** **Quality**, **Balanced**, and **Performance** cards set several start settings in one click. Change one and the runner becomes **Custom**; **Back to default** resets them.
- **Quick Play** with the console (Series S or Series X), DLC switches, and runner setup.
- **Runtime files** and **Pre-Settings** for the Direct3D, DLSS, FSR, and other files a runner needs, plus VODKA's options and **Performance** window.
- **Game settings** from the runner's own `settings.ini`, and launch options from `options.ini` where the runner has one.

### Profiles, Save, and Backups

**Profiles** (Library) gives each runner separate save and settings folders, for example for a second playthrough or another player. Pick a runner, then choose which profile its next Play and Quick Play use. **Default** keeps the runner's own folder.

**Save** opens detected game save folders, exports and imports saves, and installs save cards to one or more runners after backing up the current saves. **Backups** finds and backs up saves for your runners, with automatic backups and history. The folders and actions depend on the selected runner and detected game data.

### Mods, Installed, and Folders

**Mods** shows the **Portwatch** catalog. Search by mod or creator, sort results, filter by category, compatibility, and install status, and choose a runner. Selecting a mod shows its creator, description, compatibility reports, and available actions. You can open the mod's page, install a supported mod, and add or remove favourites. **Import mod** installs a mod file you already have, such as one downloaded from gta6-mods.fr, or runs a mod's own setup program in the launcher's Wine prefix. The **GTA6 Mods** tab opens gta6-mods.fr in your browser (or searches it for what you typed) and has **Install a mod I downloaded…**: gta6-mods.fr closed its catalog to apps, so its mods can't be listed or downloaded inside the launcher.

Mods installed from a Portwatch release show **Update** when a newer release is out; **Update all** updates every one and keeps your changed settings. A mod that needs VISE asks to install VISE on that runner first. VISE package mods (a `vise.mod.json` in the mod's folder) install as one folder in the runner's `packages` folder and need a VISE with package support (VISE 1.2.0 has it).

**Installed** shows mods detected in runner folders and installs tracked by the launcher, with switches to turn a mod off and on, **Remove**, **Check for updates**, and **Update all**. **Folders** shows each runner's mod directory and provides actions to install a local mod or build supported source projects. The Mods page also has **Run a Windows program** for setup tools that need the launcher's Wine prefix; its output goes to `logs/mod-<name>.log`.

The installer previews files before writing them and avoids replacing existing files. Follow each mod creator's instructions and only install mods you trust.

### GTAHub

GTAHub (More) searches the GTAHub community's repositories. Sort by stars, name, or recent updates, filter originals, forks, and mirrors, and open a repository in your browser.

### Port Status

Port Status shows runner progress, milestones, and recent changes from [Portwatch VI](https://portwatch-vi.xyz/), with GTAHub's race beside it. Follow a build to receive a desktop notification when it reaches another stage. The launcher checks for changes while it is open.

### Manage runners

**More > Manage runners** groups the runners known to the launcher and links to their project pages. (The **Manage runners** button on **Play > Runners** is different: it picks which PortWatch runners get a card there.) The launcher has no built-in runner list: every runner is one you added, from PortWatch's cards or with **Add runner** and a repository of your own. **Available to add** offers VODKA Linux (Linux only); nothing is downloaded until you install it. Removing a runner keeps its downloaded files on disk. The runner catalog on **Play > Runners** is refreshed from PortWatch, so available runner cards and compatibility information can change. Runner projects are maintained independently; review their requirements before installing or running them.

### Runners from older versions

Older versions listed some runners themselves: ReVIctory, VIctory - SandBar, Leila and Darner, plus three Custom Runner slots in Settings. From this version they are gone from the list. On its first start, the launcher moves every one of them you had installed to **Your runners**, with its files and settings, so nothing has to be downloaded again. Leila and Darner keep the copy you downloaded: the launcher copies that exe in and leaves your folder as it is. Darner's own page is gone; Darner starts like any other runner. Runners you had not installed are not added. To add one again, use **Add runner** with its repository, for example `https://github.com/ReTerryDavis/ReVIctory`.

### Settings

Settings has **General**, **Game**, **Graphics**, **Linux**, and **Storage** tabs. They include launcher updates (automatic updates, the **Stable** or **Release candidate** channel, and **Choose a version** to install any released version), Discord activity, ReShade, **Add to Steam**, game folder and executable, Proton management, DXC, recommended settings and launch options, storage, and cache. **ReShade** installs a ReShade you downloaded next to the game and turns it on and off; turn it off before playing online. Linux options include GameMode, gamescope, lsfg-vk frame generation, Wine's Wayland driver, Intel graphics settings, and notifications. NVIDIA and Performance controls are optional.

## Troubleshooting

- **Launcher exits immediately on Arch:** install `openssl-3` as described above.
- **Black screen at game start:** check **Settings > Linux > Download DXC** and the selected runner's required runtime files. If a runner uses an upscaler or frame generation, install its required files or turn that setting off.
- **`no D3D12 device: WARP: Not implemented`:** check Vulkan with `vulkaninfo --summary` and try a current GE-Proton.
- **Game executable not found:** use **Find game** and select the unpacked game folder, not a Wine prefix.
- **Runner fails to install or start:** review the runner console and launcher checks. If needed, try another current Proton version.
- **Need to report a problem:** use the report action on the relevant page and attach the report to an [issue](https://github.com/kgbcupcake/AmericasLauncher-Linux/issues/new/choose). Review it before sharing.

## Where things are stored

| Data | Location |
|---|---|
| Installed app | `~/.local/opt/americas-launcher/` |
| Settings, runners, and logs | `~/.local/share/AmericasLauncher/` |
| Game log | `~/.local/share/AmericasLauncher/logs/game.log` |
| Mod tool logs | `~/.local/share/AmericasLauncher/logs/mod-<name>.log` |
| Wine prefix | `~/.local/share/AmericasLauncher/prefix/` (can be changed in Settings) |

For a portable install from the `.tar.gz`, put an empty `portable.txt` next to the launcher's executable: its data then goes to a `LauncherData` folder beside it. This does not apply to the AppImage.

## Will it work on my PC?

The launcher can install and start a runner, but it cannot guarantee that every runner works on every system. Runners are separate projects, and compatibility depends on their current code as well as your hardware and software.

- **GPU and driver:** D3D12 games run through Vulkan. Use a current NVIDIA driver or Mesa driver for AMD or Intel. Some runners support only particular GPU vendors or generations.
- **Proton:** runner behavior can differ between Proton builds. If a runner fails, try another current GE-Proton from **Settings > Linux**.
- **Runner requirements:** some runners need runtime files for graphics features such as upscaling or frame generation. Install the files they require or disable those options in the runner settings.
- **First-run resources:** initial shader preparation can take several minutes and uses disk space.
- **Upstream changes:** a runner update can affect compatibility even when the launcher itself has not changed.

Community reports in the runner catalog can help compare results, but they are not a guarantee. When reporting a problem, include your distribution, GPU, driver, Proton version, and the launcher report.

## Building from source

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
git clone -b avalonia-port https://github.com/kgbcupcake/AmericasLauncher-Linux.git
cd AmericasLauncher-Linux
scripts/install-linux.sh
```

## License

[GNU GPL v3](LICENSE) (`GPL-3.0-only`), like the original.

## Disclaimer

Americas Launcher is an independent open-source project and has no affiliation with Rockstar Games or Take-Two Interactive. Runner projects, Portwatch VI, Proton, umu-launcher, and cargo-xwin are maintained independently under their own licenses. Pirated or leaked content is not supported.
