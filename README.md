<h1 align="center">☕ <a href="https://buymeacoffee.com/americaslauncher"><b>BUY ME A COFFEE</b></a></h1>
<p align="center"><b>You can buy me a coffee to support and develop Americas Launcher. Remember, the Launcher is free and will always remain free!</b></p>

**English** | [Türkçe](readme/README.tr.md) | [Русский](readme/README.ru.md) | [中文](readme/README.zh.md) | [Español](readme/README.es.md) | [Italiano](readme/README.it.md) | [Polski](readme/README.pl.md) | [Português (BR)](readme/README.pt-BR.md) | [हिन्दी](readme/README.hi.md) | [Українська](readme/README.uk.md) | [Français](readme/README.fr.md)

**Windows Build:** ✅ Working (upstream); this fork's Avalonia version still needs testing on Windows &nbsp;·&nbsp; 

**Linux Build:** 🧪 Testing: native Linux app (this fork, branch [`avalonia-port`](https://github.com/kgbcupcake/AmericasLauncher-Linux/tree/avalonia-port)); see [Linux](#linux) &nbsp;·&nbsp; 

**Mac Build:** ✅ Supported, maintained by [JzM1ckey](https://github.com/JzM1ckey): [AmericasLauncher-MacOS](https://github.com/JzM1ckey/AmericasLauncher-MacOS)

## Contents

- [Features](#features)
- [Linux](#linux)
- [How to Use](#how-to-use)
  - [1. Set up your game](#1-set-up-your-game)
  - [2. Pick a runner](#2-pick-a-runner)
  - [3. Install (download and build) the runner](#3-install-download-and-build-the-runner)
  - [4. Launch the game](#4-launch-the-game)
  - [How the different runners work](#how-the-different-runners-work)
  - [Custom Runners](#custom-runners)
  - [Quick Play on the Home screen](#quick-play-on-the-home-screen)
- [Supported Runners](#supported-runners)
- [Port Status](#port-status)
- [Settings](#settings)
- [Requirements](#requirements)
- [Building the Launcher](#building-the-launcher)
- [Usage](#usage)
- [Adding a Runner](#adding-a-runner)
- [License](#license)
- [Disclaimer](#disclaimer)

# Americas Launcher for Windows & Linux

A modern launcher for **Windows and Linux** that automatically sets up, updates, builds, and launches Xbox Series X|S (GDK) compatibility layers — with live port progress tracking built in. On Linux the runners are built with cargo-xwin and run through Proton, from the same app and the same buttons.

> This is a fork of [isaac-btw/AmericasLauncher](https://github.com/isaac-btw/AmericasLauncher) with a Linux build. The interface was ported from WPF to [Avalonia](https://avaloniaui.net/) so one app runs on both systems; everything that works on Windows is meant to keep working there. Linux details: [Linux](#linux).

> This project is intended **only for games you legally own**, unpacked on your own PC. Americas Launcher does **not** include, download, or distribute games, keys, or console SDK files..

![Americas Launcher - Home](docs/images/home-view.png)

![Americas Launcher - Launch View](docs/images/launch-view.png)

## Features

- **Modern UI:** Clean dark navy & patriot-themed interface with custom window controls and 8 selectable runner cards.
- **One-Click Install / Update:**
  - Windows: automatically checks and installs missing dependencies via `winget` (Git, Visual Studio C++ Build Tools, Rust).
  - Linux: checks Git, rustup, clang and lld (and names the command to install what is missing), adds Rust's Windows target and cargo-xwin by itself, and builds the runners with cargo-xwin (no Visual Studio).
  - Clones and updates each source-based runner with `git`, then compiles it locally. Leila and Darner download a prebuilt exe from their releases instead.
  - Displays the installed commit hash and checks upstream for updates.
- **Integrated Console Output:** Runner build and update output streams directly inside the launcher's log box — no separate CMD or terminal window pops up.
- **Stop Game at any time:** The Launch button turns into **Stop Game** as soon as you click it. It closes the game and any leftover runner process (such as `victory.exe`) still running in the background.
- **Xbox Series X / S selector:** A button in Runner Settings chooses the console per runner (VIctory forks: `--console series-x|series-s`; XCL: `XCL_DEVICE_TYPE`). Shows "N/A" for runners without the option. Every runner starts with it OFF: choose X or S yourself if the runner needs it. Some runners do not work with one of the two: if you get a black screen or a crash, try the other one.
- **Darner page:** **Darner (Old Nvidia-VIctory)** has its own page under **Launch** in the sidebar instead of a runner card. **Install** has two options: **Install last** downloads the newest `darner.exe` from the runner's [releases](https://codefloe.com/TrustNo1/Darner/releases), and **Install old** lists the earlier releases so you can pick one (for example when the newest is broken); both ask for the folder with your game files and exe first; **Check for updates** tells you if there is a newer one; **Play with Framegen** starts it and its output (and an input box) appear in the page's own log. Once you are in the game, press **F1** to open the game's own settings menu.
- **Language:** English, Russian (Русский), Spanish (Español), French (Français), Turkish (Türkçe), Polish (Polski), Portuguese (Português BR) and Simplified Chinese (简体中文). Pick it with the box under the version number in the sidebar. Logs and release notes stay in English.
- **Home:** the launcher opens on Home. **Quick Play** is on the left and the **Release Notes** (open by default, collapsible) are on the right, with a **Planned / Future Updates** list under Quick Play.
- **Log input:** the Launch log and the Nvidia log always have an input box at the bottom to type to the running game.
- **Quick Play (Home):** set a runner up once (its settings open in a pop-up), then use **Check Update / Update**, **Build** and **Play**. The gear has **Change Settings**, **New Setup** and **Delete Setup**.
- **Custom Runners:** **Settings > Custom Runners** lets you add up to three runners of your own (**Custom Runner 1, 2 and 3**): paste a GitHub repository URL (without `.git`) and the launcher clones, builds and launches it like any other runner. The repository must build like a VIctory fork (`cargo build --release`, `target\release\victory.exe`). Rename them on the Launch page with the pencil on the card.
- **Save and Mods (Victory-based runners):** **Save** shows the game's save folder (`%LOCALAPPDATA%\victory\data\<TITLE_ID>\saves`, found automatically) and **Mods** shows `%LOCALAPPDATA%\victory\mods` and what is in it. Both only open the folder; they cannot change it. On Linux `%LOCALAPPDATA%` is the one inside the launcher's Wine prefix.
- **XCL:** XCL runs the game straight from its unpacked folder, so the launcher starts `xcl.exe run "<Game Folder>"` and uses the Game Folder setting (not the Game Executable). XCL never modifies the game folder: its writes go to an overlay. On the first start it prepares the game's shaders in its own window before the game appears; later starts reuse that cache. XCL needs the Windows SDK's DXC and the system XGameRuntime, and works only on unpacked game files you own.
- **GPU selector and recommended settings:** Every runner starts with the GPU setting OFF. Choose **AMD** or **Nvidia** in Runner Settings if you want it. The launcher applies the settings each runner's own project recommends for that card (the same settings for both when the project names no difference, for example ReVIctory has separate AMD and Nvidia settings). **Settings > Recommended Settings** shows them and what they do; your own Launch Options win over them, and they can be switched off.
- **Game output in a log file:** The game's output is written to `%LocalAppData%\AmericasLauncher\logs\game.log` (Linux: `~/.local/share/AmericasLauncher/logs/game.log`) and shown in the log box in batches, so the launcher can never block the game.
- **Find game:** **Settings > Find game** searches your drives for unpacked Xbox Series games (a `MicrosoftGame.config` or `game_scarlett*.exe`) and fills in the Game Folder and Game Executable. Choosing a folder also fills in its exe.
- **Paths, Windows style:** paths are shown the way Windows shows them (on Linux as Wine shows them to the runners: `C:\…` inside the prefix, `Z:\…` for your drives), and either kind can be typed or pasted (`C:\Games\…`, `"quoted"`, `/home/…`, `~/…`).
- **Update notice:** On startup the launcher checks for updates and shows "- New Update available" by the title and a yellow dot next to Settings.
- **Settings & Self-Update Check:** Configure your Game Folder and Game Exe paths, and check GitHub Releases for newer versions of Americas Launcher. An optional **Auto Update** switch installs new versions as soon as the launcher opens, without clicking anything.
- **Live Port Status:** Built-in tracker powered by [Portwatch VI](https://portwatch-vi.xyz/).

The **Nvidia - VIctory** page (under **Launch**):

![Americas Launcher - Nvidia - VIctory page](docs/images/nvidia-view.png)

## Linux

Americas Launcher runs on Linux as a native app. The runners (XCL, the VIctory forks, Darner, Leila, FoxHound) stay Windows programs: the launcher builds them with **cargo-xwin** and starts them through **Proton** with **umu-run**, in its own Wine prefix. You use the same pages and buttons as on Windows.

### Install

The quickest way, no .NET needed (downloads the newest release from this fork and adds **Americas Launcher** to your application menu). This needs a published release: until the first one, install from source below.

```bash
curl -fsSL https://raw.githubusercontent.com/kgbcupcake/AmericasLauncher-Linux/avalonia-port/scripts/install-linux.sh | bash -s -- --release
```

From source (needs the [.NET 8 SDK](https://dotnet.microsoft.com/download)):

```bash
git clone -b avalonia-port https://github.com/kgbcupcake/AmericasLauncher-Linux.git
cd AmericasLauncher
scripts/install-linux.sh
```

Nothing needs `sudo`: the app goes to `~/.local/opt/americas-launcher` and the menu entry to `~/.local/share/applications`. Remove it with `scripts/install-linux.sh --uninstall` (your settings and runners are kept). Close the launcher before installing over it.

### What you need

| Tool | Why | Fedora | Debian / Ubuntu | Arch |
|---|---|---|---|---|
| git | downloads the runners | `sudo dnf install git` | `sudo apt install git` | `sudo pacman -S git` |
| rustup | builds the runners (Rust) | `sudo dnf install rustup && rustup-init` | [rustup.rs](https://rustup.rs) | `sudo pacman -S rustup` |
| clang, lld | compile and link Windows code (cargo-xwin) | `sudo dnf install clang lld` | `sudo apt install clang lld` | `sudo pacman -S clang lld` |
| umu-launcher | starts the runners through Proton | `sudo dnf install umu-launcher` | [umu-launcher](https://github.com/Open-Wine-Components/umu-launcher) | `sudo pacman -S umu-launcher` |

The launcher adds Rust's Windows target (`x86_64-pc-windows-msvc`) and installs cargo-xwin by itself the first time it builds. **Settings > Linux** shows which tools it found.

A Vulkan driver with D3D12 support through vkd3d-proton is needed (recent NVIDIA or Mesa drivers), as Proton needs for any D3D12 game.

### First start

1. Open **Settings > Linux**:
   - **Proton:** *Newest GE-Proton* (downloaded by umu-run when missing) or any Proton on your PC (`compatibilitytools.d`).
   - **Download DXC:** XCL compiles shaders with Microsoft's DXC; this downloads the newest release from Microsoft's GitHub page.
   - Accept **Microsoft's license** for the MSVC CRT and Windows SDK that cargo-xwin downloads to build the runners.
2. Press **Find game** (or pick the Game Folder / Game Executable). Pick the folder with the game's own files (with `MicrosoftGame.config`), not a Wine prefix made by Lutris, Bottles or Steam.
3. **Launch** > pick a runner > **Install / Update** > **Launch Game**, as on Windows.

The first start sets up the launcher's Wine prefix (about ten seconds). With XCL, the first start of a game also prepares its shaders for your GPU before the game appears, which can take 10–20 minutes; later starts reuse that cache.

### How it works

| | Windows | Linux |
|---|---|---|
| Requirements | installed with winget | checked; the install command is shown |
| Building a runner | MSVC (Visual Studio Build Tools) | `cargo xwin build --target x86_64-pc-windows-msvc` |
| Starting a runner | the exe itself | `umu-run` (Proton) in the launcher's Wine prefix |
| `%LOCALAPPDATA%` (saves, mods, caches) | yours | `C:\users\steamuser\AppData\Local` in the prefix |
| Updates | win-x64 zip of a release | linux-x64 `.tar.gz` of a release |

Details that matter when something goes wrong:

- Programs start with Proton's `runinprefix` verb, so their console output (and the log's input box) reaches the launcher. The launcher sets the DLL overrides a normal Proton start would (DXVK, vkd3d-proton, DXVK-NVAPI), so D3D12 comes from vkd3d-proton.
- The Wine prefix is `~/.local/share/AmericasLauncher/prefix` (**Settings > Linux** can move it). XCL's own log is in it: `drive_c/users/steamuser/AppData/Local/XCL/<game>/logs/xcl.log`.
- `xgameruntime.dll` (Gaming Services) does not exist under Wine; XCL uses its own replacement, so in-game dialogs, text entry, invites and streaming are missing.
- On NVIDIA, XCL runs the console's 64-lane shader programs as two 32-lane halves (XCL is developed on AMD), which is slower.

### Linux files

| What | Where |
|---|---|
| App | `~/.local/opt/americas-launcher/` |
| Settings, runner sources, logs | `~/.local/share/AmericasLauncher/` |
| Wine prefix | `~/.local/share/AmericasLauncher/prefix/` |
| DXC | `~/.local/share/AmericasLauncher/dxc/bin/x64/` |
| Menu entry | `~/.local/share/applications/americas-launcher.desktop` |

### Updates

The launcher updates itself from this fork's releases (**Settings > Check for Updates**, or **Auto Update**): it downloads the release's `linux-x64.tar.gz`, checks it against GitHub's SHA-256 checksum, replaces its files and restarts. The `--release` install above does the same the first time.

### Troubleshooting

- **"no D3D12 device: WARP: Not implemented"**: D3D12 did not come from vkd3d-proton. Check that your Vulkan driver works (`vulkaninfo --summary`) and that you use a current GE-Proton or Proton 9+.
- **"Unable to find the specified file"** after updating with the install script: the launcher was open during the install. Close it and start it again.
- **The game folder is a Wine prefix** (has `drive_c`): pick the folder with the game's own files, or use **Find game**.
- **Missing tools**: **Settings > Linux** lists them; **Install / Update** prints the command to install each.

### Tested

Fedora 44 (KDE Plasma, Wayland), NVIDIA RTX 3080 (driver 620), GE-Proton 11-16, umu-launcher 1.4: XCL builds through the launcher and starts with the GPU detected (D3D12 through vkd3d-proton) and prepares the game's shaders. A first frame in-game is not confirmed yet. Other distributions, AMD GPUs, and the Windows build of the Avalonia port still need testing: please report what you find in this fork's issues.

The Linux sections are in English only for now.

## How to Use

This part explains how to use the launcher step by step, for people who have never used it before.

### 1. Set up your game

1. Open **Settings** in the left sidebar.
2. Pick your **Game Folder** (the folder with your unpacked game files) and your **Game Executable** (`Game.exe`).

### 2. Pick a runner

A *runner* is the program that starts your game. Go to **Launch** and click the runner card you want. The card you pick is highlighted and is used by every button on that page.

### 3. Install (download and build) the runner

Click **Install / Update** on the Launch page. The launcher does everything for you:

- It checks for the tools a runner needs (Git, Visual Studio C++ Build Tools and Rust) and installs any that are missing with `winget`. This can take several minutes the first time.
- Most runners are **source projects**: the launcher downloads the source code from GitHub or Codefloe with `git` and then **builds** it on your PC. You can follow every step in the log box at the bottom.
- When it is done, the card shows that the runner is installed, and **Check Update / Update** later gets the newest version.

### 4. Launch the game

Click **Launch Game**. A short notice appears first. Click **Stop Game** (the same button) when you want to close the game. The first time you play, the game builds its shader cache, so the second and third starts are smoother.

### How the different runners work

Most runners follow the steps above. These four work differently:

- **Darner (Old Nvidia-VIctory):** Darner has its own page under **Launch** instead of a normal card.
  - **Install last** downloads the newest `darner.exe` from its [Codefloe releases](https://codefloe.com/TrustNo1/Darner/releases). **Install old** lets you pick an earlier release, for example if the newest one has a problem.
  - Both ask for the folder with your game files first.
  - **Check for updates** tells you if there is a newer version.
  - **Play with Framegen** starts the game. Its output and an input box appear on the page.
  - Once in the game, press **F1** to open the game's own settings menu.
- **FoxHound:** FoxHound runs on its own, as a separate program. It is a sub-page of **Launch**, not a runner card.
  - **Install** downloads the FoxHound zip from its latest release and unpacks it for you.
  - **Open FoxHound** starts `Foxhound.exe`. It has its own settings window.
  - In the game, press **F1** for FoxHound's settings.
- **Leila:** Leila is downloaded as a ready-made `leila.exe`, so nothing is built.
  - Use **Install last** (the newest release) or **Install old** (pick an earlier one) on the Launch tab. You choose the folder where `leila.exe` should go.
  - **Launch** starts `leila.exe` with no extra options. Leila sets up its own game folder and settings.
  - Leila's GPU and Console buttons are turned off and cannot be changed, because Leila does not use them.
- **XCL:** XCL runs the game straight from your unpacked game folder. The game files are never changed. The first start prepares the game's shaders in its own window, so it takes longer; later starts are faster.

### Custom Runners

You can add up to three runners of your own (**Custom Runner 1, 2 and 3**):

1. Open **Settings > Custom Runners**.
2. Paste the GitHub address of the project (without `.git`).
3. The launcher downloads, builds and launches it like any other runner.
4. To give it a name you like, click the pencil on its card on the Launch page.

Your project must build the same way as a VIctory fork: `cargo build --release`, which creates `target\release\victory.exe`. Otherwise the build will fail.

### Quick Play on the Home screen

The **Home** screen opens first and has **Quick Play** on the left.

1. Click the runner's **gear** and set it up once. Its settings open in a pop-up.
2. After that, use the three buttons:
   - **Check Update / Update** gets the newest version of the runner.
   - **Build** builds it again, for example after an update.
   - **Play** starts the game with that runner.
3. The gear also has **Change Settings**, **New Setup** (set the runner up again from scratch) and **Delete Setup** (remove the saved setup).

The **Release Notes** are on the right side of Home, and the **Planned / Future Updates** list is under Quick Play.

## Supported Runners

Runners are configured in [`src/AmericasLauncher/Data/runners.json`](src/AmericasLauncher/Data/runners.json). Click any of the runner cards on the **Launch** screen to switch between them (five built-in runners and three Custom Runner slots). The "Best with" column is the hint shown on each card.

| Runner | Based On | Best with | Repository |
|---|---|---|---|
| **XCL** | Independent Xbox Series compatibility layer | Both | [xcl-dev/xcl](https://github.com/xcl-dev/xcl) |
| **Darner (Old Nvidia-VIctory)** | VIctory fork (Nvidia) | Nvidia | [TrustNo1/Darner](https://codefloe.com/TrustNo1/Darner) (Codefloe) |
| **CGBJ - Victory Based** | VIctory fork | Nvidia | [DoubleGhosty/cool_fox](https://github.com/DoubleGhosty/cool_fox) |
| **ReVIctory** | VIctory fork (AMD RDNA 4) | Both | [ReTerryDavis/ReVIctory](https://github.com/ReTerryDavis/ReVIctory) |
| **Leila** | Independent (prebuilt `leila.exe`, nothing is built) | Unknown | [tshadofr/Leila](https://github.com/tshadofr/Leila) |
| **Custom Runner 1 / 2 / 3** | Your own repository (builds like a VIctory fork) | Unknown | The GitHub URL you enter in **Settings > Custom Runners** |

Runners are third-party projects that the launcher builds from source on your PC. Review a runner's code before you run it. This includes Custom Runners: you choose the repository, so check its code first.

## Port Status

The **Port Status** tab fetches live data directly from **[Portwatch VI](https://portwatch-vi.xyz/)** ([`4lwayz/portwatch-vi`](https://github.com/4lwayz/portwatch-vi)):

- **Overall progress · closest effort to playable:** Shows the leading build, overall percentage score, top-3 average, milestone progress (`Groundwork` → `Exe runs` → `First frame` → `Main menu` → `In the world` → `Playable` → `Complete`), and the four quality tracks (`Story progress`, `Rendering`, `Performance`, `Stability`).
- **What changed:** Displays the latest tracked updates and newly discovered community efforts.

## Settings

![Americas Launcher - Settings](docs/images/settings-view.png)

- **Game Folder & Game Executable:** Select your game directory and `.exe` file once; the launcher remembers them automatically.
- **Storage & Cache:** View how much disk space each installed runner and the VIctory shader/pipeline cache (`%LocalAppData%\victory\cache`) use, and delete any runner or clear the pipeline cache with one click.
- **Linux:** Proton version, Wine prefix, DXC (with a download button), the cargo-xwin license, and which tools were found. Hidden on Windows.
- **In-App Updates:** Click **Check for Updates** to check GitHub Releases. When a new version is available, click **Update Now** to download, extract, and restart into the latest version automatically without visiting GitHub.

## Requirements

**Windows**

- Windows 10/11 (64-bit) with [winget](https://learn.microsoft.com/windows/package-manager/) (App Installer)
- A D3D12 GPU with Shader Model 6.6 and mesh shaders (XCL also needs the Windows SDK's DXC and the system XGameRuntime)
- Several GB of free disk space and an internet connection for the first setup (Visual Studio Build Tools and Rust are large)
- [.NET 8 SDK](https://dotnet.microsoft.com/download) to build the launcher from source, or use a release build

**Linux** (x86-64)

- git, rustup, clang, lld and umu-launcher (see [What you need](#what-you-need))
- A Vulkan GPU driver that runs D3D12 games through vkd3d-proton, with mesh shaders for XCL
- Several GB of free disk space and an internet connection for the first setup (Proton, the MSVC CRT / Windows SDK for cargo-xwin, and Rust)
- [.NET 8 SDK](https://dotnet.microsoft.com/download) to build the launcher from source, or use a release build

## Building the Launcher

The solution `AmericasLauncher.sln` has the app (`src/AmericasLauncher`, Avalonia), its shared code (`src/AmericasLauncher.Core`: runners, builds, launching, the Windows and Linux platforms) and the tests.

```bash
git clone -b avalonia-port https://github.com/kgbcupcake/AmericasLauncher-Linux.git
cd AmericasLauncher/src/AmericasLauncher
dotnet run
```

Tests:

```bash
dotnet test tests/AmericasLauncher.Core.Tests
```

To create a release build:

```bash
dotnet publish src/AmericasLauncher -c Release -r win-x64 --self-contained -o publish     # Windows
dotnet publish src/AmericasLauncher -c Release -r linux-x64 --self-contained -o publish   # Linux
```

A tag like `v2.2.0` makes the release workflow publish both builds (`win-x64.zip` and `linux-x64.tar.gz`) in one GitHub release. The launcher updates from the releases of the repository that built it.

## Usage

1. Open **Settings** from the left sidebar and select your **Game Folder** and **Game Executable** (`Game.exe`).
2. Go to **Launch** and click the runner card you want to use.
3. Click **Install / Update** to install dependencies and build the runner. Watch the integrated log box at the bottom.
4. Click **Launch Game**. A short notice appears first. *(The game collects its shader/pipeline cache while you play, so the second or third time you play it runs better.)* With **XCL**, the first start prepares the game's shaders in XCL's own window before the game appears, and later starts reuse that cache.
5. Click **Stop Game** (the same button) whenever you want to close the game.

Launcher configuration and built runner sources are stored in `%LocalAppData%\AmericasLauncher\` (Linux: `~/.local/share/AmericasLauncher/`).

## Adding a Runner

Add an entry to `src/AmericasLauncher/Data/runners.json`:

```json
{
  "id": "example",
  "name": "Example",
  "gitUrl": "https://github.com/owner/repo.git",
  "dependencies": [
    { "name": "Git", "wingetId": "Git.Git", "check": "command:git" }
  ],
  "buildCommands": [ "cargo build --release" ],
  "exe": "target\\release\\example.exe",
  "launchArgs": "run \"{gameExe}\" --execute",
  "notes": "Optional text shown after a successful setup."
}
```

| Field | Description |
|---|---|
| `gitUrl` | Repository cloned into `%LocalAppData%\AmericasLauncher\sources\<id>` |
| `dependencies` | `winget` packages to install if missing (`command:<exe>` or `vsbuildtools`); Linux checks the `command:` ones |
| `buildCommands` | Commands run with `cmd.exe` inside the source folder. Linux: `cargo [+toolchain] build …` runs as `cargo xwin build … --target x86_64-pc-windows-msvc`, `rustup toolchain install …-msvc` is skipped, anything else runs in `sh` |
| `exe` | Built executable, relative to the source folder (Linux finds cargo-xwin's `target/x86_64-pc-windows-msvc/release/` itself) |
| `recommended` | Optional recommended settings per graphics card (`amd`, `nvidia`, or `both`): `env` list of `name`/`value`/`desc`, plus optional `args` |
| `launchArgs` | Arguments for the executable (`{gameFolder}` and `{gameExe}` are replaced automatically) |

## License

[GNU GPL v3](LICENSE) (`GPL-3.0-only`).

## Disclaimer

Americas Launcher is an independent open-source project and has **no affiliation, association, authorization, endorsement, or connection whatsoever with Grand Theft Auto (GTA), Rockstar Games, or Take-Two Interactive**. It is also not affiliated with the developers of XCL, VIctory, Portwatch VI, Proton, umu-launcher or cargo-xwin — those projects are developed separately under their own licenses. Use of pirated or leaked content is not supported.
