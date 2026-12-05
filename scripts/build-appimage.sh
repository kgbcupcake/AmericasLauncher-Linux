#!/usr/bin/env bash
# Builds Americas Launcher as one file that runs on any x86_64 Linux: AmericasLauncher-<version>-x86_64.AppImage.
# Needs the .NET 10 SDK and appimagetool (https://github.com/AppImage/appimagetool/releases) on the PATH, or its
# path in APPIMAGETOOL.
#
#   build-appimage.sh [VERSION] [OUT-DIR]     VERSION like v2.2.4 (default: the one in src/Directory.Build.props)
set -euo pipefail

SRC="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
REPO_SLUG="${AL_REPO:-kgbcupcake/AmericasLauncher-Linux}"
VERSION="${1:-v$(sed -n 's:.*<Version>\(.*\)</Version>.*:\1:p' "$SRC/src/Directory.Build.props")}"
OUT="${2:-$SRC/publish}"
TOOL="${APPIMAGETOOL:-appimagetool}"
command -v dotnet >/dev/null || { echo "The .NET SDK (10 or newer) is needed: https://dotnet.microsoft.com/download"; exit 1; }
command -v "$TOOL" >/dev/null || { echo "appimagetool is needed: https://github.com/AppImage/appimagetool/releases (or set APPIMAGETOOL to its path)"; exit 1; }

WORK="$(mktemp -d)"
trap 'rm -rf "$WORK"' EXIT
APPDIR="$WORK/AmericasLauncher.AppDir"
mkdir -p "$APPDIR/usr/bin" "$OUT"

echo "Building $VERSION..."
dotnet publish "$SRC/src/AmericasLauncher/AmericasLauncher.csproj" -c Release -r linux-x64 --self-contained \
    -p:Version="${VERSION#v}" -p:UpdateRepository="$REPO_SLUG" -p:DebugType=none -o "$APPDIR/usr/bin" --nologo -v:q
chmod +x "$APPDIR/usr/bin/AmericasLauncher"

# What an AppImage has at its top: the program to start, a menu entry and its icon.
printf '#!/bin/sh\nexec "$(dirname "$(readlink -f "$0")")/usr/bin/start.sh" "$@"\n' > "$APPDIR/AppRun"
chmod +x "$APPDIR/usr/bin/start.sh"
chmod +x "$APPDIR/AppRun"
cat > "$APPDIR/americas-launcher.desktop" <<'DESKTOP'
[Desktop Entry]
Type=Application
Name=Americas Launcher
GenericName=Xbox Series compatibility layer launcher
Comment=Build and launch Xbox Series (GDK) compatibility layers through Proton
Exec=AmericasLauncher
Icon=americas-launcher
Terminal=false
Categories=Game;
Keywords=xbox;gdk;xcl;victory;proton;
StartupWMClass=AmericasLauncher
DESKTOP
cp "$SRC/src/AmericasLauncher/assets/logo.png" "$APPDIR/americas-launcher.png"
ln -s americas-launcher.png "$APPDIR/.DirIcon"

FILE="$OUT/AmericasLauncher-$VERSION-x86_64.AppImage"
rm -f "$FILE"
ARCH=x86_64 "$TOOL" --no-appstream "$APPDIR" "$FILE" >"$WORK/tool.log" 2>&1 || { cat "$WORK/tool.log"; exit 1; }
chmod +x "$FILE"
echo "Done: $FILE"
