#!/bin/sh
# Starts the launcher on Linux: the menu entry and the AppImage both go through this file (start.sh beside the
# program). The launcher brings .NET along, but .NET uses two libraries of the system: OpenSSL (1.1 or 3; it cannot
# use OpenSSL 4, which Arch ships since 2026) and ICU. Without one of them the launcher would end at once with
# nothing on screen, so that is said here, with the package to install.
#
#   start.sh --check-libraries    only says what is missing (exit code 1), without a dialog and without starting
HERE="$(dirname "$(readlink -f "$0")")"

have() {   # $1: file name pattern of the library
    for dir in /usr/lib64 /usr/lib /lib64 /lib /usr/lib/x86_64-linux-gnu /lib/x86_64-linux-gnu; do
        for file in "$dir"/$1; do [ -e "$file" ] && return 0; done
    done
    ldconfig -p 2>/dev/null | grep -q "/$(printf '%s' "$1" | sed 's/[.]/\\./g; s/[*]/[^ ]*/g')\$"
}

missing=""
have 'libssl.so.3' || have 'libssl.so.1.1' ||
    missing="OpenSSL 3. Install it with: Arch: sudo pacman -S openssl-3 | Debian/Ubuntu: sudo apt install libssl3 | Fedora: sudo dnf install openssl-libs | openSUSE: sudo zypper install libopenssl3"
have 'libicuuc.so.*' ||
    missing="${missing:+$missing
}ICU. Install it with: Arch: sudo pacman -S icu | Debian/Ubuntu: sudo apt install libicu-dev | Fedora: sudo dnf install libicu | openSUSE: sudo zypper install icu"

if [ "$1" = "--check-libraries" ]; then
    [ -z "$missing" ] && exit 0
    echo "This system has no"; echo "$missing"
    exit 1
fi
if [ -n "$missing" ] && [ -z "$AL_SKIP_LIBRARY_CHECK" ]; then
    text="Americas Launcher cannot start: this system has no
$missing"
    echo "$text" >&2
    if command -v kdialog >/dev/null 2>&1; then kdialog --title "Americas Launcher" --error "$text"
    elif command -v zenity >/dev/null 2>&1; then zenity --error --title "Americas Launcher" --text "$text"
    elif command -v notify-send >/dev/null 2>&1; then notify-send -a "Americas Launcher" "Americas Launcher cannot start" "$missing"
    fi
    exit 1
fi
exec "$HERE/AmericasLauncher" "$@"
