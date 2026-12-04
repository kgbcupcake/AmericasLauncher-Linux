# Americas Launcher for Linux

A Linux port of [Americas Launcher](https://github.com/isaac-btw/AmericasLauncher) by isaac-btw: the launcher that sets up, builds and starts Xbox Series X|S (GDK) compatibility layers such as XCL and the VIctory forks. This fork makes it run natively on Linux. For what the launcher does and how to use each page and runner, see the [original README](https://github.com/isaac-btw/AmericasLauncher#readme).

> Only for games you legally own, unpacked on your own PC. The launcher does not include, download or distribute games, keys or console SDK files.

## What this fork adds

- **Native Linux app:** the interface was ported from WPF (Windows only) to [Avalonia](https://avaloniaui.net/), so the same launcher runs on Linux, with the same pages and buttons.
- **Runners built on Linux:** runners are cross-compiled with [cargo-xwin](https://github.com/rust-cross/cargo-xwin) instead of Visual Studio. The launcher adds Rust's Windows target and cargo-xwin by itself.
- **Runners started through Proton:** XCL, the VIctory forks, Darner, Leila and FoxHound start through Proton with [umu-launcher](https://github.com/Open-Wine-Components/umu-launcher), in the launcher's own Wine prefix, which it sets up on first use. D3D12 comes from vkd3d-proton.
- **Settings > Linux:** choose the Proton version and the Wine prefix, download DXC (XCL compiles shaders with it), accept the cargo-xwin license, and see which tools are installed.
- **Find game:** searches your drives for unpacked Xbox Series games and fills in the game folder and exe.
- **Windows-style paths:** paths are shown as Wine shows them (`C:\…`, `Z:\…`); Windows and Linux paths can both be typed or pasted.
- **Installer and updates:** a one-line install that adds the launcher to your application menu, and self-updates from this fork's releases.

## Install

```bash
curl -fsSL https://raw.githubusercontent.com/kgbcupcake/AmericasLauncher-Linux/avalonia-port/scripts/install-linux.sh | bash -s -- --release
```

This downloads the newest release, checks it against GitHub's checksum, installs it to `~/.local/opt/americas-launcher` and adds **Americas Launcher** to your application menu. No `sudo` and no .NET needed. After that the launcher updates itself (**Settings > Check for Updates**).

Or as one file, without installing: download `AmericasLauncher-<version>-x86_64.AppImage` from the [releases](https://github.com/kgbcupcake/AmericasLauncher-Linux/releases/latest), make it executable (`chmod +x`, or in your file manager's Properties) and start it. It updates itself in place, as long as the folder it lies in can be written to. It does not add itself to the application menu; a tool such as Gear Lever or AppImageLauncher does that.

The launcher brings .NET along, which uses the system's OpenSSL (1.1 or 3) and ICU. Desktop installs of Ubuntu, Debian, Fedora and openSUSE have both. **Arch and its relatives ship OpenSSL 4**, which .NET 8 cannot use: install `openssl-3` beside it (`sudo pacman -S openssl-3`). The AppImage says so itself when one is missing.

From source instead (needs the [.NET 8 SDK](https://dotnet.microsoft.com/download)):

```bash
git clone -b avalonia-port https://github.com/kgbcupcake/AmericasLauncher-Linux.git
cd AmericasLauncher-Linux
scripts/install-linux.sh
```

Uninstall with `scripts/install-linux.sh --uninstall` (your settings and runners are kept). Close the launcher before installing over it.

### What you need

| Tool | Fedora | Debian / Ubuntu | Arch |
|---|---|---|---|
| git | `sudo dnf install git` | `sudo apt install git` | `sudo pacman -S git` |
| rustup | `sudo dnf install rustup && rustup-init` | [rustup.rs](https://rustup.rs) | `sudo pacman -S rustup` |
| clang, lld | `sudo dnf install clang lld` | `sudo apt install clang lld` | `sudo pacman -S clang lld` |
| umu-launcher | `sudo dnf install umu-launcher` | [umu-launcher](https://github.com/Open-Wine-Components/umu-launcher) | `sudo pacman -S umu-launcher` |

You also need a Vulkan driver that runs D3D12 games through Proton (current NVIDIA or Mesa drivers).

### First start

1. **Settings > Linux:** keep *Newest GE-Proton* or pick a Proton, press **Download DXC**, and accept Microsoft's license (cargo-xwin downloads the MSVC CRT and Windows SDK to build the runners).
2. **Settings > Find game**, or pick the game folder yourself: the folder with the game's own files (`MicrosoftGame.config`), not a Wine prefix made by Lutris, Bottles or Steam.
3. **Launch:** pick a runner, then **Install / Update** and **Launch Game**.

The first start sets up the Wine prefix (about ten seconds). With XCL, the first start of a game prepares its shaders for your GPU before the game appears, which can take 10–20 minutes; later starts reuse that cache.

### Where things are

| What | Where |
|---|---|
| App | `~/.local/opt/americas-launcher/` |
| Settings, runners, logs | `~/.local/share/AmericasLauncher/` |
| Game log | `~/.local/share/AmericasLauncher/logs/game.log` |
| Wine prefix | `~/.local/share/AmericasLauncher/prefix/` |
| XCL's log | `prefix/drive_c/users/steamuser/AppData/Local/XCL/<game>/logs/xcl.log` |

### Troubleshooting

- **Black screen when the game starts:** the runner can't find DXC, which it needs to build the shader that shows the picture. Press **Settings > Linux > Download DXC** (the warning there shows when it is missing) and update to v2.2.1 or newer, which puts DXC in the Wine prefix before every start.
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
