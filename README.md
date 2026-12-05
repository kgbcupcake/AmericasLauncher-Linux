# Americas Launcher for Linux

![Americas Launcher: the Home page](docs/images/home-view.png)

Americas Launcher sets up, builds and starts Xbox Series X|S (GDK) compatibility layers such as XCL, Darner and the VIctory forks. This is the Linux version: a native app that builds the runners on Linux and starts them through Proton.

It is a fork of [Americas Launcher](https://github.com/isaac-btw/AmericasLauncher) by isaac-btw. The launcher is free and will always remain free.

> Only for games you legally own, unpacked on your own PC. The launcher does not include, download or distribute games, keys or console SDK files.

## Contents

- [Features](#features)
- [Install](#install)
- [What you need](#what-you-need)
- [First start](#first-start)
- [The pages](#the-pages)
  - [Home](#home)
  - [Launch](#launch)
  - [Darner](#darner)
  - [FoxHound](#foxhound)
  - [Save and Mods](#save-and-mods)
  - [Port Status](#port-status)
  - [Runners](#runners)
  - [Settings](#settings)
- [Start from a shortcut or a terminal](#start-from-a-shortcut-or-a-terminal)
- [Supported runners](#supported-runners)
- [Where things are](#where-things-are)
- [Troubleshooting](#troubleshooting)
- [Status](#status)
- [License](#license)
- [Disclaimer](#disclaimer)

## Features

- **Native Linux app:** the interface was ported from WPF (Windows only) to [Avalonia](https://avaloniaui.net/), with the same pages and buttons.
- **AppImage:** one file that runs without installing and updates itself.
- **One-click install and update of runners:** the launcher downloads each runner's source with git and builds it with [cargo-xwin](https://github.com/rust-cross/cargo-xwin), without Visual Studio. Darner, Leila and FoxHound are downloaded ready-made.
- **Runners start through Proton:** with [umu-launcher](https://github.com/Open-Wine-Components/umu-launcher), in the launcher's own Wine prefix. D3D12 comes from vkd3d-proton.
- **Quick Play:** set a runner up once, then update, build and play from the Home page.
- **Profiles:** a runner with its start tools, its Darner build and its Game Settings, started with one button or from a shortcut.
- **Darner builds:** keep several builds, switch between them, roll back, and compare how each one ran.
- **Shader preload in the background:** a new Darner build is preloaded without starting the game, with a progress bar and a notification when it is done.
- **Checks before a start:** the launcher looks at Proton, the graphics driver, DXC, memory and disk space, and can fix some problems itself.
- **Save report:** one file with the last run, the checks, your system and the log, to attach to a bug report.
- **Session stats:** every run is recorded, with the frame rate when MangoHud is on.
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

MangoHud, GameMode and gamescope are optional.

## First start

1. **Settings > Linux:** keep *Newest GE-Proton* or pick a Proton, press **Download DXC**, and accept Microsoft's license (cargo-xwin downloads the MSVC CRT and Windows SDK to build the runners).
2. **Settings > Find game**, or pick the game folder yourself: the folder with the game's own files (`MicrosoftGame.config`), not a Wine prefix made by Lutris, Bottles or Steam.
3. **Launch:** pick a runner, then **Install / Update** and **Launch Game**.

The first start sets up the Wine prefix (about ten seconds). With XCL, the first start of a game prepares its shaders for your GPU before the game appears, which can take 10–20 minutes; later starts reuse that cache.

## The pages

### Home

The launcher opens on Home.

**Quick Play** starts one runner without going through the Launch page.

1. Press the gear and set the runner up once. Its settings open in a pop-up.
2. After that, use the three buttons:
   - **Check Update** gets the newest version of the runner.
   - **Build** builds it again, for example after an update.
   - **Play** starts the game with that runner.

The gear also has **Change Settings**, **New Setup** and **Delete Setup**.

**Profiles** keep a runner with its start tools (MangoHud, GameMode, gamescope) and, for Darner, the build and its Game Settings.

1. Set everything up the way you want to play.
2. Press **Save the current setup as a profile** and give it a name.
3. **Play** on a profile puts all of it in place and starts the game. **Update**, **Rename** and **Delete** are next to it.

**Release Notes** are on the right and can be collapsed. **Planned / Future Updates** is under the profiles.

### Launch

A *runner* is the program that starts your game. Click a runner card to choose it. Every button on the page uses the chosen runner.

- **Install / Update** downloads the runner's source and builds it on your PC. The log box at the bottom shows every step. Leila has **Install last** and **Install old** instead, because it is downloaded ready-made.
- **Launch Game** starts the game. The same button turns into **Stop Game**, which closes the game and any runner process left behind.
- **GPU** and the **Xbox Series X / S** button are set per runner. Both start OFF. If you get a black screen or a crash, try the other console.
- **Checks** shows what the launcher looks at before a runner starts: umu-launcher, Proton, the Vulkan graphics driver, Direct3D 12 (vkd3d-proton), d3dcompiler_47, the DXC shader compiler, graphics memory, disk space and whether another runner is still open. Where the launcher can fix a problem, the check has a button for it (**Download DXC**, **Install it**, **Stop it**). If a start has a problem, the launcher tells you and asks whether to start anyway.
- **Save report** writes a text file with the last run, the checks, your system and the end of the log, and opens the folder it is in. Your home folder is written as `~` in the file, so your user name is not in it.
- The box under the log sends what you type to the running game.

**Session stats:** every run is written down: the runner, the build, how long it ran and how it ended. With MangoHud turned on, the frame rate is recorded too, and the log ends with a line like "Session: 42 min. Average 87 fps, 1% low 61 fps."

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

For Darner and the VIctory based runners.

- **Save** shows the game's save folder, which the launcher finds for you, with **Open save folder**.
- **Mods** shows the mods folder with **Open mods folder**. The launcher creates it if it is missing. Darner loads every `.dll` in it at the next start.

Both pages only open the folder. They cannot move it.

### Port Status

Live data from [Portwatch VI](https://portwatch-vi.xyz/): the leading build, its overall progress and milestones, and what changed lately. **Refresh** loads it again and **Report a test** opens the page for sending in your own result.

### Runners

A list of all runners. Click one to open its repository in your browser.

### Settings

| Section | What is in it |
|---|---|
| Updates | **Check for Updates**, **Update Now** and **Auto Update**, which installs a new version as soon as the launcher opens. |
| Game | **Find game**, **Select Game Folder** and **Select Game Exe**. Paths can be typed or pasted as Windows (`Z:\…`) or Linux (`/home/…`) paths. |
| Linux | The Proton version, the Wine prefix, **Download DXC**, Microsoft's license for cargo-xwin, the tools that were found, and **START THE GAME WITH**. |
| Custom Runners | Three slots. Enter a GitHub repository URL without `.git`. It must build like a VIctory fork. |
| Recommended Settings & Launch Options | What each runner's project recommends for your GPU, plus your own extra arguments and environment variables. Yours win. |
| Storage & Cache | The size of each installed runner and of the shader cache, with buttons to delete them. **Cool Start (Reset)** resets everything. |

**START THE GAME WITH** has three switches, with a box for gamescope's own options:

- **MangoHud:** an overlay with the frame rate, frame times and the load of the processor and graphics card.
- **GameMode:** asks the system for its performance settings while the game runs.
- **gamescope:** runs the game in its own display session.

They are saved as soon as you switch them and apply to every runner at its next start. A tool that is not installed is left out, and the log says so.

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
| XCL | Independent Xbox Series compatibility layer | [xcl-dev/xcl](https://github.com/xcl-dev/xcl) |
| Darner (Old Nvidia-VIctory) | VIctory fork for NVIDIA, downloaded ready-made | [TrustNo1/Darner](https://codefloe.com/TrustNo1/Darner) |
| CGBJ - Victory Based | VIctory fork | [DoubleGhosty/cool_fox](https://github.com/DoubleGhosty/cool_fox) |
| ReVIctory | VIctory fork | [ReTerryDavis/ReVIctory](https://github.com/ReTerryDavis/ReVIctory) |
| VIctory - SandBar | VIctory fork | [SandBar-developer/VIctory-SandBar](https://github.com/SandBar-developer/VIctory-SandBar) |
| Leila | Independent, downloaded ready-made | [tshadofr/Leila](https://github.com/tshadofr/Leila) |
| FoxHound | Standalone program, downloaded ready-made | Its own page under Launch |
| Custom Runner 1 / 2 / 3 | Your own repository | The URL you enter in Settings |

Runners are other people's projects, and most are built from source on your PC. Review a runner's code before you run it.

## Where things are

| What | Where |
|---|---|
| App | `~/.local/opt/americas-launcher/` |
| Settings, runners, logs | `~/.local/share/AmericasLauncher/` |
| Game log | `~/.local/share/AmericasLauncher/logs/game.log` |
| Wine prefix | `~/.local/share/AmericasLauncher/prefix/` |
| XCL's log | `prefix/drive_c/users/steamuser/AppData/Local/XCL/<game>/logs/xcl.log` |

## Troubleshooting

Start with **Checks** on the Launch or Darner page: it names what is missing and can fix some of it. For a bug report, press **Save report** and attach the file.

- **The launcher ends at once with nothing on screen (Arch):** install `openssl-3`. See [Arch: install openssl-3](#arch-install-openssl-3).
- **Black screen when the game starts:** the runner can't find DXC, which it needs to build the shader that shows the picture. Press **Settings > Linux > Download DXC** (the warning there shows when it is missing).
- **Low frame rate:** known, being worked on. The first start of a game with XCL is also slow while it prepares shaders; later starts reuse that cache.
- **"no D3D12 device: WARP: Not implemented":** D3D12 is not coming from vkd3d-proton. Check your Vulkan driver (`vulkaninfo --summary`) and use a current GE-Proton.
- **"Unable to find the specified file":** the launcher was open while it was reinstalled. Close it and start it again.
- **The game exe is not found:** the game folder is probably a Wine prefix (it has `drive_c`). Use **Find game**.
- **Missing tools:** **Settings > Linux** lists them, and **Install / Update** prints the command to install each.

## Status

Tested on Fedora 44 (KDE Plasma), NVIDIA RTX 3080, GE-Proton 11-16: the launcher installs, builds XCL, and starts a game that loads and plays into Chapter 1. The frame rate is still low; that is being worked on. **AMD GPUs are not tested**: I don't have an AMD card, so I can't check them myself. If you have one, a report saying whether it works helps a lot. Other distributions are untested too: please report what you find in this fork's [issues](https://github.com/kgbcupcake/AmericasLauncher-Linux/issues/new/choose). The bug report form asks for your distribution, GPU, driver, Proton version and logs.

## License

[GNU GPL v3](LICENSE) (`GPL-3.0-only`), like the original.

## Disclaimer

Americas Launcher is an independent open-source project and has **no affiliation, association, authorization, endorsement, or connection whatsoever with Grand Theft Auto (GTA), Rockstar Games, or Take-Two Interactive**. It is also not affiliated with the developers of XCL, VIctory, Portwatch VI, Proton, umu-launcher or cargo-xwin — those projects are developed separately under their own licenses. Use of pirated or leaked content is not supported.
