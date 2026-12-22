// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Services;

// English text ||| Russian text. {0}, {1}: any text; {n0}: a number. Lines starting with # are comments.
public static partial class Localizer
{
    private const string RuData = """
# ---- helper profile, logs, sessions page
Shader cache of Wine's helper programs ||| Кэш шейдеров вспомогательных программ Wine
The driver's shader cache is off for explorer.exe and xalia.exe, so the game keeps its cache file. ||| Кэш шейдеров драйвера отключён для explorer.exe и xalia.exe, поэтому игра сохраняет свой файл кэша.
Wine's helper programs (explorer.exe, xalia.exe) each take one of the driver's shader cache files at a start. The game can then get another file than last time and compile its shaders again. A driver profile switches the cache off for those two. ||| Вспомогательные программы Wine (explorer.exe, xalia.exe) при каждом запуске занимают по одному файлу кэша шейдеров драйвера. Тогда игре может достаться другой файл, чем в прошлый раз, и она заново скомпилирует шейдеры. Профиль драйвера отключает кэш для этих двух программ.
~/.nv/nvidia-application-profiles-rc could not be read, so the launcher leaves it alone. The README says what to add by hand. ||| Не удалось прочитать ~/.nv/nvidia-application-profiles-rc, поэтому лаунчер его не трогает. В README сказано, что добавить вручную.
Add the profile ||| Добавить профиль
Add a profile to NVIDIA's settings file (~/.nv/nvidia-application-profiles-rc) that switches the shader cache off for Wine's explorer.exe and xalia.exe? ||| Добавить в файл настроек NVIDIA (~/.nv/nvidia-application-profiles-rc) профиль, отключающий кэш шейдеров для explorer.exe и xalia.exe из Wine?
What is in the file stays, and a copy of it as it is now is kept beside it. It applies from the next start of the game. ||| Содержимое файла сохраняется, а рядом остаётся его копия в нынешнем виде. Действует со следующего запуска игры.
LOGS ||| ЖУРНАЛЫ
Show every line in the logs, also the ones every start prints that say nothing about the game (Proton looking for SteamVR, game fixes that were skipped). ||| Показывать все строки в журналах, включая те, что выводятся при каждом запуске и ничего не говорят об игре (Proton ищет SteamVR, пропущенные исправления игр).
Every run that was started from this launcher: when, with what, how long, how fast and how it ended. The newest is on top. ||| Каждый запуск из этого лаунчера: когда, с чем, как долго, с какой скоростью и чем закончился. Самый новый — сверху.
No sessions yet. Each run is written down from now on. ||| Сеансов пока нет. С этого момента каждый запуск записывается.
{n0} sessions, {1} played ||| Сеансов: {n0}, время игры: {1}
1 session, {0} played ||| 1 сеанс, время игры: {0}
Started ||| Начало
Runner ||| Раннер
Profile ||| Профиль
Length ||| Длительность
How it ended ||| Чем закончился
Error code {n0} ||| Код ошибки {n0}
Stopped ||| Остановлен
Ended well ||| Завершился нормально
{0} · with a preload ||| {0} · с предзагрузкой
The newest {n0} are shown. ||| Показаны {n0} самых новых.
The frame rates are measured by MangoHud: turn it on in Settings > Linux. ||| Частоту кадров измеряет MangoHud: включите его в Настройки > Linux.
Frame rates are measured on Linux only (by MangoHud). ||| Частота кадров измеряется только в Linux (с помощью MangoHud).
# ---- shader cache check
A shader preload is running on the Darner page. Wait for it to finish, or press Stop there, then start the game. ||| На странице Darner идёт предзагрузка шейдеров. Дождитесь её окончания или нажмите там «Стоп», затем запустите игру.
A shader preload is running on the Darner page. Wait for it to finish, or press Stop there, then save the profile. ||| На странице Darner идёт предзагрузка шейдеров. Дождитесь её окончания или нажмите там «Стоп», затем сохраните профиль.
Darner is running. Stop it on the Darner page first. ||| Darner запущен. Сначала остановите его на странице Darner.
NVIDIA shader cache ||| Кэш шейдеров NVIDIA
{0} GB, far over its limit of 4 GB: the game can then build its shaders anew for minutes at every start. Emptying it costs one slow start. ||| {0} ГБ, намного больше лимита в 4 ГБ: игра может при каждом запуске минутами заново создавать шейдеры. Очистка стоит одного медленного запуска.
{0} GB of compiled shaders (the limit is 4 GB). ||| {0} ГБ скомпилированных шейдеров (лимит — 4 ГБ).
Empty it ||| Очистить
Stop the game first: the driver is using its shader cache. ||| Сначала остановите игру: драйвер использует кэш шейдеров.
Empty the NVIDIA shader cache? ||| Очистить кэш шейдеров NVIDIA?
The next start of the game is slow once, while the driver fills it again. Nothing else is lost. ||| Следующий запуск игры один раз будет медленным, пока драйвер заново заполняет кэш. Больше ничего не теряется.
# ---- sessions, profiles, background preload
Darner build ||| Сборка Darner
Compare builds ||| Сравнить сборки
Hide the comparison ||| Скрыть сравнение
How each build ran: its sessions, the time played and, with MangoHud, the frame rate. ||| Как работала каждая сборка: её сеансы, время игры и, с MangoHud, частота кадров.
No sessions yet. Each run with Darner is written down from now on. ||| Сеансов пока нет. С этого момента каждый запуск с Darner записывается.
Sessions ||| Сеансы
Played ||| Время игры
Average fps ||| Средний FPS
1% low ||| 1% низких
Ended with an error ||| Завершилось с ошибкой
Last played ||| Последняя игра
under a minute ||| меньше минуты
{n0} h {n1} min ||| {n0} ч {n1} мин
{n0} min ||| {n0} мин
The frame rates are measured by MangoHud: turn it on in Settings > Linux. Runs shorter than 2 minutes and runs that preloaded are left out of them. The build in use is green. ||| Частоту кадров измеряет MangoHud: включите его в Настройки > Linux. Запуски короче 2 минут и запуски с предзагрузкой шейдеров не учитываются. Используемая сборка выделена зелёным.
Frame rates are measured on Linux only (by MangoHud). The build in use is green. ||| Частота кадров измеряется только в Linux (с помощью MangoHud). Используемая сборка выделена зелёным.
Preload new builds in the background ||| Предзагружать новые сборки в фоне
A build you install or add is preloaded right away, without starting the game, so it is ready when you play. Stop ends a preload. ||| Сборка, которую вы устанавливаете или добавляете, сразу предзагружается без запуска игры, чтобы быть готовой к игре. «Стоп» прерывает предзагрузку.
Preloading in the background: {0} ({n1} more waiting) ||| Предзагрузка в фоне: {0} (ещё в очереди: {n1})
Preloading in the background: {0} ||| Предзагрузка в фоне: {0}
Preload ||| Предзагрузить
Waiting ||| В очереди
This build waits for its preload: it starts when nothing else is running. ||| Эта сборка ждёт предзагрузки: она начнётся, когда ничего другого не будет запущено.
Makes this build's shaders in the background, without starting the game. Takes several minutes; Stop ends it. ||| Создаёт шейдеры этой сборки в фоне, без запуска игры. Занимает несколько минут; «Стоп» прерывает.
Profiles ||| Профили
A profile keeps a runner with its start tools and, for Darner, the build and its Game Settings. Play puts all of it in place and starts the game. ||| Профиль хранит раннер с его инструментами запуска, а для Darner — сборку и её настройки игры. «Играть» применяет всё это и запускает игру.
No profiles yet. Set the launcher up the way you want to play, then save it here. ||| Профилей пока нет. Настройте лаунчер так, как хотите играть, и сохраните это здесь.
Save the current setup as a profile ||| Сохранить текущую настройку как профиль
Puts this profile's runner, build, Game Settings and start tools in place and starts the game. ||| Применяет раннер, сборку, настройки игры и инструменты запуска этого профиля и запускает игру.
Saves what is set up right now into this profile. ||| Сохраняет в этот профиль то, что настроено сейчас.
Gives this profile another name. ||| Даёт этому профилю другое имя.
Deletes this profile. Builds and settings stay as they are. ||| Удаляет этот профиль. Сборки и настройки остаются как есть.
New profile ||| Новый профиль
Runner: ||| Раннер:
The profile keeps what is set up right now: the start tools of Settings > Linux and, for Darner, the build in use and its Game Settings. ||| Профиль хранит то, что настроено сейчас: инструменты запуска из Настройки > Linux, а для Darner — используемую сборку и её настройки игры.
Install a runner first: a profile is saved from a setup that can start the game. ||| Сначала установите раннер: профиль сохраняется из настройки, которая может запустить игру.
There is a profile named "{0}" already. Press Update on it, or choose another name. ||| Профиль с именем «{0}» уже есть. Нажмите на нём «Обновить» или выберите другое имя.
Save what is set up right now into "{0}"? ||| Сохранить в «{0}» то, что настроено сейчас?
Rename the profile ||| Переименовать профиль
Delete the profile "{0}"? ||| Удалить профиль «{0}»?
"{0}" was not started. {1} ||| «{0}» не запущен. {1}
Stop the game (or the preload) first. ||| Сначала остановите игру (или предзагрузку).
Its build "{0}" is no longer kept. Choose a build on the Darner page and press Update on the profile. ||| Его сборка «{0}» больше не хранится. Выберите сборку на странице Darner и нажмите «Обновить» на профиле.
darner.exe is not installed yet. Click Install on the Darner page. ||| darner.exe ещё не установлен. Нажмите «Установить» на странице Darner.
There is no runner "{0}" any more. ||| Раннера «{0}» больше нет.
The build "{0}" was not put in use. ||| Сборка «{0}» не была выбрана для использования.
Its Game Settings could not be written: {0} ||| Не удалось записать его настройки игры: {0}
# ---- builds, checks, start tools, report (longer patterns first)
Build in use ||| Используемая сборка
Every darner.exe you install, add or keep in the game folder as darner-NAME.exe is listed here under its own name. Choosing one puts it in the game folder as darner.exe. ||| Каждый darner.exe, который вы устанавливаете, добавляете или храните в папке игры как darner-ИМЯ.exe, показан здесь под своим именем. Выбранная сборка помещается в папку игры как darner.exe.
Manage builds ||| Управление сборками
Hide the list ||| Скрыть список
Roll back ||| Вернуть прежнюю
Add a build from a file ||| Добавить сборку из файла
Keeps a darner.exe you built or downloaded yourself as a build you can switch to. ||| Сохраняет darner.exe, который вы собрали или скачали сами, как сборку, на которую можно переключиться.
Shows every build with its notes, to rename or delete one. ||| Показывает каждую сборку с её заметками, чтобы переименовать или удалить её.
No build in the game folder: choose one ||| В папке игры нет сборки: выберите одну
Back to the build that was in use before: {0} ||| Вернуться к сборке, которая использовалась раньше: {0}
{0}   ·   preloaded {1}   ·   last played {2} ||| {0}   ·   шейдеры предзагружены {1}   ·   последняя игра {2}
{0}   ·   not preloaded yet   ·   last played {1} ||| {0}   ·   шейдеры ещё не предзагружены   ·   последняя игра {1}
{0}   ·   preloaded {1} ||| {0}   ·   шейдеры предзагружены {1}
{0}   ·   not preloaded yet ||| {0}   ·   шейдеры ещё не предзагружены
In use ||| Используется
Preloaded {0} ||| Шейдеры предзагружены {0}
Not preloaded yet ||| Шейдеры ещё не предзагружены
Last played {0}, {n1} min ||| Последняя игра {0}, {n1} мин
Last started {0} ||| Последний запуск {0}
Release ||| Релиз
Found in the game folder ||| Найдена в папке игры
Added from a file ||| Добавлена из файла
Use ||| Использовать
Puts this build in the game folder as darner.exe. ||| Помещает эту сборку в папку игры как darner.exe.
Mark as preloaded ||| Отметить как предзагруженную
For a build whose shaders you preloaded before the launcher kept track: it is not asked about again. ||| Для сборки, шейдеры которой вы предзагрузили до того, как лаунчер начал это отслеживать: вопрос о ней больше не задаётся.
Not preloaded ||| Не предзагружена
Takes the mark away, for when the shader cache was cleared or the graphics driver changed. ||| Снимает отметку, например после очистки кэша шейдеров или смены графического драйвера.
Rename ||| Переименовать
Gives this build another name. ||| Даёт этой сборке другое имя.
The build in use cannot be deleted here. ||| Используемую сборку нельзя удалить здесь.
Deletes the kept copy of this build. ||| Удаляет сохранённую копию этой сборки.
Stop the game before switching to another build. ||| Остановите игру, прежде чем переключаться на другую сборку.
"{0}" has not been preloaded on this PC yet. Its first start needs a shader preload, which takes several minutes. ||| Шейдеры для «{0}» на этом ПК ещё не предзагружены. Первому запуску нужна предзагрузка шейдеров, она занимает несколько минут.
Switch to it? ||| Переключиться на неё?
Could not switch to this build: {0} ||| Не удалось переключиться на эту сборку: {0}
Rename the build ||| Переименовать сборку
Name: ||| Имя:
Delete the kept copy of "{0}"? ||| Удалить сохранённую копию «{0}»?
Choose the darner.exe builds to keep ||| Выберите сборки darner.exe, которые нужно сохранить
"{0}" has not been preloaded on this PC yet. Without a preload the game makes its shaders while you play, which stutters. ||| Шейдеры для «{0}» на этом ПК ещё не предзагружены. Без предзагрузки игра создаёт шейдеры во время игры, из-за чего возникают подтормаживания.
Preload the shaders first? It takes several minutes, then the game starts. ||| Сначала предзагрузить шейдеры? Это займёт несколько минут, затем игра запустится.
You changed Game Settings but did not save them, so the game would start with the old ones. ||| Вы изменили настройки игры, но не сохранили их, поэтому игра запустится со старыми.
Save them now? ||| Сохранить их сейчас?
Installed: {0} (build {1}) ||| Установлено: {0} (сборка {1})
No darner.exe in the game folder. Click Install, or Use on a build. ||| В папке игры нет darner.exe. Нажмите «Установить» или «Использовать» у сборки.
Starting the preload ||| Запуск предзагрузки
Step 1 of 3: translating shaders ||| Шаг 1 из 3: трансляция шейдеров
Step 2 of 3: building pipelines ||| Шаг 2 из 3: сборка конвейеров
Step 3 of 3: storing the pipelines the game loads first ||| Шаг 3 из 3: сохранение конвейеров, которые игра загружает первыми
Done. ||| Готово.
Reading what earlier runs left. The first count can take a minute to show. ||| Чтение того, что осталось от прошлых запусков. Первый счётчик может появиться через минуту.
{0} of {1} files · about a minute left for this step ||| Файлов: {0} из {1} · до конца шага около минуты
{0} of {1} files · about {n2} min left for this step ||| Файлов: {0} из {1} · до конца шага около {n2} мин
{0} of {1} files ||| Файлов: {0} из {1}
{0} of {1} pipelines · about a minute left for this step ||| Конвейеров: {0} из {1} · до конца шага около минуты
{0} of {1} pipelines · about {n2} min left for this step ||| Конвейеров: {0} из {1} · до конца шага около {n2} мин
{0} of {1} pipelines ||| Конвейеров: {0} из {1}
Checks ||| Проверки
What the launcher checks before a start: graphics driver, Direct3D 12, DXC, graphics memory, other runners. ||| Что лаунчер проверяет перед запуском: графический драйвер, Direct3D 12, DXC, видеопамять, другие раннеры.
✕  Checks: {n0} problem ||| ✕  Проверки: проблем — {n0}
✕  Checks: {n0} problems ||| ✕  Проверки: проблем — {n0}
!  Checks: {n0} to know ||| !  Проверки: замечаний — {n0}
✓  Checks passed ||| ✓  Проверки пройдены
Checks before a start ||| Проверки перед запуском
Check again ||| Проверить снова
Working... ||| Выполняется...
Fix ||| Исправить
umu-run is installed: it starts the runners through Proton. ||| umu-run установлен: он запускает раннеры через Proton.
umu-run was not found. ||| umu-run не найден.
"{0}" is not on this PC yet: umu-run downloads it at the first start, which takes a few minutes. ||| «{0}» ещё нет на этом ПК: umu-run скачает его при первом запуске, это займёт несколько минут.
Vulkan graphics driver ||| Графический драйвер Vulkan
Could not be checked: vulkaninfo is not installed (package vulkan-tools). ||| Не удалось проверить: vulkaninfo не установлен (пакет vulkan-tools).
Only a software renderer was found ({0}): the graphics card's Vulkan driver is not installed or not working. ||| Найден только программный рендерер ({0}): драйвер Vulkan видеокарты не установлен или не работает.
No Vulkan device was found: install your graphics card's Vulkan driver. ||| Устройство Vulkan не найдено: установите драйвер Vulkan для вашей видеокарты.
The Wine prefix does not exist yet: it is set up at the first start (about ten seconds). ||| Префикс Wine ещё не создан: он создаётся при первом запуске (около десяти секунд).
d3d12.dll or d3d12core.dll is missing from the Wine prefix: choose a current GE-Proton in Settings > Linux, or Reset the prefix there. ||| В префиксе Wine нет d3d12.dll или d3d12core.dll: выберите актуальный GE-Proton в «Настройки > Linux» или сбросьте там префикс.
The prefix has Wine's own D3D12, which the runners cannot use ("no D3D12 device"): choose a current GE-Proton in Settings > Linux. ||| В префиксе собственный D3D12 от Wine, который раннеры использовать не могут ("no D3D12 device"): выберите актуальный GE-Proton в «Настройки > Linux».
vkd3d-proton is in the Wine prefix. ||| vkd3d-proton есть в префиксе Wine.
Installed in the Wine prefix. ||| Установлен в префиксе Wine.
Not in the Wine prefix. Darner does not need it; the VIctory forks build their overlay shaders with it. ||| Отсутствует в префиксе Wine. Darner он не нужен; форки VIctory собирают им шейдеры своего оверлея.
Install it ||| Установить
DXC shader compiler ||| Компилятор шейдеров DXC
dxcompiler.dll and dxil.dll are installed. ||| dxcompiler.dll и dxil.dll установлены.
Not installed: the runner cannot build its shaders and the screen stays black. ||| Не установлен: раннер не может собрать шейдеры, и экран остаётся чёрным.
Download DXC ||| Скачать DXC
Graphics memory ||| Видеопамять
Could not be read from nvidia-smi. ||| Не удалось прочитать из nvidia-smi.
{0} of {1} GB already in use by other programs. Close programs that use the graphics card (browsers, video, other games) for a smoother game. ||| {0} из {1} ГБ уже занято другими программами. Закройте программы, использующие видеокарту (браузеры, видео, другие игры), чтобы игра шла плавнее.
{0} of {1} GB already in use by other programs. ||| {0} из {1} ГБ уже занято другими программами.
Disk space ||| Место на диске
Could not be read for the shader cache. ||| Не удалось прочитать для кэша шейдеров.
{n0} GB free for the shader cache. Compiled shaders cannot be kept: free some space. ||| Для кэша шейдеров свободно {n0} ГБ. Скомпилированные шейдеры не удастся сохранить: освободите место.
{n0} GB free for the shader cache. A full preload can take several GB. ||| Для кэша шейдеров свободно {n0} ГБ. Полная предзагрузка может занять несколько ГБ.
{n0} GB free for the shader cache. ||| Для кэша шейдеров свободно {n0} ГБ.
No other runner open ||| Другие раннеры не открыты
Nothing else is using the graphics card's memory for the game. ||| Больше ничто не занимает память видеокарты, нужную игре.
Another runner is open ||| Открыт другой раннер
{0} is still running: the graphics card has no memory for two. ||| {0} всё ещё работает: памяти видеокарты не хватит на два.
Stop it ||| Остановить
The checks found a problem: ||| Проверки нашли проблему:
The checks found {n0} problems: ||| Проверки нашли проблемы ({n0}):
The Checks button has a fix for the ones the launcher can fix. Start anyway? ||| В кнопке «Проверки» есть исправление для тех, что лаунчер может исправить. Всё равно запустить?
START THE GAME WITH ||| ЗАПУСКАТЬ ИГРУ С
MangoHud: an overlay with the frame rate, frame times and the load of the processor and graphics card. ||| MangoHud: оверлей с частотой кадров, временем кадра и нагрузкой на процессор и видеокарту.
GameMode: asks the system for its performance settings while the game runs. ||| GameMode: просит систему включить настройки производительности, пока работает игра.
gamescope: runs the game in its own display session, with these options: ||| gamescope: запускает игру в собственном сеансе отображения с этими параметрами:
gamescope's own options, for example: -f (fullscreen), -W 2560 -H 1440 (output size), -r 120 (refresh rate). ||| Собственные параметры gamescope, например: -f (полный экран), -W 2560 -H 1440 (размер вывода), -r 120 (частота обновления).
Not installed, so left out of the start: {0}. Install with your package manager, e.g. sudo dnf install {1} ||| Не установлено, поэтому при запуске пропущено: {0}. Установите через менеджер пакетов, например sudo dnf install {1}
Saved as soon as you switch them. They apply to every runner at its next start. Inside gamescope, MangoHud is shown by gamescope itself (--mangoapp). ||| Сохраняются сразу при переключении. Применяются к каждому раннеру при следующем запуске. Внутри gamescope MangoHud показывает сам gamescope (--mangoapp).
Saved as soon as you switch them. They apply to every runner at its next start. ||| Сохраняются сразу при переключении. Применяются к каждому раннеру при следующем запуске.
Save report ||| Сохранить отчёт
Writes a file with the last run, the checks and the end of this log: what is needed to find out why a start went wrong. ||| Записывает файл с последним запуском, проверками и концом этого журнала: то, что нужно, чтобы выяснить, почему запуск не удался.
# ---- sidebar and window
- New Update available ||| - Доступно обновление
Minimize ||| Свернуть
Maximize / Restore ||| Развернуть / Восстановить
Close ||| Закрыть
Github Page ||| Страница на GitHub
Home ||| Главная
Launch ||| Запуск
Save ||| Сохранения
Mods ||| Моды
Port Status ||| Статус порта
Runners ||| Раннеры
Settings ||| Настройки
Language ||| Язык
A new launcher update is available ||| Доступно обновление лаунчера
Questions & Requests? ||| Вопросы и предложения?
Collapse menu ||| Свернуть меню
Expand menu ||| Развернуть меню
General ||| Общее
Library ||| Библиотека
More ||| Ещё
Show runner pages ||| Показать страницы раннеров
Hide runner pages ||| Скрыть страницы раннеров
Latest ||| Последняя
Contributors ||| Участники
release ||| версия
releases ||| версий
Newer ||| Новее
Older ||| Старее
change ||| изменение
changes ||| изменений
areas ||| разделов
fix ||| исправление
fixes ||| исправлений
Fix ||| Исправление
Click here ||| Нажмите здесь
# ---- launch page
Rename this runner ||| Переименовать этот раннер
Launch options for this runner ||| Параметры запуска для этого раннера
Runner Status ||| Статус раннера
Please select a runner ||| Выберите раннер
Runner Settings ||| Настройки раннера
GPU: Off ||| GPU: выкл.
Console: OFF ||| Консоль: ВЫКЛ
Console: N/A ||| Консоль: н/д
Choose your graphics card (AMD, Nvidia, or Off). When Off, recommended settings are disabled. ||| Выберите видеокарту (AMD, Nvidia или выкл.). При значении «выкл.» рекомендуемые настройки отключены.
Click to cycle between Xbox Series X, Xbox Series S, and OFF for this runner. ||| Нажмите, чтобы переключать Xbox Series X, Xbox Series S и ВЫКЛ для этого раннера.
↻  Update Source ||| ↻  Обновить исходники
Download or update the runner's source with git. Nothing is built or run. ||| Скачать или обновить исходный код раннера через git. Ничего не собирается и не запускается.
Install / Update ||| Установить / Обновить
⚙  Build ||| ⚙  Собрать
Build the source that is already downloaded. The source is not updated. ||| Собрать уже скачанные исходники. Исходники не обновляются.
▶  Launch Game ||| ▶  Запустить игру
Ultrawide (native) ||| Сверхширокий (родное разрешение)
Start maximized ||| Разворачивать окно при запуске
Emulator version: - ||| Версия эмулятора: -
Emulator version: not installed ||| Версия эмулятора: не установлена
Emulator version: unknown ||| Версия эмулятора: неизвестна
Emulator version: {0} ||| Версия эмулятора: {0}
Source: {0} · not built yet ||| Исходники: {0} · ещё не собрано
Source: {0} · built: {1} ||| Исходники: {0} · собрано: {1}
Game Folder and Game Exe are not selected. Please select them in Settings. ||| Папка игры и exe-файл игры не выбраны. Выберите их в настройках.
Send ||| Отправить
Git is unavailable ||| Git недоступен
Downloaded, not built ||| Скачано, не собрано
Not installed ||| Не установлен
Checking for updates... ||| Проверка обновлений...
Source newer than build ||| Исходники новее сборки
Up to date ||| Актуально
New update available ||| Доступно обновление
Could not check for updates ||| Не удалось проверить обновления
Best with Both ||| Лучше всего: оба
Best with AMD ||| Лучше всего: AMD
Best with Nvidia ||| Лучше всего: Nvidia
Best with Unknown ||| Лучше всего: неизвестно
Custom GitHub Repository ||| Свой репозиторий GitHub
Green: Runner is installed and up to date. ||| Зелёный: раннер установлен и актуален.
Red: Runner repository was deleted or is no longer working. ||| Красный: репозиторий раннера удалён или больше не работает.
Yellow: New source upstream (Update Source), or downloaded but not built yet (Build). ||| Жёлтый: в репозитории есть новые исходники («Обновить исходники») или они скачаны, но ещё не собраны («Собрать»).
Yellow: Runner is installed, but an update is available. ||| Жёлтый: раннер установлен, но доступно обновление.
Black: Runner is not built yet. ||| Чёрный: раннер ещё не собран.
Black: Runner is not installed yet. ||| Чёрный: раннер ещё не установлен.
# ---- home
Welcome to Americas Launcher ||| Добро пожаловать в Americas Launcher
Install a runner, choose your settings and launch your own copy of the game. The Launcher is free and will always remain free. ||| Установите раннер, выберите настройки и запустите свою копию игры. Лаунчер бесплатен и всегда останется бесплатным.
Quick Play ||| Быстрая игра
Start setup ||| Начать настройку
Check Update ||| Проверить обновления
Build ||| Собрать
Play ||| Играть
Update ||| Обновить
Quick Play settings ||| Настройки быстрой игры
Change Settings ||| Изменить настройки
New Setup ||| Новая настройка
Delete Setup ||| Удалить настройку
Planned / Future Updates ||| Планируемые обновления
•  More launcher languages will be added over time (English, Russian, Spanish, French, Turkish, Polish, Portuguese and Simplified Chinese are already available). ||| •  Языки лаунчера будут добавляться (уже доступны английский, русский, испанский, французский, турецкий, польский, португальский и упрощённый китайский).
•  The Kelvaroq runner will be added. It is still being built by its own developer and will be added here once it is published. ||| •  Будет добавлен раннер Kelvaroq. Его ещё разрабатывает автор, и он появится здесь после публичного выпуска.
•  Runner updates will be supported, and the launcher will be kept up to date with them. ||| •  Обновления раннеров будут поддерживаться, и лаунчер будет к ним обновляться.
Release Notes ||| Примечания к выпуску
Record run ||| Начать замер
Frame count ||| Число кадров
Slowest {0} · FPS ||| Медленные {0} · FPS
Measure performance ||| Измерить производительность
Use the same route and settings. FPS is based on PresentMon intervals. ||| Используйте одинаковый маршрут и настройки. FPS рассчитывается по интервалам PresentMon.
Import CSV ||| Импорт CSV
Copy report ||| Копировать отчёт
Export JSON ||| Экспорт JSON
Clear results ||| Очистить результаты
Average FPS ||| Средний FPS
Duration (s) ||| Длительность (с)
Swap chains ||| Цепочки обмена
Start a game or import a PresentMon CSV. ||| Запустите игру или импортируйте CSV из PresentMon.
Run this PresentMon console? Capture starts after 5 seconds. ||| Запустить эту консоль PresentMon? Запись начнётся через 5 секунд.
Reports include measurements only. ||| Отчёты содержат только результаты измерений.
Capture failed. Check the game and PresentMon. ||| Ошибка записи. Проверьте игру и PresentMon.
Choose a CSV for one process with MsBetweenPresents. ||| Выберите CSV для одного процесса со столбцом MsBetweenPresents.
Report copied. ||| Отчёт скопирован.
Copy or save log ||| Скопировать или сохранить журнал
Copy log ||| Копировать журнал
Save log ||| Сохранить журнал
Log copied. ||| Журнал скопирован.
Common paths are hidden. Remove any remaining personal details before sharing. ||| Стандартные пути скрыты. Перед отправкой удалите оставшиеся личные данные.
Apply ||| Применить
Vodka in Larp Based ||| Vodka в разделе Larp Based
Gimzzy in Larp Based ||| Gimzzy в разделе Larp Based
Not every runtime is required to run the game. You can download only the ones you need. ||| Для запуска игры нужны не все компоненты среды выполнения. Скачайте только те, которые вам нужны.
Buy me a coffee ||| Угостите меня кофе
Runner: {0}. Check Update, Build, then Play. ||| Раннер: {0}. Проверить обновления, Собрать, затем Играть.
Set up once: pick a runner and its settings. After that it is just Check Update, Build and Play. ||| Настройте один раз: выберите раннер и его настройки. Дальше остаётся: «Проверить обновления», «Собрать» и «Играть».
Darner has nothing to build: Update downloads darner.exe. ||| У Darner нечего собирать: «Обновить» скачивает darner.exe.
Setup saved. Press Check Update. ||| Настройка сохранена. Нажмите «Проверить обновления».
This setup uses the build "{0}". There is nothing to update. ||| Эта настройка использует сборку «{0}». Обновлять нечего.
The build "{0}" is no longer kept. Use the gear > New Setup. ||| Сборка «{0}» больше не хранится. Нажмите шестерёнку > «Новая настройка».
Checking... ||| Проверка...
darner.exe is not downloaded yet. Press Update. ||| darner.exe ещё не скачан. Нажмите «Обновить».
A new release is available ({0}). Press Update. ||| Доступен новый релиз ({0}). Нажмите «Обновить».
A new release is available. Press Update. ||| Доступен новый релиз. Нажмите «Обновить».
Up to date. ||| Актуально.
Not installed yet. Press Update to download it, then Build. ||| Ещё не установлено. Нажмите «Обновить», чтобы скачать, затем «Собрать».
This Custom Runner has no GitHub URL yet. Use the gear > Change Settings. ||| У этого Custom Runner ещё нет URL GitHub. Откройте шестерёнку > «Изменить настройки».
Could not read the latest release. ||| Не удалось прочитать последний релиз.
Could not check (offline or git missing). ||| Не удалось проверить (нет сети или не установлен git).
Could not check: {0} ||| Не удалось проверить: {0}
Rename runner ||| Переименовать раннер
Name for this Custom Runner: ||| Название этого Custom Runner:
OK ||| OK
Cancel ||| Отмена
Next ||| Далее
1. Choose the runner for Quick Play: ||| 1. Выберите раннер для быстрой игры:
Darner: DLSS settings ||| Darner: настройки DLSS
{0}: Custom Runner settings ||| {0}: настройки Custom Runner
{0}: Recommended settings & Launch options ||| {0}: рекомендуемые настройки и параметры запуска
Save and finish setup ||| Сохранить и завершить настройку
Save and close ||| Сохранить и закрыть
New Custom Runner ||| Новый Custom Runner
{0}: settings ||| {0}: настройки
Add runner ||| Добавить runner
Enter the GitHub URL of this Custom Runner first. ||| Сначала введите URL GitHub для этого Custom Runner.
Delete the Quick Play setup? Installed runners and their settings are kept. ||| Удалить настройку быстрой игры? Установленные раннеры и их настройки сохранятся.
Start a new setup? It replaces the current one. ||| Начать новую настройку? Она заменит текущую.
# ---- nvidia page
  by TrustNo1-Coder |||   от TrustNo1-Coder
Formerly Nvidia - VIctory: renamed to Darner, but it still runs the same. Best with Nvidia. Install downloads the newest darner.exe from the Darner releases on git.gtahub.st; Play with Framegen starts it and shows its log below. ||| Раньше назывался Nvidia - VIctory: переименован в Darner, но работает так же. Лучше всего с Nvidia. «Установить» скачивает новейший darner.exe из релизов Darner на git.gtahub.st; «Играть с Framegen» запускает его и показывает лог ниже.
1. Get the runner ||| 1. Получить раннер
Install ▾ ||| Установить ▾
Install last ||| Установить последнюю
Install old ||| Установить старую
Downloads the newest darner.exe. ||| Скачивает свежий darner.exe.
Install last downloads the newest darner.exe. Install old lets you pick an earlier release. Both ask where to save it. ||| «Установить последнюю» скачивает свежий darner.exe, «Установить старую» позволяет выбрать более ранний релиз. В обоих случаях спросит, куда сохранить.
Pick an earlier release of darner.exe, for when the newest one is broken. ||| Выберите более ранний релиз darner.exe — на случай, если последняя версия сломана.
Install an older version ||| Установка старой версии
Choose a release of darner.exe to download: ||| Выберите релиз darner.exe для скачивания:
Loading releases... ||| Загрузка списка релизов...
Could not load the releases: {0} ||| Не удалось загрузить список релизов: {0}
No releases with a darner.exe were found. ||| Релизы с darner.exe не найдены.
{0}  (installed) ||| {0}  (установлена)
Install old ||| Установить старую
Check for updates ||| Проверить обновления
Checks whether the runner has a newer release. ||| Проверяет, есть ли у раннера более новый релиз.
2. Play ||| 2. Игра
Play with Framegen ||| Играть с Framegen
Starts the downloaded darner.exe. ||| Запускает скачанный darner.exe.
Stop ||| Остановить
3. DLSS settings ||| 3. Настройки DLSS
The same settings as the game's F1 menu, saved to darner-settings.txt (only these are changed; the rest of the file stays as it is). Applies at the next start. ||| Те же настройки, что в меню F1 игры; сохраняются в darner-settings.txt (меняются только они, остальная часть файла не затрагивается). Применяются при следующем запуске.
To change these settings, install the Darner runner and run the game once. The settings file is created automatically when it runs. ||| Чтобы менять эти настройки, установите раннер Darner и один раз запустите игру. Файл настроек создаётся автоматически при запуске.
FRAME GENERATION ||| ГЕНЕРАЦИЯ КАДРОВ
FRAME GEN TYPE ||| ТИП ГЕНЕРАЦИИ КАДРОВ
FRAME RATE CAP ||| ОГРАНИЧЕНИЕ FPS
CONSOLE ||| КОНСОЛЬ
SERIES X PICTURE ||| КАРТИНКА SERIES X
SERIES S PICTURE (sets the DLSS mode) ||| КАРТИНКА SERIES S (задаёт режим DLSS)
DLSS MODEL ||| МОДЕЛЬ DLSS
MFG Unlocker (mod, RTX 20/30) ||| MFG Unlocker (мод, RTX 20/30)
A mod, not from this project: DLSS frame generation on RTX 20 and 30 cards. ||| Мод, не из этого проекта: генерация кадров DLSS на картах RTX 20 и 30.
FPS at the top ||| FPS сверху
Shows the frame rate at the top of the picture. ||| Показывает частоту кадров в верхней части картинки.
Stats panel (F3) ||| Панель статистики (F3)
The stats panel in the game. ||| Панель статистики в игре.
Fullscreen (no border) ||| Полный экран (без рамки)
Mouse capture ||| Захват мыши
Mouse and keyboard ||| Мышь и клавиатура
Plays with mouse and keyboard (F1 > KEY BINDINGS in the game changes the keys). ||| Игра с мышью и клавиатурой (клавиши меняются в игре: F1 > KEY BINDINGS).
Keybinds ||| Клавиши
Preload shaders (next start only) ||| Предзагрузка шейдеров (только при следующем запуске)
Makes every shader before the game starts: takes a while, maybe a long time. Done once, at the next Play with Framegen. ||| Создаёт все шейдеры до начала игры: это занимает время, возможно, долгое. Выполняется один раз, при следующем запуске через «Играть с Framegen».
Other settings ||| Другие настройки
The rest of the game's F1 menu: picture tweaks, controls and performance switches. Saved with the same Save button. ||| Остальное меню F1 игры: настройки картинки, управление и переключатели производительности. Сохраняются той же кнопкой «Сохранить настройки».
Save settings ||| Сохранить настройки
Tip: once you are inside the game, press F1 to open the game's own settings menu (DLSS, frame generation, frame rate cap and more). ||| Совет: оказавшись в игре, нажмите F1, чтобы открыть её собственное меню настроек (DLSS, генерация кадров, ограничение FPS и другое).
Log ||| Журнал
Installed: {0} (release {1}) ||| Установлено: {0} (релиз {1})
Installed: {0} ||| Установлено: {0}
Not installed yet. Click Install. ||| Ещё не установлено. Нажмите «Установить».
Downloading darner.exe... ||| Скачивание darner.exe...
Downloading darner.exe... {n0}% ||| Скачивание darner.exe... {n0}%
Downloading darner.exe... {n0} MB ||| Скачивание darner.exe... {n0} МБ
Install failed: {0} ||| Не удалось установить: {0}
Latest release: {0}. The installed version is unknown: click Install to update. ||| Последний релиз: {0}. Установленная версия неизвестна: нажмите «Установить», чтобы обновить.
Up to date (release {0}). ||| Актуально (релиз {0}).
An update is available ({0} -> {1}). Click Install to update. ||| Доступно обновление ({0} -> {1}). Нажмите «Установить», чтобы обновить.
Could not check (offline?). ||| Не удалось проверить (нет сети?).
Loaded from {0} ||| Загружено из {0}
Saved. Applies at the next start of darner.exe. ||| Сохранено. Применится при следующем запуске darner.exe.
Could not save: {0} ||| Не удалось сохранить: {0}
Choose the folder with your game files and exe ||| Выберите папку с файлами игры и exe
darner.exe must be downloaded into the folder where your game files and the game's exe are (the folder that contains game_scarlett_master.exe). ||| darner.exe нужно скачать в папку, где лежат файлы игры и её exe (папка с game_scarlett_master.exe).
Next, choose that folder. ||| Сейчас выберите эту папку.
# ---- keybinds window
Mouse and keyboard defaults (Darner) ||| Клавиши мыши и клавиатуры по умолчанию (Darner)
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. They are saved in bindings.ini in {0}. ||| Включите «Мышь и клавиатура» и сохраните. В игре нажмите F1 > Key bindings (mouse and keyboard), чтобы изменить клавиши. Они сохраняются в bindings.ini в {0}.
Sensitivity ||| Чувствительность
Move up ||| Движение вперёд
Move down ||| Движение назад
Move left ||| Движение влево
Move right ||| Движение вправо
Right trigger (RT) ||| Правый триггер (RT)
Left trigger (LT) ||| Левый триггер (LT)
Left bumper (LB) ||| Левый бампер (LB)
Right bumper (RB) ||| Правый бампер (RB)
Left stick click (LS) ||| Нажатие левого стика (LS)
Right stick click (RS) ||| Нажатие правого стика (RS)
Menu ||| Меню
View ||| Вид
D-pad up ||| Крестовина вверх
D-pad down ||| Крестовина вниз
D-pad left ||| Крестовина влево
D-pad right ||| Крестовина вправо
# ---- port status
Data is fetched live from  ||| Данные загружаются напрямую с 
Loading... ||| Загрузка...
Refresh ||| Обновить
Overall progress · closest effort to playable ||| Общий прогресс · ближайший к играбельности проект
Top 3 avg: --% ||| Среднее топ-3: --%
Top 3 avg: {0}% · Reached: {1} ||| Среднее топ-3: {0}% · Достигнуто: {1}
Story progress ||| Прогресс сюжета
Rendering ||| Рендеринг
Performance ||| Производительность
Stability ||| Стабильность
What changed ||| Что изменилось
Click any runner to open its GitHub repository in your browser. ||| Нажмите на любой раннер, чтобы открыть его репозиторий GitHub в браузере.
Open GitHub ↗ ||| Открыть GitHub ↗
Built-in runners ||| Встроенные раннеры
No repository set ||| Репозиторий не задан
Broken ||| Сломан
Remove from launcher ||| Убрать из лаунчера
+ Add custom runner ||| + Добавить свой раннер
Add custom runner ||| Добавить свой раннер
Any runner on GitHub. Up to three. ||| Любой раннер с GitHub. До трёх.
No custom runners yet. Add one with the GitHub URL of any runner. ||| Своих раннеров пока нет. Добавьте раннер по ссылке на GitHub.
Removed ||| Убранные
Restore ||| Вернуть
Add ||| Добавить
GitHub URL ||| Ссылка на GitHub
Remove the Custom Runner "{0}"? Its GitHub URL and name are cleared and the slot is free again. Files it downloaded or built stay on disk. ||| Убрать свой раннер "{0}"? Ссылка на GitHub и имя будут удалены, слот освободится. Скачанные и собранные файлы останутся на диске.
Remove "{0}" from the launcher? It leaves the Launch list. Files it downloaded or built stay on disk, and you can restore it on this page. ||| Убрать "{0}" из лаунчера? Он пропадёт из списка «Запуск». Скачанные и собранные файлы останутся на диске, вернуть его можно на этой странице.
All three Custom Runner slots are in use. Remove one first. ||| Все три слота для своих раннеров заняты. Сначала уберите один.
Enter a name and the repository's web address (https://...). ||| Введите имя и веб-адрес репозитория (https://...).
Standalone program. Opens its GitHub repository. ||| Самостоятельная программа. Открывает её репозиторий GitHub.
Report a test ||| Сообщить о тесте
Failed to load: {0} ||| Не удалось загрузить: {0}
# ---- save and mods
All Victory-based runners support this page. ||| Эту страницу поддерживают все раннеры на основе Victory.
Save folder ||| Папка сохранений
Found automatically: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Находится автоматически: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. Title ID у каждого компьютера свой, поэтому лаунчер определяет его сам. Папку здесь изменить нельзя.
Open save folder ||| Открыть папку сохранений
No save folder yet. Install the Darner runner and run the game once; the folder is created automatically. ||| Папки сохранений пока нет. Установите раннер Darner и один раз запустите игру: папка создаётся автоматически.
Only works with the Darner based runner. ||| Работает только с раннером на основе Darner.
Mods folder ||| Папка модов
%LOCALAPPDATA%\darner\mods. The launcher creates it if it is missing. The runner loads every .dll in it at the next start. The folder cannot be changed here. ||| %LOCALAPPDATA%\darner\mods. Лаунчер создаёт её, если её нет. Раннер загружает все .dll из неё при следующем запуске. Папку здесь изменить нельзя.
Open mods folder ||| Открыть папку модов
No mods are installed. ||| Моды не установлены.
Installed in the mods folder: {0} ||| В папке модов: {0}
The mods folder could not be created: {0} ||| Не удалось создать папку модов: {0}
Open folder ||| Открыть папку
Could not open the folder: {0} ||| Не удалось открыть папку: {0}
# ---- settings
Configure your game directory, executable path, storage, and launcher updates. ||| Настройте папку игры, путь к exe, хранилище и обновления лаунчера.
Check for Updates ||| Проверить обновления
Auto Update: OFF ||| Автообновление: ВЫКЛ
Auto Update: ON ||| Автообновление: ВКЛ
Discord RPC: OFF ||| Discord RPC: ВЫКЛ
Discord RPC: ON ||| Discord RPC: ВКЛ
Show Build: OFF ||| Показывать сборку: ВЫКЛ
Show Build: ON ||| Показывать сборку: ВКЛ
Current version ||| Текущая версия
Current version: v{0} ||| Текущая версия: v{0}
Update Now ||| Обновить сейчас
Game Folder ||| Папка игры
Select Game Folder ||| Выбрать папку игры
Game Executable ||| Исполняемый файл игры
Select Game Exe ||| Выбрать exe игры
In Settings, select the folder containing your game files. ||| В настройках выберите папку с файлами игры.
In Settings, select the game's .exe file inside the Game Folder. ||| В настройках выберите файл .exe самой игры в папке игры.
Use the folder containing this .exe as your new Game Folder? ||| Использовать папку с этим файлом .exe как новую папку игры?
Open Settings ||| Открыть настройки
Custom Runners ||| Свои раннеры
Runners you added from the Launch list. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| Раннеры, которые вы добавили из списка запуска. Введите URL репозитория GitHub без «.git» в конце. Пример: https://github.com/Marvisak/VIctory
Its name and URL are cleared. Installed files are kept. ||| Его имя и URL будут удалены. Установленные файлы сохранятся.
GitHub repository URL ||| URL репозитория GitHub
Example: https://github.com/Marvisak/VIctory (no .git at the end) ||| Пример: https://github.com/Marvisak/VIctory (без «.git» в конце)
Progress and logs for {0} are on its page. ||| Ход выполнения и журналы {0} находятся на его странице.
Recommended Settings & Launch Options ||| Рекомендуемые настройки и параметры запуска
What each runner's project recommends (pick your GPU on the Launch screen) and your own extra arguments and variables for it. Yours win over the recommended ones. ||| Что рекомендует проект каждого раннера (выберите свой GPU на экране запуска), а также ваши дополнительные аргументы и переменные. Ваши значения имеют приоритет над рекомендуемыми.
Recommended settings ||| Рекомендуемые настройки
Recommended settings: ON ||| Рекомендуемые настройки: ВКЛ
Recommended settings: OFF ||| Рекомендуемые настройки: ВЫКЛ
Launch options ||| Параметры запуска
RUNNER ||| РАННЕР
EXTRA ARGUMENTS ||| ДОПОЛНИТЕЛЬНЫЕ АРГУМЕНТЫ
Added after the runner's own arguments, e.g. --console series-s ||| Добавляются после собственных аргументов раннера, например --console series-s
ENVIRONMENT VARIABLES ||| ПЕРЕМЕННЫЕ СРЕДЫ
Name ||| Имя
Value ||| Значение
Remove ||| Удалить
None yet. Add one, or paste a list of NAME=value lines. ||| Пока нет. Добавьте переменную или вставьте список строк вида NAME=value.
+ Add ||| + Добавить
Add a variable ||| Добавить переменную
Paste list ||| Вставить список
Add NAME=value lines from the clipboard ||| Добавить строки NAME=value из буфера обмена
Copy list ||| Копировать список
Copy these variables as NAME=value lines ||| Скопировать эти переменные как строки NAME=value
Remove all ||| Удалить все
Remove every variable for this runner ||| Удалить все переменные этого раннера
Storage & Cache ||| Хранилище и кэш
Cool Start removes default builds and caches. Saves, mods and custom folders are kept. ||| Cool Start удаляет сборки и кэш из стандартных папок. Сохранения, моды и пользовательские папки остаются.
Remove the builds and caches listed below? ||| Удалить перечисленные ниже сборки и кэш?
This deletes files in these folders except data, saves and mods. Your local save exports, custom folders and game files are kept. ||| Файлы в этих папках будут удалены, кроме data, saves и mods. Экспортированные сохранения, пользовательские папки и файлы игры останутся.
Cool Start (Reset) ||| Cool Start (сброс)
Review default builds and caches before deleting them ||| Проверить сборки и кэш в стандартных папках перед удалением
Refresh Sizes ||| Обновить размеры
Custom Directories ||| Пользовательские папки
Runners Folder ||| Папка раннеров
Browse... ||| Обзор...
Reset ||| Сбросить
Pipeline Cache ||| Кэш конвейеров
Pipeline / Shader Cache ||| Кэш конвейеров / шейдеров
Delete Cache ||| Удалить кэш
Installed Runners ||| Установленные раннеры
Delete ||| Удалить
Review Before Build: OFF ||| Проверка перед сборкой: ВЫКЛ
Review Before Build: ON ||| Проверка перед сборкой: ВКЛ
Splits Install / Update into Update Source (downloads the runner with git, builds and runs nothing) and Build (builds the downloaded source without updating it), so a runner's new code can be checked before it is built. ||| Разделяет «Установить / Обновить» на «Обновить исходники» (скачивает раннер через git, ничего не собирает и не запускает) и «Собрать» (собирает скачанные исходники без обновления), чтобы новый код раннера можно было проверить до сборки.
Select Custom Runners Directory ||| Выберите папку для своих раннеров
Select Custom Pipeline / Shader Cache Directory ||| Выберите папку для кэша конвейеров / шейдеров
Select the game folder ||| Выберите папку игры
Select the game exe (game_scarlett_master.exe) ||| Выберите exe игры (game_scarlett_master.exe)
Recommended settings are disabled for Darner (the runner manages its own settings). ||| Для Darner рекомендуемые настройки отключены (раннер управляет настройками сам).
GPU is set to Off — recommended settings are disabled. ||| GPU выключен — рекомендуемые настройки отключены.
This runner has no recommended settings. ||| У этого раннера нет рекомендуемых настроек.
Arguments: {0} ||| Аргументы: {0}
Environment variables: none. ||| Переменные среды: нет.
Environment variables: ||| Переменные среды:
No runners are installed yet. Install one on the Launch page first. ||| Раннеры ещё не установлены. Сначала установите один на странице запуска.
Nothing to paste: copy lines like NAME=value first. ||| Нечего вставлять: сначала скопируйте строки вида NAME=value.
Nothing to copy yet. ||| Пока нечего копировать.
Copied {n0} variable(s) to the clipboard. ||| Скопировано переменных в буфер обмена: {n0}.
Could not copy: {0} ||| Не удалось скопировать: {0}
Not saved: {0} ||| Не сохранено: {0}
Saved. No launch options. It starts normally. ||| Сохранено. Параметров запуска нет, запуск обычный.
No launch options. It starts normally. ||| Параметров запуска нет, запуск обычный.
Saved. {n0} variable(s), arguments: {1}. ||| Сохранено. Переменных: {n0}, аргументы: {1}.
Saved. {n0} variable(s). ||| Сохранено. Переменных: {n0}.
{n0} variable(s), arguments: {1}. ||| Переменных: {n0}, аргументы: {1}.
{n0} variable(s). ||| Переменных: {n0}.
Add a name. ||| Укажите имя.
A name cannot contain =. ||| Имя не может содержать «=».
This name is already in a row above. ||| Это имя уже есть в строке выше.
# ---- launcher update
Checking for updates... ||| Проверка обновлений...
No releases published yet (current: v{0}). ||| Релизов пока нет (текущая: v{0}).
Update available: {0} (current: v{1}). ||| Доступно обновление: {0} (текущая: v{1}).
You are up to date (v{0}). ||| У вас актуальная версия (v{0}).
Latest release: {0} (current: v{1}). ||| Последний релиз: {0} (текущая: v{1}).
Could not check for updates: {0} ||| Не удалось проверить обновления: {0}
Update failed: {0} ||| Не удалось обновиться: {0}
Update {0} found, but its download is not ready yet. ||| Найдено обновление {0}, но файл для загрузки ещё не готов.
Updating to {0}... the launcher restarts by itself. ||| Обновление до {0}... лаунчер перезапустится сам.
Updating to {0}: {1} ||| Обновление до {0}: {1}
Auto Update failed: {0} ||| Автообновление не удалось: {0}
Downloading update... ||| Загрузка обновления...
Extracting update... ||| Распаковка обновления...
Restarting launcher... ||| Перезапуск лаунчера...
Downloading update... {0}% ||| Загрузка обновления... {0}%
Checking the download... ||| Проверка загрузки...
Installing update... ||| Установка обновления...
# ---- dialogs
Error ||| Ошибка
Cool Start (Clean Reset) ||| Cool Start (полный сброс)
Cool Start will delete all installed runners (Victory / XCL), pipeline/shader cache, and reset Americas Launcher local files. ||| Cool Start удалит все установленные раннеры (Victory / XCL), кэш конвейеров/шейдеров и сбросит локальные файлы Americas Launcher.
Are you sure you want to start fresh? ||| Вы уверены, что хотите начать с чистого листа?
Cool Start complete. All runners and local files have been reset. ||| Cool Start завершён. Все раннеры и локальные файлы сброшены.
Cool Start failed: {0} ||| Cool Start не удался: {0}
Remove all {n0} environment variable(s) for {1}? ||| Удалить все переменные среды ({n0}) для {1}?
Remove all variables ||| Удалить все переменные
Failed to delete pipeline cache: {0} ||| Не удалось удалить кэш конвейеров: {0}
Failed to delete {0}: {1} ||| Не удалось удалить {0}: {1}
No GitHub URL is set for this runner yet. ||| Для этого раннера ещё не задан URL GitHub.
Could not open browser: {0} ||| Не удалось открыть браузер: {0}
Before you launch ||| Перед запуском
Show Pre-launch Tips: ON ||| Показывать советы перед запуском: ВКЛ
Show Pre-launch Tips: OFF ||| Показывать советы перед запуском: ВЫКЛ
Shows the tips before a game starts. Turn this off to skip that dialog; it can be turned back on here at any time. ||| Показывает советы перед запуском игры. Выключите, чтобы пропускать это окно; включить снова можно здесь в любой момент.
Don't show this again ||| Больше не показывать
Before the game starts: ||| Перед запуском игры:
• The Pipeline option no longer exists. The game already collects its cache while you play. By the second or third time you play, the pipelines are built. ||| • Параметра «Pipeline» больше нет. Игра сама собирает кэш во время игры. К второму-третьему запуску конвейеры будут построены.
• The Xbox Series S / X option does not work with some runners. If you get a black screen or a crash, try the other Xbox Series version. ||| • Параметр Xbox Series S / X не работает с некоторыми раннерами. Если появляется чёрный экран или происходит сбой, попробуйте другую версию Xbox Series.
• Using each runner's recommended settings is advised. You can see the recommended settings and what they do in Settings. ||| • Рекомендуется использовать рекомендуемые настройки каждого раннера. Увидеть их и узнать, что они делают, можно в настройках.
What limits FPS (F2) ||| Что ограничивает FPS (F2)
A line at the top says what holds the frame rate back (the card, the CPU, shaders still being made) and what may help. F2 turns it on or off while you play. ||| Строка вверху показывает, что сдерживает частоту кадров (видеокарта, процессор, ещё создающиеся шейдеры) и что может помочь. F2 включает и выключает её прямо во время игры.
Controls ||| Управление
Auto: Controller prompts, keyboard ones when mouse and keyboard is on. Gamepad, DualSense: Controllers only. Keyboard: The game always sees the keyboard and mouse. ||| Auto: подсказки геймпада, а при включённых мыши и клавиатуре — клавиатурные. Gamepad, DualSense: только контроллеры. Keyboard: игра всегда видит клавиатуру и мышь.
Vehicle auto-center ||| Автоцентрирование в транспорте
On: The game swings the camera back behind a vehicle you drive. Off: The camera stays where you turned it. ||| Вкл.: игра возвращает камеру за транспорт, которым вы управляете. Выкл.: камера остаётся там, куда вы её повернули.
English keyboard ||| Английская раскладка
On: An english keyboard layout is used in the game window, so another language input does not take the keys. ||| Вкл.: в окне игры используется английская раскладка, чтобы ввод на другом языке не перехватывал клавиши.
GPU (part of its name) ||| GPU (часть названия)
Which graphics card runs the game, on a pc with more than one. Auto lets windows and the game pick. ||| Какая видеокарта запускает игру на ПК с несколькими картами. Auto — выбор остаётся за Windows и игрой.
Frame gen paused in movies ||| Генерация кадров на паузе в роликах
On: Frame generation pauses while the game plays a movie. In the world the game works on a movie nearly every frame, so on may leave frame generation off the whole time. ||| Вкл.: генерация кадров ставится на паузу, пока игра показывает ролик. В игровом мире игра работает с роликом почти каждый кадр, поэтому «вкл.» может отключить генерацию кадров совсем.
Force 3x on RTX 40 (mod) ||| Принудительно 3x на RTX 40 (мод)
RTX 40: 3x DLSS frame gen through MFG unlocker (a mod). No flip metering on RTX 40: Pacing is less even than 2x. If the card gives fewer, 2x stays. Applies at next start. ||| RTX 40: генерация кадров DLSS 3x через MFG Unlocker (мод). На RTX 40 нет flip metering: темп кадров менее ровный, чем при 2x. Если карта выдаёт меньше, остаётся 2x. Применяется при следующем запуске.
Light estimate ||| Оценка освещения
Light for places the game lights with its ray tracing, made without it. Higher is brighter in shade. Off: None, so rooms and shadows are darker. ||| Свет для мест, которые игра освещает трассировкой лучей, но она отключена. Чем выше значение, тем ярче тени. Off: света нет, поэтому комнаты и тени темнее.
Gray shadow lift ||| Подъём серых теней
Brightens dark scene pixels before the interface. 0% is off, 100% is the maximum gray lift. Applies live and saves without restarting. ||| Осветляет тёмные пиксели сцены до интерфейса. 0% — выкл., 100% — максимальный подъём. Применяется сразу и сохраняется без перезапуска.
Neutral probe light ||| Нейтральный свет зондов
On: Plain gray light where the light estimate has none, in place of a coloured cast. No effect with ray tracing on or light estimate off. ||| Вкл.: простой серый свет там, где у оценки освещения его нет, вместо цветного оттенка. Не действует при включённой трассировке лучей или выключенной оценке освещения.
Reflection estimate ||| Оценка отражений
On: Reflections get a stand-in for what they would show, in place of the sky. It can take odd colours: Off if reflections look wrong. ||| Вкл.: отражения получают замену тому, что они показали бы, вместо неба. Цвета могут получиться странными: выключите, если отражения выглядят неправильно.
Fog cap ||| Предел света тумана
The most light the fog and haze may have. Lower keeps fog from glowing too bright. None: As the game makes it. ||| Максимум света, который может быть у тумана и дымки. Меньше — туман не светится слишком ярко. None: как делает игра.
Ray tracing ||| Трассировка лучей
The ray tracing of the game: Light, shadows, reflections. Looks best, but slower, and it needs more card memory. Off: Light estimate stands in. ||| Трассировка лучей в игре: свет, тени, отражения. Выглядит лучше всего, но медленнее и требует больше памяти видеокарты. Off: вместо неё используется оценка освещения.
Water light ||| Освещение воды
On: The water gets the light of its own depth. Off: The water is darker and bluer, a little faster. ||| Вкл.: вода получает свет своей глубины. Выкл.: вода темнее и синее, немного быстрее.
Face relocation and heat haze ||| Перенос лиц и тепловое марево
Left out: Two steps of the game are skipped, the face relocation and the heat haze. Faster, and they broke the picture on some cards. Run: The game does both. ||| Left out: два шага игры пропускаются — перенос лиц и тепловое марево. Быстрее; на некоторых картах они портили картинку. Run: игра выполняет оба.
Repainted textures ||| Перерисованные текстуры
Textures the game paints again without saying so are looked at this often. Oftener shows changes sooner, but costs time. Off: The usual checks. ||| Текстуры, которые игра перерисовывает молча, проверяются так часто. Чаще — изменения видны раньше, но это стоит времени. Off: обычные проверки.
Early depth test ||| Ранний тест глубины
On: Pixels hidden behind others are dropped before they are coloured, as on the console. Faster. Off is for tests. ||| Вкл.: пиксели, скрытые за другими, отбрасываются до закраски, как на консоли. Быстрее. Выкл. — для тестов.
Skip big copy-backs ||| Пропуск больших обратных копий
On: What shaders write into big buffers stays on the card, not copied back to the pc each frame. Faster. Off only to test a missing part of the picture. ||| Вкл.: то, что шейдеры пишут в большие буферы, остаётся на видеокарте и не копируется обратно в ПК каждый кадр. Быстрее. Выключайте только чтобы проверить пропавшую часть картинки.
Soft views (no cut freezes) ||| Мягкие представления (без зависаний на кат-сценах)
On: Memory the game maps twice is kept as copies, not as windows views, which froze the game at cuts. ||| Вкл.: память, которую игра отображает дважды, хранится как копии, а не как окна-представления, которые вызывали зависания на кат-сценах.
Texture no wait ||| Текстуры без ожидания
On: A texture still loading is shown with what is there, not waited for. Fewer stalls, a blurry texture for a moment. ||| Вкл.: текстура, которая ещё загружается, показывается в том виде, какой есть, без ожидания. Меньше задержек, но на мгновение текстура может быть размытой.
Relay (speed, triangles) ||| Ретрансляция (скорость, треугольники)
Sends the drawing of the game to the card from a thread of ours. Higher stages are faster, and may show broken triangles on some pcs: Lower it if they do. ||| Отправляет отрисовку игры на видеокарту из нашего потока. Чем выше уровень, тем быстрее, но на некоторых ПК могут появиться сломанные треугольники: если так, уменьшите.
Card steps ||| Шаги на видеокарте
Steps that waited for the card on the CPU are done on the card in order. Higher stages are faster: Lower it if the picture breaks. ||| Шаги, которые ждали видеокарту на процессоре, выполняются на видеокарте по порядку. Чем выше уровень, тем быстрее; если картинка ломается, уменьшите.
Constants after placed copies ||| Константы после размещённых копий
On: A fill that reads what a copy just wrote takes it from the card, not after a wait. Faster on some pcs. ||| Вкл.: заполнение, читающее то, что только что записала копия, берёт данные с видеокарты, а не после ожидания. На некоторых ПК быстрее.
Narrow GPU barriers ||| Узкие барьеры GPU
On: The waits between GPU work cover only what is used, not everything. Can be faster. A test: Off if the picture breaks. ||| Вкл.: ожидания между задачами GPU охватывают только используемое, а не всё. Может быть быстрее. Тест: выключите, если картинка ломается.
Indirect batch ||| Пакеты непрямых вызовов
Draws the game has the card work out are sent in batches. Higher stages batch more: Faster. Lower it if parts of the picture go missing. ||| Отрисовки, которые игра поручает вычислить видеокарте, отправляются пакетами. Чем выше уровень, тем крупнее пакеты и быстрее. Уменьшите, если части картинки пропадают.
Card compares from (KB) ||| Сравнение на карте от (КБ)
The smallest game buffer checked for changes on the card in place of the CPU. 64 checks more of them there: Less CPU time, more card memory. ||| Наименьший буфер игры, изменения которого проверяются на видеокарте вместо процессора. 64 — проверяется больше буферов: меньше нагрузка на процессор, больше памяти видеокарты.
Constants heap in place ||| Куча констант на месте
On: The small graphics heap of the game lives in card memory in place, not as copies. A test: Off if the picture breaks. ||| Вкл.: небольшая графическая куча игры хранится в памяти видеокарты на месте, а не в виде копий. Тест: выключите, если картинка ломается.
Thin lists ||| Тонкие списки
Video memory limit ||| Лимит видеопамяти
Caps the video memory the game uses, leaving room for other programs. A number in MB, at least 2048. Empty: Windows' budget. ||| Ограничивает видеопамять, которую использует игра, оставляя место другим программам. Число в МБ, не меньше 2048. Пусто: бюджет Windows.
Clear shader cache ||| Очистить кэш шейдеров
On: Deletes the translated shaders at start, so they are built again. Use after an update breaks the picture. ||| Вкл.: удаляет переведённые шейдеры при запуске, чтобы они собрались заново. Используйте, если после обновления картинка сломалась.
Preload shaders ||| Предзагрузка шейдеров
On: Builds all shaders before the game starts. Fewer stutters later, but a long first wait. ||| Вкл.: собирает все шейдеры до запуска игры. Меньше подвисаний потом, но долгое первое ожидание.
On: The drawing calls of the game are recorded on our threads. Usually faster. Frame generation needs it, or async submit. ||| Вкл.: вызовы отрисовки игры записываются в наших потоках. Обычно быстрее. Генерации кадров это нужно, как и асинхронная отправка.
Join parts ||| Объединение частей
How many parts of the game work are sent to the card as one. 8 sends fewer, bigger pieces: Less CPU time. ||| Сколько частей работы игры отправляется на видеокарту как одна. 8 — меньше, но крупнее порции: меньше нагрузка на процессор.
Async submit (frame gen without thin) ||| Асинхронная отправка (генерация кадров без тонких списков)
On: Work for the card is sent from a thread of ours, in order. Lets frame generation run with thin lists off. ||| Вкл.: работа для видеокарты отправляется из нашего потока по порядку. Позволяет работать генерации кадров при выключенных тонких списках.
Controls and display ||| Управление и экран
Frame generation ||| Генерация кадров
Performance (advanced) ||| Производительность (расширенно)
Picture ||| Картинка
Hardware ray tracing ||| Аппаратная трассировка лучей
The rays of the game on the ray tracing cores of the card. A trial: in place of Ray tracing above, not with it. The ray tracing shaders are translated again. ||| Лучи игры на RT-ядрах видеокарты. Эксперимент: вместо трассировки лучей выше, а не вместе с ней. Шейдеры трассировки лучей транслируются заново.
More options ||| Дополнительные параметры
Delete darner.exe in folder ||| Удалить darner.exe в папке
Deletes the darner.exe in the folder you chose. ||| Удаляет darner.exe в выбранной вами папке.
Stop the game before deleting darner.exe. ||| Остановите игру перед удалением darner.exe.
There is no darner.exe to delete yet. Install the runner first. ||| Удалять пока нечего: darner.exe не скачан. Сначала установите раннер.
Could not delete darner.exe: {0} ||| Не удалось удалить darner.exe: {0}
1. Custom Runner 1 ||| 1. Пользовательский runner 1
2. Custom Runner 2 ||| 2. Пользовательский runner 2
3. Custom Runner 3 ||| 3. Пользовательский runner 3
1. Get FoxHound ||| 1. Получить FoxHound
1080p to 1440p ||| 1080p до 1440p
1113x626 (Balanced) ||| 1113x626 (Сбалансированный)
1280x720 (Quality) ||| 1280x720 (Качество)
2. Game Settings ||| 2. Настройки игры
3. Settings ||| 3. Настройки
30 (the game) ||| 30 (игра)
640x360 (Ultra Performance, fastest) ||| 640x360 (Ультрапроизводительность, самый быстрый)
6x (most) ||| 6x (максимум)
960x540 (Performance) ||| 960x540 (Производительность)
Auto ||| Авто
Auto (by mode) ||| Авто (по режиму)
Balanced ||| Сбалансированный
DARK AREAS (number, e.g. 0.8) ||| ТЁМНЫЕ ОБЛАСТИ (число, например 0.8)
DISPLAY ||| ЭКРАН
DLAA (native) ||| DLAA (нативный)
Default ||| По умолчанию
Downloads foxhound-windows-x64.zip from the latest release and unpacks it. ||| Скачивает foxhound-windows-x64.zip из последнего релиза и распаковывает его.
FRAME RATE ||| ЧАСТОТА КАДРОВ
FSR 3 (older cards) ||| FSR 3 (старые карты)
Full (default) ||| Полная (по умолчанию)
GAME EXE (game_scarlett_master.exe) ||| EXE ИГРЫ (game_scarlett_master.exe)
Half ||| Половинная
High ||| Высокая
Install ||| Установить
LOG (e.g. warn) ||| ЛОГ (например, warn)
Launch Game ||| Запустить игру
Low ||| Низкая
Medium ||| Средняя
Needs a restart. Loading screens and menu art stay at full resolution on every setting. ||| Требуется перезапуск. Экраны загрузки и графика меню остаются в полном разрешении при любой настройке.
None ||| Нет
Off ||| Выкл.
Open FoxHound ||| Открыть FoxHound
PROCESS PRIORITY ||| ПРИОРИТЕТ ПРОЦЕССА
PROFILE ||| ПРОФИЛЬ
Quality ||| Качество
RESOLUTION ||| РАЗРЕШЕНИЕ
Releases page ||| Страница релизов
Runs standalone. Install downloads the FoxHound zip and unpacks it; Launch Game starts Foxhound.exe, which has its own settings window (press F1 in the game for its settings). ||| Работает автономно. Установить скачивает zip FoxHound и распаковывает его; Запустить игру запускает Foxhound.exe, у которого есть своё окно настроек (в игре нажмите F1 для её настроек).
STREAMLINE FOLDER (for DLSS; bin\x64 of NVIDIA's Streamline SDK) ||| ПАПКА STREAMLINE (для DLSS; bin\x64 из SDK Streamline от NVIDIA)
Series S (faster) ||| Series S (быстрее)
Starts Foxhound.exe. Its settings (resolution, DLSS, folders ...) are in its own window. ||| Запускает Foxhound.exe. Его настройки (разрешение, DLSS, папки...) находятся в его собственном окне.
TEXTURE LOADING ||| ЗАГРУЗКА ТЕКСТУР
TEXTURE QUALITY (lower uses less video memory) ||| КАЧЕСТВО ТЕКСТУР (низкие значения используют меньше видеопамяти)
Ultra Performance ||| Ультрапроизводительность
VRAM LIMIT (GB, or auto) ||| ЛИМИТ VRAM (ГБ или авто)
WATER (value from launcher.ini) ||| ВОДА (значение из launcher.ini)
Written as it is. Use the value your launcher.ini already has. ||| Записывается как есть. Используйте значение, которое уже есть в launcher.ini.
Americas Launcher crashed ||| Americas Launcher аварийно завершил работу
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. ||| Включите «Мышь и клавиатура» и сохраните. В игре нажмите F1 > Управление (мышь и клавиатура), чтобы изменить клавиши.
Could not save: ||| Не удалось сохранить:
Downloading FoxHound... ||| Скачивание FoxHound...
Game exe (game_scarlett_master.exe) ||| EXE игры (game_scarlett_master.exe)
Run Foxhound.exe once first: the settings file is created then. ||| Сначала запустите Foxhound.exe один раз: тогда создаётся файл настроек.
Saved. FoxHound uses them the next time it starts. ||| Сохранено. FoxHound применит их при следующем запуске.
Streamline folder (bin\x64) ||| Папка Streamline (bin\x64)
Unpacking... ||| Распаковка...
The mods folder could not be created: ||| Не удалось создать папку модов:
Could not check: ||| Не удалось проверить:
Custom Runner ||| Пользовательский runner
Auto Update failed: ||| Автообновление не удалось:
Could not check for updates: ||| Не удалось проверить обновления:
Failed to load: ||| Не удалось загрузить:
Install failed:  ||| Установка не удалась: 
Loaded from ||| Загружено из
Update failed: ||| Обновление не удалось:
Custom Runner 1 ||| Пользовательский runner 1
Custom Runner 2 ||| Пользовательский runner 2
Custom Runner 3 ||| Пользовательский runner 3
Prebuilt: Install last or Install old downloads leila.exe. Nothing is built. ||| Готовый файл: «Установить последнюю» или «Установить старую» скачивает leila.exe. Ничего не собирается.
Could not load the FoxHound releases: {0} ||| Не удалось загрузить релизы FoxHound: {0}
(experimental) ||| (экспериментальная)
(installed) ||| (установлена)
No releases with a foxhound zip were found. ||| Релизы с архивом foxhound не найдены.
Choose a FoxHound release to download: ||| Выберите релиз FoxHound для скачивания:
Install last downloads the newest stable FoxHound. Install old lets you pick any release, experimental ones included. ||| «Установить последнюю» скачивает новейший стабильный FoxHound. «Установить старую» позволяет выбрать любой релиз, включая экспериментальные.
Downloads the newest stable foxhound-windows-x64.zip. Experimental releases are not used. ||| Скачивает новейший стабильный foxhound-windows-x64.zip. Экспериментальные релизы не используются.
Pick any FoxHound release, including experimental ones. ||| Выбрать любой релиз FoxHound, включая экспериментальные.
Darner Save ||| Сохранения Darner
VIctory Based Runners Save ||| Сохранения раннеров на базе VIctory
Darner Mods ||| Моды Darner
VIctory Based Runners Mods ||| Моды раннеров на базе VIctory
Works with the Victory based runners. ||| Работает с раннерами на базе Victory.
No save folder yet. Run a Victory-based runner once; the folder is created automatically. ||| Папки сохранений пока нет. Запустите раннер на базе Victory один раз; папка создастся автоматически.
Found automatically: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Находится автоматически: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. Title ID у каждого компьютера свой, поэтому лаунчер находит его сам. Папку здесь нельзя изменить.
%LOCALAPPDATA%\victory\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\victory\mods. Лаунчер создаёт её, если её нет. Папку здесь нельзя изменить.
# a problem in the question before a start: its title and what it says, each translated on its own
• {0}: {1} ||| • {0}: {1}
# Proton manager, Intel preset, notifications, and the slower-build warning
Manage Proton ||| Управление Proton
Download a GE-Proton release, or delete one that is on this PC. ||| Скачивает выпуск GE-Proton или удаляет тот, что есть на этом ПК.
INTEL GRAPHICS ||| ГРАФИКА INTEL
Intel preset: Mesa's shader cache gets its own folder and 10 GB instead of 1 GB, and on a PC with a second graphics card the game runs on the Intel one. ||| Набор настроек для Intel: кэш шейдеров Mesa получает свою папку и 10 ГБ вместо 1 ГБ, а на ПК со второй видеокартой игра запускается на видеокарте Intel.
No Intel graphics card was found on this PC: turned on, only the shader cache settings are set, and other drivers ignore them. ||| На этом ПК не найдена видеокарта Intel: при включении задаются только настройки кэша шейдеров, и другие драйверы их игнорируют.
This PC has an Intel graphics card and another one: turned on, the game runs on the Intel one. ||| На этом ПК есть видеокарта Intel и ещё одна: при включении игра запускается на видеокарте Intel.
This PC has an Intel graphics card: turned on, its shader cache gets more room. ||| На этом ПК есть видеокарта Intel: при включении её кэш шейдеров получает больше места.
NOTIFICATIONS ||| УВЕДОМЛЕНИЯ
Tell me when a port I follow on the Port Status page reaches another stage. ||| Сообщать, когда порт, за которым я слежу на странице Статус порта, достигает нового этапа.
Tell me when an installed runner has new commits. ||| Сообщать, когда у установленного раннера появляются новые коммиты.
notify-send is not installed, so no notification can be shown. Install it with your package manager, e.g. sudo dnf install libnotify ||| notify-send не установлен, поэтому уведомления показать нельзя. Установите его менеджером пакетов, например: sudo dnf install libnotify
The launcher looks every 30 minutes while it is open. Follow a port with the Follow button on its card on the Port Status page. ||| Лаунчер проверяет каждые 30 минут, пока он открыт. Следить за портом можно кнопкой Следить на его карточке на странице Статус порта.
★ Following ||| ★ Слежу
☆ Follow ||| ☆ Следить
Follow this build: a desktop notification says so when it reaches another stage. ||| Следить за этой сборкой: уведомление на рабочем столе сообщит, когда она достигнет нового этапа.
Loading the GE-Proton releases... ||| Загрузка списка выпусков GE-Proton...
ON THIS PC ||| НА ЭТОМ ПК
No Proton build was found. ||| Сборок Proton не найдено.
GE-PROTON RELEASES ||| ВЫПУСКИ GE-PROTON
Installed ||| Установлено
In use · {0} ||| Используется · {0}
{0} is installed. Choose it in the Proton list. ||| {0} установлен. Выберите его в списке Proton.
Could not install {0}: {1} ||| Не удалось установить {0}: {1}
Delete {0} from this PC? ||| Удалить {0} с этого ПК?
{0} was deleted. ||| {0} удалён.
Could not delete {0}: {1} ||| Не удалось удалить {0}: {1}
A download goes to {0}, where Steam and umu-run keep theirs. ||| Загрузка сохраняется в {0}, где Steam и umu-run хранят свои.
Could not load the GE-Proton releases: {0} ||| Не удалось загрузить список выпусков GE-Proton: {0}
Downloading {0}: {n1}% ||| Скачивание {0}: {1}%
Downloading {0}... ||| Скачивание {0}...
Checking {0}... ||| Проверка {0}...
Unpacking {0}... ||| Распаковка {0}...
{0} runs slower than {1}: {2}. ||| {0} работает медленнее, чем {1}: {2}.
average {0} fps, was {1} (-{n2}%); 1% low {3} fps, was {4} (-{n5}%) ||| в среднем {0} fps, было {1} (-{2}%); 1% низких {3} fps, было {4} (-{5}%)
average {0} fps, was {1} (-{n2}%) ||| в среднем {0} fps, было {1} (-{2}%)
1% low {0} fps, was {1} (-{n2}%) ||| 1% низких {0} fps, было {1} (-{2}%)
Measured by MangoHud over the sessions of each build. Other Game Settings or another place in the game change the frame rate too. ||| Измерено MangoHud по сессиям каждой сборки. Другие настройки игры или другое место в игре тоже меняют частоту кадров.
Go back to {0} ||| Вернуться к {0}
Puts the build that ran faster in the game folder as darner.exe. The slower build stays kept. ||| Кладёт сборку, которая работала быстрее, в папку игры как darner.exe. Более медленная сборка остаётся в списке.
Its Proton "{0}" is no longer on this PC. Install it in Settings > Linux > Manage Proton, or press Update on the profile. ||| Его Proton «{0}» больше нет на этом ПК. Установите его в Настройки > Linux > Управление Proton или нажмите Обновить на профиле.
# NVIDIA switches, the frame rate limit and the driver check
NVIDIA GRAPHICS ||| ГРАФИКА NVIDIA
Run on the NVIDIA card: on a PC with a second graphics card, the game and the shader preload run on the NVIDIA one. ||| Запускать на видеокарте NVIDIA: на ПК со второй видеокартой игра и предзагрузка шейдеров работают на видеокарте NVIDIA.
Smooth Motion: the driver adds a frame between every two frames of the game, for a smoother picture. RTX 40 series and newer. ||| Smooth Motion: драйвер добавляет кадр между каждыми двумя кадрами игры, чтобы картинка была плавнее. Серия RTX 40 и новее.
NVIDIA's driver does this itself (NVPRESENT_ENABLE_SMOOTH_MOTION). It can clash with an overlay such as MangoHud: turn one of them off if the picture breaks. ||| Драйвер NVIDIA делает это сам (NVPRESENT_ENABLE_SMOOTH_MOTION). Может конфликтовать с оверлеем, например MangoHud: отключите одно из двух, если картинка ломается.
The Intel preset is on and shows the game the Intel card only: turn it off to run the game on the NVIDIA card. ||| Набор настроек для Intel включён и показывает игре только видеокарту Intel: отключите его, чтобы запускать игру на видеокарте NVIDIA.
This PC has an NVIDIA graphics card and another one: with the first switch on, the game runs on the NVIDIA one. ||| На этом ПК есть видеокарта NVIDIA и ещё одна: с включённым первым переключателем игра запускается на видеокарте NVIDIA.
The NVIDIA card is the only graphics card of this PC: the game runs on it already, so the first switch changes nothing. ||| Видеокарта NVIDIA — единственная на этом ПК: игра уже работает на ней, поэтому первый переключатель ничего не меняет.
Frame rate limit: the game draws at most this many frames a second, which keeps frame times even: ||| Ограничение частоты кадров: игра рисует не больше этого числа кадров в секунду, что делает время кадра ровным:
A number from 10 to 1000. A limit a little under what the graphics card reaches gives the steadiest picture. ||| Число от 10 до 1000. Ограничение чуть ниже того, что выдаёт видеокарта, даёт самую ровную картинку.
NVIDIA driver ||| Драйвер NVIDIA
The driver was updated but its old kernel part is still loaded: the game finds no graphics card until the PC is restarted. ||| Драйвер был обновлён, но его старая часть в ядре всё ещё загружена: игра не найдёт видеокарту, пока ПК не будет перезагружен.
{0}, driver {1}. Drivers older than {2} can show frames out of order on Wayland: update the driver. ||| {0}, драйвер {1}. Драйверы старше {2} могут показывать кадры не по порядку в Wayland: обновите драйвер.
{0}, driver {1}. ||| {0}, драйвер {1}.
# NVIDIA and Performance cards, and the programs that hold the graphics memory
Switches for NVIDIA graphics cards. All are off until you turn them on, and each applies at the next start of the game. ||| Переключатели для видеокарт NVIDIA. Все выключены, пока вы их не включите, и каждый действует со следующего запуска игры.
Optional ways to a steadier picture, for any graphics card. All are off until you turn them on, and each applies at the next start of the game. ||| Необязательные способы получить более ровную картинку, для любой видеокарты. Все выключены, пока вы их не включите, и каждый действует со следующего запуска игры.
Newest DLSS: a runner that uses DLSS gets its newest version in place of the one it came with. A sharper picture; it can cost a little speed on older cards. ||| Новейший DLSS: раннер, который использует DLSS, получает его новейшую версию вместо той, с которой он поставлялся. Картинка чётче; на старых видеокартах может немного снизить скорость.
Variable refresh off: G-Sync is not used for the game. For X11 desktops: on Wayland the desktop decides. ||| Переменная частота обновления выключена: G-Sync для игры не используется. Для рабочих столов X11: в Wayland решает рабочий стол.
Performance cores only: on a processor with fast and slow cores, the game runs on the fast ones only, which can stop stutter. ||| Только производительные ядра: на процессоре с быстрыми и медленными ядрами игра работает только на быстрых, что может убрать рывки.
Low input delay: at most one finished frame waits to be shown, so the game answers sooner. It can cost a little speed. ||| Малая задержка ввода: показа ждёт не больше одного готового кадра, поэтому игра отвечает быстрее. Может немного снизить скорость.
Wine's Wayland driver: the game draws straight to a Wayland desktop, without XWayland. Experimental; not used inside gamescope. ||| Драйвер Wayland в Wine: игра рисует прямо на рабочий стол Wayland, без XWayland. Экспериментально; не используется внутри gamescope.
This processor has fast and slow cores: with Performance cores only on, the game runs on cores {0}. ||| У этого процессора есть быстрые и медленные ядра: с включённым «Только производительные ядра» игра работает на ядрах {0}.
This processor has one kind of core: Performance cores only changes nothing here. ||| У этого процессора ядра одного вида: «Только производительные ядра» здесь ничего не меняет.
No NVIDIA graphics card was found on this PC: the switches of this card do nothing here. ||| На этом ПК не найдена видеокарта NVIDIA: переключатели этой карточки здесь ничего не делают.
{0} of {1} GB already in use by other programs. Close programs that use the graphics card (browsers, video, other games) for a smoother game. The most is held by: {2}. ||| {0} из {1} ГБ уже занято другими программами. Закройте программы, использующие видеокарту (браузеры, видео, другие игры), чтобы игра шла плавнее. Больше всего занимают: {2}.
# lsfg-vk frame generation
Frame generation (lsfg-vk): shows this many frames for every frame the game draws, on any graphics card. Needs lsfg-vk and Lossless Scaling from Steam: ||| Генерация кадров (lsfg-vk): показывает столько кадров на каждый кадр, нарисованный игрой, на любой видеокарте. Нужны lsfg-vk и Lossless Scaling из Steam:
2, 3 or 4. With 2, one frame is added between every two of the game. ||| 2, 3 или 4. При 2 между каждыми двумя кадрами игры добавляется один кадр.
Lighter frame generation: a faster model with a slightly worse picture, for a graphics card that is already busy. ||| Облегчённая генерация кадров: более быстрая модель с чуть худшей картинкой, для видеокарты, которая и так загружена.
lsfg-vk is installed. It turns vertical sync on for the game, and an overlay such as MangoHud may show the wrong frame rate with it. ||| lsfg-vk установлен. Он включает вертикальную синхронизацию для игры, а оверлей вроде MangoHud может показывать с ним неверную частоту кадров.
lsfg-vk is not installed on this PC, so this switch does nothing yet. Get it from lsfg-vk.dev, and Lossless Scaling from Steam. ||| lsfg-vk не установлен на этом ПК, поэтому этот переключатель пока ничего не делает. Возьмите его на lsfg-vk.dev, а Lossless Scaling — в Steam.
# the lsfg-vk install button
Install lsfg-vk ||| Установить lsfg-vk
Remove lsfg-vk ||| Удалить lsfg-vk
Lossless Scaling on Steam ||| Lossless Scaling в Steam
Downloads the newest lsfg-vk release from builds.lsfg-vk.dev and unpacks it into ~/.local. Nothing needs sudo. ||| Скачивает новейший выпуск lsfg-vk с builds.lsfg-vk.dev и распаковывает его в ~/.local. sudo не нужен.
Opens the Steam page of Lossless Scaling, which lsfg-vk takes its frame generation from. ||| Открывает страницу Lossless Scaling в Steam, откуда lsfg-vk берёт генерацию кадров.
Remove the lsfg-vk files the launcher unpacked into ~/.local? ||| Удалить файлы lsfg-vk, которые лаунчер распаковал в ~/.local?
Download lsfg-vk from builds.lsfg-vk.dev and unpack it into ~/.local? ||| Скачать lsfg-vk с builds.lsfg-vk.dev и распаковать в ~/.local?
Its Vulkan layer is then loaded by every Vulkan program of yours, and stays idle until it is told to work. Nothing needs sudo, and the same button takes it away again. ||| Его слой Vulkan после этого загружают все ваши программы Vulkan, и он бездействует, пока ему не скажут работать. sudo не нужен, а та же кнопка убирает его обратно.
Looking for the newest lsfg-vk release... ||| Поиск новейшего выпуска lsfg-vk...
Could not install lsfg-vk: {0} ||| Не удалось установить lsfg-vk: {0}
Could not remove lsfg-vk: {0} ||| Не удалось удалить lsfg-vk: {0}
lsfg-vk is installed, but Lossless Scaling was not found in a Steam library. Frame generation is left out of the start until it is installed from Steam. ||| lsfg-vk установлен, но Lossless Scaling не найден ни в одной библиотеке Steam. Генерация кадров не используется при запуске, пока он не будет установлен из Steam.
# ---- CNF page, its community fix and game settings (from upstream)
GitHub ||| GitHub
Running... ||| Выполняется...
Recommended Runners for now ||| Рекомендуемые раннеры на данный момент
NVIDIA ||| NVIDIA
AMD ||| AMD
•  Darner ||| •  Darner
•  Foxhound ||| •  Foxhound
•  ReVIctory ||| •  ReVIctory
Mods Installer ||| Установщик модов
ViceX-Darner ||| ViceX-Darner
GitHub ||| GitHub
Check for updates ||| Проверить обновления
Delete ||| Удалить
Clear all mods ||| Удалить все моды
Darner Mods Folder ||| Папка модов Darner
VIctory Based Runners Mods Folder ||| Папка модов раннеров на основе VIctory
Not installed for any runner. ||| Не установлено ни для одного раннера.
Warning: the mods listed here are the responsibility of their authors. Check the GitHub page yourself and make sure you trust a mod before you install or update it. This launcher does not check them for safety. ||| Внимание: за моды, перечисленные здесь, отвечают их авторы. Проверьте страницу GitHub сами и убедитесь, что доверяете моду, прежде чем устанавливать или обновлять его. Этот лаунчер не проверяет их безопасность.
Working... ||| Выполняется...
Check manually added exe ||| Проверить добавленный вручную exe
Pick a darner.exe you put in place yourself. It counts as downloaded; its version is shown as unknown. ||| Выберите darner.exe, который вы разместили сами. Он считается загруженным; его версия показывается как неизвестная.
Delete everything about darner ||| Удалить всё, что связано с Darner
Deletes darner.exe and the darner folder in %LOCALAPPDATA% (settings, cache, NVIDIA files, saves). ||| Удаляет darner.exe и папку darner в %LOCALAPPDATA% (настройки, кэш, файлы NVIDIA, сохранения).
Stop the game before deleting darner. ||| Закройте игру перед удалением darner.
There is nothing to delete yet. Install the runner first. ||| Пока нечего удалять. Сначала установите раннер.
Wait until darner has finished. ||| Дождитесь завершения darner.
Choose the darner.exe you added yourself ||| Выберите darner.exe, который вы добавили сами
The file must be darner.exe. ||| Файл должен быть darner.exe.
Checking darner.exe against all releases... ||| Проверка darner.exe по всем выпускам...
darner.exe is set. Note: game_scarlett_master.exe was not found in that folder; darner must be in the game's folder. ||| darner.exe установлен. Внимание: game_scarlett_master.exe в этой папке не найден; darner должен находиться в папке игры.
NVIDIA REFLEX ||| NVIDIA REFLEX
On ||| Вкл.
On + Boost ||| Вкл. + Boost
UPSCALE ||| АПСКЕЙЛ
SERIES X INPUT (sets the DLSS mode) ||| ВХОД SERIES X (задаёт режим DLSS)
SERIES S INPUT (sets the DLSS mode) ||| ВХОД SERIES S (задаёт режим DLSS)
SERIES X OUTPUT ||| ВЫХОД SERIES X
SERIES S OUTPUT ||| ВЫХОД SERIES S
Off (no DLSS) ||| Выкл. (без DLSS)
Off (no DLSS): 1280x720 ||| Выкл. (без DLSS): 1280x720
DLAA: 1920x1080 (not supported on Series S) ||| DLAA: 1920x1080 (не поддерживается на Series S)
Quality: 1280x720 ||| Качество: 1280x720
Balanced: 1113x626 ||| Сбалансированный: 1113x626
Performance: 960x540 ||| Производительность: 960x540
Ultra Performance: 640x360 ||| Ультра производительность: 640x360
1920x1080 (the game's) ||| 1920x1080 (как в игре)
2560x1440 (experimental) ||| 2560x1440 (экспериментально)
3840x2160 (experimental, 8 GB cards may run out of memory) ||| 3840x2160 (экспериментально, карты на 8 ГБ могут не хватить памяти)
Needs DLSS on, or FSR 4 as the frame generation type. ||| Нужен включённый DLSS или FSR 4 как тип генерации кадров.
Get NVIDIA DLSS files ||| Получить файлы NVIDIA DLSS
Get AMD FSR files ||| Получить файлы AMD FSR
Open darner-settings.txt ||| Открыть darner-settings.txt
Preloads the shaders once, for this start only, then launches the game. ||| Однократно предзагружает шейдеры только для этого запуска, затем запускает игру.
Downloads: each button opens a window that runs the Darner command (darner get-dlss, or darner get-fsr) and stays open until you close it. ||| Загрузка: каждая кнопка открывает окно, которое запускает команду Darner (darner get-dlss или darner get-fsr) и остаётся открытым, пока вы его не закроете.
Pipeline / shared cache for Darner ||| Конвейер / общий кэш для Darner
Storage & Cache ||| Хранилище и кэш
Auto Save ||| Автосохранение
Re-Save ||| Восстановить сохранение
Darner Save folder ||| Папка сохранений Darner
VIctory Based Runners Save folder ||| Папка сохранений раннеров на основе VIctory
Saves from the saves folder of the GitHub repository. Install puts the chosen save into Darner, the Victory based runners, or both. ||| Сохранения из папки saves репозитория GitHub. «Установить» помещает выбранное сохранение в Darner, в раннеры на основе VIctory или в оба.
Controls and display ||| Управление и экран
Performance (advanced) ||| Производительность (дополнительно)
FPS and stats position ||| Положение FPS и статистики
Which corner the frame-rate line and the stats panel sit in. Pick one where they do not cover the game's own display, such as health (top left) or cash and ammo (top right). ||| Угол, в котором находятся строка FPS и панель статистики. Выберите тот, который не перекрывает индикаторы игры, например здоровье (слева вверху) или деньги и патроны (справа вверху).
Top left ||| Слева вверху
Top right ||| Справа вверху
Bottom left ||| Слева внизу
Bottom right ||| Справа внизу
Stats panel transparency ||| Прозрачность панели статистики
How see-through the stats panel is. ||| Насколько прозрачна панель статистики.
HDR (turn on Windows HDR first) ||| HDR (сначала включите HDR в Windows)
On: The game renders HDR for your screen's brightness. Off: SDR, as before. ||| Вкл.: игра выводит HDR с учётом яркости экрана. Выкл.: SDR, как раньше.
Map key speed ||| Скорость клавиш на карте
How far the keys push the stick in the map and menus, so WASD moves the selection slower. 1 is full speed, as the game has it. On foot keys are not changed. ||| Насколько клавиши отклоняют стик на карте и в меню, поэтому WASD перемещает выбор медленнее. 1 — полная скорость, как в игре. Клавиши при ходьбе не меняются.
0.5 (default) ||| 0,5 (по умолчанию)
1 (full) ||| 1 (полная)
Skip intro videos ||| Пропускать вступительные видео
On: Skips the logos and intro videos at the start. Videos during play still play. ||| Вкл.: пропускает логотипы и вступительные видео в начале. Видео во время игры по-прежнему воспроизводятся.
Sharpen amount ||| Степень резкости
Sharpens the picture DLSS makes, before the interface is drawn. Higher is sharper. Only with DLSS on. ||| Повышает резкость изображения DLSS до отрисовки интерфейса. Чем выше, тем резче. Только при включённом DLSS.
Sharpener ||| Фильтр резкости
NIS follows edges. CAS sharpens fine texture too. CAS only works on a picture of 8-bit colour; else NIS. ||| NIS следует за контурами. CAS также повышает резкость мелких текстур. CAS работает только с 8-битным цветом изображения; иначе NIS.
Texture LOD bias ||| Смещение LOD текстур
A texture level-of-detail bias added to the samplers the game makes. OFF is the game's own. ||| Смещение уровня детализации текстур, добавляемое к сэмплерам игры. OFF — значение самой игры.
AUTO (DLSS) ||| АВТО (DLSS)
AUTO SOFT ||| АВТО МЯГКО
Card reads game memory ||| Карта читает память игры
On: The card reads parts of the game memory where they are, not a copy. Less PC memory. May be slower or not work with every card. Off: copies, as before. ||| Вкл.: карта читает части памяти игры на месте, без копий. Меньше памяти ПК. Может работать медленнее или не работать с некоторыми картами. Выкл.: копии, как раньше.
Off (copies) ||| Выкл. (копии)
Part ||| Частично
Part and buffers ||| Частично и буферы
World Smith Trainer VI ||| World Smith Trainer VI
Install worldsmith.dll into: ||| Установить worldsmith.dll в:
Choose at least one runner. ||| Выберите хотя бы один раннер.
WARNING: This warning applies to ALL mods in this list. The mods are the responsibility of their authors. Check each mod's GitHub page yourself and make sure you trust it before you install it. ||| ВНИМАНИЕ: это предупреждение относится ко ВСЕМ модам в этом списке. За моды отвечают их авторы. Сами проверьте страницу GitHub каждого мода и убедитесь, что доверяете ему, прежде чем устанавливать.
1. Get ReVIctory ||| 1. Получить ReVIctory
Launch ReVIctory ||| Запустить ReVIctory
Running... ||| Выполняется...
Choose a ReVIctory release to download: ||| Выберите версию ReVIctory для загрузки:
Install downloads victory.exe into your Game Folder (set in Settings). Launch Game starts it; Stop Game ends it. ||| Install загружает victory.exe в папку игры (в Настройках). Запустить игру запускает его; Остановить игру останавливает.
Set the Game Folder in Settings first. victory.exe is downloaded into it. ||| Сначала укажите папку игры в Настройках. victory.exe будет загружен туда.
Delete victory.exe in folder ||| Удалить victory.exe в папке
Delete everything about ReVIctory ||| Удалить всё о ReVIctory
ASPECT RATIO (Series X 1440p picture) ||| СООТНОШЕНИЕ СТОРОН (картинка 1440p Series X)
1.5. Get Community Fix ||| 1.5. Получить community fix
3. Game settings ||| 3. Настройки игры
A community patch/fix for larp.exe, but it is not required. When you update the runner normally, you need to apply this patch again. ||| Патч/фикс сообщества для larp.exe, но он не обязателен. Когда вы обновляете runner обычным способом, этот патч нужно применить снова.
(Patch applied) ||| (Патч применён)
(Not applied, but not required) ||| (Не применён, но не обязателен)
Install V ||| Установить V
Delete Community fix ||| Удалить community fix
Change game folder ||| Изменить папку игры
Change folder ||| Изменить папку
Pick the game folder. It is also the Game Folder in Settings, and game-dir.txt is rewritten with it. ||| Выберите папку игры. Она же Game Folder в настройках, и game-dir.txt будет перезаписан этим путём.
Choose the game folder ||| Выберите папку игры
Choose a fix release (newest first): ||| Выберите релиз фикса (сначала новые):
Choose a CNF release to download: ||| Выберите релиз CNF для загрузки:
Download the normal runner first: 1. Get the runner. ||| Сначала скачайте обычный runner: 1. Получить runner.
Not applied yet. Click Install V. ||| Ещё не применён. Нажмите «Установить V».
Puts back the normal larp.exe (larp-original.exe). Works only while the fix is applied. ||| Возвращает обычный larp.exe (larp-original.exe). Работает, только пока фикс применён.
Pipeline / shared cache for CNF ||| Pipeline / общий кэш для CNF
Mods for CNF may not work yet. This has not been tested. ||| Моды для CNF могут пока не работать. Это не проверено.
%LOCALAPPDATA%\CNF-Larp\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\CNF-Larp\mods. Лаунчер создаст папку, если её нет. Папку здесь изменить нельзя.
Found automatically: %LOCALAPPDATA%\CNF-Larp\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Находится автоматически: %LOCALAPPDATA%\CNF-Larp\data\<TITLE_ID>\saves. ID игры у каждого компьютера свой, поэтому лаунчер находит папку сам. Папку здесь изменить нельзя.
Not found yet. Start CNF once so its data\TITLE_ID\saves folder is created, then press Refresh. ||| Пока не найдено. Запустите CNF один раз, чтобы создалась папка data\TITLE_ID\saves, затем нажмите Refresh.
Not found yet. Start CNF once, so its data\TITLE_ID folder is made, then open this page again. ||| Пока не найдено. Запустите CNF один раз, чтобы создалась папка data\TITLE_ID, затем снова откройте эту страницу.
Play Series S ||| Играть Series S
Play Series X ||| Играть Series X
Wait until CNF has finished. ||| Дождитесь окончания CNF.
Set the Game Folder in Settings first. game-dir.txt is written with it. ||| Сначала задайте Game Folder в настройках. Через него будет записан game-dir.txt.
Install downloads larp.zip, extracts it and writes game-dir.txt with your Game Folder. Play runs series-s.cmd or series-x.cmd. ||| Install скачивает larp.zip, распаковывает его и записывает game-dir.txt с вашей Game Folder. Play запускает series-s.cmd или series-x.cmd.
Downloads the newest larp.zip. ||| Скачивает новейший larp.zip.
Could not load the CNF releases: {0} ||| Не удалось загрузить релизы CNF: {0}
Could not load the fix releases: {0} ||| Не удалось загрузить релизы фикса: {0}
Could not read the CNF release page: {0} ||| Не удалось прочитать страницу релизов CNF: {0}
Could not read the fix releases: {0} ||| Не удалось прочитать релизы фикса: {0}
Failed to delete the CNF cache: {0} ||| Не удалось удалить кэш CNF: {0}
Not written: {0} ||| Не записано: {0}
Install failed (is the game still running?): {0} ||| Ошибка установки (игра ещё запущена?): {0}
Delete failed (is the game still running?): {0} ||| Ошибка удаления (игра ещё запущена?): {0}
Downloading larp.zip... ||| Скачивается larp.zip...
No Windows fix was found in the releases. ||| В релизах не найдено фикса для Windows.
No releases with a larp.zip were found. ||| Не найдено релизов с larp.zip.
Pick any release. ||| Выберите любой релиз.
CNF Mods Folder ||| Папка модов CNF
CNF Save folder ||| Папка сохранений CNF
The options of the game's F10 menu. Each change is written to settings.ini. ||| Параметры меню F10 игры. Каждое изменение записывается в settings.ini.
F9 shows the performance panel (frame rate and time, memory); F10 the settings menu: the upscaler (DLSS or FSR) with its mode and sharpening, frame generation (by DLSS or FSR) and Reflex, kept for the next launch. ||| F9 показывает панель производительности (частота кадров и время, память); F10 — меню настроек: апскейлер (DLSS или FSR) с его режимом и резкостью, генерация кадров (через DLSS или FSR) и Reflex, сохраняются до следующего запуска.
Install from a zip file ||| Установить из zip-файла
Original CNF ||| Оригинальный CNF
original CNF build ||| оригинальная сборка CNF
Larpcity (Community) ||| Larpcity (Community)
Community CNF-Larp ||| CNF-Larp от сообщества
Check manually added CNF ||| Проверить вручную добавленный CNF
Move CNF folder ||| Переместить папку CNF
Set default folder ||| Установить папку по умолчанию
Pick a CNF-Larp folder you put in place yourself. Updates, the shared cache and the saves then use that folder. ||| Выберите папку CNF-Larp, которую вы разместили сами. Обновления, общий кэш и сохранения будут использовать эту папку.
Move the whole CNF-Larp folder to another place. Updates, the shared cache and the saves then use the new place. ||| Переместить всю папку CNF-Larp в другое место. Обновления, общий кэш и сохранения будут использовать новое место.
Use the standard CNF-Larp folder in your AppData again. Files are not moved. ||| Снова использовать стандартную папку CNF-Larp в AppData. Файлы не перемещаются.
Original CNF save folder ||| Папка сохранений оригинального CNF
Larpcity (Community) save folder ||| Папка сохранений CNF-Larp от сообщества
Original CNF Mods Folder ||| Папка модов Original CNF
Larpcity (Community) Mods Folder ||| Папка модов Larpcity (Community)
Could not connect to git.gtahub.st. The site may be blocked on your network or temporarily unavailable. Check your internet connection (or try a different network), then try again. ||| Не удалось подключиться к git.gtahub.st. Сайт может быть заблокирован в вашей сети или временно недоступен. Проверьте интернет-соединение (или попробуйте другую сеть) и повторите попытку.
This folder does not look like CNF-Larp. Pick the folder that contains bin\larp.exe, series-s.cmd or series-x.cmd. ||| Эта папка не похожа на CNF-Larp. Выберите папку, в которой есть bin\larp.exe, series-s.cmd или series-x.cmd.
CNF is not installed here, so there is nothing to move. ||| CNF здесь не установлен, поэтому перемещать нечего.
The CNF-Larp folder will be moved to a new place. Moving it can break system settings that point to the old folder, for example shortcuts or links. Continue carefully? ||| Папка CNF-Larp будет перемещена в новое место. Это может сломать системные настройки, которые ссылаются на старую папку, например ярлыки или ссылки. Продолжайте осторожно.
Pick a place outside the CNF-Larp folder. ||| Выберите место вне папки CNF-Larp.
A folder named CNF-Larp already exists in {0}. Pick another place. ||| Папка CNF-Larp уже существует в {0}. Выберите другое место.
Preparing the move... ||| Подготовка перемещения...
Moving CNF-Larp: {0}% ({1} of {2}) ||| Перемещение CNF-Larp: {0}% ({1} из {2})
Could not move CNF-Larp: {0} ||| Не удалось переместить CNF-Larp: {0}
CNF-Larp was moved to: {0} ||| CNF-Larp перемещена в: {0}
Choose the CNF-Larp folder ||| Выберите папку CNF-Larp
Choose where to move CNF-Larp ||| Выберите, куда переместить CNF-Larp
Pick a runner. Its install, Play, game settings and log show under the cards. ||| Выберите раннер. Его установка, «Играть», настройки игры и журнал появятся под карточками.
Downloads the newest release. ||| Скачивает самый новый релиз.
Pick a zip of the runner that is on this PC already. ||| Выберите zip раннера, который уже есть на этом ПК.
Found automatically: %LOCALAPPDATA%\CNF-Larp-Community\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Находится автоматически: %LOCALAPPDATA%\CNF-Larp-Community\data\<TITLE_ID>\saves. ID игры на каждом компьютере свой, поэтому лаунчер ищет его за вас. Папку здесь изменить нельзя.
%LOCALAPPDATA%\CNF-Larp-Community\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\CNF-Larp-Community\mods. Лаунчер создаёт её, если её нет. Папку здесь изменить нельзя.
Folder: ||| Папка:
Install downloads a FULL build from git.larpcity.xyz/larpcity/larp, extracts it and writes game-dir.txt with your Game Folder. Play runs series-s.cmd or series-x.cmd. ||| «Установить» скачивает сборку FULL с git.larpcity.xyz/larpcity/larp, распаковывает её и записывает game-dir.txt с папкой игры. «Играть» запускает series-s.cmd или series-x.cmd.
Could not connect to github.com. Check your internet connection, then try again. ||| Не удалось подключиться к github.com. Проверьте подключение к интернету и попробуйте ещё раз.
The download of the original CNF cannot be reached. Larpcity (Community) is the same runner, kept up by the community on GitHub. ||| Загрузка оригинального CNF недоступна. Larpcity (Community) — тот же раннер, который поддерживает сообщество на GitHub.
Install Larpcity (Community) instead? ||| Установить вместо него Larpcity (Community)?
Installed (manual install). ||| Установлено (вручную).
New commits: ||| Новые коммиты:
Update available: {0} ||| Доступно обновление: {0}
Tell me when an installed runner has new commits or a new release. Runners with an update get an Update badge in the sidebar either way. ||| Сообщать, когда у установленного раннера появились новые коммиты или новый релиз. Раннеры с обновлением в любом случае получают значок «Обновить» на боковой панели.
# ---- ported from upstream v2.5.0: Auto Save, Export/Import, MFG Unlocker, Pre-launch tips, Discord RPC
Discord RPC: OFF ||| Discord RPC: ВЫКЛ
Discord RPC: ON ||| Discord RPC: ВКЛ
Show Pre-launch Tips: ON ||| Показывать советы перед запуском: ВКЛ
Show Pre-launch Tips: OFF ||| Показывать советы перед запуском: ВЫКЛ
Don't show this again ||| Больше не показывать
Darner Mods Folder ||| Папка модов Darner
VIctory Based Runners Mods Folder ||| Папка модов раннеров на основе VIctory
Not installed for any runner. ||| Не установлено ни для одного раннера.
Auto Save ||| Автосохранение
Re-Save ||| Восстановить сохранение
Darner Save folder ||| Папка сохранений Darner
VIctory Based Runners Save folder ||| Папка сохранений раннеров на основе VIctory
Choose at least one runner. ||| Выберите хотя бы один раннер.
This backup stays the same from now on, however often you install. To bring your current save back, press Re-Save. ||| Эта резервная копия теперь не меняется, сколько бы раз вы ни устанавливали. Чтобы вернуть текущее сохранение, нажмите Re-Save.
VIctory Based Runners ||| Раннеры на основе VIctory
Installed for: {0} ||| Установлено для: {0}
Latest version: {0} ||| Последняя версия: {0}
Up to date ({0}). ||| Актуально ({0}).
Launch options could not be opened ({0}). Changes will not be saved until the launcher is restarted. ||| Не удалось открыть параметры запуска ({0}). Изменения не будут сохранены, пока лаунчер не будет перезапущен.
Launch options could not be read ({0}). Changes will not be saved until the launcher is restarted. ||| Не удалось прочитать параметры запуска ({0}). Изменения не будут сохранены, пока лаунчер не будет перезапущен.
Launch options could not be read ({0}). The file was kept as {1}. ||| Не удалось прочитать параметры запуска ({0}). Файл сохранён как {1}.
The launch options file was damaged; it was kept as {0} and rewritten. ||| Файл параметров запуска был повреждён; он сохранён как {0} и записан заново.
Unknown error ||| Неизвестная ошибка
2x ||| 2x
3x ||| 3x
4x ||| 4x
5x ||| 5x
1920x1080 (DLAA) ||| 1920x1080 (DLAA)
Memory ||| Память
Tools ||| Инструменты
Keyboard ||| Клавиатура
Gamepad ||| Геймпад
DualSense (native) ||| DualSense (нативный)
Left out ||| Отключено
Run (slower, smears) ||| Выполнять (медленнее, размытие)
Every frame ||| Каждый кадр
Every 4 frames ||| Каждые 4 кадра
0% (off) ||| 0% (выкл.)
10% ||| 10%
20% ||| 20%
30% ||| 30%
40% ||| 40%
50% ||| 50%
60% ||| 60%
70% ||| 70%
80% ||| 80%
90% ||| 90%
100% (max) ||| 100% (макс.)
1 (off) ||| 1 (выкл.)
0 (off) ||| 0 (выкл.)
Saved in {0}. FoxHound reads them when it starts. Keys this page does not show are kept as they are. ||| Сохранено в {0}. FoxHound читает их при запуске. Ключи, которых нет на этой странице, остаются без изменений.
No FoxHound settings yet. Run Foxhound.exe once and choose its game folder; then these settings appear here. ||| Настроек FoxHound пока нет. Запустите Foxhound.exe один раз и выберите папку игры; тогда настройки появятся здесь.
GPU: AMD ||| GPU: AMD
GPU: Nvidia ||| GPU: Nvidia
GitHub ↗ ||| GitHub ↗
•  CNF ||| •  CNF
Your current save was kept in a backup folder called saves.old, next to the saves folder, for: {0}. ||| Ваше текущее сохранение сохранено в резервной папке saves.old рядом с папкой сохранений, для: {0}.
This backup stays the same from now on, however often you install. To bring your current save back, press Re-Save. ||| Эта резервная копия теперь не меняется, сколько бы раз вы ни устанавливали. Чтобы вернуть текущее сохранение, нажмите Re-Save.
VIctory Based Runners ||| Раннеры на основе VIctory
There is no victory.exe to delete yet. Install the runner first. ||| Файла victory.exe для удаления пока нет. Сначала установите раннер.
{0} is not in the CNF folder. Install CNF again. ||| {0} нет в папке CNF. Установите CNF снова.
Delete everything in the mods folder of {0}? ||| Удалить всё из папки модов {0}?
Some files could not be deleted: ||| Некоторые файлы не удалось удалить:
Frame-rate cap ||| Ограничение частоты кадров
Upscaler ||| Апскейлер
Upscaler mode ||| Режим апскейлера
Upscaler sharpening ||| Резкость апскейлера
Frame generator ||| Генератор кадров
Texture detail ||| Детализация текстур
Render scale (title's) ||| Масштаб рендеринга (игры)
Temporal anti-aliasing ||| Временное сглаживание
Motion blur ||| Размытие в движении
Motion blur limit ||| Предел размытия в движении
Motion blur scale ||| Масштаб размытия в движении
Gamma ||| Гамма
Sync interval ||| Интервал синхронизации
Desired frame rate ||| Желаемая частота кадров
Sun shadow quality ||| Качество теней от солнца
Global illumination quality ||| Качество глобального освещения
Graphics quality preset ||| Пресет качества графики
Lighting quality ||| Качество освещения
Local shadow quality ||| Качество локальных теней
Mirror quality ||| Качество зеркал
Particle quality ||| Качество частиц
Reflection quality ||| Качество отражений
Subsurface scattering ||| Подповерхностное рассеивание
Tessellation ||| Тесселяция
Texture quality ||| Качество текстур
Volumetrics quality ||| Качество объёмных эффектов
Water quality ||| Качество воды
Asynchronous compute ||| Асинхронные вычисления
Light through thin surfaces ||| Свет сквозь тонкие поверхности
Ray-tracing structure quality ||| Качество структур трассировки лучей
Damage models ||| Модели повреждений
Decal quality ||| Качество декалей
Decoration texture shift ||| Сдвиг текстур декораций
Deep surface quality ||| Качество глубоких поверхностей
Sun screen-space shadows ||| Экранные тени от солнца
Fur display quality ||| Качество отображения шерсти
Grass detail distance ||| Дистанция детализации травы
Hair memory budget ||| Бюджет памяти волос
Hair simulation quality ||| Качество симуляции волос
Object detail distance ||| Дистанция детализации объектов
Texture distance, all ||| Дистанция текстур, все
Texture distance, high mat ||| Дистанция текстур, высокие материалы
Texture distance, medium mat ||| Дистанция текстур, средние материалы
Texture distance, low mat ||| Дистанция текстур, низкие материалы
Texture distance, buildings ||| Дистанция текстур, здания
Texture distance, objects ||| Дистанция текстур, объекты
Texture distance, HD models ||| Дистанция текстур, модели HD
Texture distance, lone HD ||| Дистанция текстур, одиночные HD
Texture distance, distant ||| Дистанция текстур, дальние
Texture distance, far 1 ||| Дистанция текстур, дальние 1
Texture distance, far 2 ||| Дистанция текстур, дальние 2
Texture distance, far 3 ||| Дистанция текстур, дальние 3
Texture distance, far 4 ||| Дистанция текстур, дальние 4
Small object cull size ||| Размер отсечения мелких объектов
Texture upgrades a frame ||| Улучшений текстур за кадр
Texture streaming quality ||| Качество потоковой загрузки текстур
Lens flare resolution shift ||| Сдвиг разрешения бликов
People texture limit ||| Лимит текстур людей
People props texture limit ||| Лимит текстур предметов людей
Parallax occlusion quality ||| Качество параллакс-окклюзии
Ray-traced sun shadows ||| Тени от солнца с трассировкой
Ray-traced local shadows ||| Локальные тени с трассировкой
Ray-traced distant lights ||| Дальние источники света с трассировкой
Ray-traced moving shadows ||| Движущиеся тени с трассировкой
See-through shadow quality ||| Качество теней полупрозрачных поверхностей
Tinted see-through shadows ||| Тонированные тени полупрозрачных поверхностей
Grass shadows ||| Тени травы
Long shadows ||| Длинные тени
Particle shadows ||| Тени частиц
Soft shadows ||| Мягкие тени
Sharpening strength (adv.) ||| Сила резкости (расш.)
Screen-space samples ||| Выборки экранного пространства
Transfer queues ||| Очереди передачи
Tree quality ||| Качество деревьев
Tree tessellation ||| Тесселяция деревьев
Imposter quality ||| Качество имитаций
Vehicle detail bias ||| Смещение детализации транспорта
Vehicle texture limit ||| Лимит текстур транспорта
High-detail vehicles ||| Транспорт высокой детализации
Volumetric lighting quality ||| Качество объёмного освещения
Volumetric full resolution ||| Объёмные эффекты в полном разрешении
Water lighting quality ||| Качество освещения воды
Water reflection width ||| Ширина отражения воды
Water reflection height ||| Высота отражения воды
Water screen-space reflection ||| Экранные отражения воды
Water simulation quality ||| Качество симуляции воды
Water wave simulation ||| Симуляция волн воды
Water tessellation ||| Тесселяция воды
Weapon texture limit ||| Лимит текстур оружия
Height-map shadow quality ||| Качество теней карты высот
Map multisampling ||| Мультисэмплинг карты
Variable-rate shading ||| Шейдинг с переменной частотой
Time-of-day quality ||| Качество смены времени суток
Texture level bias ||| Смещение уровня текстур
Output size the title renders at: its window, its back buffers and the targets sized from the output (the render size is a part of it). Takes effect at the next start (the title makes its window and back buffers at this size once, at start). ||| Размер вывода, в котором игра рендерит: её окно, задние буферы и цели по размеру вывода (размер рендеринга — его часть). Действует при следующем запуске (игра один раз создаёт окно и задние буферы этого размера при старте).
Frames a second the title aims for: the frame interval it asks for and the least step of its game clock. Takes effect at once. ||| Кадров в секунду, к которым стремится игра: интервал кадров, который она запрашивает, и минимальный шаг её игрового таймера. Действует сразу.
What upscales the picture: NVIDIA DLSS, or AMD FSR (FSR 4 on the AMD cards that have it, else FSR 3.1), in place of the title's own, which renders at two thirds of the output size (off). Takes effect at once: the title makes its renderer's resources again. ||| Что масштабирует изображение: NVIDIA DLSS или AMD FSR (FSR 4 на картах AMD, которые его поддерживают, иначе FSR 3.1) вместо собственного апскейлера игры, который рендерит в две трети размера вывода (выкл.). Действует сразу: игра заново создаёт свои ресурсы рендеринга.
Render size while DLSS or FSR upscales, each side as a part of the output's: quality 0.667, balanced 0.58, performance 0.5, ultra performance 0.333, to the nearest multiple of 16 pixels. Takes effect at once: the title makes its renderer's resources again. ||| Размер рендеринга при апскейле DLSS или FSR, каждая сторона как часть вывода: качество 0,667, сбалансированный 0,58, производительность 0,5, ультра-производительность 0,333, до ближайшего кратного 16 пикселям. Действует сразу: игра заново создаёт ресурсы рендеринга.
Sharpening of the upscaled picture: FSR's own under FSR, NVIDIA Image Scaling's under DLSS, none with the title's own upscaler. The title's own sharpening never runs with an upscaler. Takes effect at once. ||| Резкость увеличенного изображения: собственная FSR при FSR, NVIDIA Image Scaling при DLSS, отсутствует при собственном апскейлере игры. Собственная резкость игры с апскейлером не работает. Действует сразу.
Pictures generated between the title's frames: one, two or three to each (2x to 4x; FSR makes one). Needs DLSS or FSR upscaling. Takes effect at once. ||| Кадры, генерируемые между кадрами игры: один, два или три на каждый (2x–4x; FSR делает один). Требует апскейла DLSS или FSR. Действует сразу.
What generates the pictures between the title's frames: NVIDIA DLSS frame generation, or AMD FSR's. Either works with either upscaler. Takes effect at once. ||| Что генерирует кадры между кадрами игры: генерация кадров NVIDIA DLSS или AMD FSR. Любая работает с любым апскейлером. Действует сразу.
The driver starts each frame's game tick as late as the card can take the frame, so what the pad does shows sooner. Boost also holds the card at its highest clock. NVIDIA cards. Takes effect at once. ||| Драйвер запускает игровой такт каждого кадра как можно позже, на которое способна карта, поэтому действия геймпада отображаются раньше. Boost также удерживает карту на максимальной частоте. Карты NVIDIA. Действует сразу.
Streamed textures one or two levels coarser than the title asks for, at every distance: each level down takes about three quarters off the nearest textures' memory on the card. For a card whose memory fills (the VRAM row of the panel, F9). Takes effect at once. ||| Потоковые текстуры на один или два уровня грубее, чем запрашивает игра, на любом расстоянии: каждый уровень ниже убирает около трёх четвертей памяти ближайших текстур на карте. Для карты, память которой заполняется (строка VRAM в панели, F9). Действует сразу.
The title's temporal anti-aliasing: 0 turns it off, above 0 on (1 is the title's default). Takes effect at once: the title makes its renderer's resources again. ||| Временное сглаживание игры: 0 выключает, выше 0 включает (1 — значение игры по умолчанию). Действует сразу: игра заново создаёт ресурсы рендеринга.
Longest blur, the limit of the motion blur's length (the title's default is 16). Takes effect at once. ||| Максимальное размытие, предел длины размытия в движении (значение игры по умолчанию — 16). Действует сразу.
Strength of the motion blur, a factor on its length (the title's default is 1). Takes effect at once. ||| Сила размытия в движении, коэффициент его длины (значение игры по умолчанию — 1). Действует сразу.
Display refreshes a frame; it sets the frame rate only while the frame-rate cap is 0. Takes effect at once: the title makes its renderer's resources again. ||| Частота обновления экрана задаёт кадр; она определяет частоту кадров, только когда ограничение кадров равно 0. Действует сразу: игра заново создаёт ресурсы рендеринга.
Quality of the sun's shadows. Takes effect at once: the title makes its renderer's resources again. ||| Качество теней от солнца. Действует сразу: игра заново создаёт ресурсы рендеринга.
Quality of the global illumination. Takes effect at once: the title makes its renderer's resources again. ||| Качество глобального освещения. Действует сразу: игра заново создаёт ресурсы рендеринга.
The title's graphics preset number; no reader of it was found. Takes effect at once. ||| Номер графического пресета игры; читатель его не найден. Действует сразу.
Quality of the lighting. Takes effect at once. ||| Качество освещения. Действует сразу.
Quality of mirror reflections. Takes effect at once: the title makes its renderer's resources again. ||| Качество зеркальных отражений. Действует сразу: игра заново создаёт ресурсы рендеринга.
Quality of particles. Takes effect at once. ||| Качество частиц. Действует сразу.
Quality of reflections. Takes effect at once: the title makes its renderer's resources again. ||| Качество отражений. Действует сразу: игра заново создаёт ресурсы рендеринга.
Quality of subsurface scattering (skin and the like). Takes effect at once: the title makes its renderer's resources again. ||| Качество подповерхностного рассеивания (кожа и подобное). Действует сразу: игра заново создаёт ресурсы рендеринга.
Tessellation level. Takes effect at once. ||| Уровень тесселяции. Действует сразу.
Texture quality; no reader of it was found. Takes effect at once. ||| Качество текстур; читатель его не найден. Действует сразу.
Quality of volumetric effects (fog, light shafts). Takes effect at once. ||| Качество объёмных эффектов (туман, световые лучи). Действует сразу.
Quality of water. Takes effect at once. ||| Качество воды. Действует сразу.
Quality of light through thin surfaces (leaves, cloth). Takes effect at once. ||| Качество света сквозь тонкие поверхности (листья, ткань). Действует сразу.
Quality of the ray-tracing structures. Takes effect at once. ||| Качество структур трассировки лучей. Действует сразу.
Damage models of vehicles and objects. Takes effect at once. ||| Модели повреждений транспорта и объектов. Действует сразу.
Quality of decals. Takes effect at once. ||| Качество декалей. Действует сразу.
Quality of deep surfaces (snow, mud, sand that deforms). Takes effect at once: the title makes its renderer's resources again. ||| Качество глубоких поверхностей (снег, грязь, деформируемый песок). Действует сразу: игра заново создаёт ресурсы рендеринга.
Quality of the sun's screen-space shadows. Takes effect at once. ||| Качество экранных теней от солнца. Действует сразу.
Quality of fur. Takes effect at once. ||| Качество шерсти. Действует сразу.
Distance scale of grass detail. Takes effect at once. ||| Масштаб дистанции детализации травы. Действует сразу.
Memory budget of hair on the card. Takes effect at once. ||| Бюджет памяти волос на карте. Действует сразу.
Quality of the hair simulation. Takes effect at once. ||| Качество симуляции волос. Действует сразу.
Distance scale of object detail. Takes effect at once. ||| Масштаб дистанции детализации объектов. Действует сразу.
Size under which small objects are not drawn. Takes effect at once. ||| Размер, ниже которого мелкие объекты не отрисовываются. Действует сразу.
Quality of texture streaming. Takes effect at once. ||| Качество потоковой загрузки текстур. Действует сразу.
Quality of parallax occlusion mapping. Takes effect at once. ||| Качество параллакс-окклюзии. Действует сразу.
Ray-traced shadows of the sun. Takes effect at once. ||| Тени от солнца с трассировкой лучей. Действует сразу.
Ray-traced shadows of local lights. Takes effect at once. ||| Тени от локальных источников света с трассировкой лучей. Действует сразу.
Ray-traced shadows of distant lights. Takes effect at once. ||| Тени от дальних источников света с трассировкой лучей. Действует сразу.
Ray-traced shadows of moving objects. Takes effect at once. ||| Тени движущихся объектов с трассировкой лучей. Действует сразу.
Quality of shadows of see-through surfaces. Takes effect at once. ||| Качество теней полупрозрачных поверхностей. Действует сразу.
Tinted shadows of see-through surfaces. Takes effect at once. ||| Окрашенные тени полупрозрачных поверхностей. Действует сразу.
Quality of grass shadows. Takes effect at once. ||| Качество теней травы. Действует сразу.
Long shadows. Takes effect at once. ||| Длинные тени. Действует сразу.
Shadows of particles. Takes effect at once. ||| Тени частиц. Действует сразу.
Soft shadows. Takes effect at once: the title makes its renderer's resources again. ||| Мягкие тени. Действует сразу: игра заново создаёт ресурсы рендеринга.
Samples of the screen-space reflection and occlusion. Takes effect at once. ||| Выборки экранных отражений и окклюзии. Действует сразу.
Quality of trees. Takes effect at once. ||| Качество деревьев. Действует сразу.
Tessellation of trees. Takes effect at once. ||| Тесселяция деревьев. Действует сразу.
Quality of imposters (flat stand-ins for distant objects). Takes effect at once. ||| Качество имитаций (плоских заменителей дальних объектов). Действует сразу.
Detail bias of vehicles. Takes effect at once. ||| Смещение детализации транспорта. Действует сразу.
Quality of the lighting of volumetric effects. Takes effect at once: the title makes its renderer's resources again. ||| Качество освещения объёмных эффектов. Действует сразу: игра заново создаёт ресурсы рендеринга.
Quality of the lighting of water. Takes effect at once: the title makes its renderer's resources again. ||| Качество освещения воды. Действует сразу: игра заново создаёт ресурсы рендеринга.
Width of the water reflection. Takes effect at once. ||| Ширина отражения воды. Действует сразу.
Height of the water reflection. Takes effect at once. ||| Высота отражения воды. Действует сразу.
Screen-space reflections on water. Takes effect at once. ||| Экранные отражения на воде. Действует сразу.
Quality of the water simulation. Takes effect at once: the title makes its renderer's resources again. ||| Качество симуляции воды. Действует сразу: игра заново создаёт ресурсы рендеринга.
Quality of the water surface wave simulation. Takes effect at once. ||| Качество симуляции волн на поверхности воды. Действует сразу.
Tessellation of water. Takes effect at once. ||| Тесселяция воды. Действует сразу.
Quality of the world height-map shadows. Takes effect at once. ||| Качество теней карты высот мира. Действует сразу.
Multisampling of the map. Takes effect at once. ||| Мультисэмплинг карты. Действует сразу.
Variable-rate shading. Takes effect at once. ||| Шейдинг с переменной частотой. Действует сразу.
Quality of the time-of-day effects. Takes effect at once. ||| Качество эффектов смены времени суток. Действует сразу.
Texture level bias added by hand (below 0 sharper, above 0 blurrier). Takes effect at once. ||| Смещение уровня текстур, задаваемое вручную (ниже 0 — резче, выше 0 — мягче). Действует сразу.
Screen effects ||| Экранные эффекты
Vignette ||| Виньетирование
The picture's own vignette. Off removes it. On is the game's own. Needs a restart. ||| Собственное виньетирование изображения. Выкл. убирает его. Вкл. — виньетирование игры. Нужен перезапуск.
Aim and speed vignette ||| Виньетирование при прицеливании и скорости
The darker vignette when aiming or moving fast. Off removes it; the exposure metering then stays as it is in those moments. On is the game's own. Needs a restart. ||| Более тёмное виньетирование при прицеливании или быстром движении. Выкл. убирает его; экспозиция в такие моменты остаётся прежней. Вкл. — виньетирование игры. Нужен перезапуск.
Dark screen edges ||| Тёмные края экрана
The darkening at the top, bottom and sides. Off removes it. On is the game's own. Needs a restart. ||| Затемнение сверху, снизу и по бокам. Выкл. убирает его. Вкл. — затемнение игры. Нужен перезапуск.
Screen overlay ||| Экранное наложение
The full-screen texture over the picture. Off removes it. On is the game's own. Needs a restart. ||| Полноэкранная текстура поверх изображения. Выкл. убирает её. Вкл. — текстура игры. Нужен перезапуск.
Lens flare ||| Блики объектива
Lens flare. Off removes it. Patches the 1.0.2.1 executable; another build is left alone. On is the game's own. Needs a restart. ||| Блики объектива. Выкл. убирает их. Меняет исполняемый файл 1.0.2.1; другие сборки не трогаются. Вкл. — эффект игры. Нужен перезапуск.
Depth of field ||| Глубина резкости
The blur of what is nearer or farther than the focus. Off removes it. On is the game's own. Needs a restart. ||| Размытие того, что ближе или дальше фокуса. Выкл. убирает его. Вкл. — эффект игры. Нужен перезапуск.
The ray tracing of the game: Light, shadows, reflections. Off: Light estimate stands in. Software: The game's own ray tracing, slower and needs more card memory. Hardware: Its rays run on the ray tracing cores of the card. A trial. ||| Трассировка лучей в игре: свет, тени, отражения. Выкл.: вместо неё работает оценка света. Программная: собственная трассировка игры, медленнее и требует больше памяти карты. Аппаратная: лучи выполняются на RT-ядрах карты. Пробный режим.
Hardware ||| Аппаратный
Software ||| Программный
Installing {0}... ||| Установка {0}...
{0} = {1} written to settings.ini. ||| {0} = {1} записано в settings.ini.
Installed for: {0} ||| Установлено для: {0}
Update available: {0} ||| Доступно обновление: {0}
Latest version: {0} ||| Последняя версия: {0}
Up to date ({0}). ||| Актуально ({0}).
Installed: {0}. Update available: {1}. ||| Установлено: {0}. Доступно обновление: {1}.
Installed: {0} (up to date). ||| Установлено: {0} (актуально).
Latest release: {0}. Click Install to download it. ||| Последний релиз: {0}. Нажмите «Установить», чтобы скачать.
Input: {0} ||| Вход: {0}
Output: {0} ||| Выход: {0}
■  Stop Game ||| ■  Остановить игру
Updated ||| Обновлено
Updated: {0} ||| Обновлено: {0}
1 level down ||| На 1 уровень ниже
2 levels down ||| На 2 уровня ниже
boost ||| буст
full ||| полный
ultra ||| ультра
{0}  (experimental) ||| {0}  (экспериментальная)
Cleared. This Custom Runner's buttons are disabled until a GitHub URL is set. ||| Очищено. Кнопки этого пользовательского раннера отключены, пока не задан адрес GitHub.
Saved: {0} ||| Сохранено: {0}
This runner has no console selection. ||| У этого раннера нет выбора консоли.
the latest release has no darner.exe. ||| в последнем релизе нет darner.exe.
the latest release has no {0}. ||| в последнем релизе нет {0}.
the latest release has no {0}. Use the Releases page. ||| в последнем релизе нет {0}. Используйте страницу релизов.
Foxhound.exe was not found in the zip. ||| Foxhound.exe не найден в zip-архиве.
Installed in {0} ||| Установлено в {0}
The installed version is unknown. Latest release: {0}. Click Install to get it. ||| Установленная версия неизвестна. Последний релиз: {0}. Нажмите «Установить», чтобы получить его.
Add variable ||| Добавить переменную
No GitHub URL set yet. Set it in Custom Runners above. ||| Адрес GitHub пока не задан. Задайте его в разделе «Пользовательские раннеры» выше.
Exe runs ||| Exe запущен
First frame ||| Первый кадр
Main menu ||| Главное меню
In the world ||| В мире
Playable ||| Можно играть
Complete ||| Завершено
Groundwork ||| Подготовка
RT on ||| RT вкл.
RT off ||| RT выкл.
{n0} testers · {n1} with evidence ||| {n0} тестировщиков · {n1} с доказательствами
All files ||| Все файлы
1080p class: Series S (lightest) ||| Класс 1080p: Series S (самый лёгкий)
1440p: Series X (tested) ||| 1440p: Series X (проверено)
4K: Series X profile ||| 4K: профиль Series X
Fullscreen (borderless) ||| Полноэкранный (без рамки)
Borderless window ||| Окно без рамки
Window with a title bar ||| Окно с заголовком
30 fps (the title's own) ||| 30 fps (родной для игры)
60 fps (experimental) ||| 60 fps (экспериментально)
Detail on demand ||| Детализация по запросу
All detail loaded ||| Вся детализация загружена
Normal ||| Обычный
Above normal ||| Выше обычного
Profile 1 ||| Профиль 1
Profile 2 ||| Профиль 2
Profile 3 ||| Профиль 3
Profile 4 ||| Профиль 4
The title's own render size as a part of the output size; while DLSS or FSR upscales its size is used instead. Takes effect at once: the title makes its renderer's resources again. ||| Собственный размер рендеринга игры как часть выходного размера; пока DLSS или FSR масштабируют изображение, вместо него используется его размер. Действует сразу: игра заново создаёт ресурсы рендеринга.
Quality of the shadows of local lights. Takes effect at once: the title makes its renderer's resources again. ||| Качество теней от локальных источников света. Действует сразу: игра заново создаёт ресурсы рендеринга.
Lets the title run work on its asynchronous compute queue. Takes effect at once. ||| Позволяет игре выполнять работу в своей асинхронной очереди вычислений. Действует сразу.
Resolution of decoration textures, as a power-of-two shift down. Takes effect at once: the title makes its renderer's resources again. ||| Разрешение декоративных текстур, как сдвиг степени двойки вниз. Действует сразу: игра заново создаёт ресурсы рендеринга.
Texture detail distance scale, all textures. Takes effect at once. ||| Масштаб дистанции детализации текстур, все текстуры. Действует сразу.
Texture detail distance scale, high-detail materials. Takes effect at once. ||| Масштаб дистанции детализации текстур, материалы высокой детализации. Действует сразу.
Texture detail distance scale, medium-detail materials. Takes effect at once. ||| Масштаб дистанции детализации текстур, материалы средней детализации. Действует сразу.
Texture detail distance scale, low-detail materials. Takes effect at once. ||| Масштаб дистанции детализации текстур, материалы низкой детализации. Действует сразу.
Texture detail distance scale, buildings. Takes effect at once. ||| Масштаб дистанции детализации текстур, здания. Действует сразу.
Texture detail distance scale, objects. Takes effect at once. ||| Масштаб дистанции детализации текстур, объекты. Действует сразу.
Texture detail distance scale, high-detail models. Takes effect at once. ||| Масштаб дистанции детализации текстур, модели высокой детализации. Действует сразу.
Texture detail distance scale, high-detail models without a parent. Takes effect at once. ||| Масштаб дистанции детализации текстур, модели высокой детализации без родителя. Действует сразу.
Texture detail distance scale, distant models. Takes effect at once. ||| Масштаб дистанции детализации текстур, удалённые модели. Действует сразу.
Texture detail distance scale, far models, level 1. Takes effect at once. ||| Масштаб дистанции детализации текстур, дальние модели, уровень 1. Действует сразу.
Texture detail distance scale, far models, level 2. Takes effect at once. ||| Масштаб дистанции детализации текстур, дальние модели, уровень 2. Действует сразу.
Texture detail distance scale, far models, level 3. Takes effect at once. ||| Масштаб дистанции детализации текстур, дальние модели, уровень 3. Действует сразу.
Texture detail distance scale, far models, level 4. Takes effect at once. ||| Масштаб дистанции детализации текстур, дальние модели, уровень 4. Действует сразу.
Texture detail upgrades the streamer makes a frame at most. Takes effect at once. ||| Максимум улучшений детализации текстур за кадр, которые делает стример. Действует сразу.
Resolution of lens flares, as a power-of-two division of the screen. Takes effect at once. ||| Разрешение бликов, как деление экрана на степень двойки. Действует сразу.
Highest texture quality of people. Takes effect at once. ||| Максимальное качество текстур людей. Действует сразу.
Highest texture quality of people's props. Takes effect at once. ||| Максимальное качество текстур предметов людей. Действует сразу.
Lets the title use its transfer queues. Takes effect at once. ||| Позволяет игре использовать свои очереди передачи. Действует сразу.
Highest texture quality of vehicles. Takes effect at once. ||| Максимальное качество текстур транспорта. Действует сразу.
Vehicles in high detail at once. Takes effect at once. ||| Транспорт высокой детализации одновременно. Действует сразу.
Ray marching of volumetric effects at an unclamped resolution. Takes effect at once: the title makes its renderer's resources again. ||| Ray marching объёмных эффектов в неограниченном разрешении. Действует сразу: игра заново создаёт ресурсы рендеринга.
Highest texture quality of weapons. Takes effect at once. ||| Максимальное качество текстур оружия. Действует сразу.
  by ReTerryDavis ||| от ReTerryDavis
  by readmet3xt-lab ||| от readmet3xt-lab
  by recklessfish ||| от recklessfish
Top 10 of The race, from  ||| Топ-10 The race, с
The title's motion blur. Takes effect at once: the title makes its renderer's resources again. ||| Размытие движения игры. Действует сразу: игра заново создаёт ресурсы рендеринга.
The picture's gamma, 2.4 at the title's default of 15 (gamma x 0.0533 + 1.6). Takes effect at once. ||| Гамма изображения: 2,4 при значении игры по умолчанию 15 (gamma x 0,0533 + 1,6). Действует сразу.
A frame rate the title keeps beside the cap; no reader of it was found. Takes effect at once. ||| Частота кадров, которую игра держит рядом с ограничением; читатель не найден. Действует сразу.
A second sharpening strength, of the advanced part; no reader of it was found. Takes effect at once. ||| Вторая сила резкости из расширенной части; читатель не найден. Действует сразу.
Installed in {0} (release {1}) ||| Установлено в {0} (версия {1})
Only Install "Update" if you have a full build! ||| Устанавливайте "Update" только если у вас полная сборка!
Export/Import Save ||| Экспорт/импорт сохранения
Export Save ||| Экспорт сохранения
Import Save ||| Импорт сохранения
Choose the runner whose save you want to export. ||| Выберите runner, сохранение которого хотите экспортировать.
No installed runner has a saves folder yet. ||| Ни у одного установленного runner пока нет папки сохранений.
Exported {0}. ||| Экспортировано: {0}.
Do not select a sub-folder or a parent folder of the saves folder. You must select the saves folder itself. ||| Не выбирайте вложенную или родительскую папку папки сохранений. Выберите саму папку сохранений.
Name this save ||| Назовите сохранение
Give the save a name: ||| Введите имя сохранения:
A save with this name already exists. ||| Сохранение с таким именем уже есть.
Imported {0}. ||| Импортировано: {0}.
Export failed: {0} ||| Ошибка экспорта: {0}
Import failed: {0} ||| Ошибка импорта: {0}
The folder must be named "saves". Choose the saves folder itself. ||| Папка должна называться "saves". Выберите саму папку сохранений.
The name contains characters that are not allowed in a file name. ||| Имя содержит символы, которые нельзя использовать в имени файла.
Choose folder ||| Выбрать папку
MFG Unlocker for Nvidia ||| MFG Unlocker для Nvidia
Unlocks Multi Frame Generation for Nvidia cards. It does NOT work on AMD cards! ||| Разблокирует Multi Frame Generation для карт Nvidia. НЕ работает на картах AMD!
Install MFG Unlocker into: ||| Установить MFG Unlocker в:
Could not read the MFG Unlocker release page: {0} ||| Не удалось открыть страницу релизов MFG Unlocker: {0}
The newest release has no MFGUnlocker zip. ||| В последнем релизе нет zip-архива MFGUnlocker.
Could not read the MFG Unlocker releases: {0} ||| Не удалось прочитать релизы MFG Unlocker: {0}
No MFG Unlocker release with a zip was found. ||| Не найден релиз MFG Unlocker с zip-архивом.
Choose an MFG Unlocker version to download: ||| Выберите версию MFG Unlocker для загрузки:
Install an older MFG Unlocker ||| Установить более раннюю версию MFG Unlocker
Delete winmm.dll from: {0}? Other mods are not touched. ||| Удалить winmm.dll из: {0}? Другие моды не затрагиваются.
Could not install MFG Unlocker: {0} ||| Не удалось установить MFG Unlocker: {0}
(newest) ||| (новейшая)
Which runner's saves do you want to bring back? ||| Сохранения какого runner'а вернуть?
There is no saves.old backup to bring back yet. A backup is made the first time you press Install. ||| Пока нет резервной копии saves.old для восстановления. Она создаётся при первом нажатии Install.
Choose a save in the list first. ||| Сначала выберите сохранение в списке.
Loading saves... ||| Загрузка сохранений...
No saves in the list yet. ||| В списке пока нет сохранений.
Install save ||| Установка сохранения
Could not delete everything: {0} ||| Не удалось всё удалить: {0}
Delete MFGUnlocker.dll from: {0}? Other mods are not touched. ||| Удалить MFGUnlocker.dll из: {0}? Другие моды не затрагиваются.
Could not install MFG Unlocker: {0} ||| Не удалось установить MFG Unlocker: {0}
The zip has no MFGUnlocker.dll. ||| В zip-архиве нет MFGUnlocker.dll.
(newest) ||| (новейшая)
Select Version (+ Pre-Release) ||| Выбрать сборку (все)
Stable Last ||| Последняя стабильная
Controller Navigation: ON ||| Управление контроллером: ON
Controller Navigation: OFF ||| Управление контроллером: OFF
Move through the launcher with an Xbox (XInput) controller: D-pad or left stick to move, A to select, B to go back, LB/RB to switch pages. Paused while a game is running. PlayStation pads work through Steam Input or DS4Windows. ||| Управляйте лаунчером контроллером Xbox (XInput): крестовина или левый стик — перемещение, A — выбрать, B — назад, LB/RB — переключение страниц. Приостанавливается во время игры. Контроллеры PlayStation работают через Steam Input или DS4Windows.
Delete the selected local save. GitHub saves cannot be deleted. ||| Удалить выбранное локальное сохранение. Сохранения из GitHub удалить нельзя.
Only local saves can be deleted. Saves from GitHub are not affected. ||| Удалять можно только локальные сохранения. Сохранения из GitHub не затрагиваются.
Delete this local save? This cannot be undone. ||| Удалить это локальное сохранение? Отменить нельзя.
Could not delete the save: {0} ||| Не удалось удалить сохранение: {0}
Deleted {0}. ||| Удалено: {0}.
Quit ||| Выход
Quit Americas Launcher? ||| Закрыть Americas Launcher?
Game ||| Игра
Runners & Storage ||| Раннеры и хранилище
Check folders.txt and finish any pending folder move in Darner, then refresh. ||| Проверьте folders.txt и завершите перенос папки в Darner, затем обновите страницу.
Check the Vodka data folder in Launch Options before managing saves. ||| Перед работой с сохранениями проверьте папку данных Vodka в параметрах запуска.
Limit startup update checks to once every 10 hours ||| Проверять обновления при запуске не чаще раза в 10 часов
Uninstall Darner… ||| Удалить Darner…
Uninstall ReVIctory… ||| Удалить ReVIctory…
Saves, data and mods are kept by default. ||| По умолчанию сохранения, данные и моды остаются.
Delete only {0}? Other files are kept. ||| Удалить только {0}? Остальные файлы останутся.
Remove {0} and its local files? The game folder is kept. ||| Удалить {0} и его локальные файлы? Папка игры останется.
Clear this box to also delete saves, data and mods. ||| Снимите флажок, чтобы удалить также сохранения, данные и моды.
Keep saves, data and mods ||| Оставить сохранения, данные и моды
Remove only bin\larp.exe? Other files in this custom folder are kept. ||| Удалить только bin\larp.exe? Остальные файлы в выбранной папке сохранятся.
Launcher updates ||| Обновления лаунчера
Yes ||| Да
No ||| Нет
Folders ||| Папки
soon ||| скоро
Update Available ||| Доступно обновление
Launcher Language ||| Язык лаунчера
Show Runners Name: ON ||| Показывать имя раннера: ON
Show the runner's name on Discord while a game is running. Turn this off to only show GTA VI. ||| Показывает название раннера в Discord, пока запущена игра. Выключите, чтобы показывать только GTA VI.
Pipeline / shared cache for CNF ||| Pipeline / общий кэш для CNF
Pipeline / shared cache for Original CNF ||| Pipeline / общий кэш для Original CNF
Pipeline / shared cache for Larpcity ||| Pipeline / общий кэш для Larpcity
Pipeline / shared cache for Larp-AMD ||| Pipeline / общий кэш для Larp-AMD
Show your Americas Launcher status on Discord while the launcher is open. ||| Показывать статус Americas Launcher в Discord, пока лаунчер открыт.
Show the active build name on Discord while a game is running. Turn this off to only show GTA VI. ||| Показывать название активной сборки в Discord во время игры. Выключите, чтобы отображать только GTA VI.
If Windows Security flags Original CNF, keep the file blocked. Check the download source and ask the runner’s maintainers to review the alert before running it. ||| Если «Безопасность Windows» выдаёт предупреждение об Original CNF, оставьте файл заблокированным. Проверьте источник загрузки и перед запуском попросите разработчиков раннера изучить предупреждение.
Mods for CNF may not work yet. This has not been tested. ||| Моды для CNF могут пока не работать. Это не проверено.
%LOCALAPPDATA%\CNF-Larp\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\CNF-Larp\mods. Лаунчер создаст папку, если её нет. Папку здесь изменить нельзя.
Found automatically: %LOCALAPPDATA%\CNF-Larp\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Находится автоматически: %LOCALAPPDATA%\CNF-Larp\data\<TITLE_ID>\saves. ID игры у каждого компьютера свой, поэтому лаунчер находит папку сам. Папку здесь изменить нельзя.
Not found yet. Start CNF once so its data\TITLE_ID\saves folder is created, then press Refresh. ||| Пока не найдено. Запустите CNF один раз, чтобы создалась папка data\TITLE_ID\saves, затем нажмите Refresh.
Not found yet. Start CNF once, so its data\TITLE_ID folder is made, then open this page again. ||| Пока не найдено. Запустите CNF один раз, чтобы создалась папка data\TITLE_ID, затем снова откройте эту страницу.
Play Series S ||| Играть Series S
Play Series X ||| Играть Series X
The GitHub addresses of the runners are here. Click a runner to open its page in your browser. ||| Здесь адреса GitHub runner'ов. Нажмите на runner, чтобы открыть его страницу в браузере.
Which runner's saves do you want to bring back? ||| Сохранения какого runner'а вернуть?
There is no saves.old backup to bring back yet. A backup is made the first time you press Install. ||| Пока нет резервной копии saves.old для восстановления. Она создаётся при первом нажатии Install.
Restore the original saves for {0}? ||| Восстановить исходные сохранения для {0}?
The oldest backup is from {0}. ||| Самая ранняя резервная копия создана {0}.
Your current saves will move to saves.replaced and replace any previous copy there. ||| Текущие сохранения будут перемещены в папку saves.replaced и заменят предыдущую копию, если она там есть.
Re-Saved: {0}. ||| Восстановлено: {0}.
Installed {0} into {1}. ||| Установлено: {0} в {1}.
Start {0} once first, so its saves folder (data\<TITLE_ID>\saves) is created. Nothing was installed there. ||| Сначала запустите {0} хотя бы раз, чтобы создалась папка сохранений (data\<TITLE_ID>\saves). Там ничего не установлено.
Choose a save in the list first. ||| Сначала выберите сохранение в списке.
Loading saves... ||| Загрузка сохранений...
No saves in the list yet. ||| В списке пока нет сохранений.
Wait until CNF has finished. ||| Дождитесь окончания CNF.
Set the Game Folder in Settings first. game-dir.txt is written with it. ||| Сначала задайте Game Folder в настройках. Через него будет записан game-dir.txt.
Install downloads larp.zip, extracts it and writes game-dir.txt with your Game Folder. Play runs series-s.cmd or series-x.cmd. ||| Install скачивает larp.zip, распаковывает его и записывает game-dir.txt с вашей Game Folder. Play запускает series-s.cmd или series-x.cmd.
Downloads the newest larp.zip. ||| Скачивает новейший larp.zip.
Different build ||| Другая сборка
Installed build: {0}. Use Install to switch to {1}. ||| Установлена сборка {0}. Нажмите «Установить», чтобы перейти на {1}.
Install save ||| Установка сохранения
(applied) ||| (применено)
This deletes victory.exe and the whole folder {0}, including its settings, cache and saves. Continue? ||| Будут удалены victory.exe и вся папка {0}, включая настройки, кэш и сохранения. Продолжить?
This deletes darner.exe and the whole folder {0}, including its settings, cache, NVIDIA files and any Darner saves. Continue? ||| Будут удалены darner.exe и вся папка {0}, включая настройки, кэш, файлы NVIDIA и все сохранения Darner. Продолжить?
Delete ViceX-Darner (vicex.dll and the vicex folder) from: {0}? Other mods are not touched. ||| Удалить ViceX-Darner (vicex.dll и папку vicex) из: {0}? Другие моды не затрагиваются.
Delete worldsmith.dll from: {0}? Other mods are not touched. ||| Удалить worldsmith.dll из: {0}? Другие моды не затрагиваются.
Could not check for updates (offline?). ||| Не удалось проверить обновления (нет сети?).
Could not check the release page: {0} ||| Не удалось открыть страницу релизов: {0}
Could not delete everything about ReVIctory: {0} ||| Не удалось полностью удалить ReVIctory: {0}
Could not delete everything about darner: {0} ||| Не удалось полностью удалить darner: {0}
Could not delete everything: {0} ||| Не удалось всё удалить: {0}
Could not delete victory.exe: {0} ||| Не удалось удалить victory.exe: {0}
Could not install ViceX-Darner: {0} ||| Не удалось установить ViceX-Darner: {0}
Could not install World Smith Trainer VI: {0} ||| Не удалось установить World Smith Trainer VI: {0}
Could not load the CNF releases: {0} ||| Не удалось загрузить релизы CNF: {0}
Could not load the ReVIctory releases: {0} ||| Не удалось загрузить релизы ReVIctory: {0}
Could not load the fix releases: {0} ||| Не удалось загрузить релизы фикса: {0}
Could not load the other releases from the release page: {0} ||| Не удалось загрузить остальные релизы со страницы: {0}
Could not load the saves list: {0} ||| Не удалось загрузить список сохранений: {0}
Could not make the saves.old backup: {0} ||| Не удалось создать резервную копию saves.old: {0}
Could not open the file: {0} ||| Не удалось открыть файл: {0}
Could not read the CNF release page: {0} ||| Не удалось прочитать страницу релизов CNF: {0}
Could not read the ViceX-Darner release page: {0} ||| Не удалось прочитать страницу релизов ViceX-Darner: {0}
Could not read the World Smith Trainer VI release page: {0} ||| Не удалось прочитать страницу релизов World Smith Trainer VI: {0}
Could not read the fix releases: {0} ||| Не удалось прочитать релизы фикса: {0}
Could not start Foxhound.exe: {0} ||| Не удалось запустить Foxhound.exe: {0}
Could not start darner.exe: {0} ||| Не удалось запустить darner.exe: {0}
Re-Save failed: {0} ||| Ошибка Re-Save: {0}
Failed to delete Darner cache: {0} ||| Не удалось удалить кэш Darner: {0}
Failed to delete the CNF cache: {0} ||| Не удалось удалить кэш CNF: {0}
Changes are written to {0} at once. Some take effect at the next start. ||| Изменения записываются в {0} сразу. Некоторые вступают в силу при следующем запуске.
Not written: {0} ||| Не записано: {0}
Install failed (is the game still running?): {0} ||| Ошибка установки (игра ещё запущена?): {0}
Delete failed (is the game still running?): {0} ||| Ошибка удаления (игра ещё запущена?): {0}
Downloading larp.zip... ||| Скачивается larp.zip...
Downloading victory.exe... ||| Скачивается victory.exe...
Downloads the newest leila.exe into the folder you choose. ||| Скачивает новейший leila.exe в выбранную папку.
Downloads the newest victory.exe. ||| Скачивает новейший victory.exe.
Deletes the victory.exe in the game folder. ||| Удаляет victory.exe из папки игры.
Deletes victory.exe and the revictory folder in %LOCALAPPDATA% (settings, cache, saves). ||| Удаляет victory.exe и папку revictory в %LOCALAPPDATA% (настройки, кэш, сохранения).
Install darner.exe first (Install last or Install old). ||| Сначала установите darner.exe (Install last или Install old).
Install last downloads the newest victory.exe. Install old lets you pick any release. ||| Install last скачивает новейший victory.exe. Install old позволяет выбрать любой релиз.
No Windows fix was found in the releases. ||| В релизах не найдено фикса для Windows.
No darner.exe is in that folder yet. Click Install to download it there. ||| В этой папке пока нет darner.exe. Нажмите Install, чтобы скачать его туда.
No releases with a larp.zip were found. ||| Не найдено релизов с larp.zip.
No releases with a leila.exe were found. ||| Не найдено релизов с leila.exe.
No releases with a victory.exe were found. ||| Не найдено релизов с victory.exe.
Open Release ||| Открыть релиз
Open this build's test report on portwatch-vi.xyz ||| Открыть отчёт о тесте этой сборки на portwatch-vi.xyz
Open this project's repository ||| Открыть репозиторий проекта
Opens portwatch-vi.xyz in your browser to report a test. ||| Открывает portwatch-vi.xyz в браузере, чтобы сообщить о тесте.
Pick a victory.exe you put in place yourself. It counts as downloaded; its version is shown as unknown if no release matches. ||| Выберите victory.exe, который вы положили сами. Он считается скачанным; если ни один релиз не совпадает, версия показывается как неизвестная.
Pick an earlier release of leila.exe. ||| Выберите более раннюю версию leila.exe.
Pick any ReVIctory release. ||| Выберите любой релиз ReVIctory.
Pick any release. ||| Выберите любой релиз.
Pick the folder where darner.exe is (the folder with the game's exe). Nothing is downloaded. ||| Выберите папку, где находится darner.exe (папку с exe игры). Ничего не скачивается.
Stop the game before deleting ReVIctory. ||| Остановите игру перед удалением ReVIctory.
Stop the game before deleting victory.exe. ||| Остановите игру перед удалением victory.exe.
The file must be victory.exe. ||| Файл должен называться victory.exe.
Wait until victory.exe has finished. ||| Дождитесь окончания victory.exe.
Choose the victory.exe you added yourself ||| Выберите victory.exe, который вы добавили сами
Checking victory.exe against all releases... ||| Проверка victory.exe по всем релизам...
Choose a release of leila.exe to download: ||| Выберите релиз leila.exe для скачивания:
Choose the folder for leila.exe (Leila sets up its game folder on first start) ||| Выберите папку для leila.exe (Leila настроит папку игры при первом запуске)
Closest effort to playable ||| Ближе всего к играбельности
CNF Mods Folder ||| Папка модов CNF
CNF Save folder ||| Папка сохранений CNF
Install "{0}" into: ||| Установить «{0}» в:
Top 10 of The race, from ||| Топ-10 в The race, с
The options of the game's F10 menu. Each change is written to settings.ini. ||| Параметры меню F10 игры. Каждое изменение записывается в settings.ini.
F9 shows the performance panel (frame rate and time, memory); F10 the settings menu: the upscaler (DLSS or FSR) with its mode and sharpening, frame generation (by DLSS or FSR) and Reflex, kept for the next launch. ||| F9 показывает панель производительности (частота кадров и время, память); F10 — меню настроек: апскейлер (DLSS или FSR) с его режимом и резкостью, генерация кадров (через DLSS или FSR) и Reflex, сохраняются до следующего запуска.
First launch only: CNF compiles shaders — this can take tens of minutes (about 30–40 min reported on a 16 GB card); loads are slow, don't close it. If the screen stays grey/idle after compiling, press Enter in the game window once. ||| Только при первом запуске: CNF компилирует шейдеры — это может занять десятки минут (сообщается о 30–40 мин на карте 16 ГБ); загрузки медленные, не закрывайте. Если после компиляции экран останется серым/простаивающим, один раз нажмите Enter в окне игры.
FSR 4 (experimental) ||| FSR 4 (экспериментально)
Frame rate ||| Частота кадров
Graphical fidelity ||| Качество графики
Memory use ||| Использование памяти
GPU: N/A ||| GPU: Н/Д
Game executable (*.exe) ||| Исполняемый файл игры (*.exe)
DLSS {0} draws the input size and upscales it to the output. ||| DLSS {0} рисует входной размер и апскейлит его до выходного.
DLSS {0} draws this size and upscales it to 1080p. ||| DLSS {0} рисует этот размер и апскейлит его до 1080p.
by {0} ||| автор: {0}
darner-settings.txt does not exist yet. Start Darner once: the game creates it. ||| darner-settings.txt ещё не существует. Запустите Darner один раз: игра создаст его.
Could not connect to git.gtahub.st. The site may be blocked on your network or temporarily unavailable. Check your internet connection (or try a different network), then try again. ||| Не удалось подключиться к git.gtahub.st. Сайт может быть заблокирован в вашей сети или временно недоступен. Проверьте интернет-соединение (или попробуйте другую сеть) и повторите попытку.
Check manually added CNF ||| Проверить вручную добавленный CNF
Pick a CNF-Larp folder you put in place yourself. Updates, the shared cache and the saves then use that folder. ||| Выберите папку CNF-Larp, которую вы разместили сами. Обновления, общий кэш и сохранения будут использовать эту папку.
Move CNF folder ||| Переместить папку CNF
Larpcity (Community) ||| Larpcity (Community)
Downloads the newest worldsmith.dll. ||| Скачивает самую новую worldsmith.dll.
Original CNF Mods Folder ||| Папка модов Original CNF
Mods for Original CNF do not work yet. This has not been tested. ||| Моды для Original CNF пока не работают. Это не проверено.
Larpcity (Community) Mods Folder ||| Папка модов Larpcity (Community)
The mods folder inside the Community CNF-Larp folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| Папка модов внутри папки Community CNF-Larp. Лаунчер создаёт её, если её нет. Папку нельзя изменить здесь.
Larp-AMD Mods Folder ||| Папка модов Larp-AMD
The mods folder inside the Larp-AMD folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| Папка модов внутри папки Larp-AMD. Лаунчер создаёт её, если её нет. Папку нельзя изменить здесь.
Installs worldsmith.dll into the runners you choose: Darner, VIctory Based Runners, Vodka, Community CNF-Larp and Larp-AMD. Original CNF is not included. ||| Устанавливает worldsmith.dll в выбранные runner'ы: Darner, VIctory Based Runners, Vodka, Community CNF-Larp и Larp-AMD. Original CNF не входит.
Choose a World Smith Trainer VI version to download: ||| Выберите версию World Smith Trainer VI для загрузки:
Install an older World Smith Trainer VI ||| Установить более раннюю версию World Smith Trainer VI
Could not read the World Smith Trainer VI releases: {0} ||| Не удалось получить релизы World Smith Trainer VI: {0}
No World Smith Trainer VI release with a worldsmith.dll was found. ||| Не найден релиз World Smith Trainer VI с файлом worldsmith.dll.
•  Larpcity (Community) ||| •  Larpcity (Community)
•  Original CNF ||| •  Original CNF
•  Larp-AMD ||| •  Larp-AMD
Original CNF save folder ||| Папка сохранений оригинального CNF
Larpcity (Community) save folder ||| Папка сохранений CNF-Larp от сообщества
Phone photos ||| Фото с телефона
Export PNG ||| Экспорт в PNG
No phone photos found. Choose the game's storage folder. ||| Фото не найдены. Выберите папку storage игры.
Cannot read this folder. Choose the game's storage folder. ||| Не удалось прочитать папку. Выберите папку storage игры.
Cannot read this photo. Try another file or refresh. ||| Не удалось открыть фото. Выберите другой файл или обновите список.
Could not export. Choose a new PNG file name. ||| Ошибка экспорта. Выберите новое имя для файла PNG.
The game may ignore files in the second saves folder. Back up both folders before making changes. ||| Игра может не видеть файлы во вложенной папке saves. Перед изменениями сделайте резервные копии обеих папок.
Gimzzy save folder ||| Папка сохранений Gimzzy
Not found yet. Start Gimzzy once so its data\TITLE_ID\saves folder is created, then press Refresh. ||| Пока не найдено. Запустите Gimzzy один раз, чтобы создалась папка data\TITLE_ID\saves, затем нажмите Refresh.
Achievements ||| Достижения
Only IDs and progress recorded on this PC are available. ||| Доступны только идентификаторы и прогресс, записанные на этом компьютере.
Recorded {0} · Completed {1} ||| Записано {0} · Получено {1}
No local progress yet. LarpCity v1.3.1 and earlier do not record achievements. ||| Локального прогресса пока нет. LarpCity версии 1.3.1 и более ранних версий не записывает достижения.
Some records could not be read. Check the data folder and refresh. ||| Некоторые записи не удалось прочитать. Проверьте папку данных и обновите список.
Choose data folder ||| Выбрать папку данных
Larp-AMD save folder ||| Папка сохранений Larp-AMD
Found automatically in the CNF-Larp-Community folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Находится автоматически в папке CNF-Larp-Community: data\<TITLE_ID>\saves. ID игры разный на каждом компьютере, поэтому лаунчер находит его сам. Папку здесь нельзя изменить.
Found automatically in the CNF-Larp-AMD folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Находится автоматически в папке CNF-Larp-AMD: data\<TITLE_ID>\saves. ID игры разный на каждом компьютере, поэтому лаунчер находит его сам. Папку здесь нельзя изменить.
Install downloads the zip release from git.gtahub.st/github/iceboerg00--larp-amd, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| Install скачивает zip-релиз с git.gtahub.st/github/iceboerg00--larp-amd, затем запускает configure.cmd в логе ниже. Play запускает series-s.cmd или series-x.cmd.
Original CNF ||| Оригинальный CNF
original CNF build ||| оригинальная сборка CNF
Community CNF-Larp ||| CNF-Larp от сообщества
Larp-AMD ||| Larp-AMD
Community Larp for AMD Gpu ||| Community Larp для GPU AMD
Install downloads the nvidia-FULL or amd-FULL release from git.larpcity.xyz/larpcity/larp, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| Install скачивает релиз nvidia-FULL или amd-FULL с git.larpcity.xyz/larpcity/larp, затем запускает configure.cmd в логе ниже. Play запускает series-s.cmd или series-x.cmd.
Broken for now. It will be fixed later. ||| Сейчас сломано. Будет исправлено позже.
Please continue from the log below. ||| Продолжите, пожалуйста, по логу ниже.
Install downloads larp.zip, extracts it and then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| Install скачивает larp.zip, распаковывает его и затем запускает configure.cmd в логе ниже. Play запускает series-s.cmd или series-x.cmd.
Set the Game Folder in Settings first. configure.cmd asks for it as its first question. ||| Сначала задайте Game Folder в настройках. configure.cmd спрашивает его первым вопросом.
Download it manually and set it up by choosing the CNF folder with the gear icon at the top right. ||| Скачайте вручную и настройте, выбрав папку CNF значком шестерёнки в правом верхнем углу.
(please extract the file from the zip) ||| (сначала распакуйте файл из zip)
Set default folder ||| Установить папку по умолчанию
Use the standard CNF-Larp folder in your AppData again. Files are not moved. ||| Снова использовать стандартную папку CNF-Larp в AppData. Файлы не перемещаются.
Move the whole CNF-Larp folder to another place. Updates, the shared cache and the saves then use the new place. ||| Переместить всю папку CNF-Larp в другое место. Обновления, общий кэш и сохранения будут использовать новое место.
Choose the CNF-Larp folder ||| Выберите папку CNF-Larp
Choose where to move CNF-Larp ||| Выберите, куда переместить CNF-Larp
This folder does not look like CNF-Larp. Pick the folder that contains bin\larp.exe, series-s.cmd or series-x.cmd. ||| Эта папка не похожа на CNF-Larp. Выберите папку, в которой есть bin\larp.exe, series-s.cmd или series-x.cmd.
The CNF-Larp folder will be moved to a new place. Moving it can break system settings that point to the old folder, for example shortcuts or links. Continue carefully? ||| Папка CNF-Larp будет перемещена в новое место. Это может сломать системные настройки, которые ссылаются на старую папку, например ярлыки или ссылки. Продолжайте осторожно.
CNF is not installed here, so there is nothing to move. ||| CNF здесь не установлен, поэтому перемещать нечего.
A folder named CNF-Larp already exists in {0}. Pick another place. ||| Папка CNF-Larp уже существует в {0}. Выберите другое место.
Could not move CNF-Larp: {0} ||| Не удалось переместить CNF-Larp: {0}
CNF-Larp was moved to: {0} ||| CNF-Larp перемещена в: {0}
Pick a place outside the CNF-Larp folder. ||| Выберите место вне папки CNF-Larp.
Preparing the move... ||| Подготовка перемещения...
Moving CNF-Larp: {0}% ({1} of {2}) ||| Перемещение CNF-Larp: {0}% ({1} из {2})
Found automatically in the CNF-Larp folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Находится автоматически в папке CNF-Larp: data\<TITLE_ID>\saves. ID игры у каждого компьютера свой, поэтому лаунчер находит папку сам. Папку здесь изменить нельзя.
The mods folder inside the CNF-Larp folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| Папка модов внутри папки CNF-Larp. Лаунчер создаст её, если её нет. Папку здесь изменить нельзя.
  by ReTerryDavis |||   автор: ReTerryDavis
  by TrustNo1-Coder |||   автор: TrustNo1-Coder
  by readmet3xt-lab |||   автор: readmet3xt-lab
  by recklessfish |||   автор: recklessfish
%LocalAppData%\darner\cache ||| %LocalAppData%\darner\cache
Add local folder ||| Добавить локальную папку
CNF-Larp was copied to  ||| CNF-Larp скопирован в 
Change Console ||| Сменить консоль
Choose the Game Folder and the Game Executable in Settings first. ||| Сначала выберите папку игры и исполняемый файл игры в настройках.
Cool Start failed:  ||| Не удалось выполнить Cool Start: 
Cool Start will delete all installed runners (Victory / XCL), pipeline/shader cache, and reset Americas Launcher local files.\n\nAre you sure you want to start fresh? ||| Cool Start удалит все установленные раннеры (Victory / XCL), кэш конвейеров и шейдеров и сбросит локальные файлы Americas Launcher.\n\nВы уверены, что хотите начать с нуля?
Could not check the release page:  ||| Не удалось проверить страницу релизов: 
Could not delete darner.exe:  ||| Не удалось удалить darner.exe: 
Could not delete everything about ReVIctory:  ||| Не удалось полностью удалить ReVIctory: 
Could not delete everything about darner:  ||| Не удалось полностью удалить darner: 
Could not delete everything:  ||| Не удалось всё удалить: 
Could not delete victory.exe:  ||| Не удалось удалить victory.exe: 
Could not install World Smith Trainer VI:  ||| Не удалось установить World Smith Trainer VI: 
Could not load the other releases from the release page:  ||| Не удалось загрузить другие релизы со страницы релизов: 
Could not make the saves.old backup:  ||| Не удалось создать резервную копию saves.old: 
Could not move CNF-Larp:  ||| Не удалось переместить CNF-Larp: 
Could not move everything:  ||| Не удалось переместить всё: 
Could not move the file:  ||| Не удалось переместить файл: 
Could not open browser:  ||| Не удалось открыть браузер: 
Could not open the file:  ||| Не удалось открыть файл: 
Could not open the folder:  ||| Не удалось открыть папку: 
Could not read the World Smith Trainer VI release page:  ||| Не удалось прочитать страницу релизов World Smith Trainer VI: 
Could not read the World Smith Trainer VI releases:  ||| Не удалось прочитать релизы World Smith Trainer VI: 
Could not rename the folder to CNF-Larp:  ||| Не удалось переименовать папку в CNF-Larp: 
Could not start darner.exe:  ||| Не удалось запустить darner.exe: 
Data is fetched live from  ||| Данные загружаются в реальном времени с 
Delete everything in the mods folder of  ||| Удалить всё в папке модов из 
Delete worldsmith.dll from:  ||| Удалить worldsmith.dll из: 
Export a save from this PC into a local zip, or import one back. ||| Экспортируйте сохранение с этого ПК в локальный zip или импортируйте его обратно.
Export/Import ▾ ||| Экспорт/импорт ▾
Failed to delete Darner cache:  ||| Не удалось удалить кэш Darner: 
Failed to delete pipeline cache:  ||| Не удалось удалить кэш конвейеров: 
Found automatically in the CNF-Larp folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Найдено автоматически в папке CNF-Larp: data\&lt;TITLE_ID&gt;\saves. Идентификатор титула отличается на каждом компьютере, поэтому лаунчер находит его сам. Эту папку здесь нельзя изменить.
Found automatically in the CNF-Larp-AMD folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Найдено автоматически в папке CNF-Larp-AMD: data\&lt;TITLE_ID&gt;\saves. Идентификатор титула отличается на каждом компьютере, поэтому лаунчер находит его сам. Эту папку здесь нельзя изменить.
Found automatically in the CNF-Larp-Community folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Найдено автоматически в папке CNF-Larp-Community: data\&lt;TITLE_ID&gt;\saves. Идентификатор титула отличается на каждом компьютере, поэтому лаунчер находит его сам. Эту папку здесь нельзя изменить.
Found automatically: %LOCALAPPDATA%\darner\data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Найдено автоматически: %LOCALAPPDATA%\darner\data\&lt;TITLE_ID&gt;\saves. Идентификатор титула отличается на каждом компьютере, поэтому лаунчер находит его сам. Эту папку здесь нельзя изменить.
Found automatically: %LOCALAPPDATA%\victory\data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Найдено автоматически: %LOCALAPPDATA%\victory\data\&lt;TITLE_ID&gt;\saves. Идентификатор титула отличается на каждом компьютере, поэтому лаунчер находит его сам. Эту папку здесь нельзя изменить.
Install failed:  ||| Не удалось установить: 
Launch Options ||| Параметры запуска
Move folder ||| Переместить папку
New ||| Новый
Not found yet. Start CNF once so its data\\TITLE_ID\\saves folder is created, then press Refresh. ||| Пока не найдено. Запустите CNF один раз, чтобы создалась папка data\\TITLE_ID\\saves, затем нажмите «Обновить».
Open this runner's GitHub page in your browser. ||| Открыть страницу GitHub этого раннера в браузере.
Please select the required information from the log. ||| Выберите нужную информацию из журнала.
Re-Save brings back the saves from before Install for:  ||| Re-Save восстанавливает сохранения, созданные до установки, для: 
Re-Save failed:  ||| Не удалось выполнить Re-Save: 
Setup completed. ||| Установка завершена.
Some files could not be deleted:\n ||| Не удалось удалить некоторые файлы:\n
Start  ||| Начать 
Streamline folder (bin\\x64) ||| Папка Streamline (bin\\x64)
The console version you select here will be saved, and subsequent launches will start the selected console directly. You can change this option later from the settings in the top right of Quick Play. ||| Выбранная здесь версия консоли будет сохранена, и последующие запуски будут сразу открывать выбранную консоль. Эту настройку можно изменить позже в параметрах в правом верхнем углу Quick Play.
The folder must be named \ ||| Папка должна называться \
This deletes darner.exe and the whole folder  ||| Это удалит darner.exe и всю папку 
This deletes victory.exe and the whole folder  ||| Это удалит victory.exe и всю папку 
This folder does not look like CNF-Larp. Pick the folder that contains bin\\larp.exe, series-s.cmd or series-x.cmd. ||| Эта папка не похожа на CNF-Larp. Выберите папку, содержащую bin\\larp.exe, series-s.cmd или series-x.cmd.
Top 10 of The race, from  ||| Топ-10 гонки, из 
Wait until the CNF runner has finished, then delete it. ||| Дождитесь завершения работы раннера CNF, затем удалите его.
Your current save was kept in a backup folder called saves.old, next to the saves folder, for:  ||| Ваше текущее сохранение оставлено в резервной папке saves.old рядом с папкой saves для: 
Your own extra arguments and environment variables for each runner. ||| Ваши собственные дополнительные аргументы и переменные окружения для каждого раннера.
darner.exe must be downloaded into the folder where your game files and the game's exe are  ||| darner.exe нужно скачать в папку, где находятся файлы игры и exe игры 
Adding OptiScaler will be available from the mod list. ||| Добавление OptiScaler будет доступно из списка модов.
Easier setup: a getting-started guide will be added so new users can get going faster. ||| Упрощение настройки: будет добавлено руководство для начала работы, чтобы новые пользователи быстрее освоились.
•  Larp-AMD in CNF ||| •  Larp-AMD в CNF
•  Larpcity in CNF ||| •  Larpcity в CNF
•  Original CNF in CNF ||| •  Оригинальный CNF в CNF
Quick Play will be more useful and better looking. ||| Quick Play станет полезнее и красивее.
The Mods section will be improved and its mod list expanded. ||| Раздел модов будет улучшен, а список модов расширен.
Vodka, Larp-dilih and Gimzzy runners will be added. ||| Будут добавлены раннеры Vodka, Larp-dilih и Gimzzy.
Want a new language in the launcher? Send your language request through the questions and requests link in the bottom left. ||| Хотите новый язык в лаунчере? Отправьте запрос по ссылке «Вопросы и запросы» в левом нижнем углу.
Add Custom Runner ||| Добавить Custom Runner
Add to favourites ||| Добавить в избранное
Remove from favourites ||| Убрать из избранного
Remove this custom runner? ||| Удалить этот Custom Runner?
Open page ||| Открыть страницу
Installed ||| Установлен
Has its own page: Launch > {0} ||| Есть своя страница: Запуск > {0}
Settings on its own page ||| Настройки на своей странице
Open its page: settings, updates and the log. ||| Открывает его страницу: настройки, обновления и журнал.
Game Settings ||| Настройки игры
The console version you select here will be saved, and subsequent launches will start the selected console directly. You can change this option later from the settings in the top right of the Quick Play card. ||| Выбранная здесь версия консоли будет сохранена, и последующие запуски будут сразу открывать выбранную консоль. Эту настройку можно изменить позже в параметрах в правом верхнем углу Quick Play.
# Launcher 3.0 (Vodka, Gimzzy, Larp Based, interface size)
Open Vodka's GitHub page in your browser. ||| Открыть страницу Vodka на GitHub в браузере.
Select Version ||| Выбрать версию
Pick any GitHub release, pre-releases included. Its commit is downloaded and built. ||| Выберите любой релиз на GitHub, включая предварительные. Его коммит будет скачан и собран.
Checks whether a newer release or commit is available. ||| Проверяет, есть ли более новый релиз или коммит.
New source is downloaded. Build it to get vodka.exe. ||| Скачан новый исходный код. Соберите его, чтобы получить vodka.exe.
First launch only: Vodka compiles shaders — this can take tens of minutes (about 30–40 min reported on a 16 GB card); loads are slow, don't close it. If the screen stays grey/idle after compiling, press Enter in the game window once. ||| Только при первом запуске: Vodka компилирует шейдеры — это может занять десятки минут (около 30–40 мин на карте с 16 ГБ); загрузка медленная, не закрывайте. Если после компиляции экран остаётся серым или ничего не происходит, нажмите один раз Enter в окне игры.
Larpcity in Larp Based ||| Larpcity в Larp Based
Original CNF in Larp Based ||| Оригинальный CNF в Larp Based
Larp-AMD in Larp Based ||| Larp-AMD в Larp Based
Built from source (Stable or Select Version) ||| Собран из исходников (стабильная или выбранная версия)
Gimzzy - Based Larp-CNF Runner ||| Gimzzy - Larp-CNF раннер на основе Larp
Vodka Mods Folder ||| Папка модов Vodka
The mods folder inside the Vodka folder (%LOCALAPPDATA%\larp\mods by default). Vodka loads every .dll and .asi in it at the next start. It also loads the mods in the mods folder beside vodka.exe, which is not shown here. The folder cannot be changed here. ||| Папка модов внутри папки Vodka (по умолчанию %LOCALAPPDATA%\larp\mods). Vodka загружает все .dll и .asi из неё при следующем запуске. Также загружаются моды из папки mods рядом с vodka.exe, которая здесь не показана. Папку здесь изменить нельзя.
Gimzzy Mods Folder ||| Папка модов Gimzzy
The mods folder inside the Gimzzy folder. The launcher does not create it. The folder cannot be changed here. ||| Папка модов внутри папки Gimzzy. Лаунчер её не создаёт. Папку здесь изменить нельзя.
Gimzzy does not load mods yet. Files in this folder have no effect. ||| Gimzzy пока не загружает моды. Файлы в этой папке ни на что не влияют.
Pipeline / shared cache for Vodka ||| Конвейер / общий кэш для Vodka
Interface size ||| Размер интерфейса
# Play time
Play time ||| Время в игре
No play time yet. It is counted from Play until the game closes. ||| Времени в игре пока нет. Оно считается от нажатия «Играть» до закрытия игры.
{n0} h {n1} min ||| {n0} ч {n1} мин
{n0} h ||| {n0} ч
{n0} min ||| {n0} мин
less than a minute ||| меньше минуты
Played: {0} ||| Сыграно: {0}
In all: {0} ||| Всего: {0}
Running now ||| Запущено сейчас
Last played {0} ||| Последний запуск {0}
Played {0} this time, {1} in all. ||| В этот раз сыграно {0}, всего {1}.
# Start from a shortcut (--play)
Quick Play is not set up yet. Set it up on Home first. ||| Быстрая игра ещё не настроена. Сначала настройте её на главной.
{0} is not installed. Install it on the Larp Based page first. ||| {0} не установлен. Сначала установите его на странице Larp Based.
{0} is not installed. Install it in the launcher first. ||| {0} не установлен. Сначала установите его в лаунчере.
There is no runner called '{0}'. Use cnf-original, cnf-community, cnf-amd, cnf-gimzzy, quickplay or a runner's id (vodka, sandbar, ...). ||| Раннера с именем '{0}' нет. Используйте cnf-original, cnf-community, cnf-amd, cnf-gimzzy, quickplay или id раннера (vodka, sandbar, ...).
# Discord button
Discord ||| Discord
Join our Discord for support ||| Присоединяйтесь к нашему Discord, чтобы получить помощь
# Portwatch Mods
Browse Portwatch mods ||| Посмотреть моды Portwatch
Portwatch Mods ||| Моды Portwatch
Search mods or creators ||| Поиск модов и авторов
All categories ||| Все категории
Most liked ||| Самые популярные
Newest ||| Сначала новые
Mod menus ||| Меню модов
Script hooks ||| Хуки скриптов
Graphics ||| Графика
Fun ||| Развлечения
Multiplayer ||| Сетевая игра
Launchers ||| Лаунчеры
Other ||| Прочее
Choose a runner ||| Выберите раннер
No eligible runners ||| Нет подходящих раннеров
Only reported working ||| Только работающие по отзывам игроков
Creator’s page ↗ ||| Страница автора ↗
Compatibility ||| Совместимость
Positive reports / total reports ||| Положительные отчёты / все отчёты
No compatibility reports yet. ||| Отчётов о совместимости пока нет.
Reported working ||| По отзывам работает
No reports for this runner. Check compatibility with the creator. ||| Для этого раннера нет отчётов. Уточните совместимость у автора.
Compatibility is uncertain. Check the creator’s instructions. ||| Совместимость под вопросом. Прочитайте инструкции автора.
Choose a runner in the built-in installer. ||| Выберите раннер во встроенном установщике.
Follow the creator’s setup instructions for this project. ||| Следуйте инструкциям автора по настройке проекта.
Install a supported runner, then refresh. ||| Установите поддерживаемый раннер и обновите список.
Choose a runner to review the install. ||| Выберите раннер для проверки установки.
Open installer ||| Открыть установщик
Review install ||| Проверить установку
View project ||| Открыть проект
Review installation ||| Проверка установки
Only install mods from creators you trust. Mods can run code when you start the runner. ||| Устанавливайте моды только от авторов, которым доверяете. Моды могут выполнять код при запуске раннера.
Files to add ||| Добавляемые файлы
Existing files will not be replaced. ||| Существующие файлы не будут заменены.
VIctory runners share their mods folder. ||| Раннеры VIctory используют общую папку модов.
No matching mods. Try a different search or filter. ||| Моды не найдены. Измените запрос или фильтр.
See the creator’s page for details. ||| Подробности на странице автора.
Loading Portwatch mods… ||| Загрузка модов Portwatch…
Live reports are unavailable. Showing Portwatch’s published catalog. ||| Свежие отчёты недоступны. Показан опубликованный каталог Portwatch.
Could not load the Portwatch catalog. ||| Не удалось загрузить каталог Portwatch.
Checking the latest release… ||| Проверка последнего выпуска…
Choose the release file for your runner. ||| Выберите файл выпуска для своего раннера.
Downloading and checking files… ||| Загрузка и проверка файлов…
Installing… ||| Установка…
Cancelled. ||| Отменено.
The request timed out. Try again. ||| Время ожидания истекло. Повторите попытку.
No published release was found. Open the creator’s page. ||| Нет опубликованных выпусков. Откройте страницу автора.
No supported release file with a SHA-256 was found. Open the creator’s page. ||| Не найден поддерживаемый файл с SHA-256. Откройте страницу автора.
This package needs a custom setup. Open the creator’s page for installation instructions. ||| Пакет требует особой настройки. Инструкции по установке есть на странице автора.
The runner changed or is busy. Check the selection and try again. ||| Раннер изменился или занят. Проверьте выбор и повторите попытку.
This file already exists. No existing files will be replaced. ||| Этот файл уже существует. Существующие файлы не будут заменены.
Install VISE with the required plugins in this runner first. ||| Сначала установите VISE с нужными плагинами в этот раннер.
This package needs ViceHook in the runner’s mods folder. ||| Для этого пакета нужен ViceHook в папке модов раннера.
This ASI needs a single identifiable loader. Check the creator’s instructions for VISE or ViceHook. ||| Для этого ASI нужен один распознанный загрузчик. Прочитайте инструкции автора по VISE или ViceHook.
The download does not match GitHub’s SHA-256. No files were installed. ||| SHA-256 не совпадает со значением на GitHub. Файлы не установлены.
GitHub is limiting requests. Try again later or open the creator’s page. ||| GitHub ограничивает запросы. Повторите попытку позже или откройте страницу автора.
This runner has no dedicated mods folder. Check its settings or use the creator’s instructions. ||| У раннера нет отдельной папки модов. Проверьте настройки или прочитайте инструкции автора.
Wait for the current operation or game to finish. ||| Дождитесь завершения текущей операции или игры.
Adds one shortcut to Steam that opens the launcher. Steam must be closed while it is added. ||| Добавляет один ярлык в Steam, который открывает лаунчер. Steam должен быть закрыт во время добавления.
Adds your own station to the radio wheel: local music, YouTube, Plex or Spotify. Install runs the author's installer for each chosen runner (VISE is installed too if it is missing). Delete keeps your music and settings. VISE is removed too when no other mod uses it. ||| Добавляет вашу станцию в радиоколесо: локальная музыка, YouTube, Plex или Spotify. «Install» запускает установщик автора для каждого выбранного раннера (VISE тоже устанавливается, если его нет). «Delete» сохраняет вашу музыку и настройки. VISE тоже удаляется, если его не использует ни один другой мод.
Allow Co-Op ||| Разрешить Co-Op
Before you start the game, press Runtime and download the required files. ||| Перед запуском игры нажмите Runtime и скачайте необходимые файлы.
Direct3D Agility SDK is missing. Download it in Runtime to enable Play. ||| Отсутствует Direct3D Agility SDK. Скачайте его в Runtime, чтобы включить Play.
Download a ready-made build from the repository's GitHub releases. Nothing is built. ||| Скачайте готовую сборку из релизов репозитория на GitHub. Ничего не собирается.
Download the runtime files (DLSS, Streamline, FSR, ...) next to vodka.exe. ||| Скачайте файлы среды выполнения (DLSS, Streamline, FSR, ...) рядом с vodka.exe.
Download the runtime files MiniXS uses, into its folder. ||| Скачайте файлы среды выполнения, которые использует MiniXS, в её папку.
Downloads the newest release and runs its installer. ||| Скачивает последний релиз и запускает его установщик.
Downloads the newest stable MiniXS.exe. ||| Скачивает последний стабильный MiniXS.exe.
Drop a runner folder to use it ||| Перетащите папку раннера, чтобы использовать его
For Darner, enable mods when asked during install. You can also change Load mods under Game Settings → Other settings → Tools. Restart the game, then press F8. ||| Для Darner включите моды, когда система попросит при установке. Также можно изменить Load mods в Game Settings → Other settings → Tools. Перезапустите игру, затем нажмите F8.
Found automatically: %LOCALAPPDATA%\larp\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Найдено автоматически: %LOCALAPPDATA%\larp\data\<TITLE_ID>\saves. Идентификатор титула отличается на каждом компьютере, поэтому лаунчер находит его сам. Папку здесь нельзя изменить.
Game settings: to change the game's settings, press F10 in the game. ||| Настройки игры: чтобы изменить настройки игры, нажмите F10 в игре.
Gameplay mod for VIctory, darner and the larp runners. Install asks which runner it is for. ||| Игровой мод для VIctory, darner и раннеров larp. При установке спрашивается, для какого раннера он нужен.
Install Stable ||| Установить Stable
Install latest release ||| Установить последний релиз
Keyboard and mouse controls for Vodka, through the release's own installer. Install downloads the newest release and checks it. ||| Управление клавиатурой и мышью для Vodka через собственный установщик релиза. «Install» скачивает последний релиз и проверяет его.
More runners will be added in the future. ||| В будущем будут добавлены и другие раннеры.
Music folder ||| Папка с музыкой
New Mods ||| Новые моды
Nothing is copied, moved or downloaded. ||| Ничего не копируется, не перемещается и не скачивается.
Open the LarpCity error guide ||| Открыть справочник ошибок LarpCity
Pick any release, pre-releases included. ||| Выберите любой релиз, включая предварительные.
Remove truekeys from Vodka ||| Удалить truekeys из Vodka
Steam shows this name for the Americas Launcher shortcut. Click Add your runner to steam again after changing it. ||| Steam показывает это имя для ярлыка Americas Launcher. После изменения снова нажмите Add your runner to steam.
The commit of the latest GitHub release (recommended). ||| Коммит последнего релиза GitHub (рекомендуется).
The newest release with a Windows zip or exe. ||| Самый новый релиз с zip или exe для Windows.
Unlock notifications, a progress list and the 100% checklist. Installs Achievements.dll into the runners you choose: Vodka, Community CNF-Larp, Larp-AMD and MiniXS. Press F11 in the game to see the list. ||| Уведомления о разблокировке, список прогресса и чек-лист 100%. Устанавливает Achievements.dll в выбранные раннеры: Vodka, Community CNF-Larp, Larp-AMD и MiniXS. Нажмите F11 в игре, чтобы увидеть список.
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
original ||| оригинал
portwatch-vi.xyz ||| portwatch-vi.xyz
runnerNew ||| runnerNew
series-s ||| series-s
series-x ||| series-x
ultraperformance ||| ultraperformance
vodka ||| vodka
zh-Hans ||| zh-Hans
zh-Hant ||| zh-Hant
Changes are saved at once. The game reads most of them while it runs. ||| Изменения сохраняются сразу. Игра читает большинство из них во время работы.
Choose a SumoNoir Achievements version to download: ||| Выберите версию SumoNoir Achievements для загрузки:
Choose a Vice Mod + Custom Radio version to download: ||| Выберите версию Vice Mod + Custom Radio для загрузки:
Choose the folder that has {0} ||| Выберите папку, в которой есть {0}
Choose the parent folder of Vodka's data, cache or mods folder. ||| Выберите родительскую папку для папки данных, кэша или модов Vodka.
Close Steam first, then try again. Steam rewrites its shortcut file while it runs, so the change would be lost. ||| Сначала закройте Steam, затем попробуйте снова. Steam перезаписывает свой файл ярлыков во время работы, поэтому изменение будет потеряно.
Close the game first, then install or remove truekeys. ||| Сначала закройте игру, затем установите или удалите truekeys.
Close the game first. A save cannot be restored while a game is running. ||| Сначала закройте игру. Сохранение нельзя восстановить, пока игра запущена.
Continue? ||| Продолжить?
Contributions ||| Вклад
Cool Start ||| Cool Start
Cool Start finished. Your save exports, data, mods and custom folders were kept. ||| Cool Start завершён. Экспорт сохранений, данные, моды и пользовательские папки сохранены.
Could not download Kerosene:  ||| Не удалось скачать Kerosene: 
Could not download Menyoo DX12:  ||| Не удалось скачать Menyoo DX12: 
Could not download Vice Mod + Custom Radio:  ||| Не удалось скачать Vice Mod + Custom Radio: 
Could not get the Vice Mod + Custom Radio installer to remove it:  ||| Не удалось получить установщик Vice Mod + Custom Radio для удаления: 
Could not install SumoNoir Achievements:  ||| Не удалось установить SumoNoir Achievements: 
Could not move the MiniXS folder:  ||| Не удалось переместить папку MiniXS: 
Could not move the Vodka folder:  ||| Не удалось переместить папку Vodka: 
Could not open the music folder:  ||| Не удалось открыть папку с музыкой: 
Could not open truekeys.ini:  ||| Не удалось открыть truekeys.ini: 
Could not read the SumoNoir Achievements release page:  ||| Не удалось прочитать страницу релизов SumoNoir Achievements: 
Could not read the SumoNoir Achievements releases:  ||| Не удалось прочитать релизы SumoNoir Achievements: 
Could not read the Vice Mod + Custom Radio release page:  ||| Не удалось прочитать страницу релизов Vice Mod + Custom Radio: 
Could not read the Vice Mod + Custom Radio releases:  ||| Не удалось прочитать релизы Vice Mod + Custom Radio: 
Could not start the Kerosene script:  ||| Не удалось запустить скрипт Kerosene: 
Could not start the Menyoo installer:  ||| Не удалось запустить установщик Menyoo: 
Could not start the Vice Mod + Custom Radio installer:  ||| Не удалось запустить установщик Vice Mod + Custom Radio: 
Delete Achievements.dll from:  ||| Удалить Achievements.dll из: 
Download the runtime files that Vodka uses. "Download all" puts every file next to vodka.exe. ||| Скачайте файлы среды выполнения, которые использует Vodka. "Download all" кладёт каждый файл рядом с vodka.exe.
Enable mods for Darner? Darner will load every DLL in its mods folder the next time it starts. ||| Включить моды для Darner? Darner загрузит каждую DLL из своей папки модов при следующем запуске.
Install Achievements.dll into: ||| Установить Achievements.dll в:
Install an older SumoNoir Achievements ||| Установить более старую версию SumoNoir Achievements
Install an older Vice Mod + Custom Radio ||| Установить более старую версию Vice Mod + Custom Radio
Install into the plugins folder of: ||| Установить в папку плагинов:
Installs on this PC ||| Установка на этот ПК
Kerosene is not installed for any runner. ||| Kerosene не установлен ни для одного раннера.
Larp build (not recognised) ||| Сборка larp (не распознана)
LarpCity ·  ||| LarpCity · 
Move Vodka folder ||| Переместить папку Vodka
No SumoNoir Achievements release with an Achievements.dll was found. ||| Не найдено ни одного релиза SumoNoir Achievements с Achievements.dll.
No Vice Mod + Custom Radio release with  ||| Не найдено ни одного релиза Vice Mod + Custom Radio с 
No default builds or caches to remove. Custom folders are kept. ||| Нет стандартных сборок или кэшей для удаления. Пользовательские папки сохраняются.
No larp or Vodka runner with its game exe was found. Set the runner's folder first (under its Play button). ||| Не найдено ни одного раннера larp или Vodka с exe игры. Сначала укажите папку раннера (под его кнопкой Play).
No releases with a Windows zip or exe were found. ||| Не найдено ни одного релиза с zip или exe для Windows.
No runner has a saves folder yet. Start a runner once so its saves folder (data\TITLE_ID\saves) is created. ||| У раннеров пока нет папки сохранений. Запустите раннер один раз, чтобы создалась его папка сохранений (data\TITLE_ID\saves).
No runner was found in that folder. Drop the folder that holds the runner's .exe. ||| В этой папке раннер не найден. Перетащите папку, в которой лежит .exe раннера.
No runner with its game exe was found. Install the runner first, then try again. ||| Раннер с exe игры не найден. Сначала установите раннер, затем попробуйте снова.
No runner with its game exe was found. Set the runner's folder first (under its Play button). ||| Раннер с exe игры не найден. Сначала укажите папку раннера (под его кнопкой Play).
No saves were found in that folder. Choose a saves folder, the data folder that holds TITLE_ID\saves, or the runner folder that holds data. ||| В этой папке сохранения не найдены. Выберите папку сохранений, папку data с TITLE_ID\saves или папку раннера с data.
Nothing found. Drag the runner's folder onto the launcher instead. ||| Ничего не найдено. Перетащите папку раннера на лаунчер.
Pick a place outside the Vodka folder. ||| Выберите место вне папки Vodka.
Portable mode needs a writable folder. Move the launcher to a folder you can write to. ||| Портативному режиму нужна папка с правом записи. Переместите лаунчер в папку, в которую можно писать.
Remove truekeys from the game folder? Its truekeys.ini (your key bindings) is deleted too. Copy that file first if you want to keep it. ||| Удалить truekeys из папки игры? Его truekeys.ini (ваши привязки клавиш) тоже будет удалён. Сначала скопируйте этот файл, если хотите его сохранить.
Restore this save into  ||| Восстановить это сохранение в 
Search finished. ||| Поиск завершён.
Set the game first (its folder and game.exe). truekeys goes into the game's folder. ||| Сначала укажите игру (её папку и game.exe). truekeys помещается в папку игры.
Several runners use this folder. Check the folder shown under each runner's Play button before deleting it. ||| Этой папкой пользуются несколько раннеров. Перед удалением проверьте папку, показанную под кнопкой Play каждого раннера.
Something went wrong. The launcher stays open; restart it if it does not behave as expected. The details are also in crash.log. ||| Что-то пошло не так. Лаунчер остаётся открытым; перезапустите его, если он работает не так, как ожидается. Подробности также есть в crash.log.
That folder is gone. ||| Эта папка исчезла.
The Vodka folder was moved to:  ||| Папка Vodka перемещена в: 
The current save there is backed up first, then replaced. The replaced folder is also kept as saves.replaced until the next restore or install. ||| Текущее сохранение там сначала копируется в резерв, затем заменяется. Заменённая папка сохраняется как saves.replaced до следующего восстановления или установки.
The game has not created its settings file yet. Start the game once (Launch Game), then open Game Settings again. ||| Игра ещё не создала свой файл настроек. Запустите игру один раз (Launch Game), затем снова откройте Game Settings.
The game is in more than one folder. Choose the one to play; you can change it in Settings. ||| Игра находится в нескольких папках. Выберите ту, в которой играть; это можно изменить в Settings.
The game was not found. Choose the Game Folder and Game Executable yourself. ||| Игра не найдена. Выберите Game Folder и Game Executable вручную.
The launcher does not know this build. Choose the page that should run it. Install or Update on that page would replace its files, and the launcher asks before it does. ||| Лаунчер не знает эту сборку. Выберите страницу, которая должна её запускать. Install или Update на этой странице заменит её файлы, и лаунчер спросит перед этим.
The minixs folder in that location is not empty. Pick another folder. ||| Папка minixs в этом месте не пуста. Выберите другую папку.
The save folder is gone. Start Vodka once, then press Refresh. ||| Папка сохранений исчезла. Запустите Vodka один раз, затем нажмите Refresh.
The save folder is gone. Start a Victory based runner once, then press Refresh. ||| Папка сохранений исчезла. Запустите один раз раннер на основе Victory, затем нажмите Refresh.
The save folder is gone. Start the runner once, then press Refresh. ||| Папка сохранений исчезла. Запустите раннер один раз, затем нажмите Refresh.
The setup was not completed: configure did not finish. Check the log, then choose this CNF version in Quick Play again to run configure again. ||| Настройка не завершена: configure не закончил работу. Проверьте журнал, затем снова выберите эту версию CNF в Quick Play, чтобы запустить configure.
This backup is locked. ||| Эта резервная копия заблокирована.
This replaces the runner files in a folder you chose yourself: ||| Это заменит файлы раннера в папке, которую вы выбрали сами:
This runs the program below with nvprofile. It changes the NVIDIA driver profile for vodka.exe and any other applications sharing it. The setting stays after uninstalling Vodka. ||| Это запускает программу ниже через nvprofile. Изменяется профиль драйвера NVIDIA для vodka.exe и любых других приложений, которые его используют. Настройка остаётся после удаления Vodka.
This truekeys release has no SHA-256 list, so its download cannot be checked. Install it anyway? ||| В этом релизе truekeys нет списка SHA-256, поэтому скачивание нельзя проверить. Всё равно установить?
This victory.exe does not say which runner it is. Choose the runner that should use it. ||| Этот victory.exe не указывает, для какого он раннера. Выберите раннер, который должен его использовать.
To add a CNF folder you downloaded yourself, click Choose folder under the Play button, or drop the folder onto the launcher. ||| Чтобы добавить папку CNF, которую вы скачали сами, нажмите Choose folder под кнопкой Play или перетащите папку на лаунчер.
Use this folder for {0}? ||| Использовать эту папку для {0}?
VISE was not removed, because its installer could not be downloaded:  ||| VISE не удалён, так как его установщик не удалось скачать: 
VIctory build (not recognised) ||| Сборка VIctory (не распознана)
Vodka now uses  ||| Vodka теперь использует 
Wait for the current operation or game to finish before changing a Custom Runner. ||| Дождитесь завершения текущей операции или игры, прежде чем менять Custom Runner.
Wait for the current operation or game to finish before changing the folder. ||| Дождитесь завершения текущей операции или игры, прежде чем менять папку.
Wait for the current operation or game to finish before deleting files. ||| Дождитесь завершения текущей операции или игры, прежде чем удалять файлы.
Wait for the current operation or game to finish before resetting storage. ||| Дождитесь завершения текущей операции или игры, прежде чем сбрасывать хранилище.
Which CNF version should Quick Play use? ||| Какую версию CNF должен использовать Quick Play?
Which copy of the game? ||| Какая копия игры?
Which runner is Kerosene for? ||| Для какого раннера Kerosene?
Which runner is Menyoo for? ||| Для какого раннера Menyoo?
Which runner is this? ||| Это какой раннер?
You can change it in Settings. ||| Это можно изменить в Settings.
You have ||| У вас
Your game was found and selected: ||| Ваша игра найдена и выбрана:
is ready to install ||| готов к установке
truekeys is not installed in the game folder yet. ||| truekeys ещё не установлен в папку игры.
{0} is not in that folder. Pick the folder that holds its .exe. ||| {0} нет в этой папке. Выберите папку, в которой находится его .exe.
# ---- CNF page: VODKA and MiniXS extras, long-stall watchdog
Keep the game running through long stalls (turn off the 30-second watchdog) ||| Не закрывать игру при долгих зависаниях (выключить 30-секундный watchdog)
The game closes itself when no frame comes for 30 seconds, as a crash at +0x23cf683. Turned off (LARP_TITLE_WATCHDOG=0), a long hitch can pass, but a graphics card that has really hung leaves the game frozen until you press Stop. Kept for this runner, from the next start. ||| Игра закрывается сама, если 30 секунд не приходит ни одного кадра, — это выглядит как сбой по адресу +0x23cf683. Если выключить (LARP_TITLE_WATCHDOG=0), долгая заминка может пройти, но если видеокарта действительно зависла, игра останется замёрзшей, пока вы не нажмёте «Остановить». Сохраняется для этого раннера, со следующего запуска.
Resolution ||| Разрешение
Runtime ||| Среда выполнения
Download the files this runner needs beside its exe (Direct3D 12, DLSS, Streamline, FSR ...). ||| Скачивает файлы, которые нужны этому раннеру рядом с его exe (Direct3D 12, DLSS, Streamline, FSR...).
Writes a text file with your system, graphics card and driver, this runner's version and settings, and the end of its log. Your user name is left out. Attach it to a bug report. ||| Записывает текстовый файл с вашей системой, видеокартой и драйвером, версией и настройками этого раннера и концом его журнала. Имя пользователя не включается. Приложите его к отчёту об ошибке.
skuza's larp fork, NVIDIA RTX only ||| форк larp от skuza, только NVIDIA RTX
lowest VRAM and RAM, NVIDIA and AMD ||| меньше всего VRAM и RAM, NVIDIA и AMD
# ---- runner uninstall, one launcher update at a time
Uninstall this runner ||| Удалить этот раннер
Removes this runner's program files, cache and logs. Your saves and settings (data), mods, options.ini, controls.ini and game-dir.txt stay, so installing it again finds them. ||| Удаляет файлы программы, кэш и журналы этого раннера. Ваши сохранения и настройки (data), моды, options.ini, controls.ini и game-dir.txt остаются, и повторная установка их найдёт.
{0} is not installed. ||| {0} не установлен.
Uninstall {0}? These are removed from {1}: ||| Удалить {0}? Из {1} будет удалено:
Your saves and settings (data), mods, options.ini, controls.ini and game-dir.txt stay, so installing it again finds them. ||| Ваши сохранения и настройки (data), моды, options.ini, controls.ini и game-dir.txt остаются, и повторная установка их найдёт.
{0} could not be uninstalled completely: {1} ||| Не удалось полностью удалить {0}: {1}
The update is already downloading; the launcher restarts when it is done. ||| Обновление уже скачивается; лаунчер перезапустится, когда оно закончится.
# ---- Larp Based page and the regrouped sidebar
Backups ||| Резервные копии
Runners built on larp. Pick one. ||| Раннеры на основе larp. Выберите один.
Already have it? ||| Уже есть?
Use the copy on your PC instead of downloading it again. ||| Используйте копию на вашем ПК вместо повторной загрузки.
VODKA Launcher › ||| Лаунчер VODKA ›
VODKA's own launcher and which runtimes are in its folder. ||| Собственный лаунчер VODKA и среды выполнения в его папке.
Game settings ||| Настройки игры
Running ||| Запущен
Working ||| В работе
Update available ||| Доступно обновление
# ---- Vodka-RDNA on Larp Based
VODKA for AMD Radeon cards ||| VODKA для видеокарт AMD Radeon
VODKA replacement shaders (latest, from gtahub skuza/vodka) ||| Заменяющие шейдеры VODKA (последние, из gtahub skuza/vodka)
# ---- VODKA's game options
Weather fix ||| Исправление погоды
Allow tearing ||| Разрешить разрывы
Async compute ||| Асинхронные вычисления
Rain fix ||| Исправление дождя
Skip intro ||| Пропустить заставку
VODKA options ||| Параметры VODKA
# ---- VarIable Weather Everywhere, FasterMP
Weather settings ||| Настройки погоды
Hosting guide ||| Руководство по хостингу
Turned off while VarIable Weather Everywhere is installed for this runner (Mods page). ||| Отключено, пока для этого раннера установлен VarIable Weather Everywhere (страница Mods).
# ---- Welcome setup, DLSS 5, Auto Save
Welcome to ||| Добро пожаловать в
Let's begin ||| Начнём
Setup your Runner ||| Настройка вашего runner
How to use ||| Как пользоваться
Select your language ||| Выберите язык
The game exe must be directly inside the game folder. If it is not, first move the game exe into the game folder. ||| Exe игры должен находиться прямо в папке игры. Если это не так, сначала переместите exe игры в папку игры.
You can choose them on the first page of this setup. ||| Выбрать их можно на первой странице этой настройки.
Other runners ||| Другие runner
Press Play to start the game with your runner. If you skipped the runner, press Start setup here first. ||| Нажмите «Играть», чтобы запустить игру с вашим раннером. Если вы пропустили раннер, сначала нажмите здесь «Начать настройку».
Add mods to your runners and open their mod folders. ||| Добавляйте моды в раннеры и открывайте их папки модов.
We recommend selecting the game folder and exe. ||| Рекомендуем выбрать папку игры и exe.
Back ||| Назад
Skip ||| Пропустить
Finish ||| Готово
NVIDIA DLSS 5 Neural Rendering 310.9.16 (experimental, about 745 MB) ||| NVIDIA DLSS 5 Neural Rendering 310.9.16 (экспериментально, около 745 МБ)
Downloading DLSS 5 Neural Rendering (about 745 MB)... ||| Скачивается DLSS 5 Neural Rendering (около 745 МБ)...
Welcome to Americas Launcher. This launcher sets up, updates, builds and starts compatibility layers for Xbox Series X|S (GDK) games on Linux. It is meant only for games you legally own, unpacked on your own PC. Americas Launcher does not include, download or share games, keys or console SDK files. ||| Добро пожаловать в Americas Launcher. Этот лаунчер настраивает, обновляет, собирает и запускает слои совместимости для игр Xbox Series X|S (GDK) на Linux. Он предназначен только для игр, которыми вы владеете законно и которые распакованы на вашем собственном ПК. Americas Launcher не содержит, не скачивает и не распространяет игры, ключи или файлы консольного SDK.
Find game ||| Найти игру
Searching your drives for Xbox Series games... ||| Поиск игр Xbox Series на ваших дисках...
No game found. Choose the game folder and exe yourself. ||| Игра не найдена. Выберите папку игры и exe сами.
Choose the game folder. ||| Выберите папку игры.
Choose the game exe. ||| Выберите exe игры.
Click one of the runners below: Larp Based opens on it and installs it. Other runners opens the Launch page, where the runners built from source are. ||| Нажмите на один из раннеров ниже: Larp Based откроется на нём и установит его. «Другие раннеры» открывает страницу Launch с раннерами, которые собираются из исходного кода.
Install, update and start VODKA, Vodka-RDNA, Larpcity, Gimzzy, MiniXS and the original CNF. ||| Устанавливайте, обновляйте и запускайте VODKA, Vodka-RDNA, Larpcity, Gimzzy, MiniXS и оригинальный CNF.
Install, update and build the other runners. ||| Устанавливайте, обновляйте и собирайте остальные раннеры.
Back up your saves and move them between runners. ||| Делайте резервные копии сохранений и переносите их между раннерами.
Change the game folder, the exe, Proton, the language and more. ||| Меняйте папку игры, exe, Proton, язык и многое другое.
Close the game first: its saves folder cannot be changed while it runs. ||| Сначала закройте игру: её папку сохранений нельзя менять, пока она запущена.
Install cancelled: a game was started while the save was downloading. ||| Установка отменена: во время загрузки сохранения была запущена игра.
Install cancelled. ||| Установка отменена.
No saves were installed. ||| Сохранения не были установлены.
# ---- Darner and FoxHound pages
Standalone ||| Отдельные
Runners that run on their own, without larp. Pick one. ||| Раннеры, которые работают сами по себе, без larp. Выберите один.
by TrustNo1-Coder, best with NVIDIA ||| от TrustNo1-Coder, лучше всего с NVIDIA
by readmet3xt-lab, own settings window ||| от readmet3xt-lab, своё окно настроек
# ---- Play time, out-of-date warning, Now Playing and the game screen
Nothing played yet. The time each runner runs from the launcher shows here. ||| Пока ничего не сыграно. Здесь видно, сколько каждый раннер работал из лаунчера.
In all: ||| Всего:
Your launcher is very out of date ||| Ваш лаунчер сильно устарел
Several releases came out since this one. Update to get their fixes for the runners. ||| С этой версии вышло несколько релизов. Обновитесь, чтобы получить их исправления для раннеров.
Hide until the next start ||| Скрыть до следующего запуска
A game is running. Stop it first (Now Playing bar at the bottom). ||| Игра уже запущена. Сначала остановите её (панель «Сейчас играет» внизу).
NOW PLAYING ||| СЕЙЧАС ИГРАЕТ
Game screen ||| Экран игры
■  Stop ||| ■  Стоп
Runner page ||| Страница раннера
This session ||| Эта сессия
Played in all ||| Сыграно всего
Shortcuts ||| Быстрые действия
Saves folder ||| Папка сохранений
Runner folder ||| Папка раннера
In the game: F9 shows the performance panel on the larp runners, F10 (larp) or F1 (Darner) the settings menu. ||| В игре: F9 показывает панель производительности у раннеров larp, F10 (larp) или F1 (Darner) — меню настроек.
Session details ||| Подробности сессии
Live log ||| Журнал в реальном времени
Live log: this game was not started from the launcher, so its log is not here. ||| Журнал в реальном времени: эта игра запущена не из лаунчера, поэтому её журнала здесь нет.
Started outside the launcher. ||| Запущена не из лаунчера.
Started from the launcher. ||| Запущена из лаунчера.
Version ||| Версия
Program ||| Программа
Saves ||| Сохранения
Install downloads the nvidia-FULL or amd-FULL release from github.com/larpcity/larp, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| Install скачивает релиз nvidia-FULL или amd-FULL с github.com/larpcity/larp, затем запускает configure.cmd в логе ниже. Play запускает series-s.cmd или series-x.cmd.
Shared saves ||| Общие сохранения
Share progress across runners and keep each runner’s original saves. ||| Используйте общий прогресс в разных раннерах, сохранив исходные сохранения каждого из них.
Sharing with {0} ||| Общий прогресс с {0}
Shared progress is kept. Turn on to resume or change runners. ||| Общий прогресс сохранён. Включите общий доступ, чтобы продолжить или изменить набор раннеров.
Shared save folder ||| Папка общих сохранений
View saves ||| Показать сохранения
Choose runners ||| Выбор раннеров
Choose at least two runners for the same game. All saves from the starting runner will be copied. ||| Выберите не менее двух раннеров для одной игры. Все сохранения исходного раннера будут скопированы.
Use compatible save versions. The launcher does not merge or convert saves. ||| Используйте совместимые версии сохранений. Лаунчер не объединяет и не преобразует сохранения.
Start here ||| Начать отсюда
Turn on ||| Включить
Resume shared saves ||| Продолжить с общими сохранениями
Choose at least two runners. Progress made while sharing was off stays separate. ||| Выберите не менее двух раннеров. Прогресс, достигнутый при отключённом общем доступе, останется отдельно.
Resume ||| Продолжить
No readable saves ||| Нет доступных для чтения сохранений
Different game title. ||| Другая игра.
Start two runners for the same game and save in at least one of them. ||| Запустите два раннера для одной игры и создайте сохранение хотя бы в одном из них.
Last saved by {0} ||| Последнее сохранение в {0}
Unknown runner ||| Неизвестный раннер
Restore each runner’s original saves? Shared progress will stay in this folder. ||| Восстановить исходные сохранения каждого раннера? Общий прогресс останется в этой папке.
Could not read shared saves. Check the folder and refresh. ||| Не удалось прочитать общие сохранения. Проверьте папку и обновите список.
Finish the interrupted move or restore before playing. ||| Перед игрой завершите прерванный перенос или восстановление.
Turn off sharing to finish restoring the original saves. ||| Отключите общий доступ, чтобы завершить восстановление исходных сохранений.
Windows could not switch save folders for {0}. Close File Explorer tabs and apps using the save folders or their subfolders, then try again. ||| Windows не удалось сменить папку сохранений для {0}. Закройте вкладки Проводника и приложения, использующие папки сохранений или их подпапки, и повторите попытку.
Close the game and wait for save or folder operations to finish first. ||| Закройте игру и дождитесь завершения операций с сохранениями или папками.
The selected runner folder or its shared link changed. ||| Папка выбранного раннера или её ссылка на общие сохранения изменилась.
A saved original already exists. ||| Копия исходных сохранений уже существует.
Shared save backups ||| Резервные копии общих сохранений
Move back to the default folder ||| Вернуть в папку по умолчанию
Move shared saves to this folder? ||| Переместить общие сохранения в эту папку?
Private saves and backup history will stay where they are. ||| Личные сохранения и история резервных копий останутся на месте.
Restore the shared backup from {0}? ||| Восстановить общую резервную копию от {0}?
This replaces shared progress for every participating runner. The launcher will verify a backup first. Private saves stay unchanged. ||| Общий прогресс будет заменён для всех подключённых раннеров. Лаунчер сначала проверит резервную копию. Личные сохранения не изменятся.
Shared saves and the best independent save each get {0} backup slots. ||| Для общих сохранений и лучшего отдельного сохранения доступно по {0} слотов резервного копирования.
Choose a Vise Mod + Custom Radio version to download: ||| Выберите версию Vise Mod + Custom Radio для загрузки:
Could not download Vise Mod + Custom Radio:  ||| Не удалось скачать Vise Mod + Custom Radio: 
Could not get the Vise Mod + Custom Radio installer to remove it:  ||| Не удалось получить установщик Vise Mod + Custom Radio для удаления: 
Could not read the Vise Mod + Custom Radio release page:  ||| Не удалось прочитать страницу релизов Vise Mod + Custom Radio: 
Could not read the Vise Mod + Custom Radio releases:  ||| Не удалось прочитать релизы Vise Mod + Custom Radio: 
Could not start the Vise Mod + Custom Radio installer:  ||| Не удалось запустить установщик Vise Mod + Custom Radio: 
Install an older Vise Mod + Custom Radio ||| Установить более старую версию Vise Mod + Custom Radio
No Vise Mod + Custom Radio release with  ||| Не найдено ни одного релиза Vise Mod + Custom Radio с 
Welcome to Americas Launcher. This launcher automatically sets up, updates, builds, and launches Xbox Series X|S (GDK) compatibility layers. This project is intended only for games you legally own, unpacked on your own PC. Americas Launcher does not include, download, or distribute games, keys, or console SDK files. ||| Добро пожаловать в Americas Launcher. Этот лаунчер автоматически настраивает, обновляет, собирает и запускает слои совместимости Xbox Series X|S (GDK). Проект предназначен только для игр, которыми вы владеете на законных основаниях и которые распакованы на вашем ПК. Americas Launcher не включает, не скачивает и не распространяет игры, ключи или SDK консолей.
Lets Start: ||| Начнём:
Select Game folder and exe: ||| Выберите папку игры и exe:
Install, update and start the other runners. ||| Устанавливайте, обновляйте и запускайте другие раннеры.
Change the game folder, the exe, the language and more. ||| Меняйте папку игры, exe, язык и многое другое.
Set folder and exe ||| Папка и exe
empty ||| пусто
Welcome ||| Добро пожаловать
to ||| в
Xbox console ||| Консоль Xbox
Installing ||| Установка
Install Done ||| Установка завершена
Building ||| Сборка
Build Done ||| Сборка завершена
The install did not finish. Check the log. ||| Установка не завершилась. Проверьте журнал.
The build did not finish. Check the log. ||| Сборка не завершилась. Проверьте журнал.
Building can take 5 to 10 minutes. Please wait. ||| Сборка может занять от 5 до 10 минут. Пожалуйста, подождите.
MiniXS installs its latest stable release. Nothing needs to be built. ||| MiniXS устанавливает последнюю стабильную версию. Собирать ничего не нужно.
Click one of the runners below to set up your runner, or click Other runners to install other runners. ||| Нажмите на один из runner ниже, чтобы настроить свой runner, или на Другие runner, чтобы установить другие runner.
Some files in this runner's source were changed on this PC, and the update changes them too: ||| Некоторые файлы исходного кода этого раннера изменены на этом ПК, и обновление тоже их меняет:
Replace them with the new version? A copy of your files is saved first. ||| Заменить их новой версией? Сначала будет сохранена копия ваших файлов.
Uninstall ||| Удалить
Uninstall this recomp from your device. ||| Удалить этот recomp с устройства.
Uninstall Darner from your device. ||| Удалить Darner с устройства.
Uninstall this CNF runner from your device. ||| Удалить этот CNF-раннер с устройства.
Delete FoxHound's installed files? ||| Удалить установленные файлы FoxHound?
The launcher did not download this copy, so it does not delete it. ||| Лаунчер не скачивал эту копию, поэтому не удаляет её.
VarIable Weather Everywhere ||| VarIable Weather Everywhere
FasterMP ||| FasterMP
More varied weather ||| Более разнообразная погода
When this mod runs, Vodka's own Weather fix setting is turned off. ||| Пока этот мод запущен, собственная настройка Weather fix в Vodka выключена.
Weather Settings ||| Настройки погоды
Opens VarIableWeather.ini in the mods folder. ||| Открывает VarIableWeather.ini в папке модов.
Weather comes in spells: fair weather from the game, then unsettled weather of clouds, rain, thunder and storms. Install asks which runner it is for. Weather Settings edits VarIableWeather.ini (spell lengths, variance, hurricanes). ||| Погода идёт периодами: сначала погода самой игры, затем неустойчивая погода с облаками, дождём, грозой и штормами. Установка спрашивает, для какого раннера мод. Настройки погоды редактируют VarIableWeather.ini (длительность периодов, изменчивость, ураганы).
Press F8 in the game to open the FasterMP menu. Choose a server to join and play together. ||| Нажмите F8 в игре, чтобы открыть меню FasterMP. Выберите сервер и играйте вместе.
Host server ||| Хостить сервер
Opens the hosting guide. ||| Открывает руководство по хостингу.
Multiplayer for Larp: see each other, drive, fight and talk together. Install asks which runner it is for. Host server explains how to run a server. ||| Мультиплеер для Larp: видеть друг друга, ездить, сражаться и общаться вместе. Установка спрашивает, для какого раннера мод. Хостинг сервера объясняет, как его запустить.
Vodka-RDNA ||| Vodka-RDNA
Vodka - AMD Radeon ||| Vodka — AMD Radeon
Theme ||| Тема
Dark ||| Тёмная
Light ||| Светлая
System ||| Системная
Off by default. Turn it on to share one save folder between runners of the same game. Each runner keeps its own settings. ||| По умолчанию выключено. Включите, чтобы раннеры одной игры использовали одну папку сохранений. Каждый раннер сохраняет свои настройки.
""";
}
