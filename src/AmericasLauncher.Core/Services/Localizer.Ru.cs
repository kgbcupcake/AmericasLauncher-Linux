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
Enter the GitHub URL of this Custom Runner first. ||| Сначала введите URL GitHub для этого Custom Runner.
Delete the Quick Play setup? Installed runners and their settings are kept. ||| Удалить настройку быстрой игры? Установленные раннеры и их настройки сохранятся.
Start a new setup? It replaces the current one. ||| Начать новую настройку? Она заменит текущую.
# ---- nvidia page
  by TrustNo1-Coder |||   от TrustNo1-Coder
Formerly Nvidia - VIctory: renamed to Darner, but it still runs the same. Best with Nvidia. Install downloads the newest darner.exe from the Darner releases on Codefloe; Play with Framegen starts it and shows its log below. ||| Раньше назывался Nvidia - VIctory: переименован в Darner, но работает так же. Лучше всего с Nvidia. «Установить» скачивает новейший darner.exe из релизов Darner на Codefloe; «Играть с Framegen» запускает его и показывает лог ниже.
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
Current version ||| Текущая версия
Current version: v{0} ||| Текущая версия: v{0}
Update Now ||| Обновить сейчас
Game Folder ||| Папка игры
Select Game Folder ||| Выбрать папку игры
Game Executable ||| Исполняемый файл игры
Select Game Exe ||| Выбрать exe игры
Custom Runners ||| Свои раннеры
Three slots for your own runners. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| Три слота для ваших раннеров. Введите URL репозитория GitHub без «.git» в конце. Пример: https://github.com/Marvisak/VIctory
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
Installed runners, the pipeline / shader cache and custom folders. Cool Start resets everything. ||| Установленные раннеры, кэш конвейеров / шейдеров и пользовательские папки. Cool Start сбрасывает всё.
Cool Start (Reset) ||| Cool Start (сброс)
Delete all runners, cache, and Americas Launcher local files to start fresh ||| Удалить все раннеры, кэш и локальные файлы Americas Launcher, чтобы начать с чистого листа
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
Select the game exe (Game.exe) ||| Выберите exe игры (Game.exe)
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
Runs standalone. Install downloads the FoxHound zip and unpacks it; Open FoxHound starts Foxhound.exe, which has its own settings window (press F1 in the game for its settings). ||| Работает автономно. Установить скачивает zip FoxHound и распаковывает его; Открыть FoxHound запускает Foxhound.exe, у которого есть своё окно настроек (в игре нажмите F1 для её настроек).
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
Install failed: ||| Установка не удалась:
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
1.5. Get Community Fix ||| 1.5. Получить community fix
3. Game settings ||| 3. Настройки игры
A community patch/fix for larp.exe, but it is not required. When you update the runner normally, you need to apply this patch again. ||| Патч/фикс сообщества для larp.exe, но он не обязателен. Когда вы обновляете runner обычным способом, этот патч нужно применить снова.
(Patch applied) ||| (Патч применён)
(Not applied, but not required) ||| (Не применён, но не обязателен)
Install V ||| Установить V
Delete Community fix ||| Удалить community fix
Change game folder ||| Изменить папку игры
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
Install downloads a FULL build from github.com/larpcity/larp, extracts it and writes game-dir.txt with your Game Folder. Play runs series-s.cmd or series-x.cmd. ||| «Установить» скачивает сборку FULL с github.com/larpcity/larp, распаковывает её и записывает game-dir.txt с папкой игры. «Играть» запускает series-s.cmd или series-x.cmd.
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
""";
}
