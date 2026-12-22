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
Collapse menu ||| Zwiń menu
Expand menu ||| Rozwiń menu
General ||| Ogólne
Library ||| Biblioteka
More ||| Więcej
Show runner pages ||| Pokaż strony runnerów
Hide runner pages ||| Ukryj strony runnerów
Latest ||| Najnowsza
Contributors ||| Współtwórcy
release ||| wersja
releases ||| wersji
Newer ||| Nowsza
Older ||| Starsza
change ||| zmiana
changes ||| zmian
areas ||| obszarów
fix ||| poprawka
fixes ||| poprawek
Fix ||| Poprawka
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
Ultrawide (native) ||| Ultraszeroki (natywna)
Start maximized ||| Uruchamiaj ze zmaksymalizowanym oknem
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
Record run ||| Nagraj pomiar
Frame count ||| Liczba klatek
Slowest {0} · FPS ||| Najwolniejsze {0} · FPS
Measure performance ||| Zmierz wydajność
Use the same route and settings. FPS is based on PresentMon intervals. ||| Użyj tej samej trasy i tych samych ustawień. FPS oblicza się na podstawie odstępów z PresentMon.
Import CSV ||| Importuj CSV
Copy report ||| Kopiuj raport
Export JSON ||| Eksportuj JSON
Clear results ||| Wyczyść wyniki
Average FPS ||| Średnie FPS
Duration (s) ||| Czas (s)
Swap chains ||| Łańcuchy wymiany
Start a game or import a PresentMon CSV. ||| Uruchom grę lub zaimportuj CSV z PresentMon.
Run this PresentMon console? Capture starts after 5 seconds. ||| Uruchomić tę konsolę PresentMon? Pomiar rozpocznie się po 5 sekundach.
Reports include measurements only. ||| Raporty zawierają tylko pomiary.
Capture failed. Check the game and PresentMon. ||| Pomiar nie powiódł się. Sprawdź grę i PresentMon.
Choose a CSV for one process with MsBetweenPresents. ||| Wybierz CSV dla jednego procesu z kolumną MsBetweenPresents.
Report copied. ||| Skopiowano raport.
Copy or save log ||| Kopiuj lub zapisz dziennik
Copy log ||| Kopiuj dziennik
Save log ||| Zapisz dziennik
Log copied. ||| Skopiowano dziennik.
Common paths are hidden. Remove any remaining personal details before sharing. ||| Typowe ścieżki są ukryte. Usuń pozostałe dane osobowe przed udostępnieniem.
Apply ||| Zastosuj
Vodka in Larp Based ||| Vodka w Larp Based
Gimzzy in Larp Based ||| Gimzzy w Larp Based
Not every runtime is required to run the game. You can download only the ones you need. ||| Gra nie wymaga wszystkich składników środowiska uruchomieniowego. Pobierz tylko te, których potrzebujesz.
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
New Custom Runner ||| Nowy własny runner
{0}: settings ||| {0}: ustawienia
Add runner ||| Dodaj runner
Enter the GitHub URL of this Custom Runner first. ||| Najpierw wprowadź adres URL GitHub tego własnego runnera.
Delete the Quick Play setup? Installed runners and their settings are kept. ||| Usunąć konfigurację szybkiej gry? Zainstalowane runnery i ich ustawienia zostaną zachowane.
Start a new setup? It replaces the current one. ||| Rozpocząć nową konfigurację? Zastąpi ona obecną.
# ---- nvidia page
  by TrustNo1-Coder |||   autor: TrustNo1-Coder
Formerly Nvidia - VIctory: renamed to Darner, but it still runs the same. Best with Nvidia. Install downloads the newest darner.exe from the Darner releases on git.gtahub.st; Play with Framegen starts it and shows its log below. ||| Dawniej Nvidia - VIctory: zmieniono nazwę na Darner, ale działa tak samo. Najlepszy z Nvidia. „Zainstaluj” pobiera najnowszy darner.exe z wydań Darner na git.gtahub.st; „Graj z Framegen” uruchamia go i pokazuje jego dziennik poniżej.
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
Built-in runners ||| Wbudowane runnery
No repository set ||| Nie ustawiono repozytorium
Broken ||| Uszkodzony
Remove from launcher ||| Usuń z launchera
+ Add custom runner ||| + Dodaj własny runner
Add custom runner ||| Dodaj własny runner
Any runner on GitHub. Up to three. ||| Dowolny runner z GitHuba. Maksymalnie trzy.
No custom runners yet. Add one with the GitHub URL of any runner. ||| Brak własnych runnerów. Dodaj jeden, podając URL GitHub dowolnego runnera.
Removed ||| Usunięte
Restore ||| Przywróć
Add ||| Dodaj
GitHub URL ||| URL GitHub
Remove the Custom Runner "{0}"? Its GitHub URL and name are cleared and the slot is free again. Files it downloaded or built stay on disk. ||| Usunąć własny runner "{0}"? Jego URL GitHub i nazwa zostaną wyczyszczone, a miejsce zwolnione. Pobrane lub zbudowane pliki zostaną na dysku.
Remove "{0}" from the launcher? It leaves the Launch list. Files it downloaded or built stay on disk, and you can restore it on this page. ||| Usunąć "{0}" z launchera? Zniknie z listy Uruchom. Pobrane lub zbudowane pliki zostaną na dysku, a runner można przywrócić na tej stronie.
All three Custom Runner slots are in use. Remove one first. ||| Wszystkie trzy miejsca na własne runnery są zajęte. Najpierw usuń jeden.
Enter a name and the repository's web address (https://...). ||| Wpisz nazwę i adres repozytorium (https://...).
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
Auto Update: OFF ||| Autoaktualizacja: WYŁ
Auto Update: ON ||| Autoaktualizacja: WŁ
Discord RPC: OFF ||| Discord RPC: WYŁ
Discord RPC: ON ||| Discord RPC: WŁ
Show Build: OFF ||| Pokazuj wersję: WYŁ
Show Build: ON ||| Pokazuj wersję: WŁ
Current version ||| Bieżąca wersja
Current version: v{0} ||| Bieżąca wersja: v{0}
Update Now ||| Aktualizuj teraz
Game Folder ||| Folder gry
Select Game Folder ||| Wybierz folder gry
Game Executable ||| Plik wykonywalny gry
Select Game Exe ||| Wybierz exe gry
In Settings, select the folder containing your game files. ||| W ustawieniach wybierz folder zawierający pliki gry.
In Settings, select the game's .exe file inside the Game Folder. ||| W ustawieniach wybierz plik .exe gry z folderu gry.
Use the folder containing this .exe as your new Game Folder? ||| Czy użyć folderu zawierającego ten plik .exe jako nowego folderu gry?
Open Settings ||| Otwórz ustawienia
Custom Runners ||| Własne runnery
Runners you added from the Launch list. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| Runnery dodane z listy Uruchom. Wprowadź adres URL repozytorium GitHub bez „.git” na końcu. Przykład: https://github.com/Marvisak/VIctory
Its name and URL are cleared. Installed files are kept. ||| Jego nazwa i adres URL zostaną usunięte. Zainstalowane pliki zostaną zachowane.
GitHub repository URL ||| Adres URL repozytorium GitHub
Example: https://github.com/Marvisak/VIctory (no .git at the end) ||| Przykład: https://github.com/Marvisak/VIctory (bez „.git” na końcu)
Progress and logs for {0} are on its page. ||| Postęp i logi {0} są na jego stronie.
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
Cool Start removes default builds and caches. Saves, mods and custom folders are kept. ||| Cool Start usuwa kompilacje i pamięć podręczną z domyślnych lokalizacji. Zapisy, mody i własne foldery zostają zachowane.
Remove the builds and caches listed below? ||| Usunąć poniższe kompilacje i pamięć podręczną?
This deletes files in these folders except data, saves and mods. Your local save exports, custom folders and game files are kept. ||| Pliki z tych folderów z wyjątkiem data, saves i mods zostaną usunięte. Wyeksportowane zapisy, własne foldery i pliki gry pozostaną na dysku.
Cool Start (Reset) ||| Cool Start (reset)
Review default builds and caches before deleting them ||| Sprawdź domyślne kompilacje i pamięć podręczną przed usunięciem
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
Select the game exe (game_scarlett_master.exe) ||| Wybierz exe gry (game_scarlett_master.exe)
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
Show Pre-launch Tips: ON ||| Pokazuj wskazówki przed uruchomieniem: WŁ
Show Pre-launch Tips: OFF ||| Pokazuj wskazówki przed uruchomieniem: WYŁ
Shows the tips before a game starts. Turn this off to skip that dialog; it can be turned back on here at any time. ||| Pokazuje wskazówki przed startem gry. Wyłącz, aby pomijać to okno; możesz je tutaj w każdej chwili włączyć ponownie.
Don't show this again ||| Nie pokazuj więcej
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
Frame generation ||| Generowanie klatek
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
FSR 3 (older cards) ||| FSR 3 (starsze karty)
Full (default) ||| Pełna (domyślnie)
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
Runs standalone. Install downloads the FoxHound zip and unpacks it; Launch Game starts Foxhound.exe, which has its own settings window (press F1 in the game for its settings). ||| Działa samodzielnie. „Zainstaluj” pobiera archiwum zip FoxHound i rozpakowuje je; „Uruchom grę” uruchamia Foxhound.exe, który ma własne okno ustawień (w grze naciśnij F1, aby otworzyć jej ustawienia).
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
Game exe (game_scarlett_master.exe) ||| Plik exe gry (game_scarlett_master.exe)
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
Install failed:  ||| Instalacja nie powiodła się: 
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
Recommended Runners for now ||| Polecane runnery na razie
NVIDIA ||| NVIDIA
AMD ||| AMD
•  Darner ||| •  Darner
•  Foxhound ||| •  Foxhound
•  ReVIctory ||| •  ReVIctory
Mods Installer ||| Instalator modów
ViceX-Darner ||| ViceX-Darner
GitHub ||| GitHub
Clear all mods ||| Usuń wszystkie mody
Darner Mods Folder ||| Folder modów Darner
VIctory Based Runners Mods Folder ||| Folder modów runnerów opartych na VIctory
Not installed for any runner. ||| Nie zainstalowano dla żadnego runnera.
Warning: the mods listed here are the responsibility of their authors. Check the GitHub page yourself and make sure you trust a mod before you install or update it. This launcher does not check them for safety. ||| Ostrzeżenie: za wymienione tutaj mody odpowiadają ich autorzy. Sprawdź sam stronę GitHub i upewnij się, że ufasz modowi, zanim go zainstalujesz lub zaktualizujesz. Ten launcher nie sprawdza ich bezpieczeństwa.
Working... ||| Trwa praca...
Check manually added exe ||| Sprawdź ręcznie dodany plik exe
Pick a darner.exe you put in place yourself. It counts as downloaded; its version is shown as unknown. ||| Wybierz plik darner.exe umieszczony przez siebie. Jest traktowany jako pobrany; jego wersja jest wyświetlana jako nieznana.
Delete everything about darner ||| Usuń wszystko, co związane z Darner
Deletes darner.exe and the darner folder in %LOCALAPPDATA% (settings, cache, NVIDIA files, saves). ||| Usuwa darner.exe i folder darner w %LOCALAPPDATA% (ustawienia, pamięć podręczna, pliki NVIDIA, zapisy).
Stop the game before deleting darner. ||| Zamknij grę przed usunięciem darner.
There is nothing to delete yet. Install the runner first. ||| Nie ma jeszcze nic do usunięcia. Najpierw zainstaluj runner.
Wait until darner has finished. ||| Poczekaj, aż darner się zakończy.
Choose the darner.exe you added yourself ||| Wybierz plik darner.exe, który dodałeś
The file must be darner.exe. ||| Plik musi być darner.exe.
Checking darner.exe against all releases... ||| Sprawdzanie darner.exe ze wszystkimi wydaniami...
darner.exe is set. Note: game_scarlett_master.exe was not found in that folder; darner must be in the game's folder. ||| Ustawiono darner.exe. Uwaga: w tym folderze nie znaleziono game_scarlett_master.exe; darner musi być w folderze gry.
NVIDIA REFLEX ||| NVIDIA REFLEX
On ||| Włączone
On + Boost ||| Włączone + Boost
UPSCALE ||| SKALOWANIE
SERIES X INPUT (sets the DLSS mode) ||| WEJŚCIE SERIES X (ustawia tryb DLSS)
SERIES S INPUT (sets the DLSS mode) ||| WEJŚCIE SERIES S (ustawia tryb DLSS)
SERIES X OUTPUT ||| WYJŚCIE SERIES X
SERIES S OUTPUT ||| WYJŚCIE SERIES S
Off (no DLSS) ||| Wyłączone (bez DLSS)
Off (no DLSS): 1280x720 ||| Wyłączone (bez DLSS): 1280x720
DLAA: 1920x1080 (not supported on Series S) ||| DLAA: 1920x1080 (nieobsługiwane na Series S)
Quality: 1280x720 ||| Jakość: 1280x720
Balanced: 1113x626 ||| Zrównoważone: 1113x626
Performance: 960x540 ||| Wydajność: 960x540
Ultra Performance: 640x360 ||| Ultra wydajność: 640x360
1920x1080 (the game's) ||| 1920x1080 (jak w grze)
2560x1440 (experimental) ||| 2560x1440 (eksperymentalne)
3840x2160 (experimental, 8 GB cards may run out of memory) ||| 3840x2160 (eksperymentalne, karty 8 GB mogą zabraknąć pamięci)
Needs DLSS on, or FSR 4 as the frame generation type. ||| Wymaga włączonego DLSS lub FSR 4 jako typu generowania klatek.
Get NVIDIA DLSS files ||| Pobierz pliki NVIDIA DLSS
Get AMD FSR files ||| Pobierz pliki AMD FSR
Open darner-settings.txt ||| Otwórz darner-settings.txt
Preloads the shaders once, for this start only, then launches the game. ||| Wczytuje shadery jednorazowo, tylko przy tym uruchomieniu, a potem uruchamia grę.
Downloads: each button opens a window that runs the Darner command (darner get-dlss, or darner get-fsr) and stays open until you close it. ||| Pobieranie: każdy przycisk otwiera okno uruchamiające polecenie Darner (darner get-dlss lub darner get-fsr), które pozostaje otwarte, dopóki go nie zamkniesz.
Pipeline / shared cache for Darner ||| Pipeline / wspólna pamięć podręczna dla Darner
Auto Save ||| Automatyczny zapis
Re-Save ||| Przywróć zapis
Darner Save folder ||| Folder zapisów Darner
VIctory Based Runners Save folder ||| Folder zapisów runnerów opartych na VIctory
Saves from the saves folder of the GitHub repository. Install puts the chosen save into Darner, the Victory based runners, or both. ||| Zapisy z folderu saves w repozytorium GitHub. Instaluj umieszcza wybrany zapis w Darner, w runnerach opartych na VIctory lub w obu.
Controls and display ||| Sterowanie i wyświetlanie
Performance (advanced) ||| Wydajność (zaawansowane)
FPS and stats position ||| Położenie FPS i statystyk
Which corner the frame-rate line and the stats panel sit in. Pick one where they do not cover the game's own display, such as health (top left) or cash and ammo (top right). ||| Narożnik, w którym znajduje się linia FPS i panel statystyk. Wybierz taki, który nie zasłania wskaźników gry, np. zdrowia (lewy górny) lub pieniędzy i amunicji (prawy górny).
Top left ||| Lewy górny
Top right ||| Prawy górny
Bottom left ||| Lewy dolny
Bottom right ||| Prawy dolny
Stats panel transparency ||| Przezroczystość panelu statystyk
How see-through the stats panel is. ||| Jak przezroczysty jest panel statystyk.
HDR (turn on Windows HDR first) ||| HDR (najpierw włącz HDR w Windows)
On: The game renders HDR for your screen's brightness. Off: SDR, as before. ||| Włączone: gra wyświetla HDR zgodnie z jasnością ekranu. Wyłączone: SDR, jak wcześniej.
Map key speed ||| Prędkość klawiszy na mapie
How far the keys push the stick in the map and menus, so WASD moves the selection slower. 1 is full speed, as the game has it. On foot keys are not changed. ||| Jak mocno klawisze wychylają gałkę na mapie i w menu, więc WASD przesuwa zaznaczenie wolniej. 1 to pełna prędkość gry. Klawisze podczas chodzenia się nie zmieniają.
0.5 (default) ||| 0,5 (domyślnie)
1 (full) ||| 1 (pełna)
Skip intro videos ||| Pomijaj filmy wstępne
On: Skips the logos and intro videos at the start. Videos during play still play. ||| Włączone: pomija logo i filmy wstępne na początku. Filmy podczas gry nadal się odtwarzają.
Sharpen amount ||| Ilość wyostrzenia
Sharpens the picture DLSS makes, before the interface is drawn. Higher is sharper. Only with DLSS on. ||| Wyostrza obraz z DLSS przed narysowaniem interfejsu. Wyższa wartość to ostrzejszy obraz. Tylko przy włączonym DLSS.
Sharpener ||| Sharpener
NIS follows edges. CAS sharpens fine texture too. CAS only works on a picture of 8-bit colour; else NIS. ||| NIS podąża za krawędziami. CAS wyostrza też drobne tekstury. CAS działa tylko przy obrazie 8-bitowym; w innym przypadku NIS.
Texture LOD bias ||| Przesunięcie LOD tekstur
A texture level-of-detail bias added to the samplers the game makes. OFF is the game's own. ||| Przesunięcie poziomu szczegółowości tekstur dodawane do próbkowania w grze. OFF to wartość gry.
AUTO (DLSS) ||| AUTO (DLSS)
AUTO SOFT ||| AUTO MIĘKKIE
Card reads game memory ||| Karta odczytuje pamięć gry
On: The card reads parts of the game memory where they are, not a copy. Less PC memory. May be slower or not work with every card. Off: copies, as before. ||| Włączone: karta odczytuje części pamięci gry w miejscu, bez kopiowania. Mniej pamięci PC. Może być wolniej lub nie działać z każdą kartą. Wyłączone: kopie, jak wcześniej.
Off (copies) ||| Wyłączone (kopie)
Part ||| Częściowo
Part and buffers ||| Częściowo i bufory
World Smith Trainer VI ||| World Smith Trainer VI
Install worldsmith.dll into: ||| Zainstaluj worldsmith.dll w:
Choose at least one runner. ||| Wybierz co najmniej jeden runner.
WARNING: This warning applies to ALL mods in this list. The mods are the responsibility of their authors. Check each mod's GitHub page yourself and make sure you trust it before you install it. ||| OSTRZEŻENIE: To ostrzeżenie dotyczy WSZYSTKICH modów na tej liście. Mody są odpowiedzialnością ich autorów. Sprawdź sam stronę GitHub każdego modu i upewnij się, że mu ufasz, zanim go zainstalujesz.
1. Get ReVIctory ||| 1. Pobierz ReVIctory
Launch ReVIctory ||| Uruchom ReVIctory
Running... ||| Działa...
Choose a ReVIctory release to download: ||| Wybierz wersję ReVIctory do pobrania:
Install downloads victory.exe into your Game Folder (set in Settings). Launch Game starts it; Stop Game ends it. ||| Install pobiera victory.exe do Folderu gry (w Ustawieniach). Uruchom grę go uruchamia; Zatrzymaj grę go zatrzymuje.
Set the Game Folder in Settings first. victory.exe is downloaded into it. ||| Najpierw ustaw Folder gry w Ustawieniach. victory.exe zostanie tam pobrany.
Delete victory.exe in folder ||| Usuń victory.exe w folderze
Delete everything about ReVIctory ||| Usuń wszystko o ReVIctory
ASPECT RATIO (Series X 1440p picture) ||| PROPORCJE OBRAZU (obraz 1440p Series X)
1.5. Get Community Fix ||| 1.5. Pobierz Community Fix
3. Game settings ||| 3. Ustawienia gry
A community patch/fix for larp.exe, but it is not required. When you update the runner normally, you need to apply this patch again. ||| Poprawka/fix społeczności dla larp.exe, ale nie jest wymagana. Po zwykłej aktualizacji runnera trzeba ją zastosować ponownie.
(Patch applied) ||| (Poprawka zastosowana)
(Not applied, but not required) ||| (Nie zastosowana, ale nie jest wymagana)
Install V ||| Zainstaluj V
Delete Community fix ||| Usuń Community Fix
Change game folder ||| Zmień folder gry
Change folder ||| Zmień folder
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
Install downloads a FULL build from git.larpcity.xyz/larpcity/larp, extracts it and writes game-dir.txt with your Game Folder. Play runs series-s.cmd or series-x.cmd. ||| Instaluj pobiera wersję FULL z git.larpcity.xyz/larpcity/larp, rozpakowuje ją i zapisuje game-dir.txt z folderem gry. Graj uruchamia series-s.cmd lub series-x.cmd.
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
Launch options could not be opened ({0}). Changes will not be saved until the launcher is restarted. ||| Nie udało się otworzyć opcji uruchamiania ({0}). Zmiany nie zostaną zapisane, dopóki launcher nie zostanie uruchomiony ponownie.
Launch options could not be read ({0}). Changes will not be saved until the launcher is restarted. ||| Nie udało się odczytać opcji uruchamiania ({0}). Zmiany nie zostaną zapisane, dopóki launcher nie zostanie uruchomiony ponownie.
Launch options could not be read ({0}). The file was kept as {1}. ||| Nie udało się odczytać opcji uruchamiania ({0}). Plik zachowano jako {1}.
The launch options file was damaged; it was kept as {0} and rewritten. ||| Plik opcji uruchamiania był uszkodzony; zachowano go jako {0} i zapisano ponownie.
Unknown error ||| Nieznany błąd
2x ||| 2x
3x ||| 3x
4x ||| 4x
5x ||| 5x
1920x1080 (DLAA) ||| 1920x1080 (DLAA)
Memory ||| Pamięć
Tools ||| Narzędzia
Keyboard ||| Klawiatura
Gamepad ||| Gamepad
DualSense (native) ||| DualSense (natywny)
Left out ||| Pominięte
Run (slower, smears) ||| Uruchom (wolniej, smużenie)
Every frame ||| Co klatkę
Every 4 frames ||| Co 4 klatki
0% (off) ||| 0% (wyłączone)
10% ||| 10%
20% ||| 20%
30% ||| 30%
40% ||| 40%
50% ||| 50%
60% ||| 60%
70% ||| 70%
80% ||| 80%
90% ||| 90%
100% (max) ||| 100% (maks.)
1 (off) ||| 1 (wyłączone)
0 (off) ||| 0 (wyłączone)
Saved in {0}. FoxHound reads them when it starts. Keys this page does not show are kept as they are. ||| Zapisano w {0}. FoxHound odczytuje je przy starcie. Klucze, których ta strona nie pokazuje, pozostają bez zmian.
No FoxHound settings yet. Run Foxhound.exe once and choose its game folder; then these settings appear here. ||| Brak ustawień FoxHound. Uruchom Foxhound.exe raz i wybierz folder gry; wtedy ustawienia pojawią się tutaj.
GPU: AMD ||| GPU: AMD
GPU: Nvidia ||| GPU: Nvidia
GitHub ↗ ||| GitHub ↗
•  CNF ||| •  CNF
Your current save was kept in a backup folder called saves.old, next to the saves folder, for: {0}. ||| Twój obecny zapis zachowano w folderze kopii zapasowej o nazwie saves.old, obok folderu zapisów, dla: {0}.
This backup stays the same from now on, however often you install. To bring your current save back, press Re-Save. ||| Ta kopia zapasowa pozostaje taka sama od teraz, bez względu na liczbę instalacji. Aby przywrócić obecny zapis, naciśnij Re-Save.
VIctory Based Runners ||| Runnery oparte na VIctory
There is no victory.exe to delete yet. Install the runner first. ||| Nie ma jeszcze pliku victory.exe do usunięcia. Najpierw zainstaluj runner.
{0} is not in the CNF folder. Install CNF again. ||| {0} nie znajduje się w folderze CNF. Zainstaluj CNF ponownie.
Delete everything in the mods folder of {0}? ||| Usunąć wszystko z folderu modów {0}?
Some files could not be deleted: ||| Niektórych plików nie udało się usunąć:
Frame-rate cap ||| Limit liczby klatek
Upscaler ||| Upscaler
Upscaler mode ||| Tryb upscalera
Upscaler sharpening ||| Ostrość upscalera
Frame generator ||| Generator klatek
Texture detail ||| Szczegółowość tekstur
Render scale (title's) ||| Skala renderowania (gry)
Temporal anti-aliasing ||| Czasowe wygładzanie krawędzi
Motion blur ||| Rozmycie ruchu
Motion blur limit ||| Limit rozmycia ruchu
Motion blur scale ||| Skala rozmycia ruchu
Gamma ||| Gamma
Sync interval ||| Interwał synchronizacji
Desired frame rate ||| Pożądana liczba klatek
Sun shadow quality ||| Jakość cieni słońca
Global illumination quality ||| Jakość globalnego oświetlenia
Graphics quality preset ||| Ustawienie jakości grafiki
Lighting quality ||| Jakość oświetlenia
Local shadow quality ||| Jakość lokalnych cieni
Mirror quality ||| Jakość luster
Particle quality ||| Jakość cząsteczek
Reflection quality ||| Jakość odbić
Subsurface scattering ||| Rozpraszanie podpowierzchniowe
Tessellation ||| Tesselacja
Texture quality ||| Jakość tekstur
Volumetrics quality ||| Jakość efektów objętościowych
Water quality ||| Jakość wody
Asynchronous compute ||| Obliczenia asynchroniczne
Light through thin surfaces ||| Światło przez cienkie powierzchnie
Ray-tracing structure quality ||| Jakość struktur ray tracingu
Damage models ||| Modele uszkodzeń
Decal quality ||| Jakość naklejek
Decoration texture shift ||| Przesunięcie tekstur dekoracji
Deep surface quality ||| Jakość głębokich powierzchni
Sun screen-space shadows ||| Cienie słońca w przestrzeni ekranu
Fur display quality ||| Jakość wyświetlania sierści
Grass detail distance ||| Odległość szczegółów trawy
Hair memory budget ||| Budżet pamięci włosów
Hair simulation quality ||| Jakość symulacji włosów
Object detail distance ||| Odległość szczegółów obiektów
Texture distance, all ||| Odległość tekstur, wszystkie
Texture distance, high mat ||| Odległość tekstur, materiały wysokie
Texture distance, medium mat ||| Odległość tekstur, materiały średnie
Texture distance, low mat ||| Odległość tekstur, materiały niskie
Texture distance, buildings ||| Odległość tekstur, budynki
Texture distance, objects ||| Odległość tekstur, obiekty
Texture distance, HD models ||| Odległość tekstur, modele HD
Texture distance, lone HD ||| Odległość tekstur, samotne HD
Texture distance, distant ||| Odległość tekstur, dalekie
Texture distance, far 1 ||| Odległość tekstur, daleko 1
Texture distance, far 2 ||| Odległość tekstur, daleko 2
Texture distance, far 3 ||| Odległość tekstur, daleko 3
Texture distance, far 4 ||| Odległość tekstur, daleko 4
Small object cull size ||| Rozmiar pomijania małych obiektów
Texture upgrades a frame ||| Ulepszenia tekstur na klatkę
Texture streaming quality ||| Jakość strumieniowania tekstur
Lens flare resolution shift ||| Przesunięcie rozdzielczości flar
People texture limit ||| Limit tekstur ludzi
People props texture limit ||| Limit tekstur rekwizytów ludzi
Parallax occlusion quality ||| Jakość okluzji paralaksy
Ray-traced sun shadows ||| Cienie słońca z ray tracingiem
Ray-traced local shadows ||| Lokalne cienie z ray tracingiem
Ray-traced distant lights ||| Odległe światła z ray tracingiem
Ray-traced moving shadows ||| Ruchome cienie z ray tracingiem
See-through shadow quality ||| Jakość cieni przezroczystych powierzchni
Tinted see-through shadows ||| Barwne cienie przezroczystych powierzchni
Grass shadows ||| Cienie trawy
Long shadows ||| Długie cienie
Particle shadows ||| Cienie cząsteczek
Soft shadows ||| Miękkie cienie
Sharpening strength (adv.) ||| Siła wyostrzania (zaaw.)
Screen-space samples ||| Próbki w przestrzeni ekranu
Transfer queues ||| Kolejki transferu
Tree quality ||| Jakość drzew
Tree tessellation ||| Tesselacja drzew
Imposter quality ||| Jakość imposterów
Vehicle detail bias ||| Odchylenie szczegółów pojazdów
Vehicle texture limit ||| Limit tekstur pojazdów
High-detail vehicles ||| Pojazdy o wysokich szczegółach
Volumetric lighting quality ||| Jakość oświetlenia objętościowego
Volumetric full resolution ||| Efekty objętościowe w pełnej rozdzielczości
Water lighting quality ||| Jakość oświetlenia wody
Water reflection width ||| Szerokość odbicia wody
Water reflection height ||| Wysokość odbicia wody
Water screen-space reflection ||| Odbicie wody w przestrzeni ekranu
Water simulation quality ||| Jakość symulacji wody
Water wave simulation ||| Symulacja fal wody
Water tessellation ||| Tesselacja wody
Weapon texture limit ||| Limit tekstur broni
Height-map shadow quality ||| Jakość cieni mapy wysokości
Map multisampling ||| Multisampling mapy
Variable-rate shading ||| Cieniowanie o zmiennej szybkości
Time-of-day quality ||| Jakość pory dnia
Texture level bias ||| Odchylenie poziomu tekstur
Output size the title renders at: its window, its back buffers and the targets sized from the output (the render size is a part of it). Takes effect at the next start (the title makes its window and back buffers at this size once, at start). ||| Rozmiar wyjścia, w jakim gra renderuje: jej okno, bufory tylne i cele dopasowane do wyjścia (rozmiar renderowania jest jego częścią). Działa od następnego uruchomienia (gra tworzy okno i bufory tylne w tym rozmiarze raz, przy starcie).
Frames a second the title aims for: the frame interval it asks for and the least step of its game clock. Takes effect at once. ||| Klatki na sekundę, do których dąży gra: odstęp klatek, o który prosi, i najmniejszy krok jej zegara gry. Działa od razu.
What upscales the picture: NVIDIA DLSS, or AMD FSR (FSR 4 on the AMD cards that have it, else FSR 3.1), in place of the title's own, which renders at two thirds of the output size (off). Takes effect at once: the title makes its renderer's resources again. ||| Co skaluje obraz: NVIDIA DLSS lub AMD FSR (FSR 4 na kartach AMD, które go obsługują, w przeciwnym razie FSR 3.1), zamiast upscalera gry, która renderuje w dwóch trzecich rozmiaru wyjścia (wyłączone). Działa od razu: gra ponownie tworzy zasoby renderowania.
Render size while DLSS or FSR upscales, each side as a part of the output's: quality 0.667, balanced 0.58, performance 0.5, ultra performance 0.333, to the nearest multiple of 16 pixels. Takes effect at once: the title makes its renderer's resources again. ||| Rozmiar renderowania podczas upscalingu DLSS lub FSR, każdy bok jako część wyjścia: jakość 0,667, zbalansowany 0,58, wydajność 0,5, ultra wydajność 0,333, zaokrąglony do najbliższej wielokrotności 16 pikseli. Działa od razu: gra ponownie tworzy zasoby renderowania.
Sharpening of the upscaled picture: FSR's own under FSR, NVIDIA Image Scaling's under DLSS, none with the title's own upscaler. The title's own sharpening never runs with an upscaler. Takes effect at once. ||| Ostrość powiększonego obrazu: własna FSR przy FSR, NVIDIA Image Scaling przy DLSS, brak przy upscalerze gry. Własna ostrość gry nigdy nie działa z upscalerem. Działa od razu.
Pictures generated between the title's frames: one, two or three to each (2x to 4x; FSR makes one). Needs DLSS or FSR upscaling. Takes effect at once. ||| Obrazy generowane między klatkami gry: jeden, dwa lub trzy na każdą (2x do 4x; FSR generuje jeden). Wymaga upscalingu DLSS lub FSR. Działa od razu.
What generates the pictures between the title's frames: NVIDIA DLSS frame generation, or AMD FSR's. Either works with either upscaler. Takes effect at once. ||| Co generuje klatki między klatkami gry: generowanie klatek NVIDIA DLSS lub AMD FSR. Oba działają z każdym upscalerem. Działa od razu.
The driver starts each frame's game tick as late as the card can take the frame, so what the pad does shows sooner. Boost also holds the card at its highest clock. NVIDIA cards. Takes effect at once. ||| Sterownik rozpoczyna takt gry każdej klatki tak późno, jak karta może ją obsłużyć, więc to, co robi pad, widać szybciej. Boost utrzymuje kartę na najwyższym zegarze. Karty NVIDIA. Działa od razu.
Streamed textures one or two levels coarser than the title asks for, at every distance: each level down takes about three quarters off the nearest textures' memory on the card. For a card whose memory fills (the VRAM row of the panel, F9). Takes effect at once. ||| Tekstury strumieniowane o jeden lub dwa poziomy grubsze niż żąda gra, na każdym dystansie: każdy poziom niżej zabiera około trzy czwarte pamięci najbliższych tekstur na karcie. Dla karty, której pamięć się zapełnia (wiersz VRAM w panelu, F9). Działa od razu.
The title's temporal anti-aliasing: 0 turns it off, above 0 on (1 is the title's default). Takes effect at once: the title makes its renderer's resources again. ||| Czasowe wygładzanie krawędzi gry: 0 wyłącza, powyżej 0 włącza (1 to domyślna wartość gry). Działa od razu: gra ponownie tworzy zasoby renderowania.
Longest blur, the limit of the motion blur's length (the title's default is 16). Takes effect at once. ||| Najdłuższe rozmycie, limit długości rozmycia ruchu (domyślna wartość gry to 16). Działa od razu.
Strength of the motion blur, a factor on its length (the title's default is 1). Takes effect at once. ||| Siła rozmycia ruchu, współczynnik długości (domyślna wartość gry to 1). Działa od razu.
Display refreshes a frame; it sets the frame rate only while the frame-rate cap is 0. Takes effect at once: the title makes its renderer's resources again. ||| Odświeżanie ekranu określa klatkę; ustawia liczbę klatek tylko wtedy, gdy limit klatek wynosi 0. Działa od razu: gra ponownie tworzy zasoby renderowania.
Quality of the sun's shadows. Takes effect at once: the title makes its renderer's resources again. ||| Jakość cieni słońca. Działa od razu: gra ponownie tworzy zasoby renderowania.
Quality of the global illumination. Takes effect at once: the title makes its renderer's resources again. ||| Jakość globalnego oświetlenia. Działa od razu: gra ponownie tworzy zasoby renderowania.
The title's graphics preset number; no reader of it was found. Takes effect at once. ||| Numer predefinicji grafiki gry; nie znaleziono jego odbiorcy. Działa od razu.
Quality of the lighting. Takes effect at once. ||| Jakość oświetlenia. Działa od razu.
Quality of mirror reflections. Takes effect at once: the title makes its renderer's resources again. ||| Jakość lustrzanych odbić. Działa od razu: gra ponownie tworzy zasoby renderowania.
Quality of particles. Takes effect at once. ||| Jakość cząsteczek. Działa od razu.
Quality of reflections. Takes effect at once: the title makes its renderer's resources again. ||| Jakość odbić. Działa od razu: gra ponownie tworzy zasoby renderowania.
Quality of subsurface scattering (skin and the like). Takes effect at once: the title makes its renderer's resources again. ||| Jakość rozpraszania podpowierzchniowego (skóra i podobne). Działa od razu: gra ponownie tworzy zasoby renderowania.
Tessellation level. Takes effect at once. ||| Poziom tesselacji. Działa od razu.
Texture quality; no reader of it was found. Takes effect at once. ||| Jakość tekstur; nie znaleziono jej odbiorcy. Działa od razu.
Quality of volumetric effects (fog, light shafts). Takes effect at once. ||| Jakość efektów objętościowych (mgła, smugi światła). Działa od razu.
Quality of water. Takes effect at once. ||| Jakość wody. Działa od razu.
Quality of light through thin surfaces (leaves, cloth). Takes effect at once. ||| Jakość światła przez cienkie powierzchnie (liście, tkaniny). Działa od razu.
Quality of the ray-tracing structures. Takes effect at once. ||| Jakość struktur ray tracingu. Działa od razu.
Damage models of vehicles and objects. Takes effect at once. ||| Modele uszkodzeń pojazdów i obiektów. Działa od razu.
Quality of decals. Takes effect at once. ||| Jakość śladów i detali powierzchni (decals). Działa od razu.
Quality of deep surfaces (snow, mud, sand that deforms). Takes effect at once: the title makes its renderer's resources again. ||| Jakość głębokich powierzchni (śnieg, błoto, piasek, który się odkształca). Działa od razu: gra ponownie tworzy zasoby renderowania.
Quality of the sun's screen-space shadows. Takes effect at once. ||| Jakość cieni słońca w przestrzeni ekranu. Działa od razu.
Quality of fur. Takes effect at once. ||| Jakość sierści. Działa od razu.
Distance scale of grass detail. Takes effect at once. ||| Skala odległości szczegółów trawy. Działa od razu.
Memory budget of hair on the card. Takes effect at once. ||| Budżet pamięci włosów na karcie. Działa od razu.
Quality of the hair simulation. Takes effect at once. ||| Jakość symulacji włosów. Działa od razu.
Distance scale of object detail. Takes effect at once. ||| Skala odległości szczegółów obiektów. Działa od razu.
Size under which small objects are not drawn. Takes effect at once. ||| Rozmiar, poniżej którego małe obiekty nie są rysowane. Działa od razu.
Quality of texture streaming. Takes effect at once. ||| Jakość strumieniowania tekstur. Działa od razu.
Quality of parallax occlusion mapping. Takes effect at once. ||| Jakość mapowania okluzji paralaksy. Działa od razu.
Ray-traced shadows of the sun. Takes effect at once. ||| Cienie słońca z ray tracingiem. Działa od razu.
Ray-traced shadows of local lights. Takes effect at once. ||| Cienie lokalnych świateł z ray tracingiem. Działa od razu.
Ray-traced shadows of distant lights. Takes effect at once. ||| Cienie odległych świateł z ray tracingiem. Działa od razu.
Ray-traced shadows of moving objects. Takes effect at once. ||| Cienie ruchomych obiektów z ray tracingiem. Działa od razu.
Quality of shadows of see-through surfaces. Takes effect at once. ||| Jakość cieni przezroczystych powierzchni. Działa od razu.
Tinted shadows of see-through surfaces. Takes effect at once. ||| Barwne cienie przezroczystych powierzchni. Działa od razu.
Quality of grass shadows. Takes effect at once. ||| Jakość cieni trawy. Działa od razu.
Long shadows. Takes effect at once. ||| Długie cienie. Działa od razu.
Shadows of particles. Takes effect at once. ||| Cienie cząsteczek. Działa od razu.
Soft shadows. Takes effect at once: the title makes its renderer's resources again. ||| Miękkie cienie. Działa od razu: gra ponownie tworzy zasoby renderowania.
Samples of the screen-space reflection and occlusion. Takes effect at once. ||| Próbki odbicia i okluzji w przestrzeni ekranu. Działa od razu.
Quality of trees. Takes effect at once. ||| Jakość drzew. Działa od razu.
Tessellation of trees. Takes effect at once. ||| Tesselacja drzew. Działa od razu.
Quality of imposters (flat stand-ins for distant objects). Takes effect at once. ||| Jakość imposterów (płaskich zastępników odległych obiektów). Działa od razu.
Detail bias of vehicles. Takes effect at once. ||| Odchylenie szczegółów pojazdów. Działa od razu.
Quality of the lighting of volumetric effects. Takes effect at once: the title makes its renderer's resources again. ||| Jakość oświetlenia efektów objętościowych. Działa od razu: gra ponownie tworzy zasoby renderowania.
Quality of the lighting of water. Takes effect at once: the title makes its renderer's resources again. ||| Jakość oświetlenia wody. Działa od razu: gra ponownie tworzy zasoby renderowania.
Width of the water reflection. Takes effect at once. ||| Szerokość odbicia wody. Działa od razu.
Height of the water reflection. Takes effect at once. ||| Wysokość odbicia wody. Działa od razu.
Screen-space reflections on water. Takes effect at once. ||| Odbicia w przestrzeni ekranu na wodzie. Działa od razu.
Quality of the water simulation. Takes effect at once: the title makes its renderer's resources again. ||| Jakość symulacji wody. Działa od razu: gra ponownie tworzy zasoby renderowania.
Quality of the water surface wave simulation. Takes effect at once. ||| Jakość symulacji fal na powierzchni wody. Działa od razu.
Tessellation of water. Takes effect at once. ||| Tesselacja wody. Działa od razu.
Quality of the world height-map shadows. Takes effect at once. ||| Jakość cieni mapy wysokości świata. Działa od razu.
Multisampling of the map. Takes effect at once. ||| Multisampling mapy. Działa od razu.
Variable-rate shading. Takes effect at once. ||| Cieniowanie o zmiennej szybkości. Działa od razu.
Quality of the time-of-day effects. Takes effect at once. ||| Jakość efektów pory dnia. Działa od razu.
Texture level bias added by hand (below 0 sharper, above 0 blurrier). Takes effect at once. ||| Odchylenie poziomu tekstur dodane ręcznie (poniżej 0 ostrzej, powyżej 0 bardziej rozmycie). Działa od razu.
Screen effects ||| Efekty ekranu
Vignette ||| Winieta
The picture's own vignette. Off removes it. On is the game's own. Needs a restart. ||| Własna winieta obrazu. Wyłączone usuwa ją. Włączone to winieta gry. Wymaga ponownego uruchomienia.
Aim and speed vignette ||| Winieta celowania i prędkości
The darker vignette when aiming or moving fast. Off removes it; the exposure metering then stays as it is in those moments. On is the game's own. Needs a restart. ||| Ciemniejsza winieta podczas celowania lub szybkiego ruchu. Wyłączone ją usuwa; pomiar ekspozycji pozostaje wtedy bez zmian. Włączone to winieta gry. Wymaga ponownego uruchomienia.
Dark screen edges ||| Ciemne krawędzie ekranu
The darkening at the top, bottom and sides. Off removes it. On is the game's own. Needs a restart. ||| Przyciemnienie u góry, na dole i po bokach. Wyłączone je usuwa. Włączone to efekt gry. Wymaga ponownego uruchomienia.
Screen overlay ||| Nakładka ekranu
The full-screen texture over the picture. Off removes it. On is the game's own. Needs a restart. ||| Tekstura pełnoekranowa nałożona na obraz. Wyłączone ją usuwa. Włączone to tekstura gry. Wymaga ponownego uruchomienia.
Lens flare ||| Flara obiektywu
Lens flare. Off removes it. Patches the 1.0.2.1 executable; another build is left alone. On is the game's own. Needs a restart. ||| Flara obiektywu. Wyłączone ją usuwa. Modyfikuje plik wykonywalny 1.0.2.1; inna wersja pozostaje bez zmian. Włączone to efekt gry. Wymaga ponownego uruchomienia.
Depth of field ||| Głębia ostrości
The blur of what is nearer or farther than the focus. Off removes it. On is the game's own. Needs a restart. ||| Rozmycie tego, co jest bliżej lub dalej niż ostrość. Wyłączone je usuwa. Włączone to efekt gry. Wymaga ponownego uruchomienia.
The ray tracing of the game: Light, shadows, reflections. Off: Light estimate stands in. Software: The game's own ray tracing, slower and needs more card memory. Hardware: Its rays run on the ray tracing cores of the card. A trial. ||| Ray tracing gry: światło, cienie, odbicia. Wyłączone: zastępuje go szacowanie światła. Oprogramowanie: ray tracing gry, wolniejszy i wymagający więcej pamięci karty. Sprzęt: promienie działają na rdzeniach ray tracingu karty. Funkcja eksperymentalna.
Hardware ||| Sprzęt
Software ||| Oprogramowanie
Installing {0}... ||| Instalowanie {0}...
{0} = {1} written to settings.ini. ||| {0} = {1} zapisano w settings.ini.
Installed for: {0} ||| Zainstalowano dla: {0}
Update available: {0} ||| Dostępna aktualizacja: {0}
Latest version: {0} ||| Najnowsza wersja: {0}
Up to date ({0}). ||| Aktualne ({0}).
Installed: {0}. Update available: {1}. ||| Zainstalowano: {0}. Dostępna aktualizacja: {1}.
Installed: {0} (up to date). ||| Zainstalowano: {0} (aktualne).
Latest release: {0}. Click Install to download it. ||| Najnowsze wydanie: {0}. Kliknij Zainstaluj, aby je pobrać.
Input: {0} ||| Wejście: {0}
Output: {0} ||| Wyjście: {0}
■  Stop Game ||| ■  Zatrzymaj grę
Updated ||| Zaktualizowano
Updated: {0} ||| Zaktualizowano: {0}
1 level down ||| 1 poziom niżej
2 levels down ||| 2 poziomy niżej
boost ||| boost
full ||| pełny
ultra ||| ultra
{0}  (experimental) ||| {0}  (eksperymentalne)
Cleared. This Custom Runner's buttons are disabled until a GitHub URL is set. ||| Wyczyszczono. Przyciski tego niestandardowego runnera są wyłączone, dopóki nie ustawisz adresu GitHub.
Saved: {0} ||| Zapisano: {0}
This runner has no console selection. ||| Ten runner nie ma wyboru konsoli.
the latest release has no darner.exe. ||| najnowsze wydanie nie zawiera darner.exe.
the latest release has no {0}. ||| najnowsze wydanie nie zawiera {0}.
the latest release has no {0}. Use the Releases page. ||| najnowsze wydanie nie zawiera {0}. Użyj strony wydań.
Foxhound.exe was not found in the zip. ||| Nie znaleziono Foxhound.exe w archiwum zip.
Installed in {0} ||| Zainstalowano w {0}
The installed version is unknown. Latest release: {0}. Click Install to get it. ||| Zainstalowana wersja jest nieznana. Najnowsze wydanie: {0}. Kliknij Zainstaluj, aby je pobrać.
Add variable ||| Dodaj zmienną
No GitHub URL set yet. Set it in Custom Runners above. ||| Nie ustawiono jeszcze adresu GitHub. Ustaw go w sekcji Niestandardowe runnery powyżej.
Exe runs ||| Exe działa
First frame ||| Pierwsza klatka
Main menu ||| Menu główne
In the world ||| W świecie
Playable ||| Grywalne
Complete ||| Ukończone
Groundwork ||| Podstawy
RT on ||| RT włączone
RT off ||| RT wyłączone
{n0} testers · {n1} with evidence ||| {n0} testerów · {n1} z dowodami
All files ||| Wszystkie pliki
1080p class: Series S (lightest) ||| Klasa 1080p: Series S (najlżejsza)
1440p: Series X (tested) ||| 1440p: Series X (testowany)
4K: Series X profile ||| 4K: profil Series X
Fullscreen (borderless) ||| Pełny ekran (bez ramki)
Borderless window ||| Okno bez ramki
Window with a title bar ||| Okno z paskiem tytułu
30 fps (the title's own) ||| 30 fps (własny gry)
60 fps (experimental) ||| 60 fps (eksperymentalne)
Detail on demand ||| Szczegóły na żądanie
All detail loaded ||| Wszystkie szczegóły załadowane
Normal ||| Normalny
Above normal ||| Powyżej normy
Profile 1 ||| Profil 1
Profile 2 ||| Profil 2
Profile 3 ||| Profil 3
Profile 4 ||| Profil 4
The title's own render size as a part of the output size; while DLSS or FSR upscales its size is used instead. Takes effect at once: the title makes its renderer's resources again. ||| Rozmiar renderowania gry jako część rozmiaru wyjściowego; gdy DLSS lub FSR skalują obraz, zamiast tego używany jest jego rozmiar. Działa od razu: gra ponownie tworzy zasoby renderowania.
Quality of the shadows of local lights. Takes effect at once: the title makes its renderer's resources again. ||| Jakość cieni lokalnych świateł. Działa od razu: gra ponownie tworzy zasoby renderowania.
Lets the title run work on its asynchronous compute queue. Takes effect at once. ||| Pozwala grze wykonywać pracę w jej asynchronicznej kolejce obliczeń. Działa od razu.
Resolution of decoration textures, as a power-of-two shift down. Takes effect at once: the title makes its renderer's resources again. ||| Rozdzielczość tekstur dekoracji jako przesunięcie w dół o potęgę dwójki. Działa od razu: gra ponownie tworzy zasoby renderowania.
Texture detail distance scale, all textures. Takes effect at once. ||| Skala odległości szczegółów tekstur, wszystkie tekstury. Działa od razu.
Texture detail distance scale, high-detail materials. Takes effect at once. ||| Skala odległości szczegółów tekstur, materiały o wysokich szczegółach. Działa od razu.
Texture detail distance scale, medium-detail materials. Takes effect at once. ||| Skala odległości szczegółów tekstur, materiały o średnich szczegółach. Działa od razu.
Texture detail distance scale, low-detail materials. Takes effect at once. ||| Skala odległości szczegółów tekstur, materiały o niskich szczegółach. Działa od razu.
Texture detail distance scale, buildings. Takes effect at once. ||| Skala odległości szczegółów tekstur, budynki. Działa od razu.
Texture detail distance scale, objects. Takes effect at once. ||| Skala odległości szczegółów tekstur, obiekty. Działa od razu.
Texture detail distance scale, high-detail models. Takes effect at once. ||| Skala odległości szczegółów tekstur, modele o wysokich szczegółach. Działa od razu.
Texture detail distance scale, high-detail models without a parent. Takes effect at once. ||| Skala odległości szczegółów tekstur, modele o wysokich szczegółach bez rodzica. Działa od razu.
Texture detail distance scale, distant models. Takes effect at once. ||| Skala odległości szczegółów tekstur, modele odległe. Działa od razu.
Texture detail distance scale, far models, level 1. Takes effect at once. ||| Skala odległości szczegółów tekstur, modele dalekie, poziom 1. Działa od razu.
Texture detail distance scale, far models, level 2. Takes effect at once. ||| Skala odległości szczegółów tekstur, modele dalekie, poziom 2. Działa od razu.
Texture detail distance scale, far models, level 3. Takes effect at once. ||| Skala odległości szczegółów tekstur, modele dalekie, poziom 3. Działa od razu.
Texture detail distance scale, far models, level 4. Takes effect at once. ||| Skala odległości szczegółów tekstur, modele dalekie, poziom 4. Działa od razu.
Texture detail upgrades the streamer makes a frame at most. Takes effect at once. ||| Ulepszenia szczegółowości tekstur, jakie streamer wykonuje najwyżej na klatkę. Działa od razu.
Resolution of lens flares, as a power-of-two division of the screen. Takes effect at once. ||| Rozdzielczość flar obiektywu jako podział ekranu przez potęgę dwójki. Działa od razu.
Highest texture quality of people. Takes effect at once. ||| Najwyższa jakość tekstur postaci. Działa od razu.
Highest texture quality of people's props. Takes effect at once. ||| Najwyższa jakość tekstur rekwizytów postaci. Działa od razu.
Lets the title use its transfer queues. Takes effect at once. ||| Pozwala grze korzystać z jej kolejek transferu. Działa od razu.
Highest texture quality of vehicles. Takes effect at once. ||| Najwyższa jakość tekstur pojazdów. Działa od razu.
Vehicles in high detail at once. Takes effect at once. ||| Pojazdy w wysokich szczegółach jednocześnie. Działa od razu.
Ray marching of volumetric effects at an unclamped resolution. Takes effect at once: the title makes its renderer's resources again. ||| Ray marching efektów objętościowych w nieograniczonej rozdzielczości. Działa od razu: gra ponownie tworzy zasoby renderowania.
Highest texture quality of weapons. Takes effect at once. ||| Najwyższa jakość tekstur broni. Działa od razu.
  by ReTerryDavis ||| autor: ReTerryDavis
  by readmet3xt-lab ||| autor: readmet3xt-lab
  by recklessfish ||| autor: recklessfish
Top 10 of The race, from  ||| Top 10 z The race, z
The title's motion blur. Takes effect at once: the title makes its renderer's resources again. ||| Rozmycie ruchu gry. Działa od razu: gra ponownie tworzy zasoby renderowania.
The picture's gamma, 2.4 at the title's default of 15 (gamma x 0.0533 + 1.6). Takes effect at once. ||| Gamma obrazu: 2,4 przy domyślnej wartości gry 15 (gamma x 0,0533 + 1,6). Działa od razu.
A frame rate the title keeps beside the cap; no reader of it was found. Takes effect at once. ||| Liczba klatek, którą gra utrzymuje obok limitu; nie znaleziono jej odbiorcy. Działa od razu.
A second sharpening strength, of the advanced part; no reader of it was found. Takes effect at once. ||| Druga siła wyostrzania z części zaawansowanej; nie znaleziono jej odbiorcy. Działa od razu.
Installed in {0} (release {1}) ||| Zainstalowano w {0} (wersja {1})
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
Delete MFGUnlocker.dll from: {0}? Other mods are not touched. ||| Usunąć MFGUnlocker.dll z: {0}? Inne mody nie zostaną zmienione.
Could not install MFG Unlocker: {0} ||| Nie udało się zainstalować MFG Unlocker: {0}
The zip has no MFGUnlocker.dll. ||| Plik zip nie zawiera MFGUnlocker.dll.
(newest) ||| (najnowsza)
Select Version (+ Pre-Release) ||| Wybierz build (wszystkie)
Stable Last ||| Najnowsza stabilna
Controller Navigation: ON ||| Nawigacja kontrolerem: ON
Controller Navigation: OFF ||| Nawigacja kontrolerem: OFF
Move through the launcher with an Xbox (XInput) controller: D-pad or left stick to move, A to select, B to go back, LB/RB to switch pages. Paused while a game is running. PlayStation pads work through Steam Input or DS4Windows. ||| Poruszaj się po launcherze kontrolerem Xbox (XInput): krzyżak lub lewy drążek, A aby wybrać, B aby wrócić, LB/RB aby zmienić stronę. Wstrzymane podczas gry. Kontrolery PlayStation działają przez Steam Input lub DS4Windows.
Delete the selected local save. GitHub saves cannot be deleted. ||| Usuń wybrany zapis lokalny. Zapisów z GitHub nie można usunąć.
Only local saves can be deleted. Saves from GitHub are not affected. ||| Można usuwać tylko zapisy lokalne. Zapisy z GitHub nie są zmieniane.
Delete this local save? This cannot be undone. ||| Usunąć ten zapis lokalny? Tej operacji nie można cofnąć.
Could not delete the save: {0} ||| Nie udało się usunąć zapisu: {0}
Deleted {0}. ||| Usunięto {0}.
Quit ||| Zakończ
Quit Americas Launcher? ||| Zamknąć Americas Launcher?
Game ||| Gra
Runners & Storage ||| Runnery i pamięć
Check folders.txt and finish any pending folder move in Darner, then refresh. ||| Sprawdź plik folders.txt, dokończ przenoszenie folderu w Darner i odśwież widok.
Check the Vodka data folder in Launch Options before managing saves. ||| Przed zarządzaniem zapisami sprawdź folder danych Vodki w opcjach uruchamiania.
Limit startup update checks to once every 10 hours ||| Przy starcie sprawdzaj aktualizacje najwyżej raz na 10 godzin
Uninstall Darner… ||| Odinstaluj Darner…
Uninstall ReVIctory… ||| Odinstaluj ReVIctory…
Saves, data and mods are kept by default. ||| Domyślnie zapisy gry, dane i mody zostaną zachowane.
Delete only {0}? Other files are kept. ||| Usunąć tylko {0}? Inne pliki zostaną zachowane.
Remove {0} and its local files? The game folder is kept. ||| Usunąć {0} i jego pliki lokalne? Folder gry zostanie zachowany.
Clear this box to also delete saves, data and mods. ||| Odznacz to pole, aby usunąć także zapisy gry, dane i mody.
Keep saves, data and mods ||| Zachowaj zapisy gry, dane i mody
Remove only bin\larp.exe? Other files in this custom folder are kept. ||| Usunąć tylko bin\larp.exe? Pozostałe pliki w tym folderze niestandardowym zostaną zachowane.
Launcher updates ||| Aktualizacje launchera
Yes ||| Tak
No ||| Nie
Folders ||| Foldery
soon ||| wkrótce
Update Available ||| Dostępna aktualizacja
Launcher Language ||| Język launchera
Show Runners Name: ON ||| Pokaż nazwę runnera: ON
Show the runner's name on Discord while a game is running. Turn this off to only show GTA VI. ||| Pokazuje nazwę runnera w Discordzie podczas gry. Wyłącz, aby pokazywać tylko GTA VI.
Pipeline / shared cache for CNF ||| Pipeline / wspólny cache dla CNF
Pipeline / shared cache for Original CNF ||| Pipeline / wspólny cache dla Original CNF
Pipeline / shared cache for Larpcity ||| Pipeline / wspólny cache dla Larpcity
Pipeline / shared cache for Larp-AMD ||| Pipeline / wspólny cache dla Larp-AMD
Show your Americas Launcher status on Discord while the launcher is open. ||| Pokazuj status Americas Launcher w Discordzie, gdy launcher jest otwarty.
Show the active build name on Discord while a game is running. Turn this off to only show GTA VI. ||| Pokazuj nazwę aktywnej wersji w Discordzie podczas gry. Wyłącz, aby pokazywać tylko GTA VI.
If Windows Security flags Original CNF, keep the file blocked. Check the download source and ask the runner’s maintainers to review the alert before running it. ||| Jeśli Zabezpieczenia Windows wyświetlą ostrzeżenie dotyczące Original CNF, pozostaw plik zablokowany. Sprawdź źródło pobrania i przed uruchomieniem poproś opiekunów runnera o weryfikację ostrzeżenia.
Mods for CNF may not work yet. This has not been tested. ||| Mody do CNF mogą jeszcze nie działać. Nie zostało to przetestowane.
%LOCALAPPDATA%\CNF-Larp\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\CNF-Larp\mods. Launcher tworzy go, jeśli go brakuje. Folderu nie można tu zmienić.
Found automatically: %LOCALAPPDATA%\CNF-Larp\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Znajdowane automatycznie: %LOCALAPPDATA%\CNF-Larp\data\<TITLE_ID>\saves. ID tytułu jest na każdym komputerze inne, więc launcher wyszukuje je za Ciebie. Folderu nie można tu zmienić.
Not found yet. Start CNF once so its data\TITLE_ID\saves folder is created, then press Refresh. ||| Jeszcze nie znaleziono. Uruchom CNF raz, aby utworzyć folder data\TITLE_ID\saves, a potem kliknij Odśwież.
Not found yet. Start CNF once, so its data\TITLE_ID folder is made, then open this page again. ||| Jeszcze nie znaleziono. Uruchom CNF raz, aby utworzyć folder data\TITLE_ID, a potem ponownie otwórz tę stronę.
Play Series S ||| Graj Series S
Play Series X ||| Graj Series X
The GitHub addresses of the runners are here. Click a runner to open its page in your browser. ||| Tutaj są adresy GitHub runnerów. Kliknij runner, aby otworzyć jego stronę w przeglądarce.
Which runner's saves do you want to bring back? ||| Zapisy którego runnera chcesz przywrócić?
There is no saves.old backup to bring back yet. A backup is made the first time you press Install. ||| Nie ma jeszcze kopii saves.old do przywrócenia. Kopia powstaje za pierwszym razem, gdy klikniesz Zainstaluj.
Restore the original saves for {0}? ||| Przywrócić pierwotne zapisy gry dla {0}?
The oldest backup is from {0}. ||| Najstarsza kopia zapasowa pochodzi z {0}.
Your current saves will move to saves.replaced and replace any previous copy there. ||| Bieżące zapisy zostaną przeniesione do folderu saves.replaced i zastąpią znajdującą się tam wcześniejszą kopię, jeśli istnieje.
Re-Saved: {0}. ||| Przywrócono: {0}.
Installed {0} into {1}. ||| Zainstalowano {0} w {1}.
Start {0} once first, so its saves folder (data\<TITLE_ID>\saves) is created. Nothing was installed there. ||| Najpierw uruchom {0} raz, aby utworzyć folder zapisów (data\<TITLE_ID>\saves). Nic tam nie zostało zainstalowane.
Choose a save in the list first. ||| Najpierw wybierz zapis z listy.
Loading saves... ||| Wczytywanie zapisów...
No saves in the list yet. ||| Na liście nie ma jeszcze zapisów.
Wait until CNF has finished. ||| Poczekaj, aż CNF się zakończy.
Set the Game Folder in Settings first. game-dir.txt is written with it. ||| Najpierw ustaw Game Folder w Ustawieniach. Zapisywany jest w nim game-dir.txt.
Install downloads larp.zip, extracts it and writes game-dir.txt with your Game Folder. Play runs series-s.cmd or series-x.cmd. ||| Install pobiera larp.zip, rozpakowuje go i zapisuje game-dir.txt z Game Folder. Play uruchamia series-s.cmd lub series-x.cmd.
Downloads the newest larp.zip. ||| Pobiera najnowszy larp.zip.
Different build ||| Inna kompilacja
Installed build: {0}. Use Install to switch to {1}. ||| Zainstalowana kompilacja: {0}. Kliknij Zainstaluj, aby zmienić ją na {1}.
Install save ||| Zainstaluj zapis
(applied) ||| (zastosowano)
This deletes victory.exe and the whole folder {0}, including its settings, cache and saves. Continue? ||| Usunie to victory.exe i cały folder {0}, wraz z ustawieniami, cache i zapisami. Kontynuować?
This deletes darner.exe and the whole folder {0}, including its settings, cache, NVIDIA files and any Darner saves. Continue? ||| Usunie to darner.exe i cały folder {0}, wraz z ustawieniami, cache, plikami NVIDIA i wszystkimi zapisami Darnera. Kontynuować?
Delete ViceX-Darner (vicex.dll and the vicex folder) from: {0}? Other mods are not touched. ||| Usunąć ViceX-Darner (vicex.dll i folder vicex) z: {0}? Inne mody nie zostaną naruszone.
Delete worldsmith.dll from: {0}? Other mods are not touched. ||| Usunąć worldsmith.dll z: {0}? Inne mody nie zostaną naruszone.
Could not check for updates (offline?). ||| Nie udało się sprawdzić aktualizacji (offline?).
Could not check the release page: {0} ||| Nie udało się sprawdzić strony wydań: {0}
Could not delete everything about ReVIctory: {0} ||| Nie udało się usunąć wszystkiego z ReVIctory: {0}
Could not delete everything about darner: {0} ||| Nie udało się usunąć wszystkiego z darner: {0}
Could not delete everything: {0} ||| Nie udało się wszystkiego usunąć: {0}
Could not delete victory.exe: {0} ||| Nie udało się usunąć victory.exe: {0}
Could not install ViceX-Darner: {0} ||| Nie udało się zainstalować ViceX-Darner: {0}
Could not install World Smith Trainer VI: {0} ||| Nie udało się zainstalować World Smith Trainer VI: {0}
Could not load the CNF releases: {0} ||| Nie udało się wczytać wydań CNF: {0}
Could not load the ReVIctory releases: {0} ||| Nie udało się wczytać wydań ReVIctory: {0}
Could not load the fix releases: {0} ||| Nie udało się wczytać wydań poprawki: {0}
Could not load the other releases from the release page: {0} ||| Nie udało się wczytać pozostałych wydań ze strony: {0}
Could not load the saves list: {0} ||| Nie udało się wczytać listy zapisów: {0}
Could not make the saves.old backup: {0} ||| Nie udało się utworzyć kopii saves.old: {0}
Could not open the file: {0} ||| Nie udało się otworzyć pliku: {0}
Could not read the CNF release page: {0} ||| Nie udało się odczytać strony wydań CNF: {0}
Could not read the ViceX-Darner release page: {0} ||| Nie udało się odczytać strony wydań ViceX-Darner: {0}
Could not read the World Smith Trainer VI release page: {0} ||| Nie udało się odczytać strony wydań World Smith Trainer VI: {0}
Could not read the fix releases: {0} ||| Nie udało się odczytać wydań poprawki: {0}
Could not start Foxhound.exe: {0} ||| Nie udało się uruchomić Foxhound.exe: {0}
Could not start darner.exe: {0} ||| Nie udało się uruchomić darner.exe: {0}
Re-Save failed: {0} ||| Re-Save nie powiodło się: {0}
Failed to delete Darner cache: {0} ||| Nie udało się usunąć cache Darnera: {0}
Failed to delete the CNF cache: {0} ||| Nie udało się usunąć cache CNF: {0}
Changes are written to {0} at once. Some take effect at the next start. ||| Zmiany są zapisywane w {0} od razu. Niektóre działają przy następnym uruchomieniu.
Not written: {0} ||| Nie zapisano: {0}
Install failed (is the game still running?): {0} ||| Instalacja nie powiodła się (czy gra nadal działa?): {0}
Delete failed (is the game still running?): {0} ||| Usuwanie nie powiodło się (czy gra nadal działa?): {0}
Downloading larp.zip... ||| Pobieranie larp.zip...
Downloading victory.exe... ||| Pobieranie victory.exe...
Downloads the newest leila.exe into the folder you choose. ||| Pobiera najnowszy leila.exe do wybranego folderu.
Downloads the newest victory.exe. ||| Pobiera najnowszy victory.exe.
Deletes the victory.exe in the game folder. ||| Usuwa victory.exe z folderu gry.
Deletes victory.exe and the revictory folder in %LOCALAPPDATA% (settings, cache, saves). ||| Usuwa victory.exe i folder revictory w %LOCALAPPDATA% (ustawienia, cache, zapisy).
Install darner.exe first (Install last or Install old). ||| Najpierw zainstaluj darner.exe (Install last lub Install old).
Install last downloads the newest victory.exe. Install old lets you pick any release. ||| Install last pobiera najnowszy victory.exe. Install old pozwala wybrać dowolne wydanie.
No Windows fix was found in the releases. ||| Nie znaleziono poprawki dla Windows w wydaniach.
No darner.exe is in that folder yet. Click Install to download it there. ||| W tym folderze nie ma jeszcze darner.exe. Kliknij Zainstaluj, aby go tam pobrać.
No releases with a larp.zip were found. ||| Nie znaleziono wydań z larp.zip.
No releases with a leila.exe were found. ||| Nie znaleziono wydań z leila.exe.
No releases with a victory.exe were found. ||| Nie znaleziono wydań z victory.exe.
Open Release ||| Otwórz wydanie
Open this build's test report on portwatch-vi.xyz ||| Otwórz raport testu tej wersji na portwatch-vi.xyz
Open this project's repository ||| Otwórz repozytorium projektu
Opens portwatch-vi.xyz in your browser to report a test. ||| Otwiera portwatch-vi.xyz w przeglądarce, aby zgłosić test.
Pick a victory.exe you put in place yourself. It counts as downloaded; its version is shown as unknown if no release matches. ||| Wybierz victory.exe, który sam umieściłeś. Jest liczony jako pobrany; jeśli żadne wydanie nie pasuje, jego wersja jest pokazywana jako nieznana.
Pick an earlier release of leila.exe. ||| Wybierz wcześniejsze wydanie leila.exe.
Pick any ReVIctory release. ||| Wybierz dowolne wydanie ReVIctory.
Pick any release. ||| Wybierz dowolne wydanie.
Pick the folder where darner.exe is (the folder with the game's exe). Nothing is downloaded. ||| Wybierz folder, w którym jest darner.exe (folder z exe gry). Nic nie jest pobierane.
Stop the game before deleting ReVIctory. ||| Zamknij grę przed usunięciem ReVIctory.
Stop the game before deleting victory.exe. ||| Zamknij grę przed usunięciem victory.exe.
The file must be victory.exe. ||| Plik musi być victory.exe.
Wait until victory.exe has finished. ||| Poczekaj, aż victory.exe się zakończy.
Choose the victory.exe you added yourself ||| Wybierz victory.exe, który sam dodałeś
Checking victory.exe against all releases... ||| Sprawdzanie victory.exe ze wszystkimi wydaniami...
Choose a release of leila.exe to download: ||| Wybierz wydanie leila.exe do pobrania:
Choose the folder for leila.exe (Leila sets up its game folder on first start) ||| Wybierz folder dla leila.exe (Leila konfiguruje folder gry przy pierwszym uruchomieniu)
Closest effort to playable ||| Najbliżej grywalności
CNF Mods Folder ||| Folder modów CNF
CNF Save folder ||| Folder zapisów CNF
Install "{0}" into: ||| Zainstalować „{0}” w:
Top 10 of The race, from ||| Top 10 w The race, z
The options of the game's F10 menu. Each change is written to settings.ini. ||| Opcje menu F10 gry. Każda zmiana jest zapisywana w settings.ini.
F9 shows the performance panel (frame rate and time, memory); F10 the settings menu: the upscaler (DLSS or FSR) with its mode and sharpening, frame generation (by DLSS or FSR) and Reflex, kept for the next launch. ||| F9 pokazuje panel wydajności (liczba klatek i czas, pamięć); F10 menu ustawień: upscaler (DLSS lub FSR) z trybem i ostrością, generowanie klatek (przez DLSS lub FSR) i Reflex, zachowane do następnego uruchomienia.
First launch only: CNF compiles shaders — this can take tens of minutes (about 30–40 min reported on a 16 GB card); loads are slow, don't close it. If the screen stays grey/idle after compiling, press Enter in the game window once. ||| Tylko przy pierwszym uruchomieniu: CNF kompiluje shadery — może to potrwać kilkadziesiąt minut (zgłaszane ok. 30–40 min na karcie 16 GB); ładowanie trwa długo, nie zamykaj okna. Jeśli po kompilacji ekran pozostanie szary lub bezczynny, naciśnij raz Enter w oknie gry.
FSR 4 (experimental) ||| FSR 4 (eksperymentalne)
Frame rate ||| Liczba klatek
Graphical fidelity ||| Jakość grafiki
Memory use ||| Zużycie pamięci
GPU: N/A ||| GPU: brak
Game executable (*.exe) ||| Plik wykonywalny gry (*.exe)
DLSS {0} draws the input size and upscales it to the output. ||| DLSS {0} renderuje w rozmiarze wejściowym i skaluje do wyjściowego.
DLSS {0} draws this size and upscales it to 1080p. ||| DLSS {0} renderuje w tym rozmiarze i skaluje do 1080p.
by {0} ||| autor: {0}
darner-settings.txt does not exist yet. Start Darner once: the game creates it. ||| Plik darner-settings.txt jeszcze nie istnieje. Uruchom Darnera raz: gra go utworzy.
Could not connect to git.gtahub.st. The site may be blocked on your network or temporarily unavailable. Check your internet connection (or try a different network), then try again. ||| Nie udało się połączyć z git.gtahub.st. Strona może być zablokowana w Twojej sieci lub chwilowo niedostępna. Sprawdź połączenie z internetem (lub spróbuj innej sieci) i spróbuj ponownie.
Check manually added CNF ||| Sprawdź ręcznie dodany CNF
Pick a CNF-Larp folder you put in place yourself. Updates, the shared cache and the saves then use that folder. ||| Wybierz folder CNF-Larp, który sam umieściłeś. Aktualizacje, wspólny cache i zapisy będą używać tego folderu.
Move CNF folder ||| Przenieś folder CNF
Larpcity (Community) ||| Larpcity (Community)
Downloads the newest worldsmith.dll. ||| Pobiera najnowszy plik worldsmith.dll.
Original CNF Mods Folder ||| Folder modów Original CNF
Mods for Original CNF do not work yet. This has not been tested. ||| Mody dla Original CNF jeszcze nie działają. Nie zostały przetestowane.
Larpcity (Community) Mods Folder ||| Folder modów Larpcity (Community)
The mods folder inside the Community CNF-Larp folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| Folder modów wewnątrz folderu Community CNF-Larp. Launcher tworzy go, jeśli go brakuje. Tego folderu nie można tutaj zmienić.
Larp-AMD Mods Folder ||| Folder modów Larp-AMD
The mods folder inside the Larp-AMD folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| Folder modów wewnątrz folderu Larp-AMD. Launcher tworzy go, jeśli go brakuje. Tego folderu nie można tutaj zmienić.
Installs worldsmith.dll into the runners you choose: Darner, VIctory Based Runners, Vodka, Community CNF-Larp and Larp-AMD. Original CNF is not included. ||| Instaluje worldsmith.dll w wybranych runnerach: Darner, VIctory Based Runners, Vodka, Community CNF-Larp i Larp-AMD. Original CNF nie jest uwzględniony.
Choose a World Smith Trainer VI version to download: ||| Wybierz wersję World Smith Trainer VI do pobrania:
Install an older World Smith Trainer VI ||| Zainstaluj starszą wersję World Smith Trainer VI
Could not read the World Smith Trainer VI releases: {0} ||| Nie udało się odczytać wydań World Smith Trainer VI: {0}
No World Smith Trainer VI release with a worldsmith.dll was found. ||| Nie znaleziono wydania World Smith Trainer VI z plikiem worldsmith.dll.
•  Larpcity (Community) ||| •  Larpcity (Community)
•  Original CNF ||| •  Original CNF
•  Larp-AMD ||| •  Larp-AMD
Original CNF save folder ||| Folder zapisów oryginalnego CNF
Larpcity (Community) save folder ||| Folder zapisów CNF-Larp od społeczności
Phone photos ||| Zdjęcia z telefonu
Export PNG ||| Eksportuj PNG
No phone photos found. Choose the game's storage folder. ||| Nie znaleziono zdjęć. Wybierz folder storage gry.
Cannot read this folder. Choose the game's storage folder. ||| Nie można odczytać folderu. Wybierz folder storage gry.
Cannot read this photo. Try another file or refresh. ||| Nie można odczytać zdjęcia. Wybierz inny plik lub odśwież listę.
Could not export. Choose a new PNG file name. ||| Eksport nie powiódł się. Wybierz nową nazwę pliku PNG.
The game may ignore files in the second saves folder. Back up both folders before making changes. ||| Gra może pomijać pliki w drugim folderze saves. Przed wprowadzeniem zmian zrób kopię zapasową obu folderów.
Gimzzy save folder ||| Folder zapisów Gimzzy
Not found yet. Start Gimzzy once so its data\TITLE_ID\saves folder is created, then press Refresh. ||| Jeszcze nie znaleziono. Uruchom Gimzzy raz, aby utworzyć folder data\TITLE_ID\saves, a potem kliknij Odśwież.
Achievements ||| Osiągnięcia
Only IDs and progress recorded on this PC are available. ||| Dostępne są tylko identyfikatory i postępy zapisane na tym komputerze.
Recorded {0} · Completed {1} ||| Zapisano {0} · Ukończono {1}
No local progress yet. LarpCity v1.3.1 and earlier do not record achievements. ||| Brak lokalnych postępów. LarpCity w wersji 1.3.1 i wcześniejszych nie zapisuje osiągnięć.
Some records could not be read. Check the data folder and refresh. ||| Nie udało się odczytać niektórych wpisów. Sprawdź folder danych i odśwież listę.
Choose data folder ||| Wybierz folder danych
Larp-AMD save folder ||| Folder zapisów Larp-AMD
Found automatically in the CNF-Larp-Community folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Znajdowane automatycznie w folderze CNF-Larp-Community: data\<TITLE_ID>\saves. Identyfikator tytułu jest inny na każdym komputerze, więc launcher szuka go za Ciebie. Folderu nie można tutaj zmienić.
Found automatically in the CNF-Larp-AMD folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Znajdowane automatycznie w folderze CNF-Larp-AMD: data\<TITLE_ID>\saves. Identyfikator tytułu jest inny na każdym komputerze, więc launcher szuka go za Ciebie. Folderu nie można tutaj zmienić.
Install downloads the zip release from git.gtahub.st/github/iceboerg00--larp-amd, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| Install pobiera wydanie zip z git.gtahub.st/github/iceboerg00--larp-amd, a następnie uruchamia configure.cmd w logu poniżej. Play uruchamia series-s.cmd lub series-x.cmd.
Original CNF ||| Oryginalny CNF
original CNF build ||| oryginalna wersja CNF
Community CNF-Larp ||| CNF-Larp od społeczności
Larp-AMD ||| Larp-AMD
Community Larp for AMD Gpu ||| Larp społecznościowy dla GPU AMD
Install downloads the nvidia-FULL or amd-FULL release from git.larpcity.xyz/larpcity/larp, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| Install pobiera wydanie nvidia-FULL lub amd-FULL z git.larpcity.xyz/larpcity/larp, a następnie uruchamia configure.cmd w logu poniżej. Play uruchamia series-s.cmd lub series-x.cmd.
Broken for now. It will be fixed later. ||| Obecnie uszkodzone. Zostanie naprawione później.
Please continue from the log below. ||| Kontynuuj według logu poniżej.
Install downloads larp.zip, extracts it and then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| Install pobiera larp.zip, rozpakowuje go, a następnie uruchamia configure.cmd w logu poniżej. Play uruchamia series-s.cmd lub series-x.cmd.
Set the Game Folder in Settings first. configure.cmd asks for it as its first question. ||| Najpierw ustaw Game Folder w Ustawieniach. configure.cmd pyta o niego jako pierwsze.
Download it manually and set it up by choosing the CNF folder with the gear icon at the top right. ||| Pobierz ręcznie i ustaw, wybierając folder CNF ikoną koła zębatego w prawym górnym rogu.
(please extract the file from the zip) ||| (najpierw wypakuj plik z zip)
Set default folder ||| Ustaw domyślny folder
Use the standard CNF-Larp folder in your AppData again. Files are not moved. ||| Wróć do standardowego folderu CNF-Larp w AppData. Pliki nie są przenoszone.
Move the whole CNF-Larp folder to another place. Updates, the shared cache and the saves then use the new place. ||| Przenieś cały folder CNF-Larp w inne miejsce. Aktualizacje, wspólny cache i zapisy będą używać nowego miejsca.
Choose the CNF-Larp folder ||| Wybierz folder CNF-Larp
Choose where to move CNF-Larp ||| Wybierz, gdzie przenieść CNF-Larp
This folder does not look like CNF-Larp. Pick the folder that contains bin\larp.exe, series-s.cmd or series-x.cmd. ||| Ten folder nie wygląda na CNF-Larp. Wybierz folder, w którym jest bin\larp.exe, series-s.cmd lub series-x.cmd.
The CNF-Larp folder will be moved to a new place. Moving it can break system settings that point to the old folder, for example shortcuts or links. Continue carefully? ||| Folder CNF-Larp zostanie przeniesiony w inne miejsce. Przeniesienie może zepsuć ustawienia systemu wskazujące na stary folder, na przykład skróty lub dowiązania. Kontynuować ostrożnie?
CNF is not installed here, so there is nothing to move. ||| CNF nie jest tu zainstalowany, więc nie ma czego przenosić.
A folder named CNF-Larp already exists in {0}. Pick another place. ||| W {0} istnieje już folder CNF-Larp. Wybierz inne miejsce.
Could not move CNF-Larp: {0} ||| Nie udało się przenieść CNF-Larp: {0}
CNF-Larp was moved to: {0} ||| Przeniesiono CNF-Larp do: {0}
Pick a place outside the CNF-Larp folder. ||| Wybierz miejsce poza folderem CNF-Larp.
Preparing the move... ||| Przygotowywanie przenoszenia...
Moving CNF-Larp: {0}% ({1} of {2}) ||| Przenoszenie CNF-Larp: {0}% ({1} z {2})
Found automatically in the CNF-Larp folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Znajdowane automatycznie w folderze CNF-Larp: data\<TITLE_ID>\saves. ID tytułu jest na każdym komputerze inne, więc launcher wyszukuje je za Ciebie. Folderu nie można tu zmienić.
The mods folder inside the CNF-Larp folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| Folder modów wewnątrz folderu CNF-Larp. Launcher tworzy go, jeśli go brakuje. Folderu nie można tu zmienić.
%LocalAppData%\CNF-Larp\cache ||| %LocalAppData%\CNF-Larp\cache
Choose the Game Folder and the Game Executable in Settings first. ||| Najpierw wybierz folder gry oraz plik wykonywalny gry w Ustawieniach.
Please select the required information from the log. ||| Wybierz wymagane informacje w logu poniżej.
Setup completed. ||| Konfiguracja zakończona.
Wait until the CNF runner has finished, then delete it. ||| Poczekaj, aż runner CNF się zakończy, a potem go usuń.
Delete {0}? Its whole folder is removed, including everything saved in it. ||| Usunąć {0}? Cały jego folder zostanie usunięty wraz ze wszystkim, co w nim zapisano.
Failed to delete the {0} cache: {1} ||| Nie udało się usunąć pamięci podręcznej {0}: {1}
Could not rename the folder to CNF-Larp: {0} ||| Nie udało się zmienić nazwy folderu na CNF-Larp: {0}
A folder named CNF-Larp already exists in {0}. Rename or move it first. ||| W {0} istnieje już folder o nazwie CNF-Larp. Najpierw zmień jego nazwę lub go przenieś.
A folder named {0} already exists in {1}. Pick another place. ||| W {1} istnieje już folder o nazwie {0}. Wybierz inne miejsce.
CNF-Larp was copied to {0}, and CNF now uses that folder. {1} ||| Skopiowano CNF-Larp do {0} i CNF korzysta teraz z tego folderu. {1}
  by ReTerryDavis |||   przez ReTerryDavis
  by TrustNo1-Coder |||   przez TrustNo1-Coder
  by readmet3xt-lab |||   przez readmet3xt-lab
  by recklessfish |||   przez recklessfish
%LocalAppData%\darner\cache ||| %LocalAppData%\darner\cache
Add local folder ||| Dodaj folder lokalny
CNF-Larp was copied to  ||| CNF-Larp został skopiowany do 
Change Console ||| Zmień konsolę
Check for Updates ||| Sprawdź aktualizacje
Cool Start failed:  ||| Nie udało się Cool Start: 
Cool Start will delete all installed runners (Victory / XCL), pipeline/shader cache, and reset Americas Launcher local files.\n\nAre you sure you want to start fresh? ||| Cool Start usunie wszystkie zainstalowane runnery (Victory / XCL), pamięć podręczną potoków i shaderów oraz zresetuje lokalne pliki Americas Launcher.\n\nCzy na pewno chcesz zacząć od nowa?
Could not check the release page:  ||| Nie można sprawdzić strony wydań: 
Could not delete darner.exe:  ||| Nie można usunąć darner.exe: 
Could not delete everything about ReVIctory:  ||| Nie można usunąć wszystkiego o ReVIctory: 
Could not delete everything about darner:  ||| Nie można usunąć wszystkiego o darner: 
Could not delete everything:  ||| Nie można usunąć wszystkiego: 
Could not delete victory.exe:  ||| Nie można usunąć victory.exe: 
Could not install World Smith Trainer VI:  ||| Nie można zainstalować World Smith Trainer VI: 
Could not load the other releases from the release page:  ||| Nie można wczytać pozostałych wydań ze strony wydań: 
Could not make the saves.old backup:  ||| Nie można utworzyć kopii zapasowej saves.old: 
Could not move CNF-Larp:  ||| Nie można przenieść CNF-Larp: 
Could not move everything:  ||| Nie można przenieść wszystkiego: 
Could not move the file:  ||| Nie można przenieść pliku: 
Could not open browser:  ||| Nie można otworzyć przeglądarki: 
Could not open the file:  ||| Nie można otworzyć pliku: 
Could not open the folder:  ||| Nie można otworzyć folderu: 
Could not read the World Smith Trainer VI release page:  ||| Nie można odczytać strony wydań World Smith Trainer VI: 
Could not read the World Smith Trainer VI releases:  ||| Nie można odczytać wydań World Smith Trainer VI: 
Could not rename the folder to CNF-Larp:  ||| Nie można zmienić nazwy folderu na CNF-Larp: 
Could not start darner.exe:  ||| Nie można uruchomić darner.exe: 
Data is fetched live from  ||| Dane są pobierane na żywo z 
Delete everything in the mods folder of  ||| Usuń wszystko w folderze mods z 
Delete worldsmith.dll from:  ||| Usuń worldsmith.dll z: 
Export a save from this PC into a local zip, or import one back. ||| Wyeksportuj zapis z tego komputera do lokalnego pliku zip lub zaimportuj zapis z powrotem.
Export/Import ▾ ||| Eksport/Import ▾
FRAME GENERATION ||| GENEROWANIE KLATEK
FRAME RATE ||| CZĘSTOTLIWOŚĆ KLATEK
Failed to delete Darner cache:  ||| Nie udało się usunąć pamięci podręcznej Darner: 
Failed to delete pipeline cache:  ||| Nie udało się usunąć pamięci podręcznej potoków: 
Found automatically in the CNF-Larp folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Znajdowany automatycznie w folderze CNF-Larp: data\&lt;TITLE_ID&gt;\saves. Identyfikator tytułu jest inny na każdym komputerze, dlatego launcher wyszukuje go za Ciebie. Tego folderu nie można tutaj zmienić.
Found automatically in the CNF-Larp-AMD folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Znajdowany automatycznie w folderze CNF-Larp-AMD: data\&lt;TITLE_ID&gt;\saves. Identyfikator tytułu jest inny na każdym komputerze, dlatego launcher wyszukuje go za Ciebie. Tego folderu nie można tutaj zmienić.
Found automatically in the CNF-Larp-Community folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Znajdowany automatycznie w folderze CNF-Larp-Community: data\&lt;TITLE_ID&gt;\saves. Identyfikator tytułu jest inny na każdym komputerze, dlatego launcher wyszukuje go za Ciebie. Tego folderu nie można tutaj zmienić.
Found automatically: %LOCALAPPDATA%\darner\data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Znajdowany automatycznie: %LOCALAPPDATA%\darner\data\&lt;TITLE_ID&gt;\saves. Identyfikator tytułu jest inny na każdym komputerze, dlatego launcher wyszukuje go za Ciebie. Tego folderu nie można tutaj zmienić.
Found automatically: %LOCALAPPDATA%\victory\data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Znajdowany automatycznie: %LOCALAPPDATA%\victory\data\&lt;TITLE_ID&gt;\saves. Identyfikator tytułu jest inny na każdym komputerze, dlatego launcher wyszukuje go za Ciebie. Tego folderu nie można tutaj zmienić.
GAME EXE (game_scarlett_master.exe) ||| PLIK EXE GRY (game_scarlett_master.exe)
Install failed:  ||| Instalacja nie powiodła się: 
Launch Options ||| Opcje uruchamiania
Move folder ||| Przenieś folder
New ||| Nowy
Not found yet. Start CNF once so its data\\TITLE_ID\\saves folder is created, then press Refresh. ||| Jeszcze nie znaleziono. Uruchom CNF raz, aby utworzyć folder data\\TITLE_ID\\saves, a następnie naciśnij Odśwież.
Open this runner's GitHub page in your browser. ||| Otwórz stronę GitHub tego runnera w przeglądarce.
Re-Save brings back the saves from before Install for:  ||| Re-Save przywraca zapisy sprzed instalacji dla: 
Re-Save failed:  ||| Re-Save nie powiodło się: 
Some files could not be deleted:\n ||| Nie udało się usunąć niektórych plików:\n
Start  ||| Start 
Streamline folder (bin\\x64) ||| Folder Streamline (bin\\x64)
The console version you select here will be saved, and subsequent launches will start the selected console directly. You can change this option later from the settings in the top right of Quick Play. ||| Wybrana tutaj wersja konsoli zostanie zapisana, a kolejne uruchomienia będą bezpośrednio uruchamiać wybraną konsolę. Tę opcję możesz później zmienić w ustawieniach w prawym górnym rogu Quick Play.
The folder must be named \ ||| Folder musi nosić nazwę \
This deletes darner.exe and the whole folder  ||| To usuwa darner.exe i cały folder 
This deletes victory.exe and the whole folder  ||| To usuwa victory.exe i cały folder 
This folder does not look like CNF-Larp. Pick the folder that contains bin\\larp.exe, series-s.cmd or series-x.cmd. ||| Ten folder nie wygląda na CNF-Larp. Wybierz folder zawierający bin\\larp.exe, series-s.cmd lub series-x.cmd.
Top 10 of The race, from  ||| Top 10 wyścigu z 
Your current save was kept in a backup folder called saves.old, next to the saves folder, for:  ||| Twój bieżący zapis został zachowany w folderze kopii zapasowej o nazwie saves.old, obok folderu saves, dla: 
Your own extra arguments and environment variables for each runner. ||| Twoje własne dodatkowe argumenty i zmienne środowiskowe dla każdego runnera.
darner.exe must be downloaded into the folder where your game files and the game's exe are  ||| darner.exe należy pobrać do folderu, w którym znajdują się pliki gry i exe gry 
Adding OptiScaler will be available from the mod list. ||| Dodawanie OptiScaler będzie dostępne z listy modów.
Easier setup: a getting-started guide will be added so new users can get going faster. ||| Łatwiejsza konfiguracja: zostanie dodany przewodnik dla początkujących, aby nowi użytkownicy szybciej zaczęli.
•  Larp-AMD in CNF ||| •  Larp-AMD w CNF
•  Larpcity in CNF ||| •  Larpcity w CNF
•  Original CNF in CNF ||| •  Oryginalny CNF w CNF
Quick Play will be more useful and better looking. ||| Quick Play będzie bardziej przydatny i ładniejszy.
The Mods section will be improved and its mod list expanded. ||| Sekcja Mody zostanie ulepszona, a lista modów rozszerzona.
Vodka, Larp-dilih and Gimzzy runners will be added. ||| Zostaną dodane runnery Vodka, Larp-dilih i Gimzzy.
Want a new language in the launcher? Send your language request through the questions and requests link in the bottom left. ||| Chcesz nowy język w launcherze? Wyślij prośbę przez link Pytania i prośby w lewym dolnym rogu.
Add Custom Runner ||| Dodaj własny runner
Add to favourites ||| Dodaj do ulubionych
Remove from favourites ||| Usuń z ulubionych
Remove this custom runner? ||| Usunąć ten własny runner?
Open page ||| Otwórz stronę
Installed ||| Zainstalowano
Has its own page: Launch > {0} ||| Ma własną stronę: Uruchamianie > {0}
Settings on its own page ||| Ustawienia na własnej stronie
Open its page: settings, updates and the log. ||| Otwiera jego stronę: ustawienia, aktualizacje i dziennik.
Game Settings ||| Ustawienia gry
The console version you select here will be saved, and subsequent launches will start the selected console directly. You can change this option later from the settings in the top right of the Quick Play card. ||| Wybrana tutaj wersja konsoli zostanie zapisana, a kolejne uruchomienia będą bezpośrednio uruchamiać wybraną konsolę. Tę opcję możesz później zmienić w ustawieniach w prawym górnym rogu Quick Play.
# Launcher 3.0 (Vodka, Gimzzy, Larp Based, interface size)
Open Vodka's GitHub page in your browser. ||| Otwiera stronę GitHub Vodki w przeglądarce.
Select Version ||| Wybierz wersję
Pick any GitHub release, pre-releases included. Its commit is downloaded and built. ||| Wybierz dowolne wydanie z GitHuba, także wersje wstępne. Jego commit zostanie pobrany i zbudowany.
Checks whether a newer release or commit is available. ||| Sprawdza, czy jest nowsze wydanie lub commit.
New source is downloaded. Build it to get vodka.exe. ||| Pobrano nowy kod źródłowy. Zbuduj go, aby otrzymać vodka.exe.
First launch only: Vodka compiles shaders — this can take tens of minutes (about 30–40 min reported on a 16 GB card); loads are slow, don't close it. If the screen stays grey/idle after compiling, press Enter in the game window once. ||| Tylko przy pierwszym uruchomieniu: Vodka kompiluje shadery — może to potrwać kilkadziesiąt minut (około 30–40 min na karcie 16 GB); wczytywanie jest wolne, nie zamykaj gry. Jeśli po kompilacji ekran pozostaje szary lub bezczynny, naciśnij raz Enter w oknie gry.
Larpcity in Larp Based ||| Larpcity w Larp Based
Original CNF in Larp Based ||| Oryginalny CNF w Larp Based
Larp-AMD in Larp Based ||| Larp-AMD w Larp Based
Built from source (Stable or Select Version) ||| Zbudowany ze źródeł (stabilna lub wybrana wersja)
Gimzzy - Based Larp-CNF Runner ||| Gimzzy - runner Larp-CNF oparty na Larp
Vodka Mods Folder ||| Folder modów Vodka
The mods folder inside the Vodka folder (%LOCALAPPDATA%\larp\mods by default). Vodka loads every .dll and .asi in it at the next start. It also loads the mods in the mods folder beside vodka.exe, which is not shown here. The folder cannot be changed here. ||| Folder modów w folderze Vodka (domyślnie %LOCALAPPDATA%\larp\mods). Vodka wczytuje przy następnym uruchomieniu każdy plik .dll i .asi z tego folderu. Wczytuje też mody z folderu mods obok vodka.exe, który nie jest tu pokazany. Folderu nie można tu zmienić.
Gimzzy Mods Folder ||| Folder modów Gimzzy
The mods folder inside the Gimzzy folder. The launcher does not create it. The folder cannot be changed here. ||| Folder modów w folderze Gimzzy. Launcher go nie tworzy. Folderu nie można tu zmienić.
Gimzzy does not load mods yet. Files in this folder have no effect. ||| Gimzzy nie wczytuje jeszcze modów. Pliki w tym folderze nic nie zmieniają.
Pipeline / shared cache for Vodka ||| Pipeline / wspólna pamięć podręczna dla Vodka
Interface size ||| Rozmiar interfejsu
# Play time
Play time ||| Czas gry
No play time yet. It is counted from Play until the game closes. ||| Brak czasu gry. Jest liczony od Graj do zamknięcia gry.
{n0} h {n1} min ||| {n0} godz. {n1} min
{n0} h ||| {n0} godz.
{n0} min ||| {n0} min
less than a minute ||| mniej niż minuta
Played: {0} ||| Grano: {0}
In all: {0} ||| Łącznie: {0}
Running now ||| Uruchomiony teraz
Last played {0} ||| Ostatnio grano {0}
Played {0} this time, {1} in all. ||| Tym razem grano {0}, łącznie {1}.
# Start from a shortcut (--play)
Quick Play is not set up yet. Set it up on Home first. ||| Szybka gra nie jest jeszcze skonfigurowana. Najpierw skonfiguruj ją na stronie głównej.
{0} is not installed. Install it on the Larp Based page first. ||| {0} nie jest zainstalowany. Najpierw zainstaluj go na stronie Larp Based.
{0} is not installed. Install it in the launcher first. ||| {0} nie jest zainstalowany. Najpierw zainstaluj go w launcherze.
There is no runner called '{0}'. Use cnf-original, cnf-community, cnf-amd, cnf-gimzzy, quickplay or a runner's id (vodka, sandbar, ...). ||| Nie ma runnera o nazwie '{0}'. Użyj cnf-original, cnf-community, cnf-amd, cnf-gimzzy, quickplay lub id runnera (vodka, sandbar, ...).
# Discord button
Discord ||| Discord
Join our Discord for support ||| Dołącz do naszego Discorda, aby uzyskać pomoc
# Portwatch Mods
Browse Portwatch mods ||| Przeglądaj mody Portwatch
Portwatch Mods ||| Mody Portwatch
Search mods or creators ||| Szukaj modów lub twórców
All categories ||| Wszystkie kategorie
Most liked ||| Najpopularniejsze
Newest ||| Najnowsze
Mod menus ||| Menu modów
Script hooks ||| Hooki skryptów
Graphics ||| Grafika
Fun ||| Zabawa
Multiplayer ||| Tryb wieloosobowy
Launchers ||| Launchery
Other ||| Inne
Choose a runner ||| Wybierz runner
No eligible runners ||| Brak zgodnych runnerów
Only reported working ||| Tylko działające według użytkowników
Creator’s page ↗ ||| Strona twórcy ↗
Compatibility ||| Zgodność
Positive reports / total reports ||| Pozytywne zgłoszenia / wszystkie zgłoszenia
No compatibility reports yet. ||| Brak zgłoszeń dotyczących zgodności.
Reported working ||| Działa według użytkowników
No reports for this runner. Check compatibility with the creator. ||| Brak zgłoszeń dla tego runnera. Zapytaj twórcę o zgodność.
Compatibility is uncertain. Check the creator’s instructions. ||| Zgodność niepewna. Sprawdź instrukcje twórcy.
Choose a runner in the built-in installer. ||| Wybierz runner we wbudowanym instalatorze.
Follow the creator’s setup instructions for this project. ||| Postępuj zgodnie z instrukcjami twórcy projektu.
Install a supported runner, then refresh. ||| Zainstaluj obsługiwany runner i odśwież listę.
Choose a runner to review the install. ||| Wybierz runner, aby sprawdzić instalację.
Open installer ||| Otwórz instalator
Review install ||| Sprawdź instalację
View project ||| Zobacz projekt
Review installation ||| Sprawdź instalację
Only install mods from creators you trust. Mods can run code when you start the runner. ||| Instaluj tylko mody od zaufanych twórców. Mody mogą wykonywać kod podczas uruchamiania runnera.
Files to add ||| Pliki do dodania
Existing files will not be replaced. ||| Istniejące pliki nie zostaną zastąpione.
VIctory runners share their mods folder. ||| Runnery VIctory mają wspólny folder modów.
No matching mods. Try a different search or filter. ||| Nie znaleziono modów. Zmień zapytanie lub filtr.
See the creator’s page for details. ||| Szczegóły znajdziesz na stronie twórcy.
Loading Portwatch mods… ||| Wczytywanie modów Portwatch…
Live reports are unavailable. Showing Portwatch’s published catalog. ||| Bieżące zgłoszenia są niedostępne. Wyświetlono katalog opublikowany przez Portwatch.
Could not load the Portwatch catalog. ||| Nie udało się wczytać katalogu Portwatch.
Checking the latest release… ||| Sprawdzanie najnowszego wydania…
Choose the release file for your runner. ||| Wybierz plik wydania dla swojego runnera.
Downloading and checking files… ||| Pobieranie i sprawdzanie plików…
Installing… ||| Instalowanie…
Cancelled. ||| Anulowano.
The request timed out. Try again. ||| Przekroczono limit czasu. Spróbuj ponownie.
No published release was found. Open the creator’s page. ||| Nie znaleziono wydania. Otwórz stronę twórcy.
No supported release file with a SHA-256 was found. Open the creator’s page. ||| Nie znaleziono obsługiwanego pliku z sumą SHA-256. Otwórz stronę twórcy.
This package needs a custom setup. Open the creator’s page for installation instructions. ||| Ten pakiet wymaga specjalnej konfiguracji. Sprawdź instrukcje instalacji na stronie twórcy.
The runner changed or is busy. Check the selection and try again. ||| Runner się zmienił lub jest zajęty. Sprawdź wybór i spróbuj ponownie.
This file already exists. No existing files will be replaced. ||| Ten plik już istnieje. Żaden istniejący plik nie zostanie zastąpiony.
Install VISE with the required plugins in this runner first. ||| Najpierw zainstaluj VISE z wymaganymi wtyczkami w tym runnerze.
This package needs ViceHook in the runner’s mods folder. ||| Ten pakiet wymaga ViceHook w folderze modów runnera.
This ASI needs a single identifiable loader. Check the creator’s instructions for VISE or ViceHook. ||| Ten plik ASI wymaga jednego rozpoznanego loadera. Sprawdź instrukcje twórcy dotyczące VISE lub ViceHook.
The download does not match GitHub’s SHA-256. No files were installed. ||| Suma SHA-256 różni się od podanej w GitHub. Nie zainstalowano żadnych plików.
GitHub is limiting requests. Try again later or open the creator’s page. ||| GitHub ogranicza liczbę żądań. Spróbuj później lub otwórz stronę twórcy.
This runner has no dedicated mods folder. Check its settings or use the creator’s instructions. ||| Runner nie ma osobnego folderu modów. Sprawdź ustawienia lub instrukcje twórcy.
Wait for the current operation or game to finish. ||| Poczekaj na zakończenie operacji lub gry.
Adds one shortcut to Steam that opens the launcher. Steam must be closed while it is added. ||| Dodaje jeden skrót do Steam, który otwiera launcher. Steam musi być zamknięty podczas dodawania.
Adds your own station to the radio wheel: local music, YouTube, Plex or Spotify. Install runs the author's installer for each chosen runner (VISE is installed too if it is missing). Delete keeps your music and settings. VISE is removed too when no other mod uses it. ||| Dodaje własną stację do koła radiowego: lokalną muzykę, YouTube, Plex lub Spotify. Zainstaluj uruchamia instalator autora dla każdego wybranego runnera (VISE jest także instalowany, jeśli go brakuje). Usuń zachowuje Twoją muzykę i ustawienia. VISE jest także usuwany, gdy nie używa go żaden inny mod.
Allow Co-Op ||| Zezwól na Co-Op
Before you start the game, press Runtime and download the required files. ||| Przed uruchomieniem gry naciśnij Runtime i pobierz wymagane pliki.
Direct3D Agility SDK is missing. Download it in Runtime to enable Play. ||| Brakuje Direct3D Agility SDK. Pobierz go w Runtime, aby włączyć Graj.
Download a ready-made build from the repository's GitHub releases. Nothing is built. ||| Pobierz gotową wersję z wydań GitHub repozytorium. Nic nie jest budowane.
Download the runtime files (DLSS, Streamline, FSR, ...) next to vodka.exe. ||| Pobierz pliki runtime (DLSS, Streamline, FSR, ...) obok vodka.exe.
Download the runtime files MiniXS uses, into its folder. ||| Pobierz pliki runtime, z których korzysta MiniXS, do jego folderu.
Downloads the newest release and runs its installer. ||| Pobiera najnowsze wydanie i uruchamia jego instalator.
Downloads the newest stable MiniXS.exe. ||| Pobiera najnowszy stabilny MiniXS.exe.
Drop a runner folder to use it ||| Przeciągnij folder runnera, aby go użyć
For Darner, enable mods when asked during install. You can also change Load mods under Game Settings → Other settings → Tools. Restart the game, then press F8. ||| W przypadku Darner włącz mody, gdy instalator o to zapyta. Możesz też zmienić Wczytuj mody w Ustawienia gry → Inne ustawienia → Narzędzia. Uruchom grę ponownie, a następnie naciśnij F8.
Found automatically: %LOCALAPPDATA%\larp\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Znaleziono automatycznie: %LOCALAPPDATA%\larp\data\<TITLE_ID>\saves. Identyfikator tytułu jest inny na każdym komputerze, dlatego launcher wyszukuje go za Ciebie. Tego folderu nie można tu zmienić.
Game settings: to change the game's settings, press F10 in the game. ||| Ustawienia gry: aby zmienić ustawienia gry, naciśnij F10 w grze.
Gameplay mod for VIctory, darner and the larp runners. Install asks which runner it is for. ||| Mod rozgrywki dla VIctory, darner i runnerów larp. Instalator pyta, dla którego runnera jest przeznaczony.
Install Stable ||| Zainstaluj stabilną
Install latest release ||| Zainstaluj najnowsze wydanie
Keyboard and mouse controls for Vodka, through the release's own installer. Install downloads the newest release and checks it. ||| Sterowanie klawiaturą i myszą dla Vodka, za pomocą instalatora wydania. Zainstaluj pobiera najnowsze wydanie i je sprawdza.
More runners will be added in the future. ||| W przyszłości zostaną dodane kolejne runnery.
Music folder ||| Folder muzyki
New Mods ||| Nowe mody
Nothing is copied, moved or downloaded. ||| Nic nie jest kopiowane, przenoszone ani pobierane.
Open the LarpCity error guide ||| Otwórz przewodnik po błędach LarpCity
Pick any release, pre-releases included. ||| Wybierz dowolne wydanie, także wersje przedpremierowe.
Remove truekeys from Vodka ||| Usuń truekeys z Vodka
Steam shows this name for the Americas Launcher shortcut. Click Add your runner to steam again after changing it. ||| Steam wyświetla tę nazwę dla skrótu Americas Launcher. Po zmianie kliknij ponownie Dodaj swój runner do Steam.
The commit of the latest GitHub release (recommended). ||| Commit najnowszego wydania GitHub (zalecane).
The newest release with a Windows zip or exe. ||| Najnowsze wydanie z plikiem zip lub exe dla Windows.
Unlock notifications, a progress list and the 100% checklist. Installs Achievements.dll into the runners you choose: Vodka, Community CNF-Larp, Larp-AMD and MiniXS. Press F11 in the game to see the list. ||| Powiadomienia o odblokowaniach, lista postępów i lista kontrolna 100%. Instaluje Achievements.dll w wybranych runnerach: Vodka, Community CNF-Larp, Larp-AMD i MiniXS. Naciśnij F11 w grze, aby zobaczyć listę.
custom3 ||| custom3
dlaa ||| dlaa
dlss ||| dlss
fsr ||| fsr
fsr4 ||| fsr4
gimzzy ||| gimzzy
https://buymeacoffee.com/americaslauncher ||| https://buymeacoffee.com/americaslauncher
https://git.gtahub.st/recklessfish/CNF-Larp/ ||| https://git.gtahub.st/recklessfish/CNF-Larp/
minixs ||| minixs
new:game ||| new:game
new:gimzzy ||| new:gimzzy
new:larp ||| new:larp
new:launch ||| new:launch
new:mods ||| new:mods
new:runtime ||| new:runtime
new:savebackup ||| new:savebackup
new:vodka ||| new:vodka
original ||| oryginalny
portwatch-vi.xyz ||| portwatch-vi.xyz
runnerNew ||| runnerNew
series-s ||| series-s
series-x ||| series-x
ultraperformance ||| ultraperformance
vodka ||| vodka
zh-Hans ||| zh-Hans
zh-Hant ||| zh-Hant
Changes are saved at once. The game reads most of them while it runs. ||| Zmiany są zapisywane od razu. Gra odczytuje większość z nich podczas działania.
Choose a SumoNoir Achievements version to download: ||| Wybierz wersję SumoNoir Achievements do pobrania:
Choose a Vice Mod + Custom Radio version to download: ||| Wybierz wersję Vice Mod + Custom Radio do pobrania:
Choose the folder that has {0} ||| Wybierz folder, który zawiera {0}
Choose the parent folder of Vodka's data, cache or mods folder. ||| Wybierz folder nadrzędny dla folderu danych, pamięci podręcznej lub modów Vodka.
Close Steam first, then try again. Steam rewrites its shortcut file while it runs, so the change would be lost. ||| Najpierw zamknij Steam, a potem spróbuj ponownie. Steam nadpisuje swój plik skrótu podczas działania, więc zmiana zostałaby utracona.
Close the game first, then install or remove truekeys. ||| Najpierw zamknij grę, a potem zainstaluj lub usuń truekeys.
Close the game first. A save cannot be restored while a game is running. ||| Najpierw zamknij grę. Zapisu nie można przywrócić, gdy gra jest uruchomiona.
Continue? ||| Kontynuować?
Contributions ||| Wkład
Cool Start ||| Cool Start
Cool Start finished. Your save exports, data, mods and custom folders were kept. ||| Cool Start zakończony. Eksporty zapisów, dane, mody i foldery niestandardowe zostały zachowane.
Could not download Kerosene:  ||| Nie można pobrać Kerosene: 
Could not download Menyoo DX12:  ||| Nie można pobrać Menyoo DX12: 
Could not download Vice Mod + Custom Radio:  ||| Nie można pobrać Vice Mod + Custom Radio: 
Could not get the Vice Mod + Custom Radio installer to remove it:  ||| Nie można pobrać instalatora Vice Mod + Custom Radio, aby go usunąć: 
Could not install SumoNoir Achievements:  ||| Nie można zainstalować SumoNoir Achievements: 
Could not move the MiniXS folder:  ||| Nie można przenieść folderu MiniXS: 
Could not move the Vodka folder:  ||| Nie można przenieść folderu Vodka: 
Could not open the music folder:  ||| Nie można otworzyć folderu muzyki: 
Could not open truekeys.ini:  ||| Nie można otworzyć truekeys.ini: 
Could not read the SumoNoir Achievements release page:  ||| Nie można odczytać strony wydań SumoNoir Achievements: 
Could not read the SumoNoir Achievements releases:  ||| Nie można odczytać wydań SumoNoir Achievements: 
Could not read the Vice Mod + Custom Radio release page:  ||| Nie można odczytać strony wydań Vice Mod + Custom Radio: 
Could not read the Vice Mod + Custom Radio releases:  ||| Nie można odczytać wydań Vice Mod + Custom Radio: 
Could not start the Kerosene script:  ||| Nie można uruchomić skryptu Kerosene: 
Could not start the Menyoo installer:  ||| Nie można uruchomić instalatora Menyoo: 
Could not start the Vice Mod + Custom Radio installer:  ||| Nie można uruchomić instalatora Vice Mod + Custom Radio: 
Delete Achievements.dll from:  ||| Usuń Achievements.dll z: 
Download the runtime files that Vodka uses. "Download all" puts every file next to vodka.exe. ||| Pobierz pliki runtime, których używa Vodka. "Pobierz wszystko" umieszcza każdy plik obok vodka.exe.
Enable mods for Darner? Darner will load every DLL in its mods folder the next time it starts. ||| Włączyć mody dla Darner? Darner załaduje każdy DLL z folderu modów przy następnym uruchomieniu.
Install Achievements.dll into: ||| Zainstaluj Achievements.dll w:
Install an older SumoNoir Achievements ||| Zainstaluj starszą wersję SumoNoir Achievements
Install an older Vice Mod + Custom Radio ||| Zainstaluj starszą wersję Vice Mod + Custom Radio
Install into the plugins folder of: ||| Zainstaluj w folderze plugins w:
Installs on this PC ||| Zainstalowane na tym komputerze
Kerosene is not installed for any runner. ||| Kerosene nie jest zainstalowane dla żadnego runnera.
Larp build (not recognised) ||| Build larp (nierozpoznany)
LarpCity ·  ||| LarpCity · 
Move Vodka folder ||| Przenieś folder Vodka
No SumoNoir Achievements release with an Achievements.dll was found. ||| Nie znaleziono wydania SumoNoir Achievements z plikiem Achievements.dll.
No Vice Mod + Custom Radio release with  ||| Nie znaleziono wydania Vice Mod + Custom Radio z 
No default builds or caches to remove. Custom folders are kept. ||| Brak domyślnych buildów ani pamięci podręcznych do usunięcia. Foldery niestandardowe są zachowane.
No larp or Vodka runner with its game exe was found. Set the runner's folder first (under its Play button). ||| Nie znaleziono runnera larp ani Vodka z plikiem exe gry. Najpierw ustaw folder runnera (pod jego przyciskiem Graj).
No releases with a Windows zip or exe were found. ||| Nie znaleziono wydań z plikiem zip lub exe dla Windows.
No runner has a saves folder yet. Start a runner once so its saves folder (data\TITLE_ID\saves) is created. ||| Żaden runner nie ma jeszcze folderu zapisów. Uruchom runner raz, aby utworzyć jego folder zapisów (data\TITLE_ID\saves).
No runner was found in that folder. Drop the folder that holds the runner's .exe. ||| Nie znaleziono runnera w tym folderze. Przeciągnij folder zawierający plik .exe runnera.
No runner with its game exe was found. Install the runner first, then try again. ||| Nie znaleziono runnera z plikiem exe gry. Najpierw zainstaluj runner, a potem spróbuj ponownie.
No runner with its game exe was found. Set the runner's folder first (under its Play button). ||| Nie znaleziono runnera z plikiem exe gry. Najpierw ustaw folder runnera (pod jego przyciskiem Graj).
No saves were found in that folder. Choose a saves folder, the data folder that holds TITLE_ID\saves, or the runner folder that holds data. ||| W tym folderze nie znaleziono zapisów. Wybierz folder zapisów, folder data zawierający TITLE_ID\saves lub folder runnera zawierający data.
Nothing found. Drag the runner's folder onto the launcher instead. ||| Nic nie znaleziono. Zamiast tego przeciągnij folder runnera na launcher.
Pick a place outside the Vodka folder. ||| Wybierz miejsce poza folderem Vodka.
Portable mode needs a writable folder. Move the launcher to a folder you can write to. ||| Tryb przenośny wymaga folderu z prawem zapisu. Przenieś launcher do folderu, do którego możesz zapisywać.
Remove truekeys from the game folder? Its truekeys.ini (your key bindings) is deleted too. Copy that file first if you want to keep it. ||| Usunąć truekeys z folderu gry? Jego plik truekeys.ini (Twoje przypisania klawiszy) również zostanie usunięty. Jeśli chcesz go zachować, najpierw skopiuj ten plik.
Restore this save into  ||| Przywróć ten zapis do 
Search finished. ||| Wyszukiwanie zakończone.
Set the game first (its folder and game.exe). truekeys goes into the game's folder. ||| Najpierw ustaw grę (jej folder i game.exe). truekeys trafi do folderu gry.
Several runners use this folder. Check the folder shown under each runner's Play button before deleting it. ||| Kilka runnerów używa tego folderu. Sprawdź folder pokazany pod przyciskiem Graj każdego runnera przed usunięciem.
Something went wrong. The launcher stays open; restart it if it does not behave as expected. The details are also in crash.log. ||| Coś poszło nie tak. Launcher pozostaje otwarty; uruchom go ponownie, jeśli nie działa zgodnie z oczekiwaniami. Szczegóły są też w crash.log.
That folder is gone. ||| Ten folder już nie istnieje.
The Vodka folder was moved to:  ||| Folder Vodka został przeniesiony do: 
The current save there is backed up first, then replaced. The replaced folder is also kept as saves.replaced until the next restore or install. ||| Obecny zapis w tym miejscu zostanie najpierw skopiowany do kopii zapasowej, a potem zastąpiony. Zastąpiony folder zostanie też zachowany jako saves.replaced do następnego przywrócenia lub instalacji.
The game has not created its settings file yet. Start the game once (Launch Game), then open Game Settings again. ||| Gra nie utworzyła jeszcze pliku ustawień. Uruchom grę raz (Uruchom grę), a następnie otwórz ponownie Ustawienia gry.
The game is in more than one folder. Choose the one to play; you can change it in Settings. ||| Gra znajduje się w więcej niż jednym folderze. Wybierz ten, w którym chcesz grać; możesz to zmienić w Ustawieniach.
The game was not found. Choose the Game Folder and Game Executable yourself. ||| Nie znaleziono gry. Wybierz samodzielnie Folder gry i Plik wykonywalny gry.
The launcher does not know this build. Choose the page that should run it. Install or Update on that page would replace its files, and the launcher asks before it does. ||| Launcher nie zna tej wersji. Wybierz stronę, która powinna ją uruchomić. Zainstaluj lub Zaktualizuj na tej stronie zastąpiłoby jej pliki, a launcher zapyta przed tym.
The minixs folder in that location is not empty. Pick another folder. ||| Folder minixs w tej lokalizacji nie jest pusty. Wybierz inny folder.
The save folder is gone. Start Vodka once, then press Refresh. ||| Folder zapisów zniknął. Uruchom Vodka raz, a następnie naciśnij Odśwież.
The save folder is gone. Start a Victory based runner once, then press Refresh. ||| Folder zapisów zniknął. Uruchom raz runner oparty na Victory, a następnie naciśnij Odśwież.
The save folder is gone. Start the runner once, then press Refresh. ||| Folder zapisów zniknął. Uruchom raz runner, a następnie naciśnij Odśwież.
The setup was not completed: configure did not finish. Check the log, then choose this CNF version in Quick Play again to run configure again. ||| Konfiguracja nie została ukończona: configure się nie zakończyło. Sprawdź log, a następnie ponownie wybierz tę wersję CNF w Szybkim uruchomieniu, aby uruchomić configure jeszcze raz.
This backup is locked. ||| Ta kopia zapasowa jest zablokowana.
This replaces the runner files in a folder you chose yourself: ||| To zastąpi pliki runnera w folderze wybranym przez Ciebie:
This runs the program below with nvprofile. It changes the NVIDIA driver profile for vodka.exe and any other applications sharing it. The setting stays after uninstalling Vodka. ||| To uruchamia poniższy program z nvprofile. Zmienia profil sterownika NVIDIA dla vodka.exe i wszystkich innych aplikacji, które go współdzielą. Ustawienie pozostaje po odinstalowaniu Vodka.
This truekeys release has no SHA-256 list, so its download cannot be checked. Install it anyway? ||| Ta wersja truekeys nie ma listy SHA-256, więc jej pobrania nie można sprawdzić. Mimo to zainstalować?
This victory.exe does not say which runner it is. Choose the runner that should use it. ||| Ten victory.exe nie mówi, dla którego runnera jest. Wybierz runner, który powinien go używać.
To add a CNF folder you downloaded yourself, click Choose folder under the Play button, or drop the folder onto the launcher. ||| Aby dodać folder CNF pobrany samodzielnie, kliknij Wybierz folder pod przyciskiem Graj lub przeciągnij folder na launcher.
Use this folder for {0}? ||| Użyć tego folderu dla {0}?
VISE was not removed, because its installer could not be downloaded:  ||| VISE nie został usunięty, ponieważ nie udało się pobrać jego instalatora: 
VIctory build (not recognised) ||| Build VIctory (nierozpoznany)
Vodka now uses  ||| Vodka używa teraz 
Wait for the current operation or game to finish before changing a Custom Runner. ||| Poczekaj na zakończenie bieżącej operacji lub gry przed zmianą Niestandardowego runnera.
Wait for the current operation or game to finish before changing the folder. ||| Poczekaj na zakończenie bieżącej operacji lub gry przed zmianą folderu.
Wait for the current operation or game to finish before deleting files. ||| Poczekaj na zakończenie bieżącej operacji lub gry przed usuwaniem plików.
Wait for the current operation or game to finish before resetting storage. ||| Poczekaj na zakończenie bieżącej operacji lub gry przed resetowaniem pamięci.
Which CNF version should Quick Play use? ||| Której wersji CNF ma używać Szybkie uruchomienie?
Which copy of the game? ||| Która kopia gry?
Which runner is Kerosene for? ||| Dla którego runnera jest Kerosene?
Which runner is Menyoo for? ||| Dla którego runnera jest Menyoo?
Which runner is this? ||| Który to runner?
You can change it in Settings. ||| Możesz to zmienić w Ustawieniach.
You have ||| Masz
Your game was found and selected: ||| Twoja gra została znaleziona i wybrana:
is ready to install ||| jest gotowy do instalacji
truekeys is not installed in the game folder yet. ||| truekeys nie jest jeszcze zainstalowany w folderze gry.
{0} is not in that folder. Pick the folder that holds its .exe. ||| {0} nie ma w tym folderze. Wybierz folder, który zawiera jego plik .exe.
# ---- CNF page: VODKA and MiniXS extras, long-stall watchdog
Keep the game running through long stalls (turn off the 30-second watchdog) ||| Utrzymuj grę przy długich zacięciach (wyłącz 30-sekundowy watchdog)
The game closes itself when no frame comes for 30 seconds, as a crash at +0x23cf683. Turned off (LARP_TITLE_WATCHDOG=0), a long hitch can pass, but a graphics card that has really hung leaves the game frozen until you press Stop. Kept for this runner, from the next start. ||| Gra zamyka się sama, gdy przez 30 sekund nie pojawi się żadna klatka, jako awaria pod +0x23cf683. Po wyłączeniu (LARP_TITLE_WATCHDOG=0) długie zacięcie może minąć, ale jeśli karta graficzna naprawdę się zawiesiła, gra pozostanie zamrożona, dopóki nie naciśniesz Zatrzymaj. Zapisywane dla tego runnera, od następnego uruchomienia.
Resolution ||| Rozdzielczość
Runtime ||| Runtime
Download the files this runner needs beside its exe (Direct3D 12, DLSS, Streamline, FSR ...). ||| Pobiera pliki, których ten runner potrzebuje obok swojego exe (Direct3D 12, DLSS, Streamline, FSR...).
Writes a text file with your system, graphics card and driver, this runner's version and settings, and the end of its log. Your user name is left out. Attach it to a bug report. ||| Zapisuje plik tekstowy z Twoim systemem, kartą graficzną i sterownikiem, wersją i ustawieniami tego runnera oraz końcem jego logu. Twoja nazwa użytkownika jest pomijana. Dołącz go do zgłoszenia błędu.
skuza's larp fork, NVIDIA RTX only ||| fork larp od skuzy, tylko NVIDIA RTX
lowest VRAM and RAM, NVIDIA and AMD ||| najmniej VRAM i RAM, NVIDIA i AMD
# ---- runner uninstall, one launcher update at a time
Uninstall this runner ||| Odinstaluj ten runner
Removes this runner's program files, cache and logs. Your saves and settings (data), mods, options.ini, controls.ini and game-dir.txt stay, so installing it again finds them. ||| Usuwa pliki programu, pamięć podręczną i logi tego runnera. Twoje zapisy i ustawienia (data), mody, options.ini, controls.ini i game-dir.txt zostają, więc ponowna instalacja je znajdzie.
{0} is not installed. ||| {0} nie jest zainstalowany.
Uninstall {0}? These are removed from {1}: ||| Odinstalować {0}? Z {1} zostanie usunięte:
Your saves and settings (data), mods, options.ini, controls.ini and game-dir.txt stay, so installing it again finds them. ||| Twoje zapisy i ustawienia (data), mody, options.ini, controls.ini i game-dir.txt zostają, więc ponowna instalacja je znajdzie.
{0} could not be uninstalled completely: {1} ||| Nie udało się całkowicie odinstalować {0}: {1}
The update is already downloading; the launcher restarts when it is done. ||| Aktualizacja już się pobiera; launcher uruchomi się ponownie, gdy się skończy.
# ---- Larp Based page and the regrouped sidebar
Backups ||| Kopie zapasowe
Runners built on larp. Pick one. ||| Runnery oparte na larp. Wybierz jeden.
Already have it? ||| Już go masz?
Use the copy on your PC instead of downloading it again. ||| Użyj kopii z komputera zamiast pobierać ją ponownie.
VODKA Launcher › ||| Launcher VODKA ›
VODKA's own launcher and which runtimes are in its folder. ||| Własny launcher VODKA i runtime'y w jego folderze.
Game settings ||| Ustawienia gry
Running ||| Uruchomiony
Working ||| Pracuje
Update available ||| Dostępna aktualizacja
# ---- Vodka-RDNA on Larp Based
VODKA for AMD Radeon cards ||| VODKA dla kart AMD Radeon
VODKA replacement shaders (latest, from gtahub skuza/vodka) ||| Zastępcze shadery VODKA (najnowsze, z gtahub skuza/vodka)
# ---- VODKA's game options
Weather fix ||| Poprawka pogody
Allow tearing ||| Zezwól na tearing
Async compute ||| Obliczenia asynchroniczne
Rain fix ||| Poprawka deszczu
Skip intro ||| Pomiń intro
VODKA options ||| Opcje VODKA
# ---- VarIable Weather Everywhere, FasterMP
Weather settings ||| Ustawienia pogody
Hosting guide ||| Poradnik hostowania
Turned off while VarIable Weather Everywhere is installed for this runner (Mods page). ||| Wyłączone, gdy VarIable Weather Everywhere jest zainstalowany dla tego runnera (strona Mods).
# ---- Welcome setup, DLSS 5, Auto Save
Welcome to ||| Witamy w
Let's begin ||| Zaczynamy
Setup your Runner ||| Skonfiguruj swój runner
How to use ||| Jak używać
Select your language ||| Wybierz język
The game exe must be directly inside the game folder. If it is not, first move the game exe into the game folder. ||| Plik exe gry musi znajdować się bezpośrednio w folderze gry. Jeśli tak nie jest, najpierw przenieś plik exe gry do folderu gry.
You can choose them on the first page of this setup. ||| Możesz je wybrać na pierwszej stronie tej konfiguracji.
Other runners ||| Inne runnery
Press Play to start the game with your runner. If you skipped the runner, press Start setup here first. ||| Naciśnij Graj, aby uruchomić grę ze swoim runnerem. Jeśli pominąłeś runner, najpierw naciśnij tutaj Rozpocznij konfigurację.
Add mods to your runners and open their mod folders. ||| Dodawaj mody do swoich runnerów i otwieraj ich foldery modów.
We recommend selecting the game folder and exe. ||| Zalecamy wybranie folderu gry i pliku exe.
Back ||| Wstecz
Skip ||| Pomiń
Finish ||| Zakończ
NVIDIA DLSS 5 Neural Rendering 310.9.16 (experimental, about 745 MB) ||| NVIDIA DLSS 5 Neural Rendering 310.9.16 (eksperymentalne, około 745 MB)
Downloading DLSS 5 Neural Rendering (about 745 MB)... ||| Pobieranie DLSS 5 Neural Rendering (około 745 MB)...
Welcome to Americas Launcher. This launcher sets up, updates, builds and starts compatibility layers for Xbox Series X|S (GDK) games on Linux. It is meant only for games you legally own, unpacked on your own PC. Americas Launcher does not include, download or share games, keys or console SDK files. ||| Witaj w Americas Launcher. Ten launcher konfiguruje, aktualizuje, buduje i uruchamia warstwy zgodności dla gier Xbox Series X|S (GDK) na Linuksie. Jest przeznaczony wyłącznie do gier, które legalnie posiadasz, rozpakowanych na własnym komputerze. Americas Launcher nie zawiera, nie pobiera ani nie udostępnia gier, kluczy ani plików SDK konsoli.
Find game ||| Znajdź grę
Searching your drives for Xbox Series games... ||| Szukanie gier Xbox Series na twoich dyskach...
No game found. Choose the game folder and exe yourself. ||| Nie znaleziono gry. Wybierz sam folder gry i plik exe.
Choose the game folder. ||| Wybierz folder gry.
Choose the game exe. ||| Wybierz plik exe gry.
Click one of the runners below: Larp Based opens on it and installs it. Other runners opens the Launch page, where the runners built from source are. ||| Kliknij jeden z runnerów poniżej: Larp Based otworzy się na nim i go zainstaluje. Inne runnery otwiera stronę Launch z runnerami budowanymi ze źródeł.
Install, update and start VODKA, Vodka-RDNA, Larpcity, Gimzzy, MiniXS and the original CNF. ||| Instaluj, aktualizuj i uruchamiaj VODKA, Vodka-RDNA, Larpcity, Gimzzy, MiniXS i oryginalny CNF.
Install, update and build the other runners. ||| Instaluj, aktualizuj i buduj pozostałe runnery.
Back up your saves and move them between runners. ||| Twórz kopie zapasowe zapisów i przenoś je między runnerami.
Change the game folder, the exe, Proton, the language and more. ||| Zmień folder gry, plik exe, Proton, język i nie tylko.
Close the game first: its saves folder cannot be changed while it runs. ||| Najpierw zamknij grę: jej folderu zapisów nie można zmienić, gdy jest uruchomiona.
Install cancelled: a game was started while the save was downloading. ||| Instalacja anulowana: gra została uruchomiona podczas pobierania zapisu.
Install cancelled. ||| Instalacja anulowana.
No saves were installed. ||| Nie zainstalowano żadnych zapisów.
# ---- Darner and FoxHound pages
Standalone ||| Samodzielne
Runners that run on their own, without larp. Pick one. ||| Runnery działające samodzielnie, bez larp. Wybierz jeden.
by TrustNo1-Coder, best with NVIDIA ||| od TrustNo1-Coder, najlepiej z NVIDIA
by readmet3xt-lab, own settings window ||| od readmet3xt-lab, własne okno ustawień
# ---- Play time, out-of-date warning, Now Playing and the game screen
Nothing played yet. The time each runner runs from the launcher shows here. ||| Jeszcze nic nie grano. Tu widać, jak długo każdy runner działa z launchera.
In all: ||| Łącznie:
Your launcher is very out of date ||| Twój launcher jest bardzo nieaktualny
Several releases came out since this one. Update to get their fixes for the runners. ||| Od tej wersji wyszło kilka wydań. Zaktualizuj, aby mieć ich poprawki runnerów.
Hide until the next start ||| Ukryj do następnego uruchomienia
A game is running. Stop it first (Now Playing bar at the bottom). ||| Gra jest uruchomiona. Najpierw ją zatrzymaj (pasek Teraz grasz na dole).
NOW PLAYING ||| TERAZ GRASZ
Game screen ||| Ekran gry
■  Stop ||| ■  Zatrzymaj
Runner page ||| Strona runnera
This session ||| Ta sesja
Played in all ||| Łącznie zagrano
Shortcuts ||| Skróty
Saves folder ||| Folder zapisów
Runner folder ||| Folder runnera
In the game: F9 shows the performance panel on the larp runners, F10 (larp) or F1 (Darner) the settings menu. ||| W grze: F9 pokazuje panel wydajności w runnerach larp, F10 (larp) lub F1 (Darner) menu ustawień.
Session details ||| Szczegóły sesji
Live log ||| Log na żywo
Live log: this game was not started from the launcher, so its log is not here. ||| Log na żywo: ta gra nie została uruchomiona z launchera, więc jej logu tu nie ma.
Started outside the launcher. ||| Uruchomiono poza launcherem.
Started from the launcher. ||| Uruchomiono z launchera.
Version ||| Wersja
Program ||| Program
Saves ||| Zapisy
Install downloads the nvidia-FULL or amd-FULL release from github.com/larpcity/larp, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| Install pobiera wydanie nvidia-FULL lub amd-FULL z github.com/larpcity/larp, a następnie uruchamia configure.cmd w logu poniżej. Play uruchamia series-s.cmd lub series-x.cmd.
Shared saves ||| Wspólne zapisy
Share progress across runners and keep each runner’s original saves. ||| Udostępniaj postępy między runnerami, zachowując oryginalne zapisy każdego z nich.
Sharing with {0} ||| Udostępniono runnerom {0}
Shared progress is kept. Turn on to resume or change runners. ||| Wspólne postępy zostają zachowane. Włącz udostępnianie, aby wznowić grę lub zmienić runnery.
Shared save folder ||| Folder wspólnych zapisów
View saves ||| Pokaż zapisy
Choose runners ||| Wybierz runnery
Choose at least two runners for the same game. All saves from the starting runner will be copied. ||| Wybierz co najmniej dwa runnery dla tej samej gry. Wszystkie zapisy z początkowego runnera zostaną skopiowane.
Use compatible save versions. The launcher does not merge or convert saves. ||| Używaj zgodnych wersji zapisów. Launcher nie łączy ani nie konwertuje zapisów.
Start here ||| Zacznij tutaj
Turn on ||| Włącz
Resume shared saves ||| Wznów grę ze wspólnymi zapisami
Choose at least two runners. Progress made while sharing was off stays separate. ||| Wybierz co najmniej dwa runnery. Postępy osiągnięte przy wyłączonym udostępnianiu pozostaną oddzielne.
Resume ||| Wznów
No readable saves ||| Brak czytelnych zapisów
Different game title. ||| Inna gra.
Start two runners for the same game and save in at least one of them. ||| Uruchom dwa runnery dla tej samej gry i zapisz grę w co najmniej jednym z nich.
Last saved by {0} ||| Ostatnio zapisano w {0}
Unknown runner ||| Nieznany runner
Restore each runner’s original saves? Shared progress will stay in this folder. ||| Przywrócić oryginalne zapisy każdego runnera? Wspólne postępy pozostaną w tym folderze.
Could not read shared saves. Check the folder and refresh. ||| Nie udało się odczytać wspólnych zapisów. Sprawdź folder i odśwież widok.
Finish the interrupted move or restore before playing. ||| Przed rozpoczęciem gry dokończ przerwane przenoszenie lub przywracanie.
Turn off sharing to finish restoring the original saves. ||| Wyłącz udostępnianie, aby dokończyć przywracanie oryginalnych zapisów.
Windows could not switch save folders for {0}. Close File Explorer tabs and apps using the save folders or their subfolders, then try again. ||| System Windows nie mógł zmienić folderu zapisów dla {0}. Zamknij karty Eksploratora plików i aplikacje korzystające z folderów zapisów lub ich podfolderów, a następnie spróbuj ponownie.
Close the game and wait for save or folder operations to finish first. ||| Zamknij grę i poczekaj na zakończenie operacji na zapisach lub folderach.
The selected runner folder or its shared link changed. ||| Folder wybranego runnera lub jego łącze do wspólnych zapisów uległy zmianie.
A saved original already exists. ||| Kopia oryginalnych zapisów już istnieje.
Shared save backups ||| Kopie zapasowe wspólnych zapisów
Move back to the default folder ||| Przenieś z powrotem do folderu domyślnego
Move shared saves to this folder? ||| Przenieść wspólne zapisy do tego folderu?
Private saves and backup history will stay where they are. ||| Prywatne zapisy i historia kopii zapasowych pozostaną na miejscu.
Restore the shared backup from {0}? ||| Przywrócić wspólną kopię zapasową z {0}?
This replaces shared progress for every participating runner. The launcher will verify a backup first. Private saves stay unchanged. ||| Wspólny postęp zostanie zastąpiony we wszystkich dołączonych runnerach. Launcher najpierw sprawdzi kopię zapasową. Prywatne zapisy pozostaną bez zmian.
Shared saves and the best independent save each get {0} backup slots. ||| Wspólne zapisy i najlepszy niezależny zapis mają po {0} miejsc na kopie zapasowe.
Choose a Vise Mod + Custom Radio version to download: ||| Wybierz wersję Vise Mod + Custom Radio do pobrania:
Could not download Vise Mod + Custom Radio:  ||| Nie można pobrać Vise Mod + Custom Radio: 
Could not get the Vise Mod + Custom Radio installer to remove it:  ||| Nie można pobrać instalatora Vise Mod + Custom Radio, aby go usunąć: 
Could not read the Vise Mod + Custom Radio release page:  ||| Nie można odczytać strony wydań Vise Mod + Custom Radio: 
Could not read the Vise Mod + Custom Radio releases:  ||| Nie można odczytać wydań Vise Mod + Custom Radio: 
Could not start the Vise Mod + Custom Radio installer:  ||| Nie można uruchomić instalatora Vise Mod + Custom Radio: 
Install an older Vise Mod + Custom Radio ||| Zainstaluj starszą wersję Vise Mod + Custom Radio
No Vise Mod + Custom Radio release with  ||| Nie znaleziono wydania Vise Mod + Custom Radio z 
Welcome to Americas Launcher. This launcher automatically sets up, updates, builds, and launches Xbox Series X|S (GDK) compatibility layers. This project is intended only for games you legally own, unpacked on your own PC. Americas Launcher does not include, download, or distribute games, keys, or console SDK files. ||| Witamy w Americas Launcher. Ten launcher automatycznie konfiguruje, aktualizuje, buduje i uruchamia warstwy zgodności Xbox Series X|S (GDK). Ten projekt jest przeznaczony wyłącznie dla gier, które legalnie posiadasz i które są rozpakowane na twoim komputerze. Americas Launcher nie zawiera, nie pobiera ani nie rozpowszechnia gier, kluczy ani plików SDK konsoli.
Lets Start: ||| Zaczynamy:
Select Game folder and exe: ||| Wybierz folder gry i plik exe:
Install, update and start the other runners. ||| Instaluj, aktualizuj i uruchamiaj pozostałe runnery.
Change the game folder, the exe, the language and more. ||| Zmień folder gry, plik exe, język i nie tylko.
Set folder and exe ||| Folder i exe
empty ||| pusto
Welcome ||| Witamy
to ||| w
Xbox console ||| Konsola Xbox
Installing ||| Instalowanie
Install Done ||| Instalacja zakończona
Building ||| Budowanie
Build Done ||| Budowanie zakończone
The install did not finish. Check the log. ||| Instalacja nie została zakończona. Sprawdź dziennik.
The build did not finish. Check the log. ||| Budowanie nie zostało zakończone. Sprawdź dziennik.
Building can take 5 to 10 minutes. Please wait. ||| Budowanie może potrwać od 5 do 10 minut. Proszę czekać.
MiniXS installs its latest stable release. Nothing needs to be built. ||| MiniXS instaluje najnowszą stabilną wersję. Nic nie trzeba budować.
Click one of the runners below to set up your runner, or click Other runners to install other runners. ||| Kliknij jeden z poniższych runnerów, aby skonfigurować swój runner, lub Inne runnery, aby zainstalować inne runnery.
Some files in this runner's source were changed on this PC, and the update changes them too: ||| Niektóre pliki w źródłach tego runnera zostały zmienione na tym komputerze, a aktualizacja też je zmienia:
Replace them with the new version? A copy of your files is saved first. ||| Zastąpić je nową wersją? Najpierw zostanie zapisana kopia twoich plików.
Uninstall ||| Odinstaluj
Uninstall this recomp from your device. ||| Odinstaluj ten recomp z urządzenia.
Uninstall Darner from your device. ||| Odinstaluj Darner z urządzenia.
Uninstall this CNF runner from your device. ||| Odinstaluj ten runner CNF z urządzenia.
Delete FoxHound's installed files? ||| Usunąć zainstalowane pliki FoxHound?
The launcher did not download this copy, so it does not delete it. ||| Launcher nie pobrał tej kopii, więc jej nie usuwa.
VarIable Weather Everywhere ||| VarIable Weather Everywhere
FasterMP ||| FasterMP
More varied weather ||| Bardziej zróżnicowana pogoda
When this mod runs, Vodka's own Weather fix setting is turned off. ||| Gdy ten mod działa, własne ustawienie Weather fix w Vodka zostaje wyłączone.
Weather Settings ||| Ustawienia pogody
Opens VarIableWeather.ini in the mods folder. ||| Otwiera VarIableWeather.ini w folderze modów.
Weather comes in spells: fair weather from the game, then unsettled weather of clouds, rain, thunder and storms. Install asks which runner it is for. Weather Settings edits VarIableWeather.ini (spell lengths, variance, hurricanes). ||| Pogoda przychodzi w okresach: najpierw pogoda z gry, potem niestabilna z chmurami, deszczem, grzmotami i burzami. Instalacja pyta, dla którego runnera jest. Ustawienia pogody edytują VarIableWeather.ini (długość okresów, zmienność, huragany).
Press F8 in the game to open the FasterMP menu. Choose a server to join and play together. ||| W grze naciśnij F8, aby otworzyć menu FasterMP. Wybierz serwer i grajcie razem.
Host server ||| Hostuj serwer
Opens the hosting guide. ||| Otwiera przewodnik hostingu.
Multiplayer for Larp: see each other, drive, fight and talk together. Install asks which runner it is for. Host server explains how to run a server. ||| Tryb wieloosobowy dla Larp: zobaczcie się nawzajem, jeździjcie, walczcie i rozmawiajcie. Instalacja pyta, dla którego runnera jest. Hostuj serwer wyjaśnia, jak uruchomić serwer.
Vodka-RDNA ||| Vodka-RDNA
Vodka - AMD Radeon ||| Vodka - AMD Radeon
Theme ||| Motyw
Dark ||| Ciemny
Light ||| Jasny
System ||| Systemowy
Off by default. Turn it on to share one save folder between runners of the same game. Each runner keeps its own settings. ||| Domyślnie wyłączone. Włącz, aby współdzielić jeden folder zapisów między runnerami tej samej gry. Każdy runner zachowuje własne ustawienia.
""";
}
