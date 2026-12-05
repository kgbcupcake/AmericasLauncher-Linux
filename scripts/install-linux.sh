#!/usr/bin/env bash
# Installs Americas Launcher on Linux and adds it to the desktop's application menu (KDE, GNOME, ...).
# Nothing needs sudo: the app goes to ~/.local/opt/americas-launcher, the menu entry to ~/.local/share/applications.
# After that the launcher updates itself (Settings > Check for Updates / Auto Update).
#
#   install-linux.sh --release      download the newest Linux release (no .NET SDK needed)
#   install-linux.sh                build from this source folder (needs the .NET 10 SDK)
#   install-linux.sh --uninstall    remove the app and the menu entry (your settings and runners are kept)
#
# Without the source folder, e.g.:
#   curl -fsSL https://raw.githubusercontent.com/kgbcupcake/AmericasLauncher-Linux/avalonia-port/scripts/install-linux.sh | bash -s -- --release
set -euo pipefail

REPO_SLUG="${AL_REPO:-kgbcupcake/AmericasLauncher-Linux}"   # the GitHub repository the releases come from
APP_DIR="$HOME/.local/opt/americas-launcher"
DESKTOP="$HOME/.local/share/applications/americas-launcher.desktop"
ICON="$HOME/.local/share/icons/hicolor/256x256/apps/americas-launcher.png"
SRC=""
if [[ -n "${BASH_SOURCE[0]:-}" && -f "${BASH_SOURCE[0]}" ]]; then
    SRC="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
fi

refresh_menu() {
    update-desktop-database "$HOME/.local/share/applications" 2>/dev/null || true
    gtk-update-icon-cache -q "$HOME/.local/share/icons/hicolor" 2>/dev/null || true
    if command -v kbuildsycoca6 >/dev/null; then kbuildsycoca6 >/dev/null 2>&1 || true
    elif command -v kbuildsycoca5 >/dev/null; then kbuildsycoca5 >/dev/null 2>&1 || true; fi
}

install_files() {   # $1: folder with the published app
    # Replacing the files of a running launcher breaks it (it loads parts of itself later): close it first.
    if pgrep -f "^$APP_DIR/AmericasLauncher( |$)" >/dev/null; then
        echo "Americas Launcher is running. Close it, then run this again (your settings are kept)."
        exit 1
    fi
    echo "Installing to $APP_DIR..."
    rm -rf "$APP_DIR"
    mkdir -p "$APP_DIR"
    cp -r "$1"/. "$APP_DIR"/
    chmod +x "$APP_DIR/AmericasLauncher"
    # start.sh checks the system's libraries first. A release from before it existed has none: started directly then.
    START="$APP_DIR/AmericasLauncher"
    if [[ -f "$APP_DIR/start.sh" ]]; then chmod +x "$APP_DIR/start.sh"; START="$APP_DIR/start.sh"; fi
}

case "${1:-}" in
--uninstall)
    rm -rf "$APP_DIR" "$DESKTOP" "$ICON"
    refresh_menu
    echo "Removed. Settings and runners in ~/.local/share/AmericasLauncher were kept."
    exit 0
    ;;
--release)
    for tool in curl tar sha256sum python3; do
        command -v "$tool" >/dev/null || { echo "$tool is needed for --release."; exit 1; }
    done
    WORK="$(mktemp -d)"
    trap 'rm -rf "$WORK"' EXIT
    echo "Looking for the newest release of $REPO_SLUG..."
    curl -fsSL -H "Accept: application/vnd.github+json" "https://api.github.com/repos/$REPO_SLUG/releases/latest" > "$WORK/release.json" \
        || { echo "No release found at https://github.com/$REPO_SLUG/releases"; exit 1; }
    # name, download address and sha256 of the linux-x64 .tar.gz
    read -r NAME URL SHA < <(python3 -I -c '
import json, sys
release = json.load(open(sys.argv[1]))
for a in release.get("assets", []):
    if "linux-x64" in a["name"] and a["name"].endswith(".tar.gz"):
        print(a["name"], a["browser_download_url"], (a.get("digest") or "").removeprefix("sha256:") or "-")
        break
' "$WORK/release.json")
    [[ -n "${URL:-}" ]] || { echo "The newest release has no Linux build (linux-x64 .tar.gz)."; exit 1; }
    echo "Downloading $NAME..."
    curl -fL --progress-bar -o "$WORK/$NAME" "$URL"
    if [[ "$SHA" != "-" ]]; then
        echo "$SHA  $WORK/$NAME" | sha256sum -c --quiet - || { echo "The download does not match the release checksum."; exit 1; }
    fi
    mkdir -p "$WORK/app"
    tar -xzf "$WORK/$NAME" -C "$WORK/app"
    [[ -f "$WORK/app/AmericasLauncher" ]] || { echo "The download has no AmericasLauncher in it."; exit 1; }
    install_files "$WORK/app"
    ;;
"")
    [[ -n "$SRC" && -f "$SRC/src/AmericasLauncher/AmericasLauncher.csproj" ]] \
        || { echo "Run this from the source folder, or use --release to download the newest release."; exit 1; }
    command -v dotnet >/dev/null || { echo "The .NET SDK (10 or newer) is needed: https://dotnet.microsoft.com/download (or use --release)"; exit 1; }
    echo "Building..."
    BUILD="$(mktemp -d)"
    trap 'rm -rf "$BUILD"' EXIT
    dotnet publish "$SRC/src/AmericasLauncher/AmericasLauncher.csproj" -c Release -r linux-x64 --self-contained \
        -p:UpdateRepository="$REPO_SLUG" -o "$BUILD" --nologo -v:q
    install_files "$BUILD"
    ;;
*)
    echo "Unknown option: $1 (use --release, --uninstall, or nothing to build from source)"; exit 2
    ;;
esac

mkdir -p "$(dirname "$DESKTOP")" "$(dirname "$ICON")"
cp "$APP_DIR/assets/logo.png" "$ICON" 2>/dev/null || true
cat > "$DESKTOP" <<EOF
[Desktop Entry]
Type=Application
Name=Americas Launcher
GenericName=Xbox Series compatibility layer launcher
Comment=Build and launch Xbox Series (GDK) compatibility layers through Proton
Exec="$START"
Path=$APP_DIR
Icon=americas-launcher
Terminal=false
Categories=Game;
Keywords=xbox;gdk;xcl;victory;proton;
StartupWMClass=AmericasLauncher
Actions=PlayDarner;PlaySelected;

[Desktop Action PlayDarner]
Name=Play with Darner
Exec="$START" --launch darner

[Desktop Action PlaySelected]
Name=Play with the runner chosen on the Launch page
Exec="$START" --launch
EOF
chmod +x "$DESKTOP"
refresh_menu
echo "Done. Start \"Americas Launcher\" from the application menu, or run: $START"
# The launcher cannot start without these, and would not say why: said now, with the package to install.
if [[ "$START" == *start.sh ]]; then
    "$START" --check-libraries || echo "Install what is named above, then start the launcher."
fi
