// SPDX-License-Identifier: GPL-3.0-only
namespace AmericasLauncher.Services;

// English text ||| Polish text. {0}, {1}: any text; {n0}: a number. Lines starting with # are comments.
public static partial class Localizer
{
    private const string PlData = """
# ---- helper profile, logs, sessions page
Shader cache of Wine's helper programs ||| Pamięć podręczna shaderów programów pomocniczych Wine
The driver's shader cache is off for explorer.exe and xalia.exe, so the game keeps its cache file. ||| Pamięć podręczna shaderów sterownika jest wyłączona dla explorer.exe i xalia.exe, więc gra zachowuje swój plik pamięci podręcznej.
Wine's helper programs (explorer.exe, xalia.exe) each take one of the driver's shader cache files at a start. The game can then get another file than last time and compile its shaders again. A driver profile switches the cache off for those two. ||| Programy pomocnicze Wine (explorer.exe, xalia.exe) przy każdym starcie zajmują po jednym pliku pamięci podręcznej shaderów sterownika. Gra może wtedy dostać inny plik niż ostatnio i ponownie kompilować shadery. Profil sterownika wyłącza pamięć podręczną dla tych dwóch.
~/.nv/nvidia-application-profiles-rc could not be read, so the launcher leaves it alone. The README says what to add by hand. ||| Nie udało się odczytać ~/.nv/nvidia-application-profiles-rc, więc launcher go nie rusza. README mówi, co dodać ręcznie.
Add the profile ||| Dodaj profil
Add a profile to NVIDIA's settings file (~/.nv/nvidia-application-profiles-rc) that switches the shader cache off for Wine's explorer.exe and xalia.exe? ||| Dodać do pliku ustawień NVIDIA (~/.nv/nvidia-application-profiles-rc) profil, który wyłącza pamięć podręczną shaderów dla explorer.exe i xalia.exe z Wine?
What is in the file stays, and a copy of it as it is now is kept beside it. It applies from the next start of the game. ||| To, co jest w pliku, zostaje, a obok zachowywana jest jego kopia w obecnym stanie. Działa od następnego startu gry.
LOGS ||| DZIENNIKI
Show every line in the logs, also the ones every start prints that say nothing about the game (Proton looking for SteamVR, game fixes that were skipped). ||| Pokazuj wszystkie wiersze w dziennikach, także te wypisywane przy każdym starcie, które nic nie mówią o grze (Proton szukający SteamVR, pominięte poprawki gier).
Every run that was started from this launcher: when, with what, how long, how fast and how it ended. The newest is on top. ||| Każde uruchomienie z tego launchera: kiedy, z czym, jak długo, jak szybko i jak się zakończyło. Najnowsze jest na górze.
No sessions yet. Each run is written down from now on. ||| Brak sesji. Od teraz każde uruchomienie jest zapisywane.
{n0} sessions, {1} played ||| Sesji: {n0}, czas gry: {1}
1 session, {0} played ||| 1 sesja, czas gry: {0}
Started ||| Start
Runner ||| Runner
Profile ||| Profil
Length ||| Czas trwania
How it ended ||| Zakończenie
Error code {n0} ||| Kod błędu {n0}
Stopped ||| Zatrzymano
Ended well ||| Zakończono poprawnie
{0} · with a preload ||| {0} · ze wstępnym ładowaniem
The newest {n0} are shown. ||| Pokazano {n0} najnowszych.
The frame rates are measured by MangoHud: turn it on in Settings > Linux. ||| FPS mierzy MangoHud: włącz go w Ustawienia > Linux.
Frame rates are measured on Linux only (by MangoHud). ||| FPS są mierzone tylko w systemie Linux (przez MangoHud).
# ---- shader cache check
A shader preload is running on the Darner page. Wait for it to finish, or press Stop there, then start the game. ||| Na stronie Darner trwa wstępne ładowanie shaderów. Poczekaj, aż się zakończy, albo kliknij tam „Zatrzymaj”, a potem uruchom grę.
A shader preload is running on the Darner page. Wait for it to finish, or press Stop there, then save the profile. ||| Na stronie Darner trwa wstępne ładowanie shaderów. Poczekaj, aż się zakończy, albo kliknij tam „Zatrzymaj”, a potem zapisz profil.
Darner is running. Stop it on the Darner page first. ||| Darner jest uruchomiony. Najpierw zatrzymaj go na stronie Darner.
NVIDIA shader cache ||| Pamięć podręczna shaderów NVIDIA
{0} GB, far over its limit of 4 GB: the game can then build its shaders anew for minutes at every start. Emptying it costs one slow start. ||| {0} GB, znacznie powyżej limitu 4 GB: gra może wtedy przy każdym starcie przez kilka minut tworzyć shadery od nowa. Opróżnienie kosztuje jeden powolny start.
{0} GB of compiled shaders (the limit is 4 GB). ||| {0} GB skompilowanych shaderów (limit to 4 GB).
Empty it ||| Opróżnij
Stop the game first: the driver is using its shader cache. ||| Najpierw zatrzymaj grę: sterownik używa pamięci podręcznej shaderów.
Empty the NVIDIA shader cache? ||| Opróżnić pamięć podręczną shaderów NVIDIA?
The next start of the game is slow once, while the driver fills it again. Nothing else is lost. ||| Następny start gry będzie raz powolny, dopóki sterownik nie zapełni jej ponownie. Nic więcej nie zostanie utracone.
# ---- sessions, profiles, background preload
Darner build ||| Kompilacja Darnera
Compare builds ||| Porównaj kompilacje
Hide the comparison ||| Ukryj porównanie
How each build ran: its sessions, the time played and, with MangoHud, the frame rate. ||| Jak działała każda kompilacja: jej sesje, czas gry i, z MangoHud, liczba klatek na sekundę.
No sessions yet. Each run with Darner is written down from now on. ||| Brak sesji. Od teraz każde uruchomienie z Darnerem jest zapisywane.
Sessions ||| Sesje
Played ||| Czas gry
Average fps ||| Średnie FPS
1% low ||| 1% najniższych
Ended with an error ||| Zakończone błędem
Last played ||| Ostatnio grano
under a minute ||| poniżej minuty
{n0} h {n1} min ||| {n0} godz. {n1} min
{n0} min ||| {n0} min
The frame rates are measured by MangoHud: turn it on in Settings > Linux. Runs shorter than 2 minutes and runs that preloaded are left out of them. The build in use is green. ||| FPS mierzy MangoHud: włącz go w Ustawienia > Linux. Uruchomienia krótsze niż 2 minuty oraz te ze wstępnym ładowaniem shaderów nie są liczone. Używana kompilacja jest zielona.
Frame rates are measured on Linux only (by MangoHud). The build in use is green. ||| FPS są mierzone tylko w systemie Linux (przez MangoHud). Używana kompilacja jest zielona.
Preload new builds in the background ||| Wstępnie ładuj nowe kompilacje w tle
A build you install or add is preloaded right away, without starting the game, so it is ready when you play. Stop ends a preload. ||| Kompilacja, którą instalujesz lub dodajesz, jest od razu wstępnie ładowana, bez uruchamiania gry, aby była gotowa do gry. „Zatrzymaj” kończy wstępne ładowanie.
Preloading in the background: {0} ({n1} more waiting) ||| Wstępne ładowanie w tle: {0} (oczekujących: {n1})
Preloading in the background: {0} ||| Wstępne ładowanie w tle: {0}
Preload ||| Załaduj wstępnie
Waiting ||| Oczekuje
This build waits for its preload: it starts when nothing else is running. ||| Ta kompilacja czeka na wstępne ładowanie: zacznie się, gdy nic innego nie będzie uruchomione.
Makes this build's shaders in the background, without starting the game. Takes several minutes; Stop ends it. ||| Tworzy shadery tej kompilacji w tle, bez uruchamiania gry. Trwa kilka minut; „Zatrzymaj” to kończy.
Profiles ||| Profile
A profile keeps a runner with its start tools and, for Darner, the build and its Game Settings. Play puts all of it in place and starts the game. ||| Profil przechowuje runner z narzędziami startowymi oraz, dla Darnera, kompilację i jej ustawienia gry. „Graj” ustawia wszystko i uruchamia grę.
No profiles yet. Set the launcher up the way you want to play, then save it here. ||| Brak profili. Ustaw launcher tak, jak chcesz grać, a potem zapisz to tutaj.
Save the current setup as a profile ||| Zapisz bieżącą konfigurację jako profil
Puts this profile's runner, build, Game Settings and start tools in place and starts the game. ||| Ustawia runner, kompilację, ustawienia gry i narzędzia startowe tego profilu i uruchamia grę.
Saves what is set up right now into this profile. ||| Zapisuje w tym profilu to, co jest teraz ustawione.
Gives this profile another name. ||| Nadaje temu profilowi inną nazwę.
Deletes this profile. Builds and settings stay as they are. ||| Usuwa ten profil. Kompilacje i ustawienia pozostają bez zmian.
New profile ||| Nowy profil
Runner: ||| Runner:
The profile keeps what is set up right now: the start tools of Settings > Linux and, for Darner, the build in use and its Game Settings. ||| Profil przechowuje to, co jest teraz ustawione: narzędzia startowe z Ustawienia > Linux oraz, dla Darnera, używaną kompilację i jej ustawienia gry.
Install a runner first: a profile is saved from a setup that can start the game. ||| Najpierw zainstaluj runner: profil zapisuje się z konfiguracji, która potrafi uruchomić grę.
There is a profile named "{0}" already. Press Update on it, or choose another name. ||| Profil o nazwie „{0}” już istnieje. Kliknij przy nim „Aktualizuj” albo wybierz inną nazwę.
Save what is set up right now into "{0}"? ||| Zapisać w „{0}” to, co jest teraz ustawione?
Rename the profile ||| Zmień nazwę profilu
Delete the profile "{0}"? ||| Usunąć profil „{0}”?
"{0}" was not started. {1} ||| Nie uruchomiono „{0}”. {1}
Stop the game (or the preload) first. ||| Najpierw zatrzymaj grę (lub wstępne ładowanie).
Its build "{0}" is no longer kept. Choose a build on the Darner page and press Update on the profile. ||| Jego kompilacja „{0}” nie jest już przechowywana. Wybierz kompilację na stronie Darner i kliknij „Aktualizuj” przy profilu.
darner.exe is not installed yet. Click Install on the Darner page. ||| darner.exe nie jest jeszcze zainstalowany. Kliknij „Zainstaluj” na stronie Darner.
There is no runner "{0}" any more. ||| Runner „{0}” już nie istnieje.
The build "{0}" was not put in use. ||| Kompilacja „{0}” nie została ustawiona jako używana.
Its Game Settings could not be written: {0} ||| Nie udało się zapisać jego ustawień gry: {0}
# ---- builds, checks, start tools, report (longer patterns first)
Build in use ||| Używana kompilacja
Every darner.exe you install, add or keep in the game folder as darner-NAME.exe is listed here under its own name. Choosing one puts it in the game folder as darner.exe. ||| Każdy darner.exe, który instalujesz, dodajesz lub trzymasz w folderze gry jako darner-NAZWA.exe, jest tu widoczny pod własną nazwą. Wybranie jednego umieszcza go w folderze gry jako darner.exe.
Manage builds ||| Zarządzaj kompilacjami
Hide the list ||| Ukryj listę
Roll back ||| Wróć do poprzedniej
Add a build from a file ||| Dodaj kompilację z pliku
Keeps a darner.exe you built or downloaded yourself as a build you can switch to. ||| Zachowuje darner.exe, który samodzielnie skompilowano lub pobrano, jako kompilację, na którą można się przełączyć.
Shows every build with its notes, to rename or delete one. ||| Pokazuje każdą kompilację z jej notatkami, aby zmienić jej nazwę lub ją usunąć.
No build in the game folder: choose one ||| Brak kompilacji w folderze gry: wybierz jedną
Back to the build that was in use before: {0} ||| Wróć do kompilacji używanej wcześniej: {0}
{0}   ·   preloaded {1}   ·   last played {2} ||| {0}   ·   wstępnie załadowana {1}   ·   ostatnio grano {2}
{0}   ·   not preloaded yet   ·   last played {1} ||| {0}   ·   jeszcze nie załadowana wstępnie   ·   ostatnio grano {1}
{0}   ·   preloaded {1} ||| {0}   ·   wstępnie załadowana {1}
{0}   ·   not preloaded yet ||| {0}   ·   jeszcze nie załadowana wstępnie
In use ||| W użyciu
Preloaded {0} ||| Wstępnie załadowana {0}
Not preloaded yet ||| Jeszcze nie załadowana wstępnie
Last played {0}, {n1} min ||| Ostatnio grano {0}, {n1} min
Last started {0} ||| Ostatnio uruchomiono {0}
Release ||| Wydanie
Found in the game folder ||| Znaleziona w folderze gry
Added from a file ||| Dodana z pliku
Use ||| Użyj
Puts this build in the game folder as darner.exe. ||| Umieszcza tę kompilację w folderze gry jako darner.exe.
Mark as preloaded ||| Oznacz jako wstępnie załadowaną
For a build whose shaders you preloaded before the launcher kept track: it is not asked about again. ||| Dla kompilacji, której shadery wstępnie załadowano, zanim launcher zaczął to zapisywać: pytanie o nią już się nie pojawi.
Not preloaded ||| Nie załadowana wstępnie
Takes the mark away, for when the shader cache was cleared or the graphics driver changed. ||| Usuwa oznaczenie, np. gdy wyczyszczono pamięć podręczną shaderów lub zmienił się sterownik graficzny.
Rename ||| Zmień nazwę
Gives this build another name. ||| Nadaje tej kompilacji inną nazwę.
The build in use cannot be deleted here. ||| Używanej kompilacji nie można tu usunąć.
Deletes the kept copy of this build. ||| Usuwa zachowaną kopię tej kompilacji.
Stop the game before switching to another build. ||| Zatrzymaj grę przed przełączeniem na inną kompilację.
"{0}" has not been preloaded on this PC yet. Its first start needs a shader preload, which takes several minutes. ||| „{0}” nie została jeszcze wstępnie załadowana na tym komputerze. Jej pierwsze uruchomienie wymaga wstępnego ładowania shaderów, które trwa kilka minut.
Switch to it? ||| Przełączyć na nią?
Could not switch to this build: {0} ||| Nie udało się przełączyć na tę kompilację: {0}
Rename the build ||| Zmień nazwę kompilacji
Name: ||| Nazwa:
Delete the kept copy of "{0}"? ||| Usunąć zachowaną kopię „{0}”?
Choose the darner.exe builds to keep ||| Wybierz kompilacje darner.exe do zachowania
"{0}" has not been preloaded on this PC yet. Without a preload the game makes its shaders while you play, which stutters. ||| „{0}” nie została jeszcze wstępnie załadowana na tym komputerze. Bez wstępnego ładowania gra tworzy shadery w trakcie rozgrywki, co powoduje przycięcia.
Preload the shaders first? It takes several minutes, then the game starts. ||| Najpierw wstępnie załadować shadery? Trwa to kilka minut, potem gra się uruchomi.
You changed Game Settings but did not save them, so the game would start with the old ones. ||| Zmieniono Ustawienia gry, ale ich nie zapisano, więc gra uruchomiłaby się ze starymi.
Save them now? ||| Zapisać je teraz?
Installed: {0} (build {1}) ||| Zainstalowano: {0} (kompilacja {1})
No darner.exe in the game folder. Click Install, or Use on a build. ||| Brak darner.exe w folderze gry. Kliknij Zainstaluj albo Użyj przy kompilacji.
Starting the preload ||| Rozpoczynanie wstępnego ładowania
Step 1 of 3: translating shaders ||| Krok 1 z 3: tłumaczenie shaderów
Step 2 of 3: building pipelines ||| Krok 2 z 3: budowanie potoków
Step 3 of 3: storing the pipelines the game loads first ||| Krok 3 z 3: zapisywanie potoków, które gra ładuje jako pierwsze
Done. ||| Gotowe.
Reading what earlier runs left. The first count can take a minute to show. ||| Odczytywanie tego, co zostało po wcześniejszych uruchomieniach. Pierwszy licznik może pojawić się po minucie.
{0} of {1} files · about a minute left for this step ||| {0} z {1} plików · około minuty do końca tego kroku
{0} of {1} files · about {n2} min left for this step ||| {0} z {1} plików · około {n2} min do końca tego kroku
{0} of {1} files ||| {0} z {1} plików
{0} of {1} pipelines · about a minute left for this step ||| {0} z {1} potoków · około minuty do końca tego kroku
{0} of {1} pipelines · about {n2} min left for this step ||| {0} z {1} potoków · około {n2} min do końca tego kroku
{0} of {1} pipelines ||| {0} z {1} potoków
Checks ||| Testy
What the launcher checks before a start: graphics driver, Direct3D 12, DXC, graphics memory, other runners. ||| Co launcher sprawdza przed uruchomieniem: sterownik graficzny, Direct3D 12, DXC, pamięć karty graficznej, inne runnery.
✕  Checks: {n0} problem ||| ✕  Testy: problemy: {n0}
✕  Checks: {n0} problems ||| ✕  Testy: problemy: {n0}
!  Checks: {n0} to know ||| !  Testy: uwagi: {n0}
✓  Checks passed ||| ✓  Testy zaliczone
Checks before a start ||| Testy przed uruchomieniem
Check again ||| Sprawdź ponownie
Working... ||| Trwa...
Fix ||| Napraw
umu-run is installed: it starts the runners through Proton. ||| umu-run jest zainstalowany: uruchamia runnery przez Proton.
umu-run was not found. ||| Nie znaleziono umu-run.
"{0}" is not on this PC yet: umu-run downloads it at the first start, which takes a few minutes. ||| „{0}” nie ma jeszcze na tym komputerze: umu-run pobierze go przy pierwszym uruchomieniu, co trwa kilka minut.
Vulkan graphics driver ||| Sterownik graficzny Vulkan
Could not be checked: vulkaninfo is not installed (package vulkan-tools). ||| Nie można sprawdzić: vulkaninfo nie jest zainstalowany (pakiet vulkan-tools).
Only a software renderer was found ({0}): the graphics card's Vulkan driver is not installed or not working. ||| Znaleziono tylko renderer programowy ({0}): sterownik Vulkan karty graficznej nie jest zainstalowany lub nie działa.
No Vulkan device was found: install your graphics card's Vulkan driver. ||| Nie znaleziono urządzenia Vulkan: zainstaluj sterownik Vulkan swojej karty graficznej.
The Wine prefix does not exist yet: it is set up at the first start (about ten seconds). ||| Prefiks Wine jeszcze nie istnieje: zostanie utworzony przy pierwszym uruchomieniu (około dziesięciu sekund).
d3d12.dll or d3d12core.dll is missing from the Wine prefix: choose a current GE-Proton in Settings > Linux, or Reset the prefix there. ||| W prefiksie Wine brakuje d3d12.dll lub d3d12core.dll: wybierz aktualny GE-Proton w Ustawienia > Linux albo zresetuj tam prefiks.
The prefix has Wine's own D3D12, which the runners cannot use ("no D3D12 device"): choose a current GE-Proton in Settings > Linux. ||| Prefiks zawiera własne D3D12 Wine, którego runnery nie mogą użyć ("no D3D12 device"): wybierz aktualny GE-Proton w Ustawienia > Linux.
vkd3d-proton is in the Wine prefix. ||| vkd3d-proton jest w prefiksie Wine.
Installed in the Wine prefix. ||| Zainstalowany w prefiksie Wine.
Not in the Wine prefix. Darner does not need it; the VIctory forks build their overlay shaders with it. ||| Brak w prefiksie Wine. Darner go nie potrzebuje; forki VIctory kompilują nim shadery swojej nakładki.
Install it ||| Zainstaluj
DXC shader compiler ||| Kompilator shaderów DXC
dxcompiler.dll and dxil.dll are installed. ||| dxcompiler.dll i dxil.dll są zainstalowane.
Not installed: the runner cannot build its shaders and the screen stays black. ||| Nie zainstalowano: runner nie może skompilować shaderów i ekran pozostaje czarny.
Download DXC ||| Pobierz DXC
Graphics memory ||| Pamięć karty graficznej
Could not be read from nvidia-smi. ||| Nie udało się odczytać z nvidia-smi.
{0} of {1} GB already in use by other programs. Close programs that use the graphics card (browsers, video, other games) for a smoother game. ||| {0} z {1} GB jest już używane przez inne programy. Zamknij programy korzystające z karty graficznej (przeglądarki, wideo, inne gry), aby gra działała płynniej.
{0} of {1} GB already in use by other programs. ||| {0} z {1} GB jest już używane przez inne programy.
Disk space ||| Miejsce na dysku
Could not be read for the shader cache. ||| Nie udało się odczytać dla pamięci podręcznej shaderów.
{n0} GB free for the shader cache. Compiled shaders cannot be kept: free some space. ||| {n0} GB wolnego dla pamięci podręcznej shaderów. Skompilowanych shaderów nie da się zachować: zwolnij miejsce.
{n0} GB free for the shader cache. A full preload can take several GB. ||| {n0} GB wolnego dla pamięci podręcznej shaderów. Pełne wstępne ładowanie może zająć kilka GB.
{n0} GB free for the shader cache. ||| {n0} GB wolnego dla pamięci podręcznej shaderów.
No other runner open ||| Żaden inny runner nie jest otwarty
Nothing else is using the graphics card's memory for the game. ||| Nic innego nie zajmuje pamięci karty graficznej potrzebnej grze.
Another runner is open ||| Inny runner jest otwarty
{0} is still running: the graphics card has no memory for two. ||| {0} nadal działa: karta graficzna nie ma pamięci na dwa.
Stop it ||| Zatrzymaj
The checks found a problem: ||| Testy wykryły problem:
The checks found {n0} problems: ||| Testy wykryły problemy ({n0}):
The Checks button has a fix for the ones the launcher can fix. Start anyway? ||| Przycisk Testy ma naprawę dla tych, które launcher potrafi naprawić. Uruchomić mimo to?
START THE GAME WITH ||| URUCHAMIAJ GRĘ Z
MangoHud: an overlay with the frame rate, frame times and the load of the processor and graphics card. ||| MangoHud: nakładka z liczbą klatek na sekundę, czasami klatek oraz obciążeniem procesora i karty graficznej.
GameMode: asks the system for its performance settings while the game runs. ||| GameMode: prosi system o ustawienia wydajności na czas działania gry.
gamescope: runs the game in its own display session, with these options: ||| gamescope: uruchamia grę we własnej sesji wyświetlania, z tymi opcjami:
gamescope's own options, for example: -f (fullscreen), -W 2560 -H 1440 (output size), -r 120 (refresh rate). ||| Własne opcje gamescope, na przykład: -f (pełny ekran), -W 2560 -H 1440 (rozmiar wyjściowy), -r 120 (częstotliwość odświeżania).
Not installed, so left out of the start: {0}. Install with your package manager, e.g. sudo dnf install {1} ||| Nie zainstalowano, więc pominięto przy uruchomieniu: {0}. Zainstaluj menedżerem pakietów, np. sudo dnf install {1}
Saved as soon as you switch them. They apply to every runner at its next start. Inside gamescope, MangoHud is shown by gamescope itself (--mangoapp). ||| Zapisują się od razu po przełączeniu. Dotyczą każdego runnera przy jego następnym uruchomieniu. W gamescope MangoHud jest wyświetlany przez sam gamescope (--mangoapp).
Saved as soon as you switch them. They apply to every runner at its next start. ||| Zapisują się od razu po przełączeniu. Dotyczą każdego runnera przy jego następnym uruchomieniu.
Save report ||| Zapisz raport
Writes a file with the last run, the checks and the end of this log: what is needed to find out why a start went wrong. ||| Zapisuje plik z ostatnim uruchomieniem, testami i końcem tego dziennika: to, co jest potrzebne, aby ustalić, dlaczego uruchomienie się nie powiodło.
# ---- sidebar and window
- New Update available ||| - Dostępna nowa aktualizacja
Minimize ||| Minimalizuj
Maximize / Restore ||| Maksymalizuj / Przywróć
Close ||| Zamknij
Github Page ||| Strona GitHub
Home ||| Główna
Launch ||| Uruchamianie
Save ||| Zapisy
Mods ||| Mody
Port Status ||| Status portów
Runners ||| Runnery
Settings ||| Ustawienia
Language ||| Język
A new launcher update is available ||| Dostępna jest nowa aktualizacja launchera
Questions & Requests? ||| Pytania i prośby?
Click here ||| Kliknij tutaj
# ---- launch page
Rename this runner ||| Zmień nazwę tego runnera
Launch options for this runner ||| Opcje uruchamiania dla tego runnera
Runner Status ||| Status runnera
Please select a runner ||| Wybierz runnera
Runner Settings ||| Ustawienia runnera
GPU: Off ||| GPU: wył.
Console: OFF ||| Konsola: WYŁ
Console: N/A ||| Konsola: nd.
Choose your graphics card (AMD, Nvidia, or Off). When Off, recommended settings are disabled. ||| Wybierz kartę graficzną (AMD, Nvidia lub Wył.). Przy ustawieniu Wył. zalecane ustawienia są wyłączone.
Click to cycle between Xbox Series X, Xbox Series S, and OFF for this runner. ||| Kliknij, aby przełączać między Xbox Series X, Xbox Series S i WYŁ dla tego runnera.
↻  Update Source ||| ↻  Aktualizuj źródła
Download or update the runner's source with git. Nothing is built or run. ||| Pobiera lub aktualizuje źródła runnera przez git. Nic nie jest budowane ani uruchamiane.
Install / Update ||| Zainstaluj / Aktualizuj
⚙  Build ||| ⚙  Zbuduj
Build the source that is already downloaded. The source is not updated. ||| Buduje już pobrane źródła. Źródła nie są aktualizowane.
▶  Launch Game ||| ▶  Uruchom grę
Emulator version: - ||| Wersja emulatora: -
Emulator version: not installed ||| Wersja emulatora: nie zainstalowano
Emulator version: unknown ||| Wersja emulatora: nieznana
Emulator version: {0} ||| Wersja emulatora: {0}
Source: {0} · not built yet ||| Źródła: {0} · jeszcze nie zbudowano
Source: {0} · built: {1} ||| Źródła: {0} · zbudowano: {1}
Game Folder and Game Exe are not selected. Please select them in Settings. ||| Nie wybrano folderu gry ani pliku exe gry. Wybierz je w ustawieniach.
Send ||| Wyślij
Git is unavailable ||| Git jest niedostępny
Downloaded, not built ||| Pobrano, nie zbudowano
Not installed ||| Nie zainstalowano
Checking for updates... ||| Sprawdzanie aktualizacji...
Source newer than build ||| Źródła nowsze niż zbudowana wersja
Up to date ||| Aktualne
New update available ||| Dostępna nowa aktualizacja
Could not check for updates ||| Nie udało się sprawdzić aktualizacji
Best with Both ||| Najlepszy z: oba
Best with AMD ||| Najlepszy z: AMD
Best with Nvidia ||| Najlepszy z: Nvidia
Best with Unknown ||| Najlepszy z: nieznane
Custom GitHub Repository ||| Własne repozytorium GitHub
Custom Runner 1 ||| Własny runner 1
Custom Runner 2 ||| Własny runner 2
Custom Runner 3 ||| Własny runner 3
Prebuilt: Install last or Install old downloads leila.exe. Nothing is built. ||| Gotowy plik: „Zainstaluj najnowszą” lub „Zainstaluj starszą” pobiera leila.exe. Nic nie jest budowane.
Green: Runner is installed and up to date. ||| Zielony: runner jest zainstalowany i aktualny.
Red: Runner repository was deleted or is no longer working. ||| Czerwony: repozytorium runnera zostało usunięte lub już nie działa.
Yellow: New source upstream (Update Source), or downloaded but not built yet (Build). ||| Żółty: nowe źródła w repozytorium (Aktualizuj źródła) lub pobrane, ale jeszcze nie zbudowane (Zbuduj).
Yellow: Runner is installed, but an update is available. ||| Żółty: runner jest zainstalowany, ale dostępna jest aktualizacja.
Black: Runner is not built yet. ||| Czarny: runner nie został jeszcze zbudowany.
Black: Runner is not installed yet. ||| Czarny: runner nie został jeszcze zainstalowany.
# ---- home
Welcome to Americas Launcher ||| Witamy w Americas Launcher
Install a runner, choose your settings and launch your own copy of the game. The Launcher is free and will always remain free. ||| Zainstaluj runnera, wybierz ustawienia i uruchom własną kopię gry. Launcher jest darmowy i zawsze taki pozostanie.
Quick Play ||| Szybka gra
Start setup ||| Rozpocznij konfigurację
Check Update ||| Sprawdź aktualizację
Build ||| Zbuduj
Play ||| Graj
Update ||| Aktualizuj
Quick Play settings ||| Ustawienia szybkiej gry
Change Settings ||| Zmień ustawienia
New Setup ||| Nowa konfiguracja
Delete Setup ||| Usuń konfigurację
Planned / Future Updates ||| Planowane / przyszłe aktualizacje
•  More launcher languages will be added over time (English, Russian, Spanish, French, Turkish, Polish, Portuguese and Simplified Chinese are already available). ||| •  Z czasem będą dodawane kolejne języki launchera (angielski, rosyjski, hiszpański, francuski, turecki, polski, portugalski i chiński uproszczony są już dostępne).
•  The Kelvaroq runner will be added. It is still being built by its own developer and will be added here once it is published. ||| •  Zostanie dodany runner Kelvaroq. Jest jeszcze tworzony przez swojego autora i pojawi się tutaj po publikacji.
•  Runner updates will be supported, and the launcher will be kept up to date with them. ||| •  Aktualizacje runnerów będą wspierane, a launcher będzie z nimi na bieżąco aktualizowany.
Release Notes ||| Informacje o wydaniu
Buy me a coffee ||| Postaw mi kawę
Runner: {0}. Check Update, Build, then Play. ||| Runner: {0}. Sprawdź aktualizację, Zbuduj, a następnie Graj.
Set up once: pick a runner and its settings. After that it is just Check Update, Build and Play. ||| Skonfiguruj raz: wybierz runnera i jego ustawienia. Potem wystarczy Sprawdź aktualizację, Zbuduj i Graj.
Darner has nothing to build: Update downloads darner.exe. ||| Darner nie ma nic do zbudowania: Aktualizuj pobiera darner.exe.
Setup saved. Press Check Update. ||| Konfiguracja zapisana. Naciśnij Sprawdź aktualizację.
This setup uses the build "{0}". There is nothing to update. ||| Ta konfiguracja używa kompilacji „{0}”. Nie ma nic do aktualizacji.
The build "{0}" is no longer kept. Use the gear > New Setup. ||| Kompilacja „{0}” nie jest już przechowywana. Użyj koła zębatego > Nowa konfiguracja.
Checking... ||| Sprawdzanie...
darner.exe is not downloaded yet. Press Update. ||| darner.exe nie został jeszcze pobrany. Naciśnij Aktualizuj.
A new release is available ({0}). Press Update. ||| Dostępne jest nowe wydanie ({0}). Naciśnij Aktualizuj.
A new release is available. Press Update. ||| Dostępne jest nowe wydanie. Naciśnij Aktualizuj.
Up to date. ||| Aktualne.
Not installed yet. Press Update to download it, then Build. ||| Jeszcze nie zainstalowano. Naciśnij Aktualizuj, aby pobrać, a następnie Zbuduj.
This Custom Runner has no GitHub URL yet. Use the gear > Change Settings. ||| Ten własny runner nie ma jeszcze adresu URL GitHub. Użyj koła zębatego > Zmień ustawienia.
Could not read the latest release. ||| Nie udało się odczytać najnowszego wydania.
Could not check (offline or git missing). ||| Nie udało się sprawdzić (brak sieci lub brak git).
Could not check: {0} ||| Nie udało się sprawdzić: {0}
Rename runner ||| Zmień nazwę runnera
Name for this Custom Runner: ||| Nazwa tego własnego runnera:
OK ||| OK
Cancel ||| Anuluj
Next ||| Dalej
1. Choose the runner for Quick Play: ||| 1. Wybierz runnera do szybkiej gry:
Darner: DLSS settings ||| Darner: ustawienia DLSS
{0}: Custom Runner settings ||| {0}: ustawienia własnego runnera
{0}: Recommended settings & Launch options ||| {0}: zalecane ustawienia i opcje uruchamiania
Save and finish setup ||| Zapisz i zakończ konfigurację
Save and close ||| Zapisz i zamknij
Enter the GitHub URL of this Custom Runner first. ||| Najpierw wprowadź adres URL GitHub tego własnego runnera.
Delete the Quick Play setup? Installed runners and their settings are kept. ||| Usunąć konfigurację szybkiej gry? Zainstalowane runnery i ich ustawienia zostaną zachowane.
Start a new setup? It replaces the current one. ||| Rozpocząć nową konfigurację? Zastąpi ona obecną.
# ---- nvidia page
  by TrustNo1-Coder |||   autor: TrustNo1-Coder
Formerly Nvidia - VIctory: renamed to Darner, but it still runs the same. Best with Nvidia. Install downloads the newest darner.exe from the Darner releases on Codefloe; Play with Framegen starts it and shows its log below. ||| Dawniej Nvidia - VIctory: zmieniono nazwę na Darner, ale działa tak samo. Najlepszy z Nvidia. „Zainstaluj” pobiera najnowszy darner.exe z wydań Darner na Codefloe; „Graj z Framegen” uruchamia go i pokazuje jego dziennik poniżej.
1. Get the runner ||| 1. Pobierz runnera
Install ▾ ||| Zainstaluj ▾
Install last ||| Zainstaluj najnowszą
Install old ||| Zainstaluj starszą
Downloads the newest darner.exe. ||| Pobiera najnowszy darner.exe.
Install last downloads the newest darner.exe. Install old lets you pick an earlier release. Both ask where to save it. ||| „Zainstaluj najnowszą” pobiera najnowszy darner.exe. „Zainstaluj starszą” pozwala wybrać wcześniejsze wydanie. W obu przypadkach zapytamy, gdzie zapisać.
Pick an earlier release of darner.exe, for when the newest one is broken. ||| Wybierz wcześniejsze wydanie darner.exe — na wypadek, gdy najnowsze jest uszkodzone.
Install an older version ||| Instalacja starszej wersji
Choose a release of darner.exe to download: ||| Wybierz wydanie darner.exe do pobrania:
Loading releases... ||| Ładowanie wydań...
Could not load the releases: {0} ||| Nie udało się załadować wydań: {0}
No releases with a darner.exe were found. ||| Nie znaleziono wydań z plikiem darner.exe.
{0}  (installed) ||| {0}  (zainstalowano)
Check for updates ||| Sprawdź aktualizacje
Checks whether the runner has a newer release. ||| Sprawdza, czy runner ma nowsze wydanie.
2. Play ||| 2. Graj
Play with Framegen ||| Graj z Framegen
Starts the downloaded darner.exe. ||| Uruchamia pobrany darner.exe.
Stop ||| Zatrzymaj
3. DLSS settings ||| 3. Ustawienia DLSS
The same settings as the game's F1 menu, saved to darner-settings.txt (only these are changed; the rest of the file stays as it is). Applies at the next start. ||| Te same ustawienia co w menu F1 gry, zapisywane w darner-settings.txt (zmieniane są tylko one; reszta pliku pozostaje bez zmian). Stosowane przy następnym uruchomieniu.
To change these settings, install the Darner runner and run the game once. The settings file is created automatically when it runs. ||| Aby zmienić te ustawienia, zainstaluj runnera Darner i uruchom grę raz. Plik ustawień tworzy się automatycznie przy uruchomieniu.
FRAME GENERATION ||| GENEROWANIE KLATEK
FRAME GEN TYPE ||| TYP GENEROWANIA KLATEK
FRAME RATE CAP ||| LIMIT KLATEK
CONSOLE ||| KONSOLA
SERIES X PICTURE ||| OBRAZ SERIES X
SERIES S PICTURE (sets the DLSS mode) ||| OBRAZ SERIES S (ustawia tryb DLSS)
DLSS MODEL ||| MODEL DLSS
MFG Unlocker (mod, RTX 20/30) ||| MFG Unlocker (mod, RTX 20/30)
A mod, not from this project: DLSS frame generation on RTX 20 and 30 cards. ||| Mod, spoza tego projektu: generowanie klatek DLSS na kartach RTX 20 i 30.
FPS at the top ||| FPS na górze
Shows the frame rate at the top of the picture. ||| Pokazuje liczbę klatek na górze obrazu.
Stats panel (F3) ||| Panel statystyk (F3)
The stats panel in the game. ||| Panel statystyk w grze.
Fullscreen (no border) ||| Pełny ekran (bez ramki)
Mouse capture ||| Przechwytywanie myszy
Mouse and keyboard ||| Mysz i klawiatura
Plays with mouse and keyboard (F1 > KEY BINDINGS in the game changes the keys). ||| Gra z myszą i klawiaturą (klawisze zmienisz w grze: F1 > KEY BINDINGS).
Keybinds ||| Klawisze
Preload shaders (next start only) ||| Wstępne ładowanie shaderów (tylko następny start)
Makes every shader before the game starts: takes a while, maybe a long time. Done once, at the next Play with Framegen. ||| Tworzy wszystkie shadery przed startem gry: trochę to trwa, czasem długo. Wykonywane raz, przy następnym „Graj z Framegen”.
Other settings ||| Inne ustawienia
The rest of the game's F1 menu: picture tweaks, controls and performance switches. Saved with the same Save button. ||| Reszta menu F1 gry: poprawki obrazu, sterowanie i przełączniki wydajności. Zapisywane tym samym przyciskiem Zapisz ustawienia.
Save settings ||| Zapisz ustawienia
Tip: once you are inside the game, press F1 to open the game's own settings menu (DLSS, frame generation, frame rate cap and more). ||| Wskazówka: gdy jesteś już w grze, naciśnij F1, aby otworzyć jej własne menu ustawień (DLSS, generowanie klatek, limit klatek i więcej).
Log ||| Dziennik
Installed: {0} (release {1}) ||| Zainstalowano: {0} (wydanie {1})
Installed: {0} ||| Zainstalowano: {0}
Not installed yet. Click Install. ||| Jeszcze nie zainstalowano. Kliknij Zainstaluj.
Downloading darner.exe... ||| Pobieranie darner.exe...
Downloading darner.exe... {n0}% ||| Pobieranie darner.exe... {n0}%
Downloading darner.exe... {n0} MB ||| Pobieranie darner.exe... {n0} MB
Install failed: {0} ||| Instalacja nie powiodła się: {0}
Latest release: {0}. The installed version is unknown: click Install to update. ||| Najnowsze wydanie: {0}. Zainstalowana wersja jest nieznana: kliknij Zainstaluj, aby zaktualizować.
Up to date (release {0}). ||| Aktualne (wydanie {0}).
An update is available ({0} -> {1}). Click Install to update. ||| Dostępna jest aktualizacja ({0} -> {1}). Kliknij Zainstaluj, aby zaktualizować.
Could not check (offline?). ||| Nie udało się sprawdzić (brak sieci?).
Loaded from {0} ||| Wczytano z {0}
Saved. Applies at the next start of darner.exe. ||| Zapisano. Zostanie zastosowane przy następnym uruchomieniu darner.exe.
Could not save: {0} ||| Nie udało się zapisać: {0}
Choose the folder with your game files and exe ||| Wybierz folder z plikami gry i plikiem exe
darner.exe must be downloaded into the folder where your game files and the game's exe are (the folder that contains game_scarlett_master.exe). ||| darner.exe trzeba pobrać do folderu, w którym znajdują się pliki gry i jej plik exe (folder zawierający game_scarlett_master.exe).
Next, choose that folder. ||| Teraz wybierz ten folder.
# ---- keybinds window
Mouse and keyboard defaults (Darner) ||| Domyślne ustawienia myszy i klawiatury (Darner)
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. They are saved in bindings.ini in {0}. ||| Włącz „Mysz i klawiatura” i zapisz. W grze naciśnij F1 > Key bindings (mouse and keyboard), aby zmienić klawisze. Są zapisywane w bindings.ini w {0}.
Sensitivity ||| Czułość
Move up ||| Ruch do przodu
Move down ||| Ruch do tyłu
Move left ||| Ruch w lewo
Move right ||| Ruch w prawo
Right trigger (RT) ||| Prawy spust (RT)
Left trigger (LT) ||| Lewy spust (LT)
Left bumper (LB) ||| Lewy bumper (LB)
Right bumper (RB) ||| Prawy bumper (RB)
Left stick click (LS) ||| Kliknięcie lewego drążka (LS)
Right stick click (RS) ||| Kliknięcie prawego drążka (RS)
Menu ||| Menu
View ||| Widok
D-pad up ||| Krzyżak w górę
D-pad down ||| Krzyżak w dół
D-pad left ||| Krzyżak w lewo
D-pad right ||| Krzyżak w prawo
# ---- port status
Data is fetched live from  ||| Dane pobierane są na żywo z
Loading... ||| Ładowanie...
Refresh ||| Odśwież
Overall progress · closest effort to playable ||| Ogólny postęp · najbliżej grywalności
Top 3 avg: --% ||| Średnia top 3: --%
Top 3 avg: {0}% · Reached: {1} ||| Średnia top 3: {0}% · Osiągnięto: {1}
Story progress ||| Postęp fabuły
Rendering ||| Renderowanie
Performance ||| Wydajność
Stability ||| Stabilność
What changed ||| Co się zmieniło
Click any runner to open its GitHub repository in your browser. ||| Kliknij dowolnego runnera, aby otworzyć jego repozytorium GitHub w przeglądarce.
Open GitHub ↗ ||| Otwórz GitHub ↗
Standalone program. Opens its GitHub repository. ||| Samodzielny program. Otwiera jego repozytorium GitHub.
Report a test ||| Zgłoś test
Failed to load: {0} ||| Nie udało się załadować: {0}
# ---- save and mods
All Victory-based runners support this page. ||| Tę stronę obsługują wszystkie runnery oparte na Victory.
Save folder ||| Folder zapisów
Found automatically: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Znajdowany automatycznie: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. Title ID jest inny na każdym komputerze, więc launcher ustala go za Ciebie. Folderu nie można tu zmienić.
Open save folder ||| Otwórz folder zapisów
No save folder yet. Install the Darner runner and run the game once; the folder is created automatically. ||| Nie ma jeszcze folderu zapisów. Zainstaluj runnera Darner i uruchom grę raz; folder tworzy się automatycznie.
Only works with the Darner based runner. ||| Działa tylko z runnerem opartym na Darner.
Mods folder ||| Folder modów
%LOCALAPPDATA%\darner\mods. The launcher creates it if it is missing. The runner loads every .dll in it at the next start. The folder cannot be changed here. ||| %LOCALAPPDATA%\darner\mods. Launcher tworzy go, jeśli go nie ma. Runner ładuje każdy plik .dll z niego przy następnym uruchomieniu. Folderu nie można tu zmienić.
Open mods folder ||| Otwórz folder modów
No mods are installed. ||| Nie zainstalowano żadnych modów.
Installed in the mods folder: {0} ||| Zainstalowane w folderze modów: {0}
The mods folder could not be created: {0} ||| Nie udało się utworzyć folderu modów: {0}
Open folder ||| Otwórz folder
Could not open the folder: {0} ||| Nie udało się otworzyć folderu: {0}
# ---- settings
Configure your game directory, executable path, storage, and launcher updates. ||| Skonfiguruj folder gry, ścieżkę do pliku wykonywalnego, pamięć i aktualizacje launchera.
Check for Updates ||| Sprawdź aktualizacje
Auto Update: OFF ||| Autoaktualizacja: WYŁ
Auto Update: ON ||| Autoaktualizacja: WŁ
Current version ||| Bieżąca wersja
Current version: v{0} ||| Bieżąca wersja: v{0}
Update Now ||| Aktualizuj teraz
Game Folder ||| Folder gry
Select Game Folder ||| Wybierz folder gry
Game Executable ||| Plik wykonywalny gry
Select Game Exe ||| Wybierz exe gry
Custom Runners ||| Własne runnery
Three slots for your own runners. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| Trzy sloty na własne runnery. Wprowadź adres URL repozytorium GitHub bez „.git” na końcu. Przykład: https://github.com/Marvisak/VIctory
Recommended Settings & Launch Options ||| Zalecane ustawienia i opcje uruchamiania
What each runner's project recommends (pick your GPU on the Launch screen) and your own extra arguments and variables for it. Yours win over the recommended ones. ||| To, co zaleca projekt każdego runnera (wybierz GPU na ekranie uruchamiania) oraz Twoje dodatkowe argumenty i zmienne. Twoje mają pierwszeństwo przed zalecanymi.
Recommended settings ||| Zalecane ustawienia
Recommended settings: ON ||| Zalecane ustawienia: WŁ
Recommended settings: OFF ||| Zalecane ustawienia: WYŁ
Launch options ||| Opcje uruchamiania
RUNNER ||| RUNNER
EXTRA ARGUMENTS ||| DODATKOWE ARGUMENTY
Added after the runner's own arguments, e.g. --console series-s ||| Dodawane po własnych argumentach runnera, np. --console series-s
ENVIRONMENT VARIABLES ||| ZMIENNE ŚRODOWISKOWE
Name ||| Nazwa
Value ||| Wartość
Remove ||| Usuń
None yet. Add one, or paste a list of NAME=value lines. ||| Jeszcze nic. Dodaj zmienną lub wklej listę wierszy NAZWA=wartość.
+ Add ||| + Dodaj
Add a variable ||| Dodaj zmienną
Paste list ||| Wklej listę
Add NAME=value lines from the clipboard ||| Dodaj wiersze NAZWA=wartość ze schowka
Copy list ||| Kopiuj listę
Copy these variables as NAME=value lines ||| Skopiuj te zmienne jako wiersze NAZWA=wartość
Remove all ||| Usuń wszystkie
Remove every variable for this runner ||| Usuń wszystkie zmienne tego runnera
Storage & Cache ||| Pamięć i pamięć podręczna
Installed runners, the pipeline / shader cache and custom folders. Cool Start resets everything. ||| Zainstalowane runnery, pamięć podręczna potoków / shaderów i własne foldery. Cool Start resetuje wszystko.
Cool Start (Reset) ||| Cool Start (reset)
Delete all runners, cache, and Americas Launcher local files to start fresh ||| Usuń wszystkie runnery, pamięć podręczną i pliki lokalne Americas Launcher, aby zacząć od nowa
Refresh Sizes ||| Odśwież rozmiary
Custom Directories ||| Własne foldery
Runners Folder ||| Folder runnerów
Browse... ||| Przeglądaj...
Reset ||| Resetuj
Pipeline Cache ||| Pamięć podręczna potoków
Pipeline / Shader Cache ||| Pamięć podręczna potoków / shaderów
Delete Cache ||| Usuń pamięć podręczną
Installed Runners ||| Zainstalowane runnery
Delete ||| Usuń
Review Before Build: OFF ||| Przegląd przed budową: WYŁ
Review Before Build: ON ||| Przegląd przed budową: WŁ
Splits Install / Update into Update Source (downloads the runner with git, builds and runs nothing) and Build (builds the downloaded source without updating it), so a runner's new code can be checked before it is built. ||| Dzieli „Zainstaluj / Aktualizuj” na „Aktualizuj źródła” (pobiera runnera przez git, nic nie buduje ani nie uruchamia) i „Zbuduj” (buduje pobrane źródła bez ich aktualizacji), aby nowy kod runnera można było sprawdzić przed zbudowaniem.
Select Custom Runners Directory ||| Wybierz folder na własne runnery
Select Custom Pipeline / Shader Cache Directory ||| Wybierz folder na pamięć podręczną potoków / shaderów
Select the game folder ||| Wybierz folder gry
Select the game exe (Game.exe) ||| Wybierz exe gry (Game.exe)
Recommended settings are disabled for Darner (the runner manages its own settings). ||| Zalecane ustawienia są wyłączone dla Darner (runner sam zarządza swoimi ustawieniami).
GPU is set to Off — recommended settings are disabled. ||| GPU ustawiono na Wył. — zalecane ustawienia są wyłączone.
This runner has no recommended settings. ||| Ten runner nie ma zalecanych ustawień.
Arguments: {0} ||| Argumenty: {0}
Environment variables: none. ||| Zmienne środowiskowe: brak.
Environment variables: ||| Zmienne środowiskowe:
No runners are installed yet. Install one on the Launch page first. ||| Nie zainstalowano jeszcze żadnych runnerów. Najpierw zainstaluj jednego na stronie uruchamiania.
Nothing to paste: copy lines like NAME=value first. ||| Nie ma czego wkleić: najpierw skopiuj wiersze typu NAZWA=wartość.
Nothing to copy yet. ||| Nie ma jeszcze czego kopiować.
Copied {n0} variable(s) to the clipboard. ||| Skopiowano do schowka zmienne: {n0}.
Could not copy: {0} ||| Nie udało się skopiować: {0}
Not saved: {0} ||| Nie zapisano: {0}
Saved. No launch options. It starts normally. ||| Zapisano. Brak opcji uruchamiania. Startuje normalnie.
No launch options. It starts normally. ||| Brak opcji uruchamiania. Startuje normalnie.
Saved. {n0} variable(s), arguments: {1}. ||| Zapisano. Zmienne: {n0}, argumenty: {1}.
Saved. {n0} variable(s). ||| Zapisano. Zmienne: {n0}.
{n0} variable(s), arguments: {1}. ||| Zmienne: {n0}, argumenty: {1}.
{n0} variable(s). ||| Zmienne: {n0}.
Add a name. ||| Podaj nazwę.
A name cannot contain =. ||| Nazwa nie może zawierać znaku =.
This name is already in a row above. ||| Ta nazwa jest już w wierszu powyżej.
# ---- launcher update
No releases published yet (current: v{0}). ||| Nie opublikowano jeszcze żadnych wydań (bieżąca: v{0}).
Update available: {0} (current: v{1}). ||| Dostępna aktualizacja: {0} (bieżąca: v{1}).
You are up to date (v{0}). ||| Masz aktualną wersję (v{0}).
Latest release: {0} (current: v{1}). ||| Najnowsze wydanie: {0} (bieżąca: v{1}).
Could not check for updates: {0} ||| Nie udało się sprawdzić aktualizacji: {0}
Update failed: {0} ||| Aktualizacja nie powiodła się: {0}
Update {0} found, but its download is not ready yet. ||| Znaleziono aktualizację {0}, ale plik do pobrania nie jest jeszcze gotowy.
Updating to {0}... the launcher restarts by itself. ||| Aktualizacja do {0}... launcher uruchomi się ponownie samodzielnie.
Updating to {0}: {1} ||| Aktualizacja do {0}: {1}
Auto Update failed: {0} ||| Autoaktualizacja nie powiodła się: {0}
Downloading update... ||| Pobieranie aktualizacji...
Extracting update... ||| Rozpakowywanie aktualizacji...
Restarting launcher... ||| Ponowne uruchamianie launchera...
Downloading update... {0}% ||| Pobieranie aktualizacji... {0}%
Checking the download... ||| Sprawdzanie pobranego pliku...
Installing update... ||| Instalowanie aktualizacji...
# ---- dialogs
Error ||| Błąd
Cool Start (Clean Reset) ||| Cool Start (pełny reset)
Cool Start will delete all installed runners (Victory / XCL), pipeline/shader cache, and reset Americas Launcher local files. ||| Cool Start usunie wszystkie zainstalowane runnery (Victory / XCL), pamięć podręczną potoków/shaderów i zresetuje pliki lokalne Americas Launcher.
Are you sure you want to start fresh? ||| Czy na pewno chcesz zacząć od nowa?
Cool Start complete. All runners and local files have been reset. ||| Cool Start zakończony. Wszystkie runnery i pliki lokalne zostały zresetowane.
Cool Start failed: {0} ||| Cool Start nie powiódł się: {0}
Remove all {n0} environment variable(s) for {1}? ||| Usunąć wszystkie zmienne środowiskowe ({n0}) dla {1}?
Remove all variables ||| Usuń wszystkie zmienne
Failed to delete pipeline cache: {0} ||| Nie udało się usunąć pamięci podręcznej potoków: {0}
Failed to delete {0}: {1} ||| Nie udało się usunąć {0}: {1}
No GitHub URL is set for this runner yet. ||| Dla tego runnera nie ustawiono jeszcze adresu URL GitHub.
Could not open browser: {0} ||| Nie udało się otworzyć przeglądarki: {0}
Before you launch ||| Przed uruchomieniem
Before the game starts: ||| Zanim gra się uruchomi:
• The Pipeline option no longer exists. The game already collects its cache while you play. By the second or third time you play, the pipelines are built. ||| • Opcja Pipeline już nie istnieje. Gra sama zbiera pamięć podręczną podczas grania. Do drugiego lub trzeciego uruchomienia potoki zostają zbudowane.
• The Xbox Series S / X option does not work with some runners. If you get a black screen or a crash, try the other Xbox Series version. ||| • Opcja Xbox Series S / X nie działa z niektórymi runnerami. Jeśli pojawi się czarny ekran lub awaria, spróbuj drugiej wersji Xbox Series.
• Using each runner's recommended settings is advised. You can see the recommended settings and what they do in Settings. ||| • Zaleca się używanie zalecanych ustawień każdego runnera. Zalecane ustawienia i ich działanie zobaczysz w Ustawieniach.
What limits FPS (F2) ||| Co ogranicza FPS (F2)
A line at the top says what holds the frame rate back (the card, the CPU, shaders still being made) and what may help. F2 turns it on or off while you play. ||| Wiersz u góry pokazuje, co ogranicza liczbę klatek (karta, procesor, wciąż tworzone shadery) i co może pomóc. F2 włącza i wyłącza go podczas grania.
Controls ||| Sterowanie
Auto: Controller prompts, keyboard ones when mouse and keyboard is on. Gamepad, DualSense: Controllers only. Keyboard: The game always sees the keyboard and mouse. ||| Auto: podpowiedzi kontrolera, a przy włączonej myszy i klawiaturze — klawiaturowe. Gamepad, DualSense: tylko kontrolery. Keyboard: gra zawsze widzi klawiaturę i mysz.
Vehicle auto-center ||| Autocentrowanie w pojeździe
On: The game swings the camera back behind a vehicle you drive. Off: The camera stays where you turned it. ||| Wł.: gra odchyla kamerę z powrotem za pojazd, którym jedziesz. Wył.: kamera pozostaje tam, gdzie ją obróciłeś.
English keyboard ||| Angielski układ klawiatury
On: An english keyboard layout is used in the game window, so another language input does not take the keys. ||| Wł.: w oknie gry używany jest angielski układ klawiatury, aby wprowadzanie w innym języku nie przejmowało klawiszy.
GPU (part of its name) ||| GPU (część nazwy)
Which graphics card runs the game, on a pc with more than one. Auto lets windows and the game pick. ||| Która karta graficzna uruchamia grę na komputerze z kilkoma kartami. Auto pozostawia wybór Windows i grze.
Frame gen paused in movies ||| Generowanie klatek wstrzymane w filmach
On: Frame generation pauses while the game plays a movie. In the world the game works on a movie nearly every frame, so on may leave frame generation off the whole time. ||| Wł.: generowanie klatek jest wstrzymywane, gdy gra odtwarza film. W świecie gry gra pracuje nad filmem niemal w każdej klatce, więc „wł.” może pozostawić generowanie klatek wyłączone przez cały czas.
Force 3x on RTX 40 (mod) ||| Wymuś 3x na RTX 40 (mod)
RTX 40: 3x DLSS frame gen through MFG unlocker (a mod). No flip metering on RTX 40: Pacing is less even than 2x. If the card gives fewer, 2x stays. Applies at next start. ||| RTX 40: generowanie klatek DLSS 3x przez MFG unlocker (mod). Brak flip metering na RTX 40: tempo klatek mniej równe niż przy 2x. Jeśli karta daje mniej, pozostaje 2x. Stosowane przy następnym uruchomieniu.
Light estimate ||| Szacowanie światła
Light for places the game lights with its ray tracing, made without it. Higher is brighter in shade. Off: None, so rooms and shadows are darker. ||| Światło dla miejsc, które gra oświetla śledzeniem promieni, tworzone bez niego. Wyższe jest jaśniejsze w cieniu. Off: brak, więc pomieszczenia i cienie są ciemniejsze.
Gray shadow lift ||| Rozjaśnienie szarych cieni
Brightens dark scene pixels before the interface. 0% is off, 100% is the maximum gray lift. Applies live and saves without restarting. ||| Rozjaśnia ciemne piksele sceny przed interfejsem. 0% to wył., 100% to maksymalne rozjaśnienie. Stosowane na bieżąco i zapisywane bez ponownego uruchamiania.
Neutral probe light ||| Neutralne światło sond
On: Plain gray light where the light estimate has none, in place of a coloured cast. No effect with ray tracing on or light estimate off. ||| Wł.: zwykłe szare światło tam, gdzie szacowanie światła go nie ma, zamiast kolorowego odcienia. Bez efektu przy włączonym śledzeniu promieni lub wyłączonym szacowaniu światła.
Reflection estimate ||| Szacowanie odbić
On: Reflections get a stand-in for what they would show, in place of the sky. It can take odd colours: Off if reflections look wrong. ||| Wł.: odbicia otrzymują namiastkę tego, co by pokazały, zamiast nieba. Mogą przyjmować dziwne kolory: wyłącz, jeśli odbicia wyglądają źle.
Fog cap ||| Limit światła mgły
The most light the fog and haze may have. Lower keeps fog from glowing too bright. None: As the game makes it. ||| Najwięcej światła, jakie mogą mieć mgła i zamglenie. Niżej — mgła nie świeci zbyt jasno. None: tak, jak robi to gra.
Ray tracing ||| Śledzenie promieni
The ray tracing of the game: Light, shadows, reflections. Looks best, but slower, and it needs more card memory. Off: Light estimate stands in. ||| Śledzenie promieni w grze: światło, cienie, odbicia. Wygląda najlepiej, ale jest wolniejsze i potrzebuje więcej pamięci karty. Off: zastępuje je szacowanie światła.
Water light ||| Światło wody
On: The water gets the light of its own depth. Off: The water is darker and bluer, a little faster. ||| Wł.: woda otrzymuje światło własnej głębi. Wył.: woda jest ciemniejsza i bardziej niebieska, nieco szybciej.
Face relocation and heat haze ||| Przenoszenie twarzy i drżenie powietrza
Left out: Two steps of the game are skipped, the face relocation and the heat haze. Faster, and they broke the picture on some cards. Run: The game does both. ||| Left out: dwa kroki gry są pomijane — przenoszenie twarzy i drżenie powietrza. Szybciej; na niektórych kartach psuły obraz. Run: gra wykonuje oba.
Repainted textures ||| Przemalowane tekstury
Textures the game paints again without saying so are looked at this often. Oftener shows changes sooner, but costs time. Off: The usual checks. ||| Tekstury, które gra przemalowuje po cichu, są sprawdzane tak często. Częściej — zmiany widać szybciej, ale kosztuje to czas. Off: zwykłe sprawdzenia.
Early depth test ||| Wczesny test głębi
On: Pixels hidden behind others are dropped before they are coloured, as on the console. Faster. Off is for tests. ||| Wł.: piksele ukryte za innymi są odrzucane przed pokolorowaniem, jak na konsoli. Szybciej. Wył. służy do testów.
Skip big copy-backs ||| Pomijaj duże kopie zwrotne
On: What shaders write into big buffers stays on the card, not copied back to the pc each frame. Faster. Off only to test a missing part of the picture. ||| Wł.: to, co shadery zapisują do dużych buforów, zostaje na karcie i nie jest kopiowane z powrotem do komputera w każdej klatce. Szybciej. Wyłączaj tylko po to, by sprawdzić brakujący fragment obrazu.
Soft views (no cut freezes) ||| Miękkie widoki (bez zacięć na przerywnikach)
On: Memory the game maps twice is kept as copies, not as windows views, which froze the game at cuts. ||| Wł.: pamięć, którą gra mapuje dwukrotnie, jest przechowywana jako kopie, a nie jako widoki okien, które zawieszały grę na przerywnikach.
Texture no wait ||| Tekstury bez oczekiwania
On: A texture still loading is shown with what is there, not waited for. Fewer stalls, a blurry texture for a moment. ||| Wł.: wciąż ładująca się tekstura jest pokazywana w takim stanie, w jakim jest, bez czekania. Mniej przestojów, przez chwilę rozmyta tekstura.
Relay (speed, triangles) ||| Przekazywanie (szybkość, trójkąty)
Sends the drawing of the game to the card from a thread of ours. Higher stages are faster, and may show broken triangles on some pcs: Lower it if they do. ||| Wysyła rysowanie gry do karty z naszego wątku. Wyższe poziomy są szybsze i na niektórych komputerach mogą pokazywać uszkodzone trójkąty: jeśli tak, zmniejsz.
Card steps ||| Kroki na karcie
Steps that waited for the card on the CPU are done on the card in order. Higher stages are faster: Lower it if the picture breaks. ||| Kroki, które czekały na kartę na procesorze, są wykonywane na karcie po kolei. Wyższe poziomy są szybsze: zmniejsz, jeśli obraz się psuje.
Constants after placed copies ||| Stałe po umieszczonych kopiach
On: A fill that reads what a copy just wrote takes it from the card, not after a wait. Faster on some pcs. ||| Wł.: wypełnienie, które odczytuje to, co właśnie zapisała kopia, pobiera to z karty, a nie po oczekiwaniu. Szybsze na niektórych komputerach.
Narrow GPU barriers ||| Wąskie bariery GPU
On: The waits between GPU work cover only what is used, not everything. Can be faster. A test: Off if the picture breaks. ||| Wł.: oczekiwania między pracą GPU obejmują tylko to, co jest używane, a nie wszystko. Może być szybsze. Test: wyłącz, jeśli obraz się psuje.
Indirect batch ||| Partie pośrednich wywołań
Draws the game has the card work out are sent in batches. Higher stages batch more: Faster. Lower it if parts of the picture go missing. ||| Rysunki, których obliczenie gra zleca karcie, są wysyłane w partiach. Wyższe poziomy łączą więcej: szybciej. Zmniejsz, jeśli znikają fragmenty obrazu.
Card compares from (KB) ||| Porównania na karcie od (KB)
The smallest game buffer checked for changes on the card in place of the CPU. 64 checks more of them there: Less CPU time, more card memory. ||| Najmniejszy bufor gry sprawdzany pod kątem zmian na karcie zamiast na procesorze. 64 sprawdza ich tam więcej: mniej czasu procesora, więcej pamięci karty.
Constants heap in place ||| Sterta stałych w miejscu
On: The small graphics heap of the game lives in card memory in place, not as copies. A test: Off if the picture breaks. ||| Wł.: mała sterta graficzna gry znajduje się w pamięci karty w miejscu, a nie jako kopie. Test: wyłącz, jeśli obraz się psuje.
Thin lists ||| Cienkie listy
Video memory limit ||| Limit pamięci wideo
Caps the video memory the game uses, leaving room for other programs. A number in MB, at least 2048. Empty: Windows' budget. ||| Ogranicza pamięć wideo używaną przez grę, zostawiając miejsce dla innych programów. Liczba w MB, co najmniej 2048. Puste: budżet Windows.
Clear shader cache ||| Wyczyść pamięć podręczną shaderów
On: Deletes the translated shaders at start, so they are built again. Use after an update breaks the picture. ||| Wł.: usuwa przetłumaczone shadery przy starcie, aby zostały zbudowane ponownie. Użyj, gdy aktualizacja popsuła obraz.
Preload shaders ||| Wstępne ładowanie shaderów
On: Builds all shaders before the game starts. Fewer stutters later, but a long first wait. ||| Wł.: buduje wszystkie shadery przed startem gry. Później mniej zacięć, ale długie pierwsze oczekiwanie.
On: The drawing calls of the game are recorded on our threads. Usually faster. Frame generation needs it, or async submit. ||| Wł.: wywołania rysowania gry są rejestrowane w naszych wątkach. Zwykle szybciej. Potrzebuje tego generowanie klatek — lub asynchronicznego wysyłania.
Join parts ||| Łączenie części
How many parts of the game work are sent to the card as one. 8 sends fewer, bigger pieces: Less CPU time. ||| Ile części pracy gry jest wysyłanych do karty jako jedna. 8 wysyła mniej, większych porcji: mniej czasu procesora.
Async submit (frame gen without thin) ||| Wysyłanie asynchroniczne (gen. klatek bez cienkich list)
On: Work for the card is sent from a thread of ours, in order. Lets frame generation run with thin lists off. ||| Wł.: praca dla karty jest wysyłana z naszego wątku, po kolei. Pozwala generowaniu klatek działać przy wyłączonych cienkich listach.
Controls and display ||| Sterowanie i ekran
Frame generation ||| Generowanie klatek
Performance (advanced) ||| Wydajność (zaawansowane)
Picture ||| Obraz
Hardware ray tracing ||| Sprzętowe śledzenie promieni
The rays of the game on the ray tracing cores of the card. A trial: in place of Ray tracing above, not with it. The ray tracing shaders are translated again. ||| Promienie gry na rdzeniach śledzenia promieni karty. Próba: zamiast Śledzenia promieni powyżej, nie razem z nim. Shadery śledzenia promieni są tłumaczone ponownie.
More options ||| Więcej opcji
Delete darner.exe in folder ||| Usuń darner.exe w folderze
Deletes the darner.exe in the folder you chose. ||| Usuwa darner.exe w wybranym przez Ciebie folderze.
Stop the game before deleting darner.exe. ||| Zatrzymaj grę przed usunięciem darner.exe.
There is no darner.exe to delete yet. Install the runner first. ||| Nie ma jeszcze darner.exe do usunięcia. Najpierw zainstaluj runnera.
Could not delete darner.exe: {0} ||| Nie udało się usunąć darner.exe: {0}
1. Custom Runner 1 ||| 1. Własny runner 1
2. Custom Runner 2 ||| 2. Własny runner 2
3. Custom Runner 3 ||| 3. Własny runner 3
1. Get FoxHound ||| 1. Pobierz FoxHound
1080p to 1440p ||| 1080p do 1440p
1113x626 (Balanced) ||| 1113x626 (Zrównoważony)
1280x720 (Quality) ||| 1280x720 (Jakość)
2. Game Settings ||| 2. Ustawienia gry
3. Settings ||| 3. Ustawienia
30 (the game) ||| 30 (gra)
640x360 (Ultra Performance, fastest) ||| 640x360 (Ultra wydajność, najszybszy)
6x (most) ||| 6x (maksimum)
960x540 (Performance) ||| 960x540 (Wydajność)
Auto ||| Auto
Auto (by mode) ||| Auto (wg trybu)
Balanced ||| Zrównoważony
DARK AREAS (number, e.g. 0.8) ||| CIEMNE OBSZARY (liczba, np. 0.8)
DISPLAY ||| EKRAN
DLAA (native) ||| DLAA (natywny)
Default ||| Domyślny
Downloads foxhound-windows-x64.zip from the latest release and unpacks it. ||| Pobiera foxhound-windows-x64.zip z najnowszego wydania i rozpakowuje go.
FRAME RATE ||| LICZBA KLATEK
FSR 3 (older cards) ||| FSR 3 (starsze karty)
Full (default) ||| Pełna (domyślnie)
GAME EXE (game_scarlett_master.exe) ||| EXE GRY (game_scarlett_master.exe)
Half ||| Połowiczna
High ||| Wysoka
Install ||| Zainstaluj
LOG (e.g. warn) ||| LOG (np. warn)
Launch Game ||| Uruchom grę
Low ||| Niska
Medium ||| Średnia
Needs a restart. Loading screens and menu art stay at full resolution on every setting. ||| Wymaga ponownego uruchomienia. Ekrany ładowania i grafika menu pozostają w pełnej rozdzielczości przy każdym ustawieniu.
None ||| Brak
Off ||| Wył.
Open FoxHound ||| Otwórz FoxHound
PROCESS PRIORITY ||| PRIORYTET PROCESU
PROFILE ||| PROFIL
Quality ||| Jakość
RESOLUTION ||| ROZDZIELCZOŚĆ
Releases page ||| Strona wydań
Runs standalone. Install downloads the FoxHound zip and unpacks it; Open FoxHound starts Foxhound.exe, which has its own settings window (press F1 in the game for its settings). ||| Działa samodzielnie. „Zainstaluj” pobiera archiwum zip FoxHound i rozpakowuje je; „Otwórz FoxHound” uruchamia Foxhound.exe, który ma własne okno ustawień (w grze naciśnij F1, aby otworzyć jej ustawienia).
STREAMLINE FOLDER (for DLSS; bin\x64 of NVIDIA's Streamline SDK) ||| FOLDER STREAMLINE (dla DLSS; bin\x64 z SDK Streamline firmy NVIDIA)
Series S (faster) ||| Series S (szybciej)
Starts Foxhound.exe. Its settings (resolution, DLSS, folders ...) are in its own window. ||| Uruchamia Foxhound.exe. Jego ustawienia (rozdzielczość, DLSS, foldery...) znajdują się w jego własnym oknie.
TEXTURE LOADING ||| ŁADOWANIE TEKSTUR
TEXTURE QUALITY (lower uses less video memory) ||| JAKOŚĆ TEKSTUR (niższa zużywa mniej pamięci wideo)
Ultra Performance ||| Ultra wydajność
VRAM LIMIT (GB, or auto) ||| LIMIT VRAM (GB lub auto)
WATER (value from launcher.ini) ||| WODA (wartość z launcher.ini)
Written as it is. Use the value your launcher.ini already has. ||| Zapisywane bez zmian. Użyj wartości, którą już masz w launcher.ini.
Americas Launcher crashed ||| Americas Launcher uległ awarii
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. ||| Włącz „Mysz i klawiatura” i zapisz. W grze naciśnij F1 > Key bindings (mouse and keyboard), aby zmienić klawisze.
Could not save: ||| Nie udało się zapisać:
Downloading FoxHound... ||| Pobieranie FoxHound...
Game exe (game_scarlett_master.exe) ||| Exe gry (game_scarlett_master.exe)
Run Foxhound.exe once first: the settings file is created then. ||| Najpierw uruchom Foxhound.exe raz: wtedy tworzony jest plik ustawień.
Saved. FoxHound uses them the next time it starts. ||| Zapisano. FoxHound użyje ich przy następnym uruchomieniu.
Streamline folder (bin\x64) ||| Folder Streamline (bin\x64)
Unpacking... ||| Rozpakowywanie...
The mods folder could not be created: ||| Nie udało się utworzyć folderu modów:
Could not check: ||| Nie udało się sprawdzić:
Custom Runner ||| Własny runner
Auto Update failed: ||| Autoaktualizacja nie powiodła się:
Could not check for updates: ||| Nie udało się sprawdzić aktualizacji:
Failed to load: ||| Nie udało się załadować:
Install failed: ||| Instalacja nie powiodła się:
Loaded from ||| Wczytano z
Update failed: ||| Aktualizacja nie powiodła się:
Could not load the FoxHound releases: {0} ||| Nie udało się wczytać wydań FoxHound: {0}
(experimental) ||| (eksperymentalne)
(installed) ||| (zainstalowana)
No releases with a foxhound zip were found. ||| Nie znaleziono wydań z plikiem zip foxhound.
Choose a FoxHound release to download: ||| Wybierz wydanie FoxHound do pobrania:
Install last downloads the newest stable FoxHound. Install old lets you pick any release, experimental ones included. ||| „Instaluj najnowszą” pobiera najnowszy stabilny FoxHound. „Instaluj starą” pozwala wybrać dowolne wydanie, także eksperymentalne.
Downloads the newest stable foxhound-windows-x64.zip. Experimental releases are not used. ||| Pobiera najnowszy stabilny foxhound-windows-x64.zip. Wydania eksperymentalne nie są używane.
Pick any FoxHound release, including experimental ones. ||| Wybierz dowolne wydanie FoxHound, także eksperymentalne.
Darner Save ||| Zapisy Darner
VIctory Based Runners Save ||| Zapisy runnerów opartych na VIctory
Darner Mods ||| Mody Darner
VIctory Based Runners Mods ||| Mody runnerów opartych na VIctory
Works with the Victory based runners. ||| Działa z runnerami opartymi na Victory.
No save folder yet. Run a Victory-based runner once; the folder is created automatically. ||| Nie ma jeszcze folderu zapisów. Uruchom runner oparty na Victory raz; folder tworzy się automatycznie.
Found automatically: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Znajdowany automatycznie: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. Title ID jest inny na każdym komputerze, więc launcher szuka go za Ciebie. Folderu nie można tu zmienić.
%LOCALAPPDATA%\victory\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\victory\mods. Launcher tworzy go, jeśli go brakuje. Folderu nie można tu zmienić.
# a problem in the question before a start: its title and what it says, each translated on its own
• {0}: {1} ||| • {0}: {1}
# Proton manager, Intel preset, notifications, and the slower-build warning
Manage Proton ||| Zarządzaj Protonem
Download a GE-Proton release, or delete one that is on this PC. ||| Pobiera wydanie GE-Proton albo usuwa takie, które jest na tym komputerze.
INTEL GRAPHICS ||| GRAFIKA INTEL
Intel preset: Mesa's shader cache gets its own folder and 10 GB instead of 1 GB, and on a PC with a second graphics card the game runs on the Intel one. ||| Ustawienie dla Intela: pamięć podręczna shaderów Mesy dostaje własny folder i 10 GB zamiast 1 GB, a na komputerze z drugą kartą graficzną gra działa na karcie Intela.
No Intel graphics card was found on this PC: turned on, only the shader cache settings are set, and other drivers ignore them. ||| Na tym komputerze nie znaleziono karty graficznej Intel: po włączeniu ustawiane są tylko ustawienia pamięci podręcznej shaderów, a inne sterowniki je pomijają.
This PC has an Intel graphics card and another one: turned on, the game runs on the Intel one. ||| Ten komputer ma kartę graficzną Intel i jeszcze jedną: po włączeniu gra działa na karcie Intela.
This PC has an Intel graphics card: turned on, its shader cache gets more room. ||| Ten komputer ma kartę graficzną Intel: po włączeniu jej pamięć podręczna shaderów dostaje więcej miejsca.
NOTIFICATIONS ||| POWIADOMIENIA
Tell me when a port I follow on the Port Status page reaches another stage. ||| Powiadom mnie, gdy port obserwowany na stronie Status portów osiągnie kolejny etap.
Tell me when an installed runner has new commits. ||| Powiadom mnie, gdy zainstalowany runner ma nowe commity.
notify-send is not installed, so no notification can be shown. Install it with your package manager, e.g. sudo dnf install libnotify ||| notify-send nie jest zainstalowany, więc nie można pokazać żadnego powiadomienia. Zainstaluj go menedżerem pakietów, np. sudo dnf install libnotify
The launcher looks every 30 minutes while it is open. Follow a port with the Follow button on its card on the Port Status page. ||| Launcher sprawdza co 30 minut, dopóki jest otwarty. Obserwuj port przyciskiem Obserwuj na jego karcie na stronie Status portów.
★ Following ||| ★ Obserwujesz
☆ Follow ||| ☆ Obserwuj
Follow this build: a desktop notification says so when it reaches another stage. ||| Obserwuj tę kompilację: powiadomienie na pulpicie da znać, gdy osiągnie kolejny etap.
Loading the GE-Proton releases... ||| Wczytywanie wydań GE-Proton...
ON THIS PC ||| NA TYM KOMPUTERZE
No Proton build was found. ||| Nie znaleziono żadnej kompilacji Protona.
GE-PROTON RELEASES ||| WYDANIA GE-PROTON
Installed ||| Zainstalowano
In use · {0} ||| W użyciu · {0}
{0} is installed. Choose it in the Proton list. ||| {0} jest zainstalowany. Wybierz go z listy Proton.
Could not install {0}: {1} ||| Nie udało się zainstalować {0}: {1}
Delete {0} from this PC? ||| Usunąć {0} z tego komputera?
{0} was deleted. ||| Usunięto {0}.
Could not delete {0}: {1} ||| Nie udało się usunąć {0}: {1}
A download goes to {0}, where Steam and umu-run keep theirs. ||| Pobrane pliki trafiają do {0}, gdzie Steam i umu-run trzymają swoje.
Could not load the GE-Proton releases: {0} ||| Nie udało się wczytać wydań GE-Proton: {0}
Downloading {0}: {n1}% ||| Pobieranie {0}: {1}%
Downloading {0}... ||| Pobieranie {0}...
Checking {0}... ||| Sprawdzanie {0}...
Unpacking {0}... ||| Rozpakowywanie {0}...
{0} runs slower than {1}: {2}. ||| {0} działa wolniej niż {1}: {2}.
average {0} fps, was {1} (-{n2}%); 1% low {3} fps, was {4} (-{n5}%) ||| średnio {0} fps, wcześniej {1} (-{2}%); 1% najniższych {3} fps, wcześniej {4} (-{5}%)
average {0} fps, was {1} (-{n2}%) ||| średnio {0} fps, wcześniej {1} (-{2}%)
1% low {0} fps, was {1} (-{n2}%) ||| 1% najniższych {0} fps, wcześniej {1} (-{2}%)
Measured by MangoHud over the sessions of each build. Other Game Settings or another place in the game change the frame rate too. ||| Zmierzone przez MangoHud w sesjach każdej kompilacji. Inne ustawienia gry lub inne miejsce w grze też zmieniają liczbę klatek.
Go back to {0} ||| Wróć do {0}
Puts the build that ran faster in the game folder as darner.exe. The slower build stays kept. ||| Umieszcza szybszą kompilację w folderze gry jako darner.exe. Wolniejsza kompilacja zostaje zachowana.
Its Proton "{0}" is no longer on this PC. Install it in Settings > Linux > Manage Proton, or press Update on the profile. ||| Jego Protona „{0}” nie ma już na tym komputerze. Zainstaluj go w Ustawienia > Linux > Zarządzaj Protonem albo naciśnij Aktualizuj przy profilu.
# NVIDIA switches, the frame rate limit and the driver check
NVIDIA GRAPHICS ||| GRAFIKA NVIDIA
Run on the NVIDIA card: on a PC with a second graphics card, the game and the shader preload run on the NVIDIA one. ||| Uruchamiaj na karcie NVIDIA: na komputerze z drugą kartą graficzną gra i wstępne ładowanie shaderów działają na karcie NVIDIA.
Smooth Motion: the driver adds a frame between every two frames of the game, for a smoother picture. RTX 40 series and newer. ||| Smooth Motion: sterownik dodaje klatkę między każdymi dwiema klatkami gry, dla płynniejszego obrazu. Seria RTX 40 i nowsze.
NVIDIA's driver does this itself (NVPRESENT_ENABLE_SMOOTH_MOTION). It can clash with an overlay such as MangoHud: turn one of them off if the picture breaks. ||| Sterownik NVIDIA robi to sam (NVPRESENT_ENABLE_SMOOTH_MOTION). Może kolidować z nakładką taką jak MangoHud: wyłącz jedno z nich, jeśli obraz się psuje.
The Intel preset is on and shows the game the Intel card only: turn it off to run the game on the NVIDIA card. ||| Ustawienie dla Intela jest włączone i pokazuje grze tylko kartę Intela: wyłącz je, aby uruchamiać grę na karcie NVIDIA.
This PC has an NVIDIA graphics card and another one: with the first switch on, the game runs on the NVIDIA one. ||| Ten komputer ma kartę graficzną NVIDIA i jeszcze jedną: z włączonym pierwszym przełącznikiem gra działa na karcie NVIDIA.
The NVIDIA card is the only graphics card of this PC: the game runs on it already, so the first switch changes nothing. ||| Karta NVIDIA jest jedyną kartą graficzną tego komputera: gra już na niej działa, więc pierwszy przełącznik niczego nie zmienia.
Frame rate limit: the game draws at most this many frames a second, which keeps frame times even: ||| Limit klatek: gra rysuje najwyżej tyle klatek na sekundę, co utrzymuje równe czasy klatek:
A number from 10 to 1000. A limit a little under what the graphics card reaches gives the steadiest picture. ||| Liczba od 10 do 1000. Limit nieco poniżej tego, co osiąga karta graficzna, daje najrówniejszy obraz.
NVIDIA driver ||| Sterownik NVIDIA
The driver was updated but its old kernel part is still loaded: the game finds no graphics card until the PC is restarted. ||| Sterownik został zaktualizowany, ale jego stara część w jądrze jest nadal załadowana: gra nie znajdzie karty graficznej, dopóki komputer nie zostanie uruchomiony ponownie.
{0}, driver {1}. Drivers older than {2} can show frames out of order on Wayland: update the driver. ||| {0}, sterownik {1}. Sterowniki starsze niż {2} mogą na Waylandzie pokazywać klatki w złej kolejności: zaktualizuj sterownik.
{0}, driver {1}. ||| {0}, sterownik {1}.
# NVIDIA and Performance cards, and the programs that hold the graphics memory
Switches for NVIDIA graphics cards. All are off until you turn them on, and each applies at the next start of the game. ||| Przełączniki dla kart graficznych NVIDIA. Wszystkie są wyłączone, dopóki ich nie włączysz, a każdy działa od następnego uruchomienia gry.
Optional ways to a steadier picture, for any graphics card. All are off until you turn them on, and each applies at the next start of the game. ||| Opcjonalne sposoby na równiejszy obraz, dla każdej karty graficznej. Wszystkie są wyłączone, dopóki ich nie włączysz, a każdy działa od następnego uruchomienia gry.
Newest DLSS: a runner that uses DLSS gets its newest version in place of the one it came with. A sharper picture; it can cost a little speed on older cards. ||| Najnowszy DLSS: runner, który używa DLSS, dostaje jego najnowszą wersję zamiast tej, z którą przyszedł. Ostrzejszy obraz; na starszych kartach może kosztować trochę szybkości.
Variable refresh off: G-Sync is not used for the game. For X11 desktops: on Wayland the desktop decides. ||| Zmienne odświeżanie wyłączone: G-Sync nie jest używany dla gry. Dla pulpitów X11: na Waylandzie decyduje pulpit.
Performance cores only: on a processor with fast and slow cores, the game runs on the fast ones only, which can stop stutter. ||| Tylko rdzenie wydajnościowe: na procesorze z szybkimi i wolnymi rdzeniami gra działa tylko na szybkich, co może usunąć przycięcia.
Low input delay: at most one finished frame waits to be shown, so the game answers sooner. It can cost a little speed. ||| Małe opóźnienie wejścia: najwyżej jedna gotowa klatka czeka na pokazanie, więc gra reaguje szybciej. Może kosztować trochę szybkości.
Wine's Wayland driver: the game draws straight to a Wayland desktop, without XWayland. Experimental; not used inside gamescope. ||| Sterownik Wayland w Wine: gra rysuje bezpośrednio na pulpicie Wayland, bez XWayland. Eksperymentalne; nieużywane wewnątrz gamescope.
This processor has fast and slow cores: with Performance cores only on, the game runs on cores {0}. ||| Ten procesor ma szybkie i wolne rdzenie: z włączonym „Tylko rdzenie wydajnościowe” gra działa na rdzeniach {0}.
This processor has one kind of core: Performance cores only changes nothing here. ||| Ten procesor ma tylko jeden rodzaj rdzeni: „Tylko rdzenie wydajnościowe” niczego tu nie zmienia.
No NVIDIA graphics card was found on this PC: the switches of this card do nothing here. ||| Na tym komputerze nie znaleziono karty graficznej NVIDIA: przełączniki z tej karty nic tu nie robią.
{0} of {1} GB already in use by other programs. Close programs that use the graphics card (browsers, video, other games) for a smoother game. The most is held by: {2}. ||| {0} z {1} GB jest już używane przez inne programy. Zamknij programy korzystające z karty graficznej (przeglądarki, wideo, inne gry), aby gra działała płynniej. Najwięcej zajmują: {2}.
# lsfg-vk frame generation
Frame generation (lsfg-vk): shows this many frames for every frame the game draws, on any graphics card. Needs lsfg-vk and Lossless Scaling from Steam: ||| Generowanie klatek (lsfg-vk): pokazuje tyle klatek na każdą klatkę narysowaną przez grę, na dowolnej karcie graficznej. Wymaga lsfg-vk i Lossless Scaling ze Steama:
2, 3 or 4. With 2, one frame is added between every two of the game. ||| 2, 3 lub 4. Przy 2 między każdymi dwiema klatkami gry dodawana jest jedna klatka.
Lighter frame generation: a faster model with a slightly worse picture, for a graphics card that is already busy. ||| Lżejsze generowanie klatek: szybszy model z nieco gorszym obrazem, dla karty graficznej, która już jest mocno obciążona.
lsfg-vk is installed. It turns vertical sync on for the game, and an overlay such as MangoHud may show the wrong frame rate with it. ||| lsfg-vk jest zainstalowany. Włącza synchronizację pionową dla gry, a nakładka taka jak MangoHud może przy nim pokazywać błędną liczbę klatek.
lsfg-vk is not installed on this PC, so this switch does nothing yet. Get it from lsfg-vk.dev, and Lossless Scaling from Steam. ||| lsfg-vk nie jest zainstalowany na tym komputerze, więc ten przełącznik na razie nic nie robi. Pobierz go z lsfg-vk.dev, a Lossless Scaling ze Steama.
# the lsfg-vk install button
Install lsfg-vk ||| Zainstaluj lsfg-vk
Remove lsfg-vk ||| Usuń lsfg-vk
Lossless Scaling on Steam ||| Lossless Scaling na Steamie
Downloads the newest lsfg-vk release from builds.lsfg-vk.dev and unpacks it into ~/.local. Nothing needs sudo. ||| Pobiera najnowsze wydanie lsfg-vk z builds.lsfg-vk.dev i rozpakowuje je do ~/.local. Nie wymaga sudo.
Opens the Steam page of Lossless Scaling, which lsfg-vk takes its frame generation from. ||| Otwiera stronę Lossless Scaling na Steamie, z którego lsfg-vk bierze generowanie klatek.
Remove the lsfg-vk files the launcher unpacked into ~/.local? ||| Usunąć pliki lsfg-vk, które launcher rozpakował do ~/.local?
Download lsfg-vk from builds.lsfg-vk.dev and unpack it into ~/.local? ||| Pobrać lsfg-vk z builds.lsfg-vk.dev i rozpakować do ~/.local?
Its Vulkan layer is then loaded by every Vulkan program of yours, and stays idle until it is told to work. Nothing needs sudo, and the same button takes it away again. ||| Jego warstwę Vulkan ładują wtedy wszystkie twoje programy Vulkan, a pozostaje ona bezczynna, dopóki nie dostanie polecenia działania. Nie wymaga sudo, a ten sam przycisk usuwa go z powrotem.
Looking for the newest lsfg-vk release... ||| Szukanie najnowszego wydania lsfg-vk...
Could not install lsfg-vk: {0} ||| Nie udało się zainstalować lsfg-vk: {0}
Could not remove lsfg-vk: {0} ||| Nie udało się usunąć lsfg-vk: {0}
lsfg-vk is installed, but Lossless Scaling was not found in a Steam library. Frame generation is left out of the start until it is installed from Steam. ||| lsfg-vk jest zainstalowany, ale nie znaleziono Lossless Scaling w żadnej bibliotece Steama. Generowanie klatek jest pomijane przy uruchamianiu, dopóki nie zostanie zainstalowany ze Steama.
# ---- CNF page, its community fix and game settings (from upstream)
GitHub ||| GitHub
Running... ||| Działa...
1.5. Get Community Fix ||| 1.5. Pobierz Community Fix
3. Game settings ||| 3. Ustawienia gry
A community patch/fix for larp.exe, but it is not required. When you update the runner normally, you need to apply this patch again. ||| Poprawka/fix społeczności dla larp.exe, ale nie jest wymagana. Po zwykłej aktualizacji runnera trzeba ją zastosować ponownie.
(Patch applied) ||| (Poprawka zastosowana)
(Not applied, but not required) ||| (Nie zastosowana, ale nie jest wymagana)
Install V ||| Zainstaluj V
Delete Community fix ||| Usuń Community Fix
Change game folder ||| Zmień folder gry
Pick the game folder. It is also the Game Folder in Settings, and game-dir.txt is rewritten with it. ||| Wybierz folder gry. To także Game Folder w Ustawieniach, a game-dir.txt zostanie nadpisany tą ścieżką.
Choose the game folder ||| Wybierz folder gry
Choose a fix release (newest first): ||| Wybierz wydanie poprawki (najnowsze najpierw):
Choose a CNF release to download: ||| Wybierz wydanie CNF do pobrania:
Download the normal runner first: 1. Get the runner. ||| Najpierw pobierz zwykły runner: 1. Pobierz runner.
Not applied yet. Click Install V. ||| Jeszcze nie zastosowano. Kliknij Zainstaluj V.
Puts back the normal larp.exe (larp-original.exe). Works only while the fix is applied. ||| Przywraca zwykły larp.exe (larp-original.exe). Działa tylko, gdy poprawka jest zastosowana.
Pipeline / shared cache for CNF ||| Pipeline / wspólny cache dla CNF
Mods for CNF may not work yet. This has not been tested. ||| Mody do CNF mogą jeszcze nie działać. Nie zostało to przetestowane.
%LOCALAPPDATA%\CNF-Larp\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\CNF-Larp\mods. Launcher tworzy go, jeśli go brakuje. Folderu nie można tu zmienić.
Found automatically: %LOCALAPPDATA%\CNF-Larp\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Znajdowane automatycznie: %LOCALAPPDATA%\CNF-Larp\data\<TITLE_ID>\saves. ID tytułu jest na każdym komputerze inne, więc launcher wyszukuje je za Ciebie. Folderu nie można tu zmienić.
Not found yet. Start CNF once so its data\TITLE_ID\saves folder is created, then press Refresh. ||| Jeszcze nie znaleziono. Uruchom CNF raz, aby utworzyć folder data\TITLE_ID\saves, a potem kliknij Refresh.
Not found yet. Start CNF once, so its data\TITLE_ID folder is made, then open this page again. ||| Jeszcze nie znaleziono. Uruchom CNF raz, aby utworzyć folder data\TITLE_ID, a potem ponownie otwórz tę stronę.
Play Series S ||| Graj Series S
Play Series X ||| Graj Series X
Wait until CNF has finished. ||| Poczekaj, aż CNF się zakończy.
Set the Game Folder in Settings first. game-dir.txt is written with it. ||| Najpierw ustaw Game Folder w Ustawieniach. Zapisywany jest w nim game-dir.txt.
Install downloads larp.zip, extracts it and writes game-dir.txt with your Game Folder. Play runs series-s.cmd or series-x.cmd. ||| Install pobiera larp.zip, rozpakowuje go i zapisuje game-dir.txt z Game Folder. Play uruchamia series-s.cmd lub series-x.cmd.
Downloads the newest larp.zip. ||| Pobiera najnowszy larp.zip.
Could not load the CNF releases: {0} ||| Nie udało się wczytać wydań CNF: {0}
Could not load the fix releases: {0} ||| Nie udało się wczytać wydań poprawki: {0}
Could not read the CNF release page: {0} ||| Nie udało się odczytać strony wydań CNF: {0}
Could not read the fix releases: {0} ||| Nie udało się odczytać wydań poprawki: {0}
Failed to delete the CNF cache: {0} ||| Nie udało się usunąć cache CNF: {0}
Not written: {0} ||| Nie zapisano: {0}
Install failed (is the game still running?): {0} ||| Instalacja nie powiodła się (czy gra nadal działa?): {0}
Delete failed (is the game still running?): {0} ||| Usuwanie nie powiodło się (czy gra nadal działa?): {0}
Downloading larp.zip... ||| Pobieranie larp.zip...
No Windows fix was found in the releases. ||| Nie znaleziono poprawki dla Windows w wydaniach.
No releases with a larp.zip were found. ||| Nie znaleziono wydań z larp.zip.
Pick any release. ||| Wybierz dowolne wydanie.
CNF Mods Folder ||| Folder modów CNF
CNF Save folder ||| Folder zapisów CNF
The options of the game's F10 menu. Each change is written to settings.ini. ||| Opcje menu F10 gry. Każda zmiana jest zapisywana w settings.ini.
F9 shows the performance panel (frame rate and time, memory); F10 the settings menu: the upscaler (DLSS or FSR) with its mode and sharpening, frame generation (by DLSS or FSR) and Reflex, kept for the next launch. ||| F9 pokazuje panel wydajności (liczba klatek i czas, pamięć); F10 menu ustawień: upscaler (DLSS lub FSR) z trybem i ostrością, generowanie klatek (przez DLSS lub FSR) i Reflex, zachowane do następnego uruchomienia.
Install from a zip file ||| Zainstaluj z pliku zip
Original CNF ||| Oryginalny CNF
original CNF build ||| oryginalna wersja CNF
Larpcity (Community) ||| Larpcity (Community)
Community CNF-Larp ||| CNF-Larp od społeczności
Check manually added CNF ||| Sprawdź ręcznie dodany CNF
Move CNF folder ||| Przenieś folder CNF
Set default folder ||| Ustaw domyślny folder
Pick a CNF-Larp folder you put in place yourself. Updates, the shared cache and the saves then use that folder. ||| Wybierz folder CNF-Larp, który sam umieściłeś. Aktualizacje, wspólny cache i zapisy będą używać tego folderu.
Move the whole CNF-Larp folder to another place. Updates, the shared cache and the saves then use the new place. ||| Przenieś cały folder CNF-Larp w inne miejsce. Aktualizacje, wspólny cache i zapisy będą używać nowego miejsca.
Use the standard CNF-Larp folder in your AppData again. Files are not moved. ||| Wróć do standardowego folderu CNF-Larp w AppData. Pliki nie są przenoszone.
Original CNF save folder ||| Folder zapisów oryginalnego CNF
Larpcity (Community) save folder ||| Folder zapisów CNF-Larp od społeczności
Original CNF Mods Folder ||| Folder modów Original CNF
Larpcity (Community) Mods Folder ||| Folder modów Larpcity (Community)
Could not connect to git.gtahub.st. The site may be blocked on your network or temporarily unavailable. Check your internet connection (or try a different network), then try again. ||| Nie udało się połączyć z git.gtahub.st. Strona może być zablokowana w Twojej sieci lub chwilowo niedostępna. Sprawdź połączenie z internetem (lub spróbuj innej sieci) i spróbuj ponownie.
This folder does not look like CNF-Larp. Pick the folder that contains bin\larp.exe, series-s.cmd or series-x.cmd. ||| Ten folder nie wygląda na CNF-Larp. Wybierz folder, w którym jest bin\larp.exe, series-s.cmd lub series-x.cmd.
CNF is not installed here, so there is nothing to move. ||| CNF nie jest tu zainstalowany, więc nie ma czego przenosić.
The CNF-Larp folder will be moved to a new place. Moving it can break system settings that point to the old folder, for example shortcuts or links. Continue carefully? ||| Folder CNF-Larp zostanie przeniesiony w inne miejsce. Przeniesienie może zepsuć ustawienia systemu wskazujące na stary folder, na przykład skróty lub dowiązania. Kontynuować ostrożnie?
Pick a place outside the CNF-Larp folder. ||| Wybierz miejsce poza folderem CNF-Larp.
A folder named CNF-Larp already exists in {0}. Pick another place. ||| W {0} istnieje już folder CNF-Larp. Wybierz inne miejsce.
Preparing the move... ||| Przygotowywanie przenoszenia...
Moving CNF-Larp: {0}% ({1} of {2}) ||| Przenoszenie CNF-Larp: {0}% ({1} z {2})
Could not move CNF-Larp: {0} ||| Nie udało się przenieść CNF-Larp: {0}
CNF-Larp was moved to: {0} ||| Przeniesiono CNF-Larp do: {0}
Choose the CNF-Larp folder ||| Wybierz folder CNF-Larp
Choose where to move CNF-Larp ||| Wybierz, gdzie przenieść CNF-Larp
Pick a runner. Its install, Play, game settings and log show under the cards. ||| Wybierz runner. Jego instalacja, Graj, ustawienia gry i dziennik pojawią się pod kartami.
Downloads the newest release. ||| Pobiera najnowsze wydanie.
Pick a zip of the runner that is on this PC already. ||| Wybierz zip runnera, który jest już na tym komputerze.
Found automatically: %LOCALAPPDATA%\CNF-Larp-Community\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Znajdowany automatycznie: %LOCALAPPDATA%\CNF-Larp-Community\data\<TITLE_ID>\saves. ID tytułu jest inne na każdym komputerze, więc launcher wyszukuje je za Ciebie. Tego folderu nie można tu zmienić.
%LOCALAPPDATA%\CNF-Larp-Community\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\CNF-Larp-Community\mods. Launcher tworzy go, jeśli go brakuje. Tego folderu nie można tu zmienić.
Folder: ||| Folder:
Install downloads a FULL build from github.com/larpcity/larp, extracts it and writes game-dir.txt with your Game Folder. Play runs series-s.cmd or series-x.cmd. ||| Instaluj pobiera wersję FULL z github.com/larpcity/larp, rozpakowuje ją i zapisuje game-dir.txt z folderem gry. Graj uruchamia series-s.cmd lub series-x.cmd.
Could not connect to github.com. Check your internet connection, then try again. ||| Nie udało się połączyć z github.com. Sprawdź połączenie z internetem i spróbuj ponownie.
The download of the original CNF cannot be reached. Larpcity (Community) is the same runner, kept up by the community on GitHub. ||| Pobieranie oryginalnego CNF jest nieosiągalne. Larpcity (Community) to ten sam runner, utrzymywany przez społeczność na GitHubie.
Install Larpcity (Community) instead? ||| Zainstalować zamiast tego Larpcity (Community)?
Installed (manual install). ||| Zainstalowano (instalacja ręczna).
New commits: ||| Nowe commity:
Update available: {0} ||| Dostępna aktualizacja: {0}
Tell me when an installed runner has new commits or a new release. Runners with an update get an Update badge in the sidebar either way. ||| Powiadom mnie, gdy zainstalowany runner ma nowe commity lub nowe wydanie. Runnery z aktualizacją i tak dostają znaczek Aktualizuj na pasku bocznym.
# ---- ported from upstream v2.5.0: Auto Save, Export/Import, MFG Unlocker, Pre-launch tips, Discord RPC
Discord RPC: OFF ||| Discord RPC: WYŁ
Discord RPC: ON ||| Discord RPC: WŁ
Show Pre-launch Tips: ON ||| Pokazuj wskazówki przed uruchomieniem: WŁ
Show Pre-launch Tips: OFF ||| Pokazuj wskazówki przed uruchomieniem: WYŁ
Don't show this again ||| Nie pokazuj więcej
Darner Mods Folder ||| Folder modów Darner
VIctory Based Runners Mods Folder ||| Folder modów runnerów opartych na VIctory
Not installed for any runner. ||| Nie zainstalowano dla żadnego runnera.
Auto Save ||| Automatyczny zapis
Re-Save ||| Przywróć zapis
Darner Save folder ||| Folder zapisów Darner
VIctory Based Runners Save folder ||| Folder zapisów runnerów opartych na VIctory
Choose at least one runner. ||| Wybierz co najmniej jeden runner.
This backup stays the same from now on, however often you install. To bring your current save back, press Re-Save. ||| Ta kopia zapasowa pozostaje taka sama od teraz, bez względu na liczbę instalacji. Aby przywrócić obecny zapis, naciśnij Re-Save.
VIctory Based Runners ||| Runnery oparte na VIctory
Installed for: {0} ||| Zainstalowano dla: {0}
Latest version: {0} ||| Najnowsza wersja: {0}
Up to date ({0}). ||| Aktualne ({0}).
Only Install "Update" if you have a full build! ||| Instaluj "Update" tylko wtedy, gdy masz pełną wersję!
Export/Import Save ||| Eksportuj/Importuj zapis
Export Save ||| Eksportuj zapis
Import Save ||| Importuj zapis
Choose the runner whose save you want to export. ||| Wybierz runnera, którego zapis chcesz wyeksportować.
No installed runner has a saves folder yet. ||| Żaden zainstalowany runner nie ma jeszcze folderu zapisów.
Exported {0}. ||| Wyeksportowano {0}.
Do not select a sub-folder or a parent folder of the saves folder. You must select the saves folder itself. ||| Nie wybieraj podfolderu ani folderu nadrzędnego folderu zapisów. Musisz wybrać sam folder zapisów.
Name this save ||| Nazwij ten zapis
Give the save a name: ||| Podaj nazwę zapisu:
A save with this name already exists. ||| Zapis o tej nazwie już istnieje.
Imported {0}. ||| Zaimportowano {0}.
Export failed: {0} ||| Eksport nie powiódł się: {0}
Import failed: {0} ||| Import nie powiódł się: {0}
The folder must be named "saves". Choose the saves folder itself. ||| Folder musi nazywać się „saves”. Wybierz sam folder zapisów.
The name contains characters that are not allowed in a file name. ||| Nazwa zawiera znaki niedozwolone w nazwie pliku.
Choose folder ||| Wybierz folder
MFG Unlocker for Nvidia ||| MFG Unlocker dla Nvidia
Unlocks Multi Frame Generation for Nvidia cards. It does NOT work on AMD cards! ||| Odblokowuje Multi Frame Generation dla kart Nvidia. NIE działa na kartach AMD!
Install MFG Unlocker into: ||| Zainstaluj MFG Unlocker w:
Could not read the MFG Unlocker release page: {0} ||| Nie udało się odczytać strony wydań MFG Unlocker: {0}
The newest release has no MFGUnlocker zip. ||| Najnowsze wydanie nie ma pliku zip MFGUnlocker.
Could not read the MFG Unlocker releases: {0} ||| Nie udało się odczytać wydań MFG Unlocker: {0}
No MFG Unlocker release with a zip was found. ||| Nie znaleziono wydania MFG Unlocker z plikiem zip.
Choose an MFG Unlocker version to download: ||| Wybierz wersję MFG Unlocker do pobrania:
Install an older MFG Unlocker ||| Zainstaluj starszą wersję MFG Unlocker
Delete winmm.dll from: {0}? Other mods are not touched. ||| Usunąć winmm.dll z: {0}? Inne mody nie zostaną zmienione.
Could not install MFG Unlocker: {0} ||| Nie udało się zainstalować MFG Unlocker: {0}
(newest) ||| (najnowsza)
Which runner's saves do you want to bring back? ||| Zapisy którego runnera chcesz przywrócić?
There is no saves.old backup to bring back yet. A backup is made the first time you press Install. ||| Nie ma jeszcze kopii saves.old do przywrócenia. Kopia powstaje za pierwszym razem, gdy klikniesz Zainstaluj.
Choose a save in the list first. ||| Najpierw wybierz zapis z listy.
Loading saves... ||| Wczytywanie zapisów...
No saves in the list yet. ||| Na liście nie ma jeszcze zapisów.
Install save ||| Zainstaluj zapis
Could not delete everything: {0} ||| Nie udało się wszystkiego usunąć: {0}
%LocalAppData%\CNF-Larp\cache ||| %LocalAppData%\CNF-Larp\cache
""";
}
