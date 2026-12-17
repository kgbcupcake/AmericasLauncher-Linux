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

<br>

Americas Launcher sets up, builds and starts Xbox Series X|S (GDK) compatibility layers such as Darner and the VIctory forks. This is the Linux version: a native app that builds the runners on Linux and starts them through Proton.

It is a fork of [Americas Launcher](https://github.com/isaac-btw/AmericasLauncher) by isaac-btw. The launcher is free and will always remain free.

> [!IMPORTANT]
> Only for games you legally own, unpacked on your own PC. The launcher does not include, download or distribute games, keys or console SDK files.

<div align="center">

| | Windows | Linux &nbsp;<sub>(this repository)</sub> |
|:-:|:-:|:-:|
| **Status** | ![working](https://img.shields.io/badge/status-working-2ef2c4?style=flat-square) | ![working](https://img.shields.io/badge/status-working-2ef2c4?style=flat-square) |
| **Repository** | [isaac-btw/AmericasLauncher](https://github.com/isaac-btw/AmericasLauncher) | [kgbcupcake/AmericasLauncher-Linux](https://github.com/kgbcupcake/AmericasLauncher-Linux) |

</div>

![Americas Launcher: the Home page](docs/images/home-view.png)

## Contents

<table>
<tr>
<td valign="top" width="25%">

**🚀 Get started**

[Features](#features)<br>
[Install](#install)<br>
[What you need](#what-you-need)<br>
[First start](#first-start)

</td>
<td valign="top" width="25%">

**🧭 The pages**

[Home](#home) · [Launch](#launch)<br>
[Larp Based](#larp-based)<br>
[Darner](#darner) · [FoxHound](#foxhound)<br>
[Save and Mods](#save-and-mods) · [Homestead](#homestead)<br>
[Sessions](#sessions) · [Port Status](#port-status)<br>
[Runners](#runners) · [Settings](#settings)

</td>
<td valign="top" width="25%">

**📖 Reference**

[Shortcuts and terminal](#start-from-a-shortcut-or-a-terminal)<br>
[Supported runners](#supported-runners)<br>
[Will it work on my PC?](#will-it-work-on-my-pc)<br>
[Where things are](#where-things-are)<br>
[Troubleshooting](#troubleshooting)

</td>
<td valign="top" width="25%">

**💜 Project**

[Status](#status)<br>
[Support](#support)<br>
[License](#license)<br>
[Disclaimer](#disclaimer)

</td>
</tr>
</table>

## Features

- **Native Linux app:** the interface was ported from WPF (Windows only) to [Avalonia](https://avaloniaui.net/), with the same pages and buttons.
- **AppImage:** one file that runs without installing and updates itself.
- **One-click install and update of runners:** the launcher downloads each runner's source with git and builds it with [cargo-xwin](https://github.com/rust-cross/cargo-xwin), without Visual Studio. Darner, Leila and FoxHound are downloaded ready-made.
- **Runners start through Proton:** with [umu-launcher](https://github.com/Open-Wine-Components/umu-launcher), in the launcher's own Wine prefix. D3D12 comes from vkd3d-proton.
- **Quick Play:** set a runner up once, then update, build and play from the Home page.
- **Larp Based:** VODKA, Vodka-RDNA, Gimzzy, MiniXS, VIctory - Bogdy, LarpCity and Original CNF, installed from their releases and started through Proton.
- **Mods:** one-click installers with update checks, the [Portwatch](https://portwatch-vi.xyz/mods/) mod catalog with install and remove, and, on every runner, **Install local mod** and **Build from source** for mods you have.
- **Homestead** on Linux: the launcher downloads it from its creator and sets up what its Windows setup needs under Proton.
- **Profiles:** a runner with its start tools, its Darner build and its Game Settings, started with one button or from a shortcut.
- **Darner builds:** keep several builds, switch between them, roll back, and compare how each one ran.
- **Shader preload in the background:** a new Darner build is preloaded without starting the game, with a progress bar and a notification when it is done.
- **Checks before a start:** the launcher looks at Proton, the graphics driver, DXC, memory and disk space, and can fix some problems itself.
- **Save report:** one file with the last run, the checks, your system and the log, to attach to a bug report.
- **Session stats:** every run is recorded, with the frame rate when MangoHud is on. A Darner build that runs noticeably slower than the one before is pointed out, with a button to go back.
- **Proton manager:** download a GE-Proton release or delete one from inside the launcher. A profile keeps the Proton it was saved with.
- **Notifications:** a desktop notification when a port you follow reaches another stage, or an installed runner has new commits.
- **Intel preset:** more room for Mesa's shader cache, and the game on the Intel card when the PC has a second one.
- **NVIDIA card in Settings:** the game on the NVIDIA card when the PC has a second one, the driver's Smooth Motion (RTX 40 series and newer), the newest DLSS, and variable refresh off. All are off until you turn them on.
- **Performance card in Settings:** an optional frame rate limit, performance cores only, low input delay, and Wine's Wayland driver. All are off until you turn them on, and a play profile keeps them.
- **MangoHud, GameMode and gamescope:** three switches start every runner with these tools.
- **Find game:** searches your drives for unpacked Xbox Series games and fills in the game folder and exe.
- **Port Status:** live progress of the ports, from [Portwatch VI](https://portwatch-vi.xyz/).
- **Custom Runners:** three slots for your own runner repositories.
- **Eight languages:** English, Russian, Spanish, French, Turkish, Polish, Portuguese and Simplified Chinese.

## Install

There are three ways. Pick one.

| Way | For whom |
|---|---|
| [AppImage](#appimage) | One file. Nothing is installed. |
| [Install script](#install-script) | Adds the launcher to your application menu. |
| [From source](#from-source) | You want to build it yourself. |

### AppImage

1. Download `AmericasLauncher-<version>-x86_64.AppImage` from the [newest release](https://github.com/kgbcupcake/AmericasLauncher-Linux/releases/latest).
2. Make it executable: `chmod +x AmericasLauncher-*-x86_64.AppImage`, or tick the box in your file manager's Properties.
3. Start it.

- It updates itself in place, as long as the folder it lies in can be written to.
- It does not add itself to the application menu. A tool such as Gear Lever or AppImageLauncher does that.
- It checks for OpenSSL 3 and ICU before it starts, and names the package to install when one is missing.
- It was tried on Ubuntu 22.04 and 24.04, Debian 12, Fedora, Arch and openSUSE Tumbleweed.

### Install script

```bash
curl -fsSL https://raw.githubusercontent.com/kgbcupcake/AmericasLauncher-Linux/avalonia-port/scripts/install-linux.sh | bash -s -- --release
```

This downloads the newest release, checks it against GitHub's checksum, installs it to `~/.local/opt/americas-launcher` and adds **Americas Launcher** to your application menu. No `sudo` and no .NET needed. After that the launcher updates itself (**Settings > Check for Updates**).

### Arch: install openssl-3

The launcher brings .NET along, which uses the system's OpenSSL (1.1 or 3) and ICU. Desktop installs of Ubuntu, Debian, Fedora and openSUSE have both. **Arch and its relatives ship OpenSSL 4**, which .NET cannot use (tried with .NET 8 and 10), so the launcher ends at once with nothing on screen. Install `openssl-3` beside it:

```bash
sudo pacman -S openssl-3
```

This applies to the AppImage and the install script alike.

### From source

Needs the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
git clone -b avalonia-port https://github.com/kgbcupcake/AmericasLauncher-Linux.git
cd AmericasLauncher-Linux
scripts/install-linux.sh
```

Uninstall with `scripts/install-linux.sh --uninstall` (your settings and runners are kept). Close the launcher before installing over it.

## What you need

| Tool | Why | Fedora | Debian / Ubuntu | Arch |
|---|---|---|---|---|
| git | downloads the runners | `sudo dnf install git` | `sudo apt install git` | `sudo pacman -S git` |
| rustup | builds the runners | `sudo dnf install rustup && rustup-init` | [rustup.rs](https://rustup.rs) | `sudo pacman -S rustup` |
| clang, lld | compile and link Windows code | `sudo dnf install clang lld` | `sudo apt install clang lld` | `sudo pacman -S clang lld` |
| umu-launcher | starts the runners through Proton | `sudo dnf install umu-launcher` | [umu-launcher](https://github.com/Open-Wine-Components/umu-launcher) | `sudo pacman -S umu-launcher` |

The launcher adds Rust's Windows target and cargo-xwin by itself the first time it builds.

You also need a Vulkan driver that runs D3D12 games through Proton (current NVIDIA or Mesa drivers), and several GB of free disk space.

MangoHud, GameMode and gamescope are optional. So are these, for some mod features:

| Tool | For | Fedora | Debian / Ubuntu | Arch |
|---|---|---|---|---|
| Rust's Windows GNU target, MinGW-w64 | **Build from source** (mods published only as Rust code) | `rustup target add x86_64-pc-windows-gnu` and `sudo dnf install mingw64-gcc` | `rustup target add x86_64-pc-windows-gnu` and `sudo apt install gcc-mingw-w64-x86-64` | `rustup target add x86_64-pc-windows-gnu` and `sudo pacman -S mingw-w64-gcc` |
| cabextract (or 7z) | Homestead's WebView2 | `sudo dnf install cabextract` | `sudo apt install cabextract` | `sudo pacman -S cabextract` |

The launcher says which one is missing when you need it.

## First start

1. **Settings > Linux:** keep *Newest GE-Proton* or pick a Proton, press **Download DXC**, and accept Microsoft's license (cargo-xwin downloads the MSVC CRT and Windows SDK to build the runners).
2. **Settings > Find game**, or pick the game folder yourself: the folder with the game's own files (`MicrosoftGame.config`), not a Wine prefix made by Lutris, Bottles or Steam.
3. **Launch:** pick a runner, then **Install / Update** and **Launch Game**.

The first start sets up the Wine prefix (about ten seconds). The first start of a game with a runner prepares its shaders for your GPU, which can take several minutes; later starts reuse that cache.

## The pages

### Home

![The Home page: Quick Play, recommended runners, planned updates and profiles](docs/images/home-view.png)

The launcher opens on Home.

**Quick Play** starts one runner without going through the Launch page.

1. Press **Start setup** and set the runner up once. Its settings open in a pop-up.
2. After that, use the three buttons:
   - **Check Update** gets the newest version of the runner.
   - **Build** builds it again, for example after an update.
   - **Play** starts the game with that runner.

The gear also has **Change Settings**, **New Setup** and **Delete Setup**.

**Profiles** keep a runner with its start tools (MangoHud, GameMode, gamescope) and, for Darner, the build and its Game Settings.

1. Set everything up the way you want to play.
2. Press **Save the current setup as a profile** and give it a name.
3. **Play** on a profile puts all of it in place and starts the game. **Update**, **Rename** and **Delete** are next to it.

**Recommended Runners for now** lists the runners to use on NVIDIA and on AMD cards; click one to open its page. **Planned / Future Updates** is next to it. **Release Notes** have their own page in the sidebar, under Home.

### Launch

![The Launch page: runner cards, Runner Status and Settings, and the log](docs/images/launch-view.png)

A *runner* is the program that starts your game. Click a runner card to choose it. Every button on the page uses the chosen runner.

- **Install / Update** downloads the runner's source and builds it on your PC. The log box at the bottom shows every step. Leila has **Install last** and **Install old** instead, because it is downloaded ready-made.
- **Launch Game** starts the game. The same button turns into **Stop Game**, which closes the game and any runner process left behind.
- **GPU** and the **Xbox Series X / S** button are set per runner. Both start OFF. If you get a black screen or a crash, try the other console.
- **Checks** shows what the launcher looks at before a runner starts: umu-launcher, Proton, the Vulkan graphics driver, Direct3D 12 (vkd3d-proton), d3dcompiler_47, the DXC shader compiler, graphics memory, disk space and whether another runner is still open. Where the launcher can fix a problem, the check has a button for it (**Download DXC**, **Install it**, **Stop it**). If a start has a problem, the launcher tells you and asks whether to start anyway.
- **Save report** writes a text file with the last run, the checks, your system and the end of the log, and opens the folder it is in. Your home folder is written as `~` in the file, so your user name is not in it.
- The box under the log sends what you type to the running game.

**Session stats:** every run is written down: the runner, the build, how long it ran and how it ended. With MangoHud turned on, the frame rate is recorded too, and the log ends with a line like "Session: 42 min. Average 87 fps, 1% low 61 fps."

### Larp Based

The Larp Based page holds the runners that come as release builds: VODKA, Vodka-RDNA, Gimzzy, MiniXS, VIctory - Bogdy, LarpCity (Community) and Original CNF. The runners are listed on the left; click one to open it on the right. Stars put your favourites on top, and you can look at other runners while a game runs.

- **Install** downloads the runner's release and checks it. VIctory - Bogdy's zip parts are joined and checked against its release's SHA-256 list; nothing is built.
- **Play** starts it through Proton. VIctory - Bogdy starts through its own `linux/play.sh` (needs `umu-run`).
- **VODKA:** **Pre-Settings** for AMD or NVIDIA downloads the missing runtime files and turns the right options on; **Performance** has VODKA's video memory, pipeline and processor options with profiles; **Runtime** installs DLSS, FSR, XeSS and Direct3D 12 beside it.
- **Game Settings** shows the picture and launch options the runner keeps in its own files.

### Darner

Darner (formerly Nvidia - VIctory) has its own page under **Launch**. It is best with NVIDIA cards.

**1. Get the runner**

- **Install last** downloads the newest darner.exe from the [Darner releases](https://codefloe.com/TrustNo1/Darner/releases). **Install old** lists the earlier releases, for when the newest one has a problem.
- **Check for updates** tells you if there is a newer one.
- **Add a build from a file** keeps a darner.exe you built or downloaded yourself.

**Builds**

Every darner.exe you install or add is kept under its own name, and so is every `darner-NAME.exe` in the game folder.

- **Build in use** lists them. Choosing one puts it in the game folder as darner.exe.
- **Roll back** returns to the build you used before.
- **Manage builds** shows each build with its notes. There you can rename or delete a build, preload it, or record a preload you ran outside the launcher with **Mark as preloaded**.
- **Compare builds** shows each build's sessions, time played, average fps, 1% low and the runs that ended with an error, so you can see which build runs better. Runs shorter than 2 minutes and runs that preloaded are left out of the frame rates. The frame rates need MangoHud turned on.

**2. Game Settings**

The same settings as the game's F1 menu: upscaling, frame generation, frame limit, console, resolution and more. They are saved to darner-settings.txt and apply at the next start. Run the game once first, because that creates the settings file.

If you changed the settings and start the game without saving, the launcher asks whether to save them first.

**Shader preload**

A build you install or add is preloaded right away, without starting the game, so it is ready when you play.

- The progress card shows the step (1 to 3), a progress bar, the time left, which build is being preloaded and how many are waiting. A desktop notification says when it is done.
- Starting the game is off while a preload runs. **Stop** ends it, and what it made is kept.
- **Preload** in **Manage builds** preloads any build that is not preloaded yet.
- To turn the automatic preload off, switch off **Preload new builds in the background** under Game Settings.
- The launcher asks before you switch to or start a build that was not preloaded on this PC.

On NVIDIA, runners start with the driver's shader cache in its own folder with room for about 4 GB, so what a preload compiled is still there at the next start.

The page has its own **Checks** and **Save report** buttons, and its own log with an input box.

### FoxHound

FoxHound runs on its own, as a separate program. It also has its own page under **Launch**.

- **Install last** downloads the FoxHound zip from its newest release and unpacks it. **Install old** picks an earlier one.
- Under **Settings** on the page, set the game exe and, for DLSS, the Streamline folder.
- **Open FoxHound** starts it. It has its own settings window. In the game, press F1 for its settings.

### Save and Mods

![The Mods page: a card for each mod with Install, Update, GitHub and Delete](docs/images/mods-view.png)

**Save** shows the game's save folder, which the launcher finds for you, with **Open save folder**.

**Mods** has a card for each mod the launcher installs for you (Kerosene, Menyoo DX12, World Smith Trainer VI, SumoNoir Achievements, Custom Radio, Truekeys, VarIable Weather Everywhere, SixM, Modmee Character Editor and [Homestead](#homestead)). Each card has **Install**, **Update**, **GitHub** and **Delete**, asks which runner, and says which runners it is installed for. **Check for updates** at the top reads the newest release of every mod, and **Update all** updates the ones that are behind.

**Browse Portwatch mods** opens the catalog of mods [Portwatch](https://portwatch-vi.xyz/mods/) lists, with search, categories and compatibility reports per runner.

- **Install…** downloads the mod's release from its creator's GitHub page, checks it against the SHA-256 GitHub lists, and shows exactly which files it adds before anything is written. Existing files are never replaced. A mod whose creator publishes only pre-releases gets the newest one, marked as such.
- **Installed** shows on every mod you have, however it got there: the page looks in each runner's mods, plugins and scripts folders. **Remove** deletes the files of that install (a file you changed since is kept).
- **Install from file** installs a `.zip`, `.dll`, `.asi` or `.luau` you downloaded yourself, for mods the launcher cannot download.
- **Build from source** builds a mod that is published only as Rust source code, on your PC (see [What you need](#what-you-need)).

**Mods folders** has a card for each runner, with its mods folder and what is in it.

- **Install local mod** adds a mod file you have: a `.dll` goes to the mods folder, an `.asi` to where its loader reads it, and a zip keeps its `mods`, `plugins` and `scripts` folders. Loader files such as `dinput8.dll` or `dxgi.dll` need the creator's own setup, and a zip with its own setup program is named as such.
- **Build from source ▾** builds a mod from a source zip or folder you have. Only plain Rust libraries are built (no build script, no dependencies), so nothing from the project runs on your PC while it builds. Your folder is copied first and never written to.

Both show the exact files before anything is written, and never replace an existing file.

### Homestead

[Homestead](https://git.gtahub.st/seven/homestead) by svnvs (buy, furnish and sell homes in free roam) has its own card on the Mods page. It installs itself with its own Windows setup, which does not run under Proton as it is, so the launcher prepares the prefix for it:

1. **Install** asks which runner, downloads Homestead from its creator's releases (the launcher never ships it), checks it against the release's SHA-256 and unpacks it.
2. The first time, it adds Microsoft's WebView2 runtime to the Wine prefix (about 450 MB), which the setup needs for its window.
3. It writes the launcher settings Vodka's own launcher would (game, saves, native mods on), which the setup reads.
4. It gives the game a path without links: a copy of the game folder on the prefix's `C:` drive made of hard links, so it takes no extra space.
5. It opens Homestead's setup. Pick **Vodka**; if it is not listed, choose **Browse for a game** and paste the folder the launcher copied for you. Then **Install Homestead**.

After that, start VODKA from the launcher as usual: it starts the game from the `C:` copy, the path Homestead checks. In free roam, pause and choose **Homestead** below Settings, or press **H**. **Open setup** on the card updates or removes it.

- On Linux it works with **VODKA** and **Vodka-RDNA**.
- The game must be on the same drive as `~/.local/share` (where the launcher keeps its Wine prefix): hard links cannot cross drives, and Homestead's setup refuses a game whose path goes through a link.
- Homestead is a release candidate. Back up your saves first.

### Sessions

Every run started from the launcher, newest on top: when it started, the runner, the Darner build, the profile, how long it ran, the average frame rate and 1% low (with MangoHud on), and how it ended.

When the Darner build in use is at least 10% under the build measured before it, in its average frame rate or its 1% low, a warning on top of the page says so. **Go back to …** puts the faster build in use again; the slower one stays kept. Only runs with MangoHud that lasted two minutes or more and did not preload are counted. Other Game Settings or another place in the game change the frame rate too, so read it as a hint.

### Port Status

Live data from [Portwatch VI](https://portwatch-vi.xyz/): the leading build, its overall progress and milestones, and what changed lately. **Refresh** loads it again and **Report a test** opens the page for sending in your own result.

**Follow** on a build's card follows it: a desktop notification says so when the build reaches another stage (for example from *First frame* to *Main menu*). The launcher looks every 30 minutes while it is open.

### Runners

A list of all runners. Click one to open its repository in your browser.

### Settings

![The Settings page: the NVIDIA and Performance switches](docs/images/settings-view.png)

| Section | What is in it |
|---|---|
| Updates | **Check for Updates**, **Update Now** and **Auto Update**, which installs a new version as soon as the launcher opens. |
| Game | **Find game**, **Select Game Folder** and **Select Game Exe**. Paths can be typed or pasted as Windows (`Z:\…`) or Linux (`/home/…`) paths. |
| Linux | The Proton version and **Manage Proton**, the Wine prefix, **Download DXC**, Microsoft's license for cargo-xwin, the tools that were found, **START THE GAME WITH**, **INTEL GRAPHICS** and **NOTIFICATIONS**. |
| Custom Runners | Three slots. Enter a GitHub repository URL without `.git`. It must build like a VIctory fork. |
| Recommended Settings & Launch Options | What each runner's project recommends for your GPU, plus your own extra arguments and environment variables. Yours win. |
| Storage & Cache | The size of each installed runner and of the shader cache, with buttons to delete them. **Cool Start (Reset)** resets everything. |

**START THE GAME WITH** has three switches, with a box for gamescope's own options:

- **MangoHud:** an overlay with the frame rate, frame times and the load of the processor and graphics card.
- **GameMode:** asks the system for its performance settings while the game runs.
- **gamescope:** runs the game in its own display session.

They are saved as soon as you switch them and apply to every runner at its next start. A tool that is not installed is left out, and the log says so.

**Manage Proton** lists the Proton builds on this PC and the newest GE-Proton releases. **Install** downloads a release, checks it against the checksum its release lists, and unpacks it to `~/.local/share/Steam/compatibilitytools.d`, where Steam and umu-run keep theirs. **Delete** removes a build from that folder; Steam's own Proton builds are left alone. A profile keeps the Proton that was chosen when it was saved (press **Update** on an older profile to give it one).

**INTEL GRAPHICS** has one switch, the Intel preset. It gives Mesa's shader cache its own folder and 10 GB instead of 1 GB (`MESA_SHADER_CACHE_DIR`, `MESA_SHADER_CACHE_MAX_SIZE`). On a PC with an Intel card and another one, it also shows the game the Intel card only (`VKD3D_FILTER_DEVICE_NAME`, `DXVK_FILTER_DEVICE_NAME`). Your own values for these variables win.

Settings also has an **NVIDIA** card and a **Performance** card above the Linux one. Every switch in them is off until you turn it on, applies at the next start of the game, and is kept by a play profile. Your own environment variables and a runner's Launch Options win over all of them.

| Card | Switch | What it sets |
|---|---|---|
| NVIDIA | Run on the NVIDIA card | On a PC with a second graphics card: `__NV_PRIME_RENDER_OFFLOAD`, `__VK_LAYER_NV_optimus`, `__GLX_VENDOR_LIBRARY_NAME`, and the device filters of vkd3d-proton and DXVK. Left out while the Intel preset is on. |
| NVIDIA | Smooth Motion | `NVPRESENT_ENABLE_SMOOTH_MOTION`: the driver adds a frame between every two (RTX 40 series and newer). |
| NVIDIA | Newest DLSS | `PROTON_DLSS_UPGRADE`, for a runner that uses DLSS. |
| NVIDIA | Variable refresh off | `__GL_VRR_ALLOWED=0`, `__GL_GSYNC_ALLOWED=0`. X11 desktops; on Wayland the desktop decides. |
| Performance | Frame rate limit | `VKD3D_FRAME_RATE`, `DXVK_FRAME_RATE`: a number from 10 to 1000. |
| Performance | Frame generation (lsfg-vk) | `LSFGVK_ENV=1`, `LSFGVK_MULTIPLIER` (2 to 4) and, for the lighter model, `LSFGVK_PERFORMANCE_MODE`. Works on any graphics card; needs [lsfg-vk](https://lsfg-vk.dev) installed and Lossless Scaling from Steam. It turns vertical sync on. **Install lsfg-vk** under the switch downloads the newest release from builds.lsfg-vk.dev into `~/.local` (no sudo), and the same button removes it again. |
| Performance | Performance cores only | Starts the game with `taskset` on the fast cores of a processor that has slow ones too. |
| Performance | Low input delay | `VKD3D_SWAPCHAIN_LATENCY_FRAMES=1`. |
| Performance | Wine's Wayland driver | `PROTON_ENABLE_WAYLAND`. Experimental; not used inside gamescope. |

**NOTIFICATIONS** has two switches: one for the ports you follow on the Port Status page, one for installed runners that have new commits. They need `notify-send` (package `libnotify`), and the launcher has to be open.

The language box is at the bottom of the sidebar.

## Start from a shortcut or a terminal

| Command | What it starts |
|---|---|
| `AmericasLauncher --launch` | The runner chosen on the Launch page |
| `AmericasLauncher --launch darner` | Darner |
| `AmericasLauncher --launch ID` | Any other runner, by its id |
| `AmericasLauncher --profile "Name"` | A profile |

The launcher's entry in the application menu has the first two as right-click actions.

## Supported runners

| Runner | What it is | Source |
|---|---|---|
| Darner (Old Nvidia-VIctory) | VIctory fork for NVIDIA, downloaded ready-made | [TrustNo1/Darner](https://codefloe.com/TrustNo1/Darner) |
| ReVIctory | VIctory fork | [ReTerryDavis/ReVIctory](https://github.com/ReTerryDavis/ReVIctory) |
| VIctory - SandBar | VIctory fork | [SandBar-developer/VIctory-SandBar](https://github.com/SandBar-developer/VIctory-SandBar) |
| Leila | Independent, downloaded ready-made | [tshadofr/Leila](https://github.com/tshadofr/Leila) |
| FoxHound | Standalone program, downloaded ready-made | Its own page under Launch |
| Original CNF, Larpcity (Community) | Release builds, installed from the Larp Based page | [CNF-Larp](https://git.gtahub.st/recklessfish/CNF-Larp), [larpcity/larp](https://git.larpcity.xyz/larpcity/larp) |
| VODKA | Release build, installed from the Larp Based page, NVIDIA RTX only | [skuza-oss/vodka](https://github.com/skuza-oss/vodka) |
| Vodka-RDNA | VODKA for AMD Radeon (RDNA 2 and 3), installed from the Larp Based page | [VGLALALA/vodka-rdna](https://github.com/VGLALALA/vodka-rdna) |
| Gimzzy | Larp build with its own fixes, installed from the Larp Based page | [gimzzy/GimzzyLarp](https://git.gtahub.st/gimzzy/GimzzyLarp) |
| VIctory - Bogdy | Ready-made package, installed from the Larp Based page | [ByBogdy/victory-bogdy](https://git.gtahub.st/ByBogdy/victory-bogdy) |
| MiniXS | Single exe, installed from the Larp Based page | [Androtim/MiniXS](https://github.com/Androtim/MiniXS) |
| Custom Runner 1 / 2 / 3 | Your own repository | The URL you enter in Settings |

Runners are other people's projects, and most are built from source on your PC. Review a runner's code before you run it.

XCL and CGBJ were removed in v2.2.6: their source repositories are no longer public, so they could not be downloaded or updated any more.

## Will it work on my PC?

Not every runner works on every PC. The runners are Windows programs: the launcher starts them through Proton (with `umu-launcher`), so it can install and start them the same way everywhere, but whether a runner then works depends on your PC. The launcher cannot promise that.

What decides it:

- **Your graphics card and driver.** The runners need a D3D12 game to run through Vulkan: a current NVIDIA driver, or a current Mesa driver for AMD and Intel, with Vulkan 1.3. A runner can be written for one vendor only (see the table).
- **Proton.** A different Proton build can behave differently. If a runner fails, try another current GE-Proton in **Settings > Linux**.
- **The runner's own files and settings.** For example, a runner set to an upscaler (DLSS, FSR, XeSS) or frame generation whose files are not installed can show a black screen. On the Larp Based page, **Runtime** installs these files, and the launcher warns before VODKA starts in that state.
- **Memory.** The first start compiles the shaders and needs a lot of RAM and disk space.
- **New releases.** The runners are other people's projects, updated often and written for Windows. A new release can stop working on Linux without the launcher changing.

What each runner says it needs (from its own page). "Linux reports" is for you: nobody has confirmed these on other PCs yet.

| Runner | GPU, by its own documentation | Linux reports |
|---|---|---|
| VODKA | NVIDIA GeForce RTX only; AMD and Intel are not supported | Wanted |
| Vodka-RDNA | AMD Radeon, RDNA 2 and 3 | Wanted |
| Gimzzy, VIctory - Bogdy | See their pages | Wanted |
| MiniXS | NVIDIA and AMD | Wanted |
| Larpcity (Community) | NVIDIA and AMD builds (the launcher installs the NVIDIA build) | Wanted |
| Original CNF | See its page | Wanted |
| Darner | NVIDIA | Wanted |
| VIctory forks (ReVIctory, SandBar), Leila | See their pages | Wanted |

If it does not work for you, press **Save report** (on the Larp Based, Launch or Darner page) and attach the file to an issue. It lists your system with the graphics card and driver, the runner and its version, which settings are not at their defaults, which runtime files are there, and the end of the runner's log. Your user name and home folder are left out (shown as `~`), but read it before you share it.

## Where things are

| What | Where |
|---|---|
| App | `~/.local/opt/americas-launcher/` |
| Settings, runners, logs | `~/.local/share/AmericasLauncher/` |
| Game log | `~/.local/share/AmericasLauncher/logs/game.log` |
| Wine prefix | `~/.local/share/AmericasLauncher/prefix/` |
| Mod setup logs | `~/.local/share/AmericasLauncher/logs/mod-<name>.log` |
| Mods installed by the launcher | `~/.local/share/AmericasLauncher/portwatch-installs.json` |
| Homestead's download, WebView2, the game's copy on C: | In the Wine prefix: `drive_c/users/steamuser/Downloads/Homestead`, `drive_c/AmericasLauncher/WebView2`, `drive_c/Games` |

## Troubleshooting

Start with **Checks** on the Launch or Darner page: it names what is missing and can fix some of it. For a bug report, press **Save report** and attach the file.

- **The launcher ends at once with nothing on screen (Arch):** install `openssl-3`. See [Arch: install openssl-3](#arch-install-openssl-3).
- **Black screen when the game starts:** the runner can't find DXC, which it needs to build the shader that shows the picture. Press **Settings > Linux > Download DXC** (the warning there shows when it is missing).
- **Black screen with VODKA or another Larp Based runner:** the game's settings may ask for DLSS, FSR or XeSS (or frame generation) while its files are not installed. Open the runner on the Larp Based page, press **Runtime** and install what your card uses, or set Upscaler and Frame generation to Off under Game settings. If it stays black, press **Save report** and send it with a note of when the screen goes black.
- **Low frame rate:** known, being worked on. The first start of a game is also slow while the runner prepares its shaders; later starts reuse that cache.
- **"no D3D12 device: WARP: Not implemented":** D3D12 is not coming from vkd3d-proton. Check your Vulkan driver (`vulkaninfo --summary`) and use a current GE-Proton.
- **"Unable to find the specified file":** the launcher was open while it was reinstalled. Close it and start it again.
- **The game exe is not found:** the game folder is probably a Wine prefix (it has `drive_c`). Use **Find game**.
- **The game compiles its shaders again at a start (NVIDIA):** Wine's helper programs `explorer.exe` and `xalia.exe` (the launcher no longer starts xalia) each take one of the driver's shader cache files, so the game can get a different one than last time. **Checks > Shader cache of Wine's helper programs > Add the profile** switches the cache off for those two. By hand, add this to `~/.nv/nvidia-application-profiles-rc` (merge it with what is there):

  ```json
  {
    "rules": [
      { "pattern": { "feature": "commname", "matches": "explorer.exe" }, "profile": "no-shader-cache-for-wine-helpers" },
      { "pattern": { "feature": "cmdline", "matches": "explorer.exe" }, "profile": "no-shader-cache-for-wine-helpers" },
      { "pattern": { "feature": "commname", "matches": "xalia.exe" }, "profile": "no-shader-cache-for-wine-helpers" },
      { "pattern": { "feature": "cmdline", "matches": "xalia.exe" }, "profile": "no-shader-cache-for-wine-helpers" }
    ],
    "profiles": [
      { "name": "no-shader-cache-for-wine-helpers", "settings": [ { "key": "GLShaderDiskCache", "value": false } ] }
    ]
  }
  ```
- **Homestead's menu does nothing:** Homestead opens only while the game has the focus. Click once inside the game window, then pause and choose it again. Its log is `homestead.log` in `drive_c/users/steamuser/AppData/Local/Homestead/Player`.
- **Homestead's setup says "Choose a folder without links":** the game is on another drive than the launcher's Wine prefix, so it cannot get a path without links. Move the game to the same drive as `~/.local/share`, or wait for Homestead to support Wine's drives.
- **A mod's menu ignores the mouse or the pad:** the launcher starts games without Proton's xalia helper, which took the focus from the game. If you set `PROTON_USE_XALIA` yourself, remove it.
- **Missing tools:** **Settings > Linux** lists them, and **Install / Update** prints the command to install each.

## Status

Tested on Fedora 44 (KDE Plasma), NVIDIA RTX 3080, GE-Proton 11-16: the launcher installs, builds the runners, and starts a game that loads and plays into Chapter 1. The frame rate is still low; that is being worked on. **AMD GPUs are not tested**: I don't have an AMD card, so I can't check them myself. If you have one, a report saying whether it works helps a lot. Other distributions are untested too: please report what you find in this fork's [issues](https://github.com/kgbcupcake/AmericasLauncher-Linux/issues/new/choose). The bug report form asks for your distribution, GPU, driver, Proton version and logs.

## Support

The launcher is free and will always remain free. If you want to say thanks, the sidebar has a button for each:

- **Support the Linux port** (this fork: the Linux and Proton support, the Avalonia version and the new design): [ko-fi.com/marie25710](https://ko-fi.com/marie25710)
- **Support the original** (Americas Launcher by isaac-btw, which this fork is built on): [buymeacoffee.com/americaslauncher](https://buymeacoffee.com/americaslauncher)

## License

[GNU GPL v3](LICENSE) (`GPL-3.0-only`), like the original.

## Disclaimer

Americas Launcher is an independent open-source project and has **no affiliation, association, authorization, endorsement, or connection whatsoever with Grand Theft Auto (GTA), Rockstar Games, or Take-Two Interactive**. It is also not affiliated with the developers of XCL, VIctory, Portwatch VI, Proton, umu-launcher or cargo-xwin — those projects are developed separately under their own licenses. Use of pirated or leaked content is not supported.
