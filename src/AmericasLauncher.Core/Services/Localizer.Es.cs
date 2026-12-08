// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Services;

// English text ||| Spanish text. {0}, {1}: any text; {n0}: a number. Lines starting with # are comments.
public static partial class Localizer
{
    private const string EsData = """
# ---- helper profile, logs, sessions page
Shader cache of Wine's helper programs ||| Caché de shaders de los programas auxiliares de Wine
The driver's shader cache is off for explorer.exe and xalia.exe, so the game keeps its cache file. ||| La caché de shaders del controlador está desactivada para explorer.exe y xalia.exe, así que el juego conserva su archivo de caché.
Wine's helper programs (explorer.exe, xalia.exe) each take one of the driver's shader cache files at a start. The game can then get another file than last time and compile its shaders again. A driver profile switches the cache off for those two. ||| Los programas auxiliares de Wine (explorer.exe, xalia.exe) toman cada uno un archivo de la caché de shaders del controlador en cada inicio. El juego puede recibir entonces un archivo distinto al de la última vez y volver a compilar sus shaders. Un perfil del controlador desactiva la caché para esos dos.
~/.nv/nvidia-application-profiles-rc could not be read, so the launcher leaves it alone. The README says what to add by hand. ||| No se pudo leer ~/.nv/nvidia-application-profiles-rc, así que el launcher no lo toca. El README explica qué añadir a mano.
Add the profile ||| Añadir el perfil
Add a profile to NVIDIA's settings file (~/.nv/nvidia-application-profiles-rc) that switches the shader cache off for Wine's explorer.exe and xalia.exe? ||| ¿Añadir al archivo de ajustes de NVIDIA (~/.nv/nvidia-application-profiles-rc) un perfil que desactive la caché de shaders para explorer.exe y xalia.exe de Wine?
What is in the file stays, and a copy of it as it is now is kept beside it. It applies from the next start of the game. ||| Lo que hay en el archivo se conserva, y se guarda al lado una copia tal como está ahora. Se aplica desde el próximo inicio del juego.
LOGS ||| REGISTROS
Show every line in the logs, also the ones every start prints that say nothing about the game (Proton looking for SteamVR, game fixes that were skipped). ||| Mostrar todas las líneas de los registros, también las que cada inicio imprime y no dicen nada sobre el juego (Proton buscando SteamVR, correcciones de juego omitidas).
Every run that was started from this launcher: when, with what, how long, how fast and how it ended. The newest is on top. ||| Cada partida iniciada desde este launcher: cuándo, con qué, cuánto duró, a qué velocidad y cómo terminó. La más reciente está arriba.
No sessions yet. Each run is written down from now on. ||| Aún no hay sesiones. A partir de ahora se anota cada partida.
{n0} sessions, {1} played ||| {n0} sesiones, {1} jugado
1 session, {0} played ||| 1 sesión, {0} jugado
Started ||| Inicio
Runner ||| Runner
Profile ||| Perfil
Length ||| Duración
How it ended ||| Cómo terminó
Error code {n0} ||| Código de error {n0}
Stopped ||| Detenido
Ended well ||| Terminó bien
{0} · with a preload ||| {0} · con precarga
The newest {n0} are shown. ||| Se muestran las {n0} más recientes.
The frame rates are measured by MangoHud: turn it on in Settings > Linux. ||| Los FPS los mide MangoHud: actívalo en Ajustes > Linux.
Frame rates are measured on Linux only (by MangoHud). ||| Los FPS solo se miden en Linux (con MangoHud).
# ---- shader cache check
A shader preload is running on the Darner page. Wait for it to finish, or press Stop there, then start the game. ||| Hay una precarga de shaders en curso en la página de Darner. Espera a que termine, o pulsa «Detener» allí, y luego inicia el juego.
A shader preload is running on the Darner page. Wait for it to finish, or press Stop there, then save the profile. ||| Hay una precarga de shaders en curso en la página de Darner. Espera a que termine, o pulsa «Detener» allí, y luego guarda el perfil.
Darner is running. Stop it on the Darner page first. ||| Darner está en ejecución. Detenlo primero en la página de Darner.
NVIDIA shader cache ||| Caché de shaders de NVIDIA
{0} GB, far over its limit of 4 GB: the game can then build its shaders anew for minutes at every start. Emptying it costs one slow start. ||| {0} GB, muy por encima de su límite de 4 GB: el juego puede volver a crear sus shaders durante minutos en cada inicio. Vaciarla cuesta un inicio lento.
{0} GB of compiled shaders (the limit is 4 GB). ||| {0} GB de shaders compilados (el límite es de 4 GB).
Empty it ||| Vaciarla
Stop the game first: the driver is using its shader cache. ||| Detén primero el juego: el controlador está usando su caché de shaders.
Empty the NVIDIA shader cache? ||| ¿Vaciar la caché de shaders de NVIDIA?
The next start of the game is slow once, while the driver fills it again. Nothing else is lost. ||| El próximo inicio del juego será lento una vez, mientras el controlador la vuelve a llenar. No se pierde nada más.
# ---- sessions, profiles, background preload
Darner build ||| Compilación de Darner
Compare builds ||| Comparar compilaciones
Hide the comparison ||| Ocultar la comparación
How each build ran: its sessions, the time played and, with MangoHud, the frame rate. ||| Cómo funcionó cada compilación: sus sesiones, el tiempo jugado y, con MangoHud, los fotogramas por segundo.
No sessions yet. Each run with Darner is written down from now on. ||| Aún no hay sesiones. A partir de ahora se anota cada partida con Darner.
Sessions ||| Sesiones
Played ||| Jugado
Average fps ||| FPS medios
1% low ||| 1 % más bajo
Ended with an error ||| Terminó con error
Last played ||| Última partida
under a minute ||| menos de un minuto
{n0} h {n1} min ||| {n0} h {n1} min
{n0} min ||| {n0} min
The frame rates are measured by MangoHud: turn it on in Settings > Linux. Runs shorter than 2 minutes and runs that preloaded are left out of them. The build in use is green. ||| Los FPS los mide MangoHud: actívalo en Ajustes > Linux. No cuentan las partidas de menos de 2 minutos ni las que precargaron shaders. La compilación en uso está en verde.
Frame rates are measured on Linux only (by MangoHud). The build in use is green. ||| Los FPS solo se miden en Linux (con MangoHud). La compilación en uso está en verde.
Preload new builds in the background ||| Precargar las compilaciones nuevas en segundo plano
A build you install or add is preloaded right away, without starting the game, so it is ready when you play. Stop ends a preload. ||| Una compilación que instalas o añades se precarga enseguida, sin iniciar el juego, para que esté lista cuando juegues. «Detener» termina la precarga.
Preloading in the background: {0} ({n1} more waiting) ||| Precargando en segundo plano: {0} ({n1} más en espera)
Preloading in the background: {0} ||| Precargando en segundo plano: {0}
Preload ||| Precargar
Waiting ||| En espera
This build waits for its preload: it starts when nothing else is running. ||| Esta compilación espera su precarga: empieza cuando no haya nada más en ejecución.
Makes this build's shaders in the background, without starting the game. Takes several minutes; Stop ends it. ||| Crea los shaders de esta compilación en segundo plano, sin iniciar el juego. Tarda varios minutos; «Detener» lo termina.
Profiles ||| Perfiles
A profile keeps a runner with its start tools and, for Darner, the build and its Game Settings. Play puts all of it in place and starts the game. ||| Un perfil guarda un runner con sus herramientas de inicio y, para Darner, la compilación y sus ajustes del juego. «Jugar» lo aplica todo e inicia el juego.
No profiles yet. Set the launcher up the way you want to play, then save it here. ||| Aún no hay perfiles. Configura el launcher como quieras jugar y guárdalo aquí.
Save the current setup as a profile ||| Guardar la configuración actual como perfil
Puts this profile's runner, build, Game Settings and start tools in place and starts the game. ||| Aplica el runner, la compilación, los ajustes del juego y las herramientas de inicio de este perfil e inicia el juego.
Saves what is set up right now into this profile. ||| Guarda en este perfil lo que está configurado ahora mismo.
Gives this profile another name. ||| Da otro nombre a este perfil.
Deletes this profile. Builds and settings stay as they are. ||| Elimina este perfil. Las compilaciones y los ajustes quedan como están.
New profile ||| Perfil nuevo
Runner: ||| Runner:
The profile keeps what is set up right now: the start tools of Settings > Linux and, for Darner, the build in use and its Game Settings. ||| El perfil guarda lo que está configurado ahora: las herramientas de inicio de Ajustes > Linux y, para Darner, la compilación en uso y sus ajustes del juego.
Install a runner first: a profile is saved from a setup that can start the game. ||| Instala primero un runner: un perfil se guarda a partir de una configuración que puede iniciar el juego.
There is a profile named "{0}" already. Press Update on it, or choose another name. ||| Ya hay un perfil llamado «{0}». Pulsa «Actualizar» en él o elige otro nombre.
Save what is set up right now into "{0}"? ||| ¿Guardar en «{0}» lo que está configurado ahora mismo?
Rename the profile ||| Cambiar el nombre del perfil
Delete the profile "{0}"? ||| ¿Eliminar el perfil «{0}»?
"{0}" was not started. {1} ||| «{0}» no se inició. {1}
Stop the game (or the preload) first. ||| Detén primero el juego (o la precarga).
Its build "{0}" is no longer kept. Choose a build on the Darner page and press Update on the profile. ||| Su compilación «{0}» ya no está guardada. Elige una compilación en la página de Darner y pulsa «Actualizar» en el perfil.
darner.exe is not installed yet. Click Install on the Darner page. ||| darner.exe aún no está instalado. Pulsa «Instalar» en la página de Darner.
There is no runner "{0}" any more. ||| Ya no existe el runner «{0}».
The build "{0}" was not put in use. ||| La compilación «{0}» no se puso en uso.
Its Game Settings could not be written: {0} ||| No se pudieron escribir sus ajustes del juego: {0}
# ---- builds, checks, start tools, report (longer patterns first)
Build in use ||| Compilación en uso
Every darner.exe you install, add or keep in the game folder as darner-NAME.exe is listed here under its own name. Choosing one puts it in the game folder as darner.exe. ||| Cada darner.exe que instalas, añades o guardas en la carpeta del juego como darner-NOMBRE.exe aparece aquí con su propio nombre. Al elegir uno, se coloca en la carpeta del juego como darner.exe.
Manage builds ||| Gestionar compilaciones
Hide the list ||| Ocultar la lista
Roll back ||| Volver a la anterior
Add a build from a file ||| Añadir una compilación desde un archivo
Keeps a darner.exe you built or downloaded yourself as a build you can switch to. ||| Guarda un darner.exe que compilaste o descargaste tú como una compilación a la que puedes cambiar.
Shows every build with its notes, to rename or delete one. ||| Muestra cada compilación con sus notas, para renombrarla o eliminarla.
No build in the game folder: choose one ||| No hay compilación en la carpeta del juego: elige una
Back to the build that was in use before: {0} ||| Volver a la compilación que estaba en uso antes: {0}
{0}   ·   preloaded {1}   ·   last played {2} ||| {0}   ·   precargada el {1}   ·   última partida el {2}
{0}   ·   not preloaded yet   ·   last played {1} ||| {0}   ·   aún sin precargar   ·   última partida el {1}
{0}   ·   preloaded {1} ||| {0}   ·   precargada el {1}
{0}   ·   not preloaded yet ||| {0}   ·   aún sin precargar
In use ||| En uso
Preloaded {0} ||| Precargada el {0}
Not preloaded yet ||| Aún sin precargar
Last played {0}, {n1} min ||| Última partida el {0}, {n1} min
Last started {0} ||| Último inicio el {0}
Release ||| Versión publicada
Found in the game folder ||| Encontrada en la carpeta del juego
Added from a file ||| Añadida desde un archivo
Use ||| Usar
Puts this build in the game folder as darner.exe. ||| Coloca esta compilación en la carpeta del juego como darner.exe.
Mark as preloaded ||| Marcar como precargada
For a build whose shaders you preloaded before the launcher kept track: it is not asked about again. ||| Para una compilación cuyos shaders precargaste antes de que el launcher llevara la cuenta: no se vuelve a preguntar por ella.
Not preloaded ||| Sin precargar
Takes the mark away, for when the shader cache was cleared or the graphics driver changed. ||| Quita la marca, para cuando se borró la caché de shaders o cambió el controlador gráfico.
Rename ||| Renombrar
Gives this build another name. ||| Da otro nombre a esta compilación.
The build in use cannot be deleted here. ||| La compilación en uso no se puede eliminar aquí.
Deletes the kept copy of this build. ||| Elimina la copia guardada de esta compilación.
Stop the game before switching to another build. ||| Detén el juego antes de cambiar a otra compilación.
"{0}" has not been preloaded on this PC yet. Its first start needs a shader preload, which takes several minutes. ||| «{0}» aún no se ha precargado en este PC. Su primer inicio necesita una precarga de shaders, que tarda varios minutos.
Switch to it? ||| ¿Cambiar a ella?
Could not switch to this build: {0} ||| No se pudo cambiar a esta compilación: {0}
Rename the build ||| Renombrar la compilación
Name: ||| Nombre:
Delete the kept copy of "{0}"? ||| ¿Eliminar la copia guardada de «{0}»?
Choose the darner.exe builds to keep ||| Elige las compilaciones de darner.exe que quieres guardar
"{0}" has not been preloaded on this PC yet. Without a preload the game makes its shaders while you play, which stutters. ||| «{0}» aún no se ha precargado en este PC. Sin precarga, el juego crea sus shaders mientras juegas, lo que provoca tirones.
Preload the shaders first? It takes several minutes, then the game starts. ||| ¿Precargar los shaders primero? Tarda varios minutos y después se inicia el juego.
You changed Game Settings but did not save them, so the game would start with the old ones. ||| Cambiaste los Ajustes del juego pero no los guardaste, así que el juego se iniciaría con los anteriores.
Save them now? ||| ¿Guardarlos ahora?
Installed: {0} (build {1}) ||| Instalado: {0} (compilación {1})
No darner.exe in the game folder. Click Install, or Use on a build. ||| No hay darner.exe en la carpeta del juego. Haz clic en Instalar, o en Usar en una compilación.
Starting the preload ||| Iniciando la precarga
Step 1 of 3: translating shaders ||| Paso 1 de 3: traduciendo shaders
Step 2 of 3: building pipelines ||| Paso 2 de 3: creando pipelines
Step 3 of 3: storing the pipelines the game loads first ||| Paso 3 de 3: guardando los pipelines que el juego carga primero
Done. ||| Listo.
Reading what earlier runs left. The first count can take a minute to show. ||| Leyendo lo que dejaron las ejecuciones anteriores. El primer recuento puede tardar un minuto en aparecer.
{0} of {1} files · about a minute left for this step ||| {0} de {1} archivos · queda aproximadamente un minuto para este paso
{0} of {1} files · about {n2} min left for this step ||| {0} de {1} archivos · quedan unos {n2} min para este paso
{0} of {1} files ||| {0} de {1} archivos
{0} of {1} pipelines · about a minute left for this step ||| {0} de {1} pipelines · queda aproximadamente un minuto para este paso
{0} of {1} pipelines · about {n2} min left for this step ||| {0} de {1} pipelines · quedan unos {n2} min para este paso
{0} of {1} pipelines ||| {0} de {1} pipelines
Checks ||| Comprobaciones
What the launcher checks before a start: graphics driver, Direct3D 12, DXC, graphics memory, other runners. ||| Lo que el launcher comprueba antes de un inicio: controlador gráfico, Direct3D 12, DXC, memoria gráfica, otros runners.
✕  Checks: {n0} problem ||| ✕  Comprobaciones: {n0} problema
✕  Checks: {n0} problems ||| ✕  Comprobaciones: {n0} problemas
!  Checks: {n0} to know ||| !  Comprobaciones: {n0} avisos
✓  Checks passed ||| ✓  Comprobaciones superadas
Checks before a start ||| Comprobaciones antes de un inicio
Check again ||| Comprobar de nuevo
Working... ||| Trabajando...
Fix ||| Corregir
umu-run is installed: it starts the runners through Proton. ||| umu-run está instalado: inicia los runners mediante Proton.
umu-run was not found. ||| No se encontró umu-run.
"{0}" is not on this PC yet: umu-run downloads it at the first start, which takes a few minutes. ||| «{0}» aún no está en este PC: umu-run lo descarga en el primer inicio, lo que tarda unos minutos.
Vulkan graphics driver ||| Controlador gráfico Vulkan
Could not be checked: vulkaninfo is not installed (package vulkan-tools). ||| No se pudo comprobar: vulkaninfo no está instalado (paquete vulkan-tools).
Only a software renderer was found ({0}): the graphics card's Vulkan driver is not installed or not working. ||| Solo se encontró un renderizador por software ({0}): el controlador Vulkan de la tarjeta gráfica no está instalado o no funciona.
No Vulkan device was found: install your graphics card's Vulkan driver. ||| No se encontró ningún dispositivo Vulkan: instala el controlador Vulkan de tu tarjeta gráfica.
The Wine prefix does not exist yet: it is set up at the first start (about ten seconds). ||| El prefijo de Wine aún no existe: se crea en el primer inicio (unos diez segundos).
d3d12.dll or d3d12core.dll is missing from the Wine prefix: choose a current GE-Proton in Settings > Linux, or Reset the prefix there. ||| Falta d3d12.dll o d3d12core.dll en el prefijo de Wine: elige un GE-Proton actual en Ajustes > Linux, o restablece allí el prefijo.
The prefix has Wine's own D3D12, which the runners cannot use ("no D3D12 device"): choose a current GE-Proton in Settings > Linux. ||| El prefijo tiene el D3D12 propio de Wine, que los runners no pueden usar ("no D3D12 device"): elige un GE-Proton actual en Ajustes > Linux.
vkd3d-proton is in the Wine prefix. ||| vkd3d-proton está en el prefijo de Wine.
Installed in the Wine prefix. ||| Instalado en el prefijo de Wine.
Not in the Wine prefix. Darner does not need it; the VIctory forks build their overlay shaders with it. ||| No está en el prefijo de Wine. Darner no lo necesita; los forks de VIctory compilan con él los shaders de su overlay.
Install it ||| Instalarlo
DXC shader compiler ||| Compilador de shaders DXC
dxcompiler.dll and dxil.dll are installed. ||| dxcompiler.dll y dxil.dll están instalados.
Not installed: the runner cannot build its shaders and the screen stays black. ||| No está instalado: el runner no puede compilar sus shaders y la pantalla se queda en negro.
Download DXC ||| Descargar DXC
Graphics memory ||| Memoria gráfica
Could not be read from nvidia-smi. ||| No se pudo leer de nvidia-smi.
{0} of {1} GB already in use by other programs. Close programs that use the graphics card (browsers, video, other games) for a smoother game. ||| {0} de {1} GB ya en uso por otros programas. Cierra los programas que usan la tarjeta gráfica (navegadores, vídeo, otros juegos) para que el juego vaya más fluido.
{0} of {1} GB already in use by other programs. ||| {0} de {1} GB ya en uso por otros programas.
Disk space ||| Espacio en disco
Could not be read for the shader cache. ||| No se pudo leer para la caché de shaders.
{n0} GB free for the shader cache. Compiled shaders cannot be kept: free some space. ||| {n0} GB libres para la caché de shaders. Los shaders compilados no se pueden guardar: libera espacio.
{n0} GB free for the shader cache. A full preload can take several GB. ||| {n0} GB libres para la caché de shaders. Una precarga completa puede ocupar varios GB.
{n0} GB free for the shader cache. ||| {n0} GB libres para la caché de shaders.
No other runner open ||| Ningún otro runner abierto
Nothing else is using the graphics card's memory for the game. ||| Nada más está usando la memoria de la tarjeta gráfica para el juego.
Another runner is open ||| Hay otro runner abierto
{0} is still running: the graphics card has no memory for two. ||| {0} sigue en ejecución: la tarjeta gráfica no tiene memoria para dos.
Stop it ||| Detenerlo
The checks found a problem: ||| Las comprobaciones encontraron un problema:
The checks found {n0} problems: ||| Las comprobaciones encontraron {n0} problemas:
The Checks button has a fix for the ones the launcher can fix. Start anyway? ||| El botón Comprobaciones tiene una corrección para los que el launcher puede corregir. ¿Iniciar de todos modos?
START THE GAME WITH ||| INICIAR EL JUEGO CON
MangoHud: an overlay with the frame rate, frame times and the load of the processor and graphics card. ||| MangoHud: una superposición con los fotogramas por segundo, los tiempos de fotograma y la carga del procesador y la tarjeta gráfica.
GameMode: asks the system for its performance settings while the game runs. ||| GameMode: pide al sistema sus ajustes de rendimiento mientras el juego está en marcha.
gamescope: runs the game in its own display session, with these options: ||| gamescope: ejecuta el juego en su propia sesión de pantalla, con estas opciones:
gamescope's own options, for example: -f (fullscreen), -W 2560 -H 1440 (output size), -r 120 (refresh rate). ||| Opciones propias de gamescope, por ejemplo: -f (pantalla completa), -W 2560 -H 1440 (tamaño de salida), -r 120 (frecuencia de actualización).
Not installed, so left out of the start: {0}. Install with your package manager, e.g. sudo dnf install {1} ||| No instalado, por lo que se omite en el inicio: {0}. Instálalo con tu gestor de paquetes, p. ej. sudo dnf install {1}
Saved as soon as you switch them. They apply to every runner at its next start. Inside gamescope, MangoHud is shown by gamescope itself (--mangoapp). ||| Se guardan al cambiarlos. Se aplican a todos los runners en su próximo inicio. Dentro de gamescope, MangoHud lo muestra el propio gamescope (--mangoapp).
Saved as soon as you switch them. They apply to every runner at its next start. ||| Se guardan al cambiarlos. Se aplican a todos los runners en su próximo inicio.
Save report ||| Guardar informe
Writes a file with the last run, the checks and the end of this log: what is needed to find out why a start went wrong. ||| Escribe un archivo con la última ejecución, las comprobaciones y el final de este registro: lo necesario para averiguar por qué falló un inicio.
# ---- sidebar and window
- New Update available ||| - Actualización disponible
Minimize ||| Minimizar
Maximize / Restore ||| Maximizar / Restaurar
Close ||| Cerrar
Github Page ||| Página de GitHub
Home ||| Inicio
Launch ||| Lanzar
Save ||| Partidas
Mods ||| Mods
Port Status ||| Estado del port
Runners ||| Runners
Settings ||| Ajustes
Language ||| Idioma
A new launcher update is available ||| Hay una nueva actualización del launcher
Questions & Requests? ||| ¿Preguntas y sugerencias?
Click here ||| Haz clic aquí
# ---- launch page
Rename this runner ||| Renombrar este runner
Launch options for this runner ||| Opciones de lanzamiento de este runner
Runner Status ||| Estado del runner
Please select a runner ||| Selecciona un runner
Runner Settings ||| Ajustes del runner
GPU: Off ||| GPU: desact.
Console: OFF ||| Consola: NO
Console: N/A ||| Consola: n/d
Choose your graphics card (AMD, Nvidia, or Off). When Off, recommended settings are disabled. ||| Elige tu tarjeta gráfica (AMD, Nvidia o desactivada). Si está desactivada, los ajustes recomendados se desactivan.
Click to cycle between Xbox Series X, Xbox Series S, and OFF for this runner. ||| Haz clic para alternar entre Xbox Series X, Xbox Series S y NO para este runner.
↻  Update Source ||| ↻  Actualizar código
Download or update the runner's source with git. Nothing is built or run. ||| Descarga o actualiza el código fuente del runner con git. No se compila ni se ejecuta nada.
Install / Update ||| Instalar / Actualizar
⚙  Build ||| ⚙  Compilar
Build the source that is already downloaded. The source is not updated. ||| Compila el código ya descargado. El código no se actualiza.
▶  Launch Game ||| ▶  Iniciar juego
Emulator version: - ||| Versión del emulador: -
Emulator version: not installed ||| Versión del emulador: no instalado
Emulator version: unknown ||| Versión del emulador: desconocida
Emulator version: {0} ||| Versión del emulador: {0}
Source: {0} · not built yet ||| Código: {0} · aún sin compilar
Source: {0} · built: {1} ||| Código: {0} · compilado: {1}
Game Folder and Game Exe are not selected. Please select them in Settings. ||| La carpeta del juego y el exe del juego no están seleccionados. Selecciónalos en Ajustes.
Send ||| Enviar
Git is unavailable ||| Git no está disponible
Downloaded, not built ||| Descargado, sin compilar
Not installed ||| No instalado
Checking for updates... ||| Buscando actualizaciones...
Source newer than build ||| Código más reciente que la compilación
Up to date ||| Al día
New update available ||| Actualización disponible
Could not check for updates ||| No se pudo buscar actualizaciones
Best with Both ||| Mejor con ambas
Best with AMD ||| Mejor con AMD
Best with Nvidia ||| Mejor con Nvidia
Best with Unknown ||| Mejor con desconocida
Custom GitHub Repository ||| Repositorio de GitHub personalizado
Green: Runner is installed and up to date. ||| Verde: el runner está instalado y al día.
Red: Runner repository was deleted or is no longer working. ||| Rojo: el repositorio del runner fue eliminado o ya no funciona.
Yellow: New source upstream (Update Source), or downloaded but not built yet (Build). ||| Amarillo: hay código nuevo en el repositorio (Actualizar código) o está descargado pero sin compilar (Compilar).
Yellow: Runner is installed, but an update is available. ||| Amarillo: el runner está instalado, pero hay una actualización disponible.
Black: Runner is not built yet. ||| Negro: el runner aún no está compilado.
Black: Runner is not installed yet. ||| Negro: el runner aún no está instalado.
# ---- home
Welcome to Americas Launcher ||| Te damos la bienvenida a Americas Launcher
Install a runner, choose your settings and launch your own copy of the game. The Launcher is free and will always remain free. ||| Instala un runner, elige tus ajustes y lanza tu propia copia del juego. El launcher es gratuito y siempre lo será.
Quick Play ||| Juego rápido
Start setup ||| Iniciar configuración
Check Update ||| Buscar actualización
Build ||| Compilar
Play ||| Jugar
Update ||| Actualizar
Quick Play settings ||| Ajustes de juego rápido
Change Settings ||| Cambiar ajustes
New Setup ||| Nueva configuración
Delete Setup ||| Eliminar configuración
Planned / Future Updates ||| Actualizaciones planificadas / futuras
•  More launcher languages will be added over time (English, Russian, Spanish, French, Turkish, Polish, Portuguese and Simplified Chinese are already available). ||| •  Se añadirán más idiomas al launcher (ya están disponibles inglés, ruso, español, francés, turco, polaco, portugués y chino simplificado).
•  The Kelvaroq runner will be added. It is still being built by its own developer and will be added here once it is published. ||| •  Se añadirá el runner Kelvaroq. Su desarrollador todavía lo está creando y se añadirá aquí cuando se publique.
•  Runner updates will be supported, and the launcher will be kept up to date with them. ||| •  Se admitirán las actualizaciones de los runners, y el launcher se mantendrá al día con ellas.
Release Notes ||| Notas de la versión
Buy me a coffee ||| Invítame a un café
Runner: {0}. Check Update, Build, then Play. ||| Runner: {0}. Buscar actualización, Compilar y luego Jugar.
Set up once: pick a runner and its settings. After that it is just Check Update, Build and Play. ||| Configúralo una vez: elige un runner y sus ajustes. Después solo queda Buscar actualización, Compilar y Jugar.
Darner has nothing to build: Update downloads darner.exe. ||| Darner no tiene nada que compilar: Actualizar descarga darner.exe.
Setup saved. Press Check Update. ||| Configuración guardada. Pulsa Buscar actualización.
This setup uses the build "{0}". There is nothing to update. ||| Esta configuración usa la compilación «{0}». No hay nada que actualizar.
The build "{0}" is no longer kept. Use the gear > New Setup. ||| La compilación «{0}» ya no se conserva. Usa el engranaje > Nueva configuración.
Checking... ||| Comprobando...
darner.exe is not downloaded yet. Press Update. ||| darner.exe aún no está descargado. Pulsa Actualizar.
A new release is available ({0}). Press Update. ||| Hay una versión nueva ({0}). Pulsa Actualizar.
A new release is available. Press Update. ||| Hay una versión nueva. Pulsa Actualizar.
Up to date. ||| Al día.
Not installed yet. Press Update to download it, then Build. ||| Aún no está instalado. Pulsa Actualizar para descargarlo y luego Compilar.
This Custom Runner has no GitHub URL yet. Use the gear > Change Settings. ||| Este Custom Runner aún no tiene URL de GitHub. Usa el engranaje > Cambiar ajustes.
Could not read the latest release. ||| No se pudo leer la última versión.
Could not check (offline or git missing). ||| No se pudo comprobar (sin conexión o falta git).
Could not check: {0} ||| No se pudo comprobar: {0}
Rename runner ||| Renombrar runner
Name for this Custom Runner: ||| Nombre de este Custom Runner:
OK ||| Aceptar
Cancel ||| Cancelar
Next ||| Siguiente
1. Choose the runner for Quick Play: ||| 1. Elige el runner para el juego rápido:
Darner: DLSS settings ||| Darner: ajustes de DLSS
{0}: Custom Runner settings ||| {0}: ajustes del Custom Runner
{0}: Recommended settings & Launch options ||| {0}: ajustes recomendados y opciones de lanzamiento
Save and finish setup ||| Guardar y terminar la configuración
Save and close ||| Guardar y cerrar
Enter the GitHub URL of this Custom Runner first. ||| Primero introduce la URL de GitHub de este Custom Runner.
Delete the Quick Play setup? Installed runners and their settings are kept. ||| ¿Eliminar la configuración de juego rápido? Los runners instalados y sus ajustes se conservan.
Start a new setup? It replaces the current one. ||| ¿Iniciar una nueva configuración? Reemplazará la actual.
# ---- nvidia page
  by TrustNo1-Coder |||   por TrustNo1-Coder
Formerly Nvidia - VIctory: renamed to Darner, but it still runs the same. Best with Nvidia. Install downloads the newest darner.exe from the Darner releases on Codefloe; Play with Framegen starts it and shows its log below. ||| Antes se llamaba Nvidia - VIctory: ahora se llama Darner, pero funciona igual. Mejor con Nvidia. Instalar descarga el darner.exe más reciente de las versiones de Darner en Codefloe; Jugar con Framegen lo inicia y muestra su registro abajo.
1. Get the runner ||| 1. Obtener el runner
Install ▾ ||| Instalar ▾
Install last ||| Instalar la última
Install old ||| Instalar una antigua
Downloads the newest darner.exe. ||| Descarga el darner.exe más reciente.
Install last downloads the newest darner.exe. Install old lets you pick an earlier release. Both ask where to save it. ||| «Instalar la última» descarga el darner.exe más reciente. «Instalar una antigua» te deja elegir una versión anterior. Ambas preguntan dónde guardarlo.
Pick an earlier release of darner.exe, for when the newest one is broken. ||| Elige una versión anterior de darner.exe, por si la más reciente falla.
Install an older version ||| Instalar una versión antigua
Choose a release of darner.exe to download: ||| Elige una versión de darner.exe para descargar:
Loading releases... ||| Cargando versiones...
Could not load the releases: {0} ||| No se pudieron cargar las versiones: {0}
No releases with a darner.exe were found. ||| No se encontraron versiones con darner.exe.
{0}  (installed) ||| {0}  (instalada)
Install old ||| Instalar una antigua
Check for updates ||| Buscar actualizaciones
Checks whether the runner has a newer release. ||| Comprueba si el runner tiene una versión más reciente.
2. Play ||| 2. Jugar
Play with Framegen ||| Jugar con Framegen
Starts the downloaded darner.exe. ||| Inicia el darner.exe descargado.
Stop ||| Detener
3. DLSS settings ||| 3. Ajustes de DLSS
The same settings as the game's F1 menu, saved to darner-settings.txt (only these are changed; the rest of the file stays as it is). Applies at the next start. ||| Los mismos ajustes que el menú F1 del juego, guardados en darner-settings.txt (solo se cambian estos; el resto del archivo se queda igual). Se aplican en el próximo inicio.
To change these settings, install the Darner runner and run the game once. The settings file is created automatically when it runs. ||| Para cambiar estos ajustes, instala el runner Darner y ejecuta el juego una vez. El archivo de ajustes se crea automáticamente al ejecutarlo.
FRAME GENERATION ||| GENERACIÓN DE FOTOGRAMAS
FRAME GEN TYPE ||| TIPO DE GENERACIÓN DE FOTOGRAMAS
FRAME RATE CAP ||| LÍMITE DE FPS
CONSOLE ||| CONSOLA
SERIES X PICTURE ||| IMAGEN SERIES X
SERIES S PICTURE (sets the DLSS mode) ||| IMAGEN SERIES S (define el modo DLSS)
DLSS MODEL ||| MODELO DLSS
MFG Unlocker (mod, RTX 20/30) ||| MFG Unlocker (mod, RTX 20/30)
A mod, not from this project: DLSS frame generation on RTX 20 and 30 cards. ||| Un mod que no es de este proyecto: generación de fotogramas DLSS en tarjetas RTX 20 y 30.
FPS at the top ||| FPS arriba
Shows the frame rate at the top of the picture. ||| Muestra la tasa de fotogramas en la parte superior de la imagen.
Stats panel (F3) ||| Panel de estadísticas (F3)
The stats panel in the game. ||| El panel de estadísticas del juego.
Fullscreen (no border) ||| Pantalla completa (sin bordes)
Mouse capture ||| Captura del ratón
Mouse and keyboard ||| Ratón y teclado
Plays with mouse and keyboard (F1 > KEY BINDINGS in the game changes the keys). ||| Se juega con ratón y teclado (las teclas se cambian en el juego: F1 > KEY BINDINGS).
Keybinds ||| Teclas
Preload shaders (next start only) ||| Precargar shaders (solo en el próximo inicio)
Makes every shader before the game starts: takes a while, maybe a long time. Done once, at the next Play with Framegen. ||| Crea todos los shaders antes de iniciar el juego: tarda un rato, quizá mucho. Se hace una vez, en el próximo Jugar con Framegen.
Other settings ||| Otros ajustes
The rest of the game's F1 menu: picture tweaks, controls and performance switches. Saved with the same Save button. ||| El resto del menú F1 del juego: ajustes de imagen, controles e interruptores de rendimiento. Se guardan con el mismo botón Guardar.
Save settings ||| Guardar ajustes
Tip: once you are inside the game, press F1 to open the game's own settings menu (DLSS, frame generation, frame rate cap and more). ||| Consejo: una vez dentro del juego, pulsa F1 para abrir su propio menú de ajustes (DLSS, generación de fotogramas, límite de FPS y más).
Log ||| Registro
Installed: {0} (release {1}) ||| Instalado: {0} (versión {1})
Installed: {0} ||| Instalado: {0}
Not installed yet. Click Install. ||| Aún no está instalado. Haz clic en Instalar.
Downloading darner.exe... ||| Descargando darner.exe...
Downloading darner.exe... {n0}% ||| Descargando darner.exe... {n0}%
Downloading darner.exe... {n0} MB ||| Descargando darner.exe... {n0} MB
Install failed: {0} ||| Error al instalar: {0}
Latest release: {0}. The installed version is unknown: click Install to update. ||| Última versión: {0}. La versión instalada se desconoce: haz clic en Instalar para actualizar.
Up to date (release {0}). ||| Al día (versión {0}).
An update is available ({0} -> {1}). Click Install to update. ||| Hay una actualización disponible ({0} -> {1}). Haz clic en Instalar para actualizar.
Could not check (offline?). ||| No se pudo comprobar (¿sin conexión?).
Loaded from {0} ||| Cargado desde {0}
Saved. Applies at the next start of darner.exe. ||| Guardado. Se aplicará en el próximo inicio de darner.exe.
Could not save: {0} ||| No se pudo guardar: {0}
Choose the folder with your game files and exe ||| Elige la carpeta con los archivos y el exe del juego
darner.exe must be downloaded into the folder where your game files and the game's exe are (the folder that contains game_scarlett_master.exe). ||| darner.exe debe descargarse en la carpeta donde están los archivos del juego y su exe (la carpeta que contiene game_scarlett_master.exe).
Next, choose that folder. ||| A continuación, elige esa carpeta.
# ---- keybinds window
Mouse and keyboard defaults (Darner) ||| Valores por defecto de ratón y teclado (Darner)
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. They are saved in bindings.ini in {0}. ||| Activa «Ratón y teclado» y guarda. En el juego, pulsa F1 > Key bindings (mouse and keyboard) para cambiar las teclas. Se guardan en bindings.ini en {0}.
Sensitivity ||| Sensibilidad
Move up ||| Avanzar
Move down ||| Retroceder
Move left ||| Mover a la izquierda
Move right ||| Mover a la derecha
Right trigger (RT) ||| Gatillo derecho (RT)
Left trigger (LT) ||| Gatillo izquierdo (LT)
Left bumper (LB) ||| Botón izquierdo (LB)
Right bumper (RB) ||| Botón derecho (RB)
Left stick click (LS) ||| Pulsar stick izquierdo (LS)
Right stick click (RS) ||| Pulsar stick derecho (RS)
Menu ||| Menú
View ||| Vista
D-pad up ||| Cruceta arriba
D-pad down ||| Cruceta abajo
D-pad left ||| Cruceta izquierda
D-pad right ||| Cruceta derecha
# ---- port status
Data is fetched live from  ||| Los datos se obtienen en directo de
Loading... ||| Cargando...
Refresh ||| Actualizar
Overall progress · closest effort to playable ||| Progreso general · el proyecto más cercano a ser jugable
Top 3 avg: --% ||| Media del top 3: --%
Top 3 avg: {0}% · Reached: {1} ||| Media del top 3: {0}% · Alcanzado: {1}
Story progress ||| Progreso de la historia
Rendering ||| Renderizado
Performance ||| Rendimiento
Stability ||| Estabilidad
What changed ||| Qué ha cambiado
Click any runner to open its GitHub repository in your browser. ||| Haz clic en cualquier runner para abrir su repositorio de GitHub en el navegador.
Open GitHub ↗ ||| Abrir GitHub ↗
Standalone program. Opens its GitHub repository. ||| Programa independiente. Abre su repositorio de GitHub.
Report a test ||| Informar de una prueba
Failed to load: {0} ||| Error al cargar: {0}
# ---- save and mods
All Victory-based runners support this page. ||| Todos los runners basados en Victory admiten esta página.
Save folder ||| Carpeta de partidas
Found automatically: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Se encuentra automáticamente: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. El title ID es distinto en cada ordenador, así que el launcher lo busca por ti. La carpeta no se puede cambiar aquí.
Open save folder ||| Abrir carpeta de partidas
No save folder yet. Install the Darner runner and run the game once; the folder is created automatically. ||| Aún no hay carpeta de partidas. Instala el runner Darner y ejecuta el juego una vez; la carpeta se crea automáticamente.
Only works with the Darner based runner. ||| Solo funciona con el runner basado en Darner.
Mods folder ||| Carpeta de mods
%LOCALAPPDATA%\darner\mods. The launcher creates it if it is missing. The runner loads every .dll in it at the next start. The folder cannot be changed here. ||| %LOCALAPPDATA%\darner\mods. El launcher la crea si no existe. El runner carga todos los .dll de ella en el próximo inicio. La carpeta no se puede cambiar aquí.
Open mods folder ||| Abrir carpeta de mods
No mods are installed. ||| No hay mods instalados.
Installed in the mods folder: {0} ||| Instalados en la carpeta de mods: {0}
The mods folder could not be created: {0} ||| No se pudo crear la carpeta de mods: {0}
Open folder ||| Abrir carpeta
Could not open the folder: {0} ||| No se pudo abrir la carpeta: {0}
# ---- settings
Configure your game directory, executable path, storage, and launcher updates. ||| Configura la carpeta del juego, la ruta del ejecutable, el almacenamiento y las actualizaciones del launcher.
Check for Updates ||| Buscar actualizaciones
Auto Update: OFF ||| Actualización automática: NO
Auto Update: ON ||| Actualización automática: SÍ
Current version ||| Versión actual
Current version: v{0} ||| Versión actual: v{0}
Update Now ||| Actualizar ahora
Game Folder ||| Carpeta del juego
Select Game Folder ||| Seleccionar carpeta del juego
Game Executable ||| Ejecutable del juego
Select Game Exe ||| Seleccionar exe del juego
Custom Runners ||| Runners personalizados
Three slots for your own runners. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| Tres ranuras para tus propios runners. Introduce la URL del repositorio de GitHub sin «.git» al final. Ejemplo: https://github.com/Marvisak/VIctory
Recommended Settings & Launch Options ||| Ajustes recomendados y opciones de lanzamiento
What each runner's project recommends (pick your GPU on the Launch screen) and your own extra arguments and variables for it. Yours win over the recommended ones. ||| Lo que recomienda el proyecto de cada runner (elige tu GPU en la pantalla de lanzamiento) y tus propios argumentos y variables adicionales. Los tuyos tienen prioridad sobre los recomendados.
Recommended settings ||| Ajustes recomendados
Recommended settings: ON ||| Ajustes recomendados: SÍ
Recommended settings: OFF ||| Ajustes recomendados: NO
Launch options ||| Opciones de lanzamiento
RUNNER ||| RUNNER
EXTRA ARGUMENTS ||| ARGUMENTOS ADICIONALES
Added after the runner's own arguments, e.g. --console series-s ||| Se añaden después de los argumentos propios del runner, p. ej. --console series-s
ENVIRONMENT VARIABLES ||| VARIABLES DE ENTORNO
Name ||| Nombre
Value ||| Valor
Remove ||| Quitar
None yet. Add one, or paste a list of NAME=value lines. ||| Aún no hay ninguna. Añade una o pega una lista de líneas NAME=value.
+ Add ||| + Añadir
Add a variable ||| Añadir una variable
Paste list ||| Pegar lista
Add NAME=value lines from the clipboard ||| Añade líneas NAME=value desde el portapapeles
Copy list ||| Copiar lista
Copy these variables as NAME=value lines ||| Copia estas variables como líneas NAME=value
Remove all ||| Quitar todas
Remove every variable for this runner ||| Quita todas las variables de este runner
Storage & Cache ||| Almacenamiento y caché
Installed runners, the pipeline / shader cache and custom folders. Cool Start resets everything. ||| Runners instalados, caché de pipelines / shaders y carpetas personalizadas. Cool Start lo restablece todo.
Cool Start (Reset) ||| Cool Start (restablecer)
Delete all runners, cache, and Americas Launcher local files to start fresh ||| Elimina todos los runners, la caché y los archivos locales de Americas Launcher para empezar de cero
Refresh Sizes ||| Actualizar tamaños
Custom Directories ||| Carpetas personalizadas
Runners Folder ||| Carpeta de runners
Browse... ||| Examinar...
Reset ||| Restablecer
Pipeline Cache ||| Caché de pipelines
Pipeline / Shader Cache ||| Caché de pipelines / shaders
Delete Cache ||| Eliminar caché
Installed Runners ||| Runners instalados
Delete ||| Eliminar
Review Before Build: OFF ||| Revisar antes de compilar: NO
Review Before Build: ON ||| Revisar antes de compilar: SÍ
Splits Install / Update into Update Source (downloads the runner with git, builds and runs nothing) and Build (builds the downloaded source without updating it), so a runner's new code can be checked before it is built. ||| Divide Instalar / Actualizar en Actualizar código (descarga el runner con git, no compila ni ejecuta nada) y Compilar (compila el código descargado sin actualizarlo), para poder revisar el código nuevo de un runner antes de compilarlo.
Select Custom Runners Directory ||| Selecciona la carpeta de runners personalizados
Select Custom Pipeline / Shader Cache Directory ||| Selecciona la carpeta de la caché de pipelines / shaders
Select the game folder ||| Selecciona la carpeta del juego
Select the game exe (Game.exe) ||| Selecciona el exe del juego (Game.exe)
Recommended settings are disabled for Darner (the runner manages its own settings). ||| Los ajustes recomendados están desactivados para Darner (el runner gestiona sus propios ajustes).
GPU is set to Off — recommended settings are disabled. ||| La GPU está desactivada: los ajustes recomendados están desactivados.
This runner has no recommended settings. ||| Este runner no tiene ajustes recomendados.
Arguments: {0} ||| Argumentos: {0}
Environment variables: none. ||| Variables de entorno: ninguna.
Environment variables: ||| Variables de entorno:
No runners are installed yet. Install one on the Launch page first. ||| Aún no hay runners instalados. Primero instala uno en la página de lanzamiento.
Nothing to paste: copy lines like NAME=value first. ||| Nada que pegar: primero copia líneas como NAME=value.
Nothing to copy yet. ||| Aún no hay nada que copiar.
Copied {n0} variable(s) to the clipboard. ||| Se copiaron {n0} variable(s) al portapapeles.
Could not copy: {0} ||| No se pudo copiar: {0}
Not saved: {0} ||| No guardado: {0}
Saved. No launch options. It starts normally. ||| Guardado. Sin opciones de lanzamiento. Se inicia con normalidad.
No launch options. It starts normally. ||| Sin opciones de lanzamiento. Se inicia con normalidad.
Saved. {n0} variable(s), arguments: {1}. ||| Guardado. {n0} variable(s), argumentos: {1}.
Saved. {n0} variable(s). ||| Guardado. {n0} variable(s).
{n0} variable(s), arguments: {1}. ||| {n0} variable(s), argumentos: {1}.
{n0} variable(s). ||| {n0} variable(s).
Add a name. ||| Añade un nombre.
A name cannot contain =. ||| Un nombre no puede contener «=».
This name is already in a row above. ||| Este nombre ya está en una fila anterior.
# ---- launcher update
Checking for updates... ||| Buscando actualizaciones...
No releases published yet (current: v{0}). ||| Aún no hay versiones publicadas (actual: v{0}).
Update available: {0} (current: v{1}). ||| Actualización disponible: {0} (actual: v{1}).
You are up to date (v{0}). ||| Estás al día (v{0}).
Latest release: {0} (current: v{1}). ||| Última versión: {0} (actual: v{1}).
Could not check for updates: {0} ||| No se pudo buscar actualizaciones: {0}
Update failed: {0} ||| Error al actualizar: {0}
Update {0} found, but its download is not ready yet. ||| Se encontró la actualización {0}, pero su descarga aún no está lista.
Updating to {0}... the launcher restarts by itself. ||| Actualizando a {0}... el launcher se reinicia solo.
Updating to {0}: {1} ||| Actualizando a {0}: {1}
Auto Update failed: {0} ||| Error en la actualización automática: {0}
Downloading update... ||| Descargando actualización...
Extracting update... ||| Extrayendo actualización...
Restarting launcher... ||| Reiniciando el launcher...
Downloading update... {0}% ||| Descargando actualización... {0}%
Checking the download... ||| Comprobando la descarga...
Installing update... ||| Instalando actualización...
# ---- dialogs
Error ||| Error
Cool Start (Clean Reset) ||| Cool Start (restablecimiento completo)
Cool Start will delete all installed runners (Victory / XCL), pipeline/shader cache, and reset Americas Launcher local files. ||| Cool Start eliminará todos los runners instalados (Victory / XCL), la caché de pipelines/shaders y restablecerá los archivos locales de Americas Launcher.
Are you sure you want to start fresh? ||| ¿Seguro que quieres empezar de cero?
Cool Start complete. All runners and local files have been reset. ||| Cool Start completado. Todos los runners y archivos locales se han restablecido.
Cool Start failed: {0} ||| Cool Start falló: {0}
Remove all {n0} environment variable(s) for {1}? ||| ¿Quitar las {n0} variable(s) de entorno de {1}?
Remove all variables ||| Quitar todas las variables
Failed to delete pipeline cache: {0} ||| No se pudo eliminar la caché de pipelines: {0}
Failed to delete {0}: {1} ||| No se pudo eliminar {0}: {1}
No GitHub URL is set for this runner yet. ||| Este runner aún no tiene URL de GitHub.
Could not open browser: {0} ||| No se pudo abrir el navegador: {0}
Before you launch ||| Antes de lanzar
Before the game starts: ||| Antes de iniciar el juego:
• The Pipeline option no longer exists. The game already collects its cache while you play. By the second or third time you play, the pipelines are built. ||| • La opción Pipeline ya no existe. El juego recopila su caché mientras juegas. Para la segunda o tercera vez que juegues, los pipelines ya estarán construidos.
• The Xbox Series S / X option does not work with some runners. If you get a black screen or a crash, try the other Xbox Series version. ||| • La opción Xbox Series S / X no funciona con algunos runners. Si ves una pantalla negra o se cierra el juego, prueba la otra versión de Xbox Series.
• Using each runner's recommended settings is advised. You can see the recommended settings and what they do in Settings. ||| • Se aconseja usar los ajustes recomendados de cada runner. Puedes ver cuáles son y qué hacen en Ajustes.
What limits FPS (F2) ||| Qué limita los FPS (F2)
A line at the top says what holds the frame rate back (the card, the CPU, shaders still being made) and what may help. F2 turns it on or off while you play. ||| Una línea en la parte superior indica qué frena la tasa de fotogramas (la tarjeta, la CPU, shaders aún en creación) y qué puede ayudar. F2 la activa o desactiva mientras juegas.
Controls ||| Controles
Auto: Controller prompts, keyboard ones when mouse and keyboard is on. Gamepad, DualSense: Controllers only. Keyboard: The game always sees the keyboard and mouse. ||| Auto: indicaciones de mando y, con ratón y teclado activados, las del teclado. Gamepad, DualSense: solo mandos. Keyboard: el juego siempre ve el teclado y el ratón.
Vehicle auto-center ||| Autocentrado en vehículos
On: The game swings the camera back behind a vehicle you drive. Off: The camera stays where you turned it. ||| Sí: el juego devuelve la cámara detrás del vehículo que conduces. No: la cámara se queda donde la giraste.
English keyboard ||| Teclado en inglés
On: An english keyboard layout is used in the game window, so another language input does not take the keys. ||| Sí: en la ventana del juego se usa la distribución de teclado en inglés, para que la entrada de otro idioma no capture las teclas.
GPU (part of its name) ||| GPU (parte de su nombre)
Which graphics card runs the game, on a pc with more than one. Auto lets windows and the game pick. ||| Qué tarjeta gráfica ejecuta el juego en un PC con más de una. Auto deja que elijan Windows y el juego.
Frame gen paused in movies ||| Generación de fotogramas en pausa en vídeos
On: Frame generation pauses while the game plays a movie. In the world the game works on a movie nearly every frame, so on may leave frame generation off the whole time. ||| Sí: la generación de fotogramas se pausa mientras el juego reproduce un vídeo. En el mundo, el juego trabaja con un vídeo casi en cada fotograma, así que «sí» puede dejar la generación de fotogramas apagada todo el tiempo.
Force 3x on RTX 40 (mod) ||| Forzar 3x en RTX 40 (mod)
RTX 40: 3x DLSS frame gen through MFG unlocker (a mod). No flip metering on RTX 40: Pacing is less even than 2x. If the card gives fewer, 2x stays. Applies at next start. ||| RTX 40: generación de fotogramas DLSS 3x mediante MFG Unlocker (un mod). Las RTX 40 no tienen flip metering: el ritmo es menos uniforme que con 2x. Si la tarjeta da menos, se queda en 2x. Se aplica en el próximo inicio.
Light estimate ||| Estimación de luz
Light for places the game lights with its ray tracing, made without it. Higher is brighter in shade. Off: None, so rooms and shadows are darker. ||| Luz para los lugares que el juego ilumina con su trazado de rayos, creada sin él. Más alto es más brillante en la sombra. Off: ninguna, así que las habitaciones y las sombras son más oscuras.
Gray shadow lift ||| Elevación de sombras grises
Brightens dark scene pixels before the interface. 0% is off, 100% is the maximum gray lift. Applies live and saves without restarting. ||| Aclara los píxeles oscuros de la escena antes de la interfaz. 0% es desactivado y 100% es la elevación máxima de grises. Se aplica al instante y se guarda sin reiniciar.
Neutral probe light ||| Luz neutra de sondas
On: Plain gray light where the light estimate has none, in place of a coloured cast. No effect with ray tracing on or light estimate off. ||| Sí: luz gris simple donde la estimación de luz no tiene ninguna, en lugar de un tinte de color. No tiene efecto con el trazado de rayos activado o la estimación de luz desactivada.
Reflection estimate ||| Estimación de reflejos
On: Reflections get a stand-in for what they would show, in place of the sky. It can take odd colours: Off if reflections look wrong. ||| Sí: los reflejos reciben un sustituto de lo que mostrarían, en lugar del cielo. Puede tomar colores raros: desactívalo si los reflejos se ven mal.
Fog cap ||| Límite de luz de la niebla
The most light the fog and haze may have. Lower keeps fog from glowing too bright. None: As the game makes it. ||| La máxima luz que pueden tener la niebla y la bruma. Más bajo evita que la niebla brille demasiado. None: tal como la hace el juego.
Ray tracing ||| Trazado de rayos
The ray tracing of the game: Light, shadows, reflections. Looks best, but slower, and it needs more card memory. Off: Light estimate stands in. ||| El trazado de rayos del juego: luz, sombras, reflejos. Se ve mejor, pero es más lento y necesita más memoria de la tarjeta. Off: lo sustituye la estimación de luz.
Water light ||| Luz del agua
On: The water gets the light of its own depth. Off: The water is darker and bluer, a little faster. ||| Sí: el agua recibe la luz de su propia profundidad. No: el agua es más oscura y azulada, y algo más rápida.
Face relocation and heat haze ||| Reubicación de caras y calima
Left out: Two steps of the game are skipped, the face relocation and the heat haze. Faster, and they broke the picture on some cards. Run: The game does both. ||| Left out: se omiten dos pasos del juego, la reubicación de caras y la calima. Más rápido; en algunas tarjetas estropeaban la imagen. Run: el juego hace ambos.
Repainted textures ||| Texturas repintadas
Textures the game paints again without saying so are looked at this often. Oftener shows changes sooner, but costs time. Off: The usual checks. ||| Las texturas que el juego repinta sin avisar se revisan con esta frecuencia. Más a menudo muestra los cambios antes, pero cuesta tiempo. Off: las comprobaciones habituales.
Early depth test ||| Prueba de profundidad temprana
On: Pixels hidden behind others are dropped before they are coloured, as on the console. Faster. Off is for tests. ||| Sí: los píxeles ocultos tras otros se descartan antes de colorearse, como en la consola. Más rápido. No es para pruebas.
Skip big copy-backs ||| Omitir copias de vuelta grandes
On: What shaders write into big buffers stays on the card, not copied back to the pc each frame. Faster. Off only to test a missing part of the picture. ||| Sí: lo que los shaders escriben en búferes grandes se queda en la tarjeta y no se copia de vuelta al PC en cada fotograma. Más rápido. Desactívalo solo para probar si falta una parte de la imagen.
Soft views (no cut freezes) ||| Vistas suaves (sin congelaciones en cortes)
On: Memory the game maps twice is kept as copies, not as windows views, which froze the game at cuts. ||| Sí: la memoria que el juego asigna dos veces se guarda como copias y no como vistas de ventana, que congelaban el juego en los cortes.
Texture no wait ||| Texturas sin espera
On: A texture still loading is shown with what is there, not waited for. Fewer stalls, a blurry texture for a moment. ||| Sí: una textura que aún se carga se muestra con lo que hay, sin esperar. Menos parones, pero una textura borrosa por un momento.
Relay (speed, triangles) ||| Relé (velocidad, triángulos)
Sends the drawing of the game to the card from a thread of ours. Higher stages are faster, and may show broken triangles on some pcs: Lower it if they do. ||| Envía el dibujado del juego a la tarjeta desde un hilo nuestro. Los niveles más altos son más rápidos y pueden mostrar triángulos rotos en algunos PC: bájalo si ocurre.
Card steps ||| Pasos en la tarjeta
Steps that waited for the card on the CPU are done on the card in order. Higher stages are faster: Lower it if the picture breaks. ||| Los pasos que esperaban a la tarjeta en la CPU se hacen en la tarjeta, en orden. Los niveles más altos son más rápidos: bájalo si la imagen se rompe.
Constants after placed copies ||| Constantes tras copias colocadas
On: A fill that reads what a copy just wrote takes it from the card, not after a wait. Faster on some pcs. ||| Sí: un relleno que lee lo que acaba de escribir una copia lo toma de la tarjeta, sin esperar. Más rápido en algunos PC.
Narrow GPU barriers ||| Barreras de GPU estrechas
On: The waits between GPU work cover only what is used, not everything. Can be faster. A test: Off if the picture breaks. ||| Sí: las esperas entre trabajos de la GPU cubren solo lo que se usa, no todo. Puede ser más rápido. Es una prueba: desactívalo si la imagen se rompe.
Indirect batch ||| Lote indirecto
Draws the game has the card work out are sent in batches. Higher stages batch more: Faster. Lower it if parts of the picture go missing. ||| Los dibujados que el juego encarga calcular a la tarjeta se envían por lotes. Los niveles más altos agrupan más: más rápido. Bájalo si desaparecen partes de la imagen.
Card compares from (KB) ||| Comparación en la tarjeta desde (KB)
The smallest game buffer checked for changes on the card in place of the CPU. 64 checks more of them there: Less CPU time, more card memory. ||| El búfer de juego más pequeño cuyos cambios se comprueban en la tarjeta en lugar de la CPU. Con 64 se comprueban más: menos tiempo de CPU, más memoria de la tarjeta.
Constants heap in place ||| Montón de constantes en su sitio
On: The small graphics heap of the game lives in card memory in place, not as copies. A test: Off if the picture breaks. ||| Sí: el pequeño montón gráfico del juego vive en la memoria de la tarjeta, en su sitio, y no como copias. Es una prueba: desactívalo si la imagen se rompe.
Thin lists ||| Listas finas
Video memory limit ||| Límite de memoria de vídeo
Caps the video memory the game uses, leaving room for other programs. A number in MB, at least 2048. Empty: Windows' budget. ||| Limita la memoria de vídeo que usa el juego, dejando espacio a otros programas. Un número en MB, mínimo 2048. Vacío: el presupuesto de Windows.
Clear shader cache ||| Borrar caché de shaders
On: Deletes the translated shaders at start, so they are built again. Use after an update breaks the picture. ||| Sí: borra los shaders traducidos al iniciar, para que se vuelvan a construir. Úsalo si una actualización rompe la imagen.
Preload shaders ||| Precargar shaders
On: Builds all shaders before the game starts. Fewer stutters later, but a long first wait. ||| Sí: construye todos los shaders antes de que empiece el juego. Menos tirones después, pero una espera inicial larga.
On: The drawing calls of the game are recorded on our threads. Usually faster. Frame generation needs it, or async submit. ||| Sí: las llamadas de dibujado del juego se graban en nuestros hilos. Suele ser más rápido. La generación de fotogramas lo necesita, o el envío asíncrono.
Join parts ||| Unir partes
How many parts of the game work are sent to the card as one. 8 sends fewer, bigger pieces: Less CPU time. ||| Cuántas partes del trabajo del juego se envían a la tarjeta como una. Con 8 se envían menos porciones, pero más grandes: menos tiempo de CPU.
Async submit (frame gen without thin) ||| Envío asíncrono (generación de fotogramas sin listas finas)
On: Work for the card is sent from a thread of ours, in order. Lets frame generation run with thin lists off. ||| Sí: el trabajo para la tarjeta se envía desde un hilo nuestro, en orden. Permite que la generación de fotogramas funcione con las listas finas desactivadas.
Controls and display ||| Controles y pantalla
Frame generation ||| Generación de fotogramas
Performance (advanced) ||| Rendimiento (avanzado)
Picture ||| Imagen
Hardware ray tracing ||| Trazado de rayos por hardware
The rays of the game on the ray tracing cores of the card. A trial: in place of Ray tracing above, not with it. The ray tracing shaders are translated again. ||| Los rayos del juego en los núcleos de trazado de rayos de la tarjeta. Es un ensayo: en lugar del trazado de rayos de arriba, no junto con él. Los shaders de trazado de rayos se traducen de nuevo.
More options ||| Más opciones
Delete darner.exe in folder ||| Eliminar darner.exe de la carpeta
Deletes the darner.exe in the folder you chose. ||| Elimina el darner.exe de la carpeta que elegiste.
Stop the game before deleting darner.exe. ||| Detén el juego antes de eliminar darner.exe.
There is no darner.exe to delete yet. Install the runner first. ||| Aún no hay ningún darner.exe que eliminar. Primero instala el runner.
Could not delete darner.exe: {0} ||| No se pudo eliminar darner.exe: {0}
1. Custom Runner 1 ||| 1. Runner personalizado 1
2. Custom Runner 2 ||| 2. Runner personalizado 2
3. Custom Runner 3 ||| 3. Runner personalizado 3
1. Get FoxHound ||| 1. Obtener FoxHound
1080p to 1440p ||| 1080p a 1440p
1113x626 (Balanced) ||| 1113x626 (Equilibrado)
1280x720 (Quality) ||| 1280x720 (Calidad)
2. Game Settings ||| 2. Ajustes del juego
3. Settings ||| 3. Ajustes
30 (the game) ||| 30 (el juego)
640x360 (Ultra Performance, fastest) ||| 640x360 (Ultra rendimiento, el más rápido)
6x (most) ||| 6x (máximo)
960x540 (Performance) ||| 960x540 (Rendimiento)
Auto ||| Automático
Auto (by mode) ||| Automático (según el modo)
Balanced ||| Equilibrado
DARK AREAS (number, e.g. 0.8) ||| ZONAS OSCURAS (número, p. ej. 0.8)
DISPLAY ||| PANTALLA
DLAA (native) ||| DLAA (nativo)
Default ||| Predeterminado
Downloads foxhound-windows-x64.zip from the latest release and unpacks it. ||| Descarga foxhound-windows-x64.zip de la última versión y lo descomprime.
FRAME RATE ||| TASA DE FOTOGRAMAS
FSR 3 (older cards) ||| FSR 3 (tarjetas antiguas)
Full (default) ||| Completa (predeterminada)
GAME EXE (game_scarlett_master.exe) ||| EJECUTABLE DEL JUEGO (game_scarlett_master.exe)
Half ||| Mitad
High ||| Alta
Install ||| Instalar
LOG (e.g. warn) ||| REGISTRO (p. ej. warn)
Launch Game ||| Iniciar juego
Low ||| Baja
Medium ||| Media
Needs a restart. Loading screens and menu art stay at full resolution on every setting. ||| Requiere reiniciar. Las pantallas de carga y el arte de los menús siguen a resolución completa con cualquier ajuste.
None ||| Ninguno
Off ||| Desactivado
Open FoxHound ||| Abrir FoxHound
PROCESS PRIORITY ||| PRIORIDAD DEL PROCESO
PROFILE ||| PERFIL
Quality ||| Calidad
RESOLUTION ||| RESOLUCIÓN
Releases page ||| Página de versiones
Runs standalone. Install downloads the FoxHound zip and unpacks it; Open FoxHound starts Foxhound.exe, which has its own settings window (press F1 in the game for its settings). ||| Funciona por sí solo. Instalar descarga el zip de FoxHound y lo descomprime; Abrir FoxHound inicia Foxhound.exe, que tiene su propia ventana de ajustes (pulsa F1 en el juego para sus ajustes).
STREAMLINE FOLDER (for DLSS; bin\x64 of NVIDIA's Streamline SDK) ||| CARPETA DE STREAMLINE (para DLSS; bin\x64 del SDK Streamline de NVIDIA)
Series S (faster) ||| Series S (más rápido)
Starts Foxhound.exe. Its settings (resolution, DLSS, folders ...) are in its own window. ||| Inicia Foxhound.exe. Sus ajustes (resolución, DLSS, carpetas...) están en su propia ventana.
TEXTURE LOADING ||| CARGA DE TEXTURAS
TEXTURE QUALITY (lower uses less video memory) ||| CALIDAD DE TEXTURAS (las más bajas usan menos memoria de vídeo)
Ultra Performance ||| Ultra rendimiento
VRAM LIMIT (GB, or auto) ||| LÍMITE DE VRAM (GB, o automático)
WATER (value from launcher.ini) ||| AGUA (valor de launcher.ini)
Written as it is. Use the value your launcher.ini already has. ||| Se escribe tal cual. Usa el valor que ya tiene tu launcher.ini.
Americas Launcher crashed ||| Americas Launcher se ha cerrado inesperadamente
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. ||| Activa "Ratón y teclado" y guarda. En el juego, pulsa F1 > Controles (ratón y teclado) para cambiar las teclas.
Could not save: ||| No se pudo guardar:
Downloading FoxHound... ||| Descargando FoxHound...
Game exe (game_scarlett_master.exe) ||| Ejecutable del juego (game_scarlett_master.exe)
Run Foxhound.exe once first: the settings file is created then. ||| Ejecuta Foxhound.exe una vez primero: entonces se crea el archivo de ajustes.
Saved. FoxHound uses them the next time it starts. ||| Guardado. FoxHound los usará la próxima vez que se inicie.
Streamline folder (bin\x64) ||| Carpeta de Streamline (bin\x64)
Unpacking... ||| Descomprimiendo...
The mods folder could not be created: ||| No se pudo crear la carpeta de mods:
Could not check: ||| No se pudo comprobar:
Custom Runner ||| Runner personalizado
Auto Update failed: ||| La actualización automática falló:
Could not check for updates: ||| No se pudo buscar actualizaciones:
Failed to load: ||| No se pudo cargar:
Install failed: ||| La instalación falló:
Loaded from ||| Cargado desde
Update failed: ||| La actualización falló:
Custom Runner 1 ||| Runner personalizado 1
Custom Runner 2 ||| Runner personalizado 2
Custom Runner 3 ||| Runner personalizado 3
Prebuilt: Install last or Install old downloads leila.exe. Nothing is built. ||| Archivo ya compilado: «Instalar la última» o «Instalar una antigua» descarga leila.exe. No se compila nada.
Could not load the FoxHound releases: {0} ||| No se pudieron cargar las versiones de FoxHound: {0}
(experimental) ||| (experimental)
(installed) ||| (instalada)
No releases with a foxhound zip were found. ||| No se encontró ninguna versión con el zip de foxhound.
Choose a FoxHound release to download: ||| Elige una versión de FoxHound para descargar:
Install last downloads the newest stable FoxHound. Install old lets you pick any release, experimental ones included. ||| «Instalar la última» descarga la FoxHound estable más reciente. «Instalar una antigua» te deja elegir cualquier versión, incluidas las experimentales.
Downloads the newest stable foxhound-windows-x64.zip. Experimental releases are not used. ||| Descarga el foxhound-windows-x64.zip estable más reciente. No se usan las versiones experimentales.
Pick any FoxHound release, including experimental ones. ||| Elige cualquier versión de FoxHound, incluidas las experimentales.
Darner Save ||| Partidas de Darner
VIctory Based Runners Save ||| Partidas de runners basados en VIctory
Darner Mods ||| Mods de Darner
VIctory Based Runners Mods ||| Mods de runners basados en VIctory
Works with the Victory based runners. ||| Funciona con los runners basados en Victory.
No save folder yet. Run a Victory-based runner once; the folder is created automatically. ||| Aún no hay carpeta de partidas. Ejecuta un runner basado en Victory una vez; la carpeta se crea automáticamente.
Found automatically: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Se encuentra automáticamente: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. El title ID es distinto en cada ordenador, así que el launcher lo busca por ti. La carpeta no se puede cambiar aquí.
%LOCALAPPDATA%\victory\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\victory\mods. El launcher la crea si falta. La carpeta no se puede cambiar aquí.
# a problem in the question before a start: its title and what it says, each translated on its own
• {0}: {1} ||| • {0}: {1}
# Proton manager, Intel preset, notifications, and the slower-build warning
Manage Proton ||| Gestionar Proton
Download a GE-Proton release, or delete one that is on this PC. ||| Descarga una versión de GE-Proton o elimina una que esté en este PC.
INTEL GRAPHICS ||| GRÁFICOS INTEL
Intel preset: Mesa's shader cache gets its own folder and 10 GB instead of 1 GB, and on a PC with a second graphics card the game runs on the Intel one. ||| Ajuste para Intel: la caché de shaders de Mesa tiene su propia carpeta y 10 GB en lugar de 1 GB, y en un PC con una segunda tarjeta gráfica el juego se ejecuta en la de Intel.
No Intel graphics card was found on this PC: turned on, only the shader cache settings are set, and other drivers ignore them. ||| No se encontró ninguna tarjeta gráfica Intel en este PC: activado, solo se aplican los ajustes de la caché de shaders, y los demás controladores los ignoran.
This PC has an Intel graphics card and another one: turned on, the game runs on the Intel one. ||| Este PC tiene una tarjeta gráfica Intel y otra más: activado, el juego se ejecuta en la de Intel.
This PC has an Intel graphics card: turned on, its shader cache gets more room. ||| Este PC tiene una tarjeta gráfica Intel: activado, su caché de shaders tiene más espacio.
NOTIFICATIONS ||| NOTIFICACIONES
Tell me when a port I follow on the Port Status page reaches another stage. ||| Avisarme cuando un port que sigo en la página Estado del port alcance otra etapa.
Tell me when an installed runner has new commits. ||| Avisarme cuando un runner instalado tenga commits nuevos.
notify-send is not installed, so no notification can be shown. Install it with your package manager, e.g. sudo dnf install libnotify ||| notify-send no está instalado, así que no se puede mostrar ninguna notificación. Instálalo con tu gestor de paquetes, p. ej. sudo dnf install libnotify
The launcher looks every 30 minutes while it is open. Follow a port with the Follow button on its card on the Port Status page. ||| El launcher lo comprueba cada 30 minutos mientras está abierto. Sigue un port con el botón Seguir de su tarjeta en la página Estado del port.
★ Following ||| ★ Siguiendo
☆ Follow ||| ☆ Seguir
Follow this build: a desktop notification says so when it reaches another stage. ||| Seguir esta compilación: una notificación de escritorio avisa cuando alcanza otra etapa.
Loading the GE-Proton releases... ||| Cargando las versiones de GE-Proton...
ON THIS PC ||| EN ESTE PC
No Proton build was found. ||| No se encontró ninguna compilación de Proton.
GE-PROTON RELEASES ||| VERSIONES DE GE-PROTON
Installed ||| Instalado
In use · {0} ||| En uso · {0}
{0} is installed. Choose it in the Proton list. ||| {0} está instalado. Elígelo en la lista de Proton.
Could not install {0}: {1} ||| No se pudo instalar {0}: {1}
Delete {0} from this PC? ||| ¿Eliminar {0} de este PC?
{0} was deleted. ||| {0} se eliminó.
Could not delete {0}: {1} ||| No se pudo eliminar {0}: {1}
A download goes to {0}, where Steam and umu-run keep theirs. ||| Las descargas van a {0}, donde Steam y umu-run guardan las suyas.
Could not load the GE-Proton releases: {0} ||| No se pudieron cargar las versiones de GE-Proton: {0}
Downloading {0}: {n1}% ||| Descargando {0}: {1}%
Downloading {0}... ||| Descargando {0}...
Checking {0}... ||| Comprobando {0}...
Unpacking {0}... ||| Descomprimiendo {0}...
{0} runs slower than {1}: {2}. ||| {0} va más lento que {1}: {2}.
average {0} fps, was {1} (-{n2}%); 1% low {3} fps, was {4} (-{n5}%) ||| media {0} fps, antes {1} (-{2} %); 1 % más bajo {3} fps, antes {4} (-{5} %)
average {0} fps, was {1} (-{n2}%) ||| media {0} fps, antes {1} (-{2} %)
1% low {0} fps, was {1} (-{n2}%) ||| 1 % más bajo {0} fps, antes {1} (-{2} %)
Measured by MangoHud over the sessions of each build. Other Game Settings or another place in the game change the frame rate too. ||| Medido por MangoHud en las sesiones de cada compilación. Otros ajustes del juego u otro lugar del juego también cambian la tasa de fotogramas.
Go back to {0} ||| Volver a {0}
Puts the build that ran faster in the game folder as darner.exe. The slower build stays kept. ||| Pone la compilación que iba más rápido en la carpeta del juego como darner.exe. La compilación más lenta se conserva.
Its Proton "{0}" is no longer on this PC. Install it in Settings > Linux > Manage Proton, or press Update on the profile. ||| Su Proton «{0}» ya no está en este PC. Instálalo en Ajustes > Linux > Gestionar Proton, o pulsa Actualizar en el perfil.
# NVIDIA switches, the frame rate limit and the driver check
NVIDIA GRAPHICS ||| GRÁFICOS NVIDIA
Run on the NVIDIA card: on a PC with a second graphics card, the game and the shader preload run on the NVIDIA one. ||| Ejecutar en la tarjeta NVIDIA: en un PC con una segunda tarjeta gráfica, el juego y la precarga de shaders se ejecutan en la de NVIDIA.
Smooth Motion: the driver adds a frame between every two frames of the game, for a smoother picture. RTX 40 series and newer. ||| Smooth Motion: el controlador añade un fotograma entre cada dos fotogramas del juego, para una imagen más fluida. Serie RTX 40 y posteriores.
NVIDIA's driver does this itself (NVPRESENT_ENABLE_SMOOTH_MOTION). It can clash with an overlay such as MangoHud: turn one of them off if the picture breaks. ||| El controlador de NVIDIA lo hace por sí mismo (NVPRESENT_ENABLE_SMOOTH_MOTION). Puede chocar con una superposición como MangoHud: desactiva uno de los dos si la imagen se rompe.
The Intel preset is on and shows the game the Intel card only: turn it off to run the game on the NVIDIA card. ||| El ajuste para Intel está activado y solo muestra al juego la tarjeta Intel: desactívalo para ejecutar el juego en la tarjeta NVIDIA.
This PC has an NVIDIA graphics card and another one: with the first switch on, the game runs on the NVIDIA one. ||| Este PC tiene una tarjeta gráfica NVIDIA y otra más: con el primer interruptor activado, el juego se ejecuta en la de NVIDIA.
The NVIDIA card is the only graphics card of this PC: the game runs on it already, so the first switch changes nothing. ||| La tarjeta NVIDIA es la única tarjeta gráfica de este PC: el juego ya se ejecuta en ella, así que el primer interruptor no cambia nada.
Frame rate limit: the game draws at most this many frames a second, which keeps frame times even: ||| Límite de fotogramas: el juego dibuja como máximo esta cantidad de fotogramas por segundo, lo que mantiene estables los tiempos de fotograma:
A number from 10 to 1000. A limit a little under what the graphics card reaches gives the steadiest picture. ||| Un número de 10 a 1000. Un límite un poco por debajo de lo que alcanza la tarjeta gráfica da la imagen más estable.
NVIDIA driver ||| Controlador NVIDIA
The driver was updated but its old kernel part is still loaded: the game finds no graphics card until the PC is restarted. ||| El controlador se actualizó pero su parte antigua del kernel sigue cargada: el juego no encuentra ninguna tarjeta gráfica hasta que se reinicie el PC.
{0}, driver {1}. Drivers older than {2} can show frames out of order on Wayland: update the driver. ||| {0}, controlador {1}. Los controladores anteriores a {2} pueden mostrar los fotogramas desordenados en Wayland: actualiza el controlador.
{0}, driver {1}. ||| {0}, controlador {1}.
# NVIDIA and Performance cards, and the programs that hold the graphics memory
Switches for NVIDIA graphics cards. All are off until you turn them on, and each applies at the next start of the game. ||| Interruptores para tarjetas gráficas NVIDIA. Todos están desactivados hasta que los actives, y cada uno se aplica en el próximo inicio del juego.
Optional ways to a steadier picture, for any graphics card. All are off until you turn them on, and each applies at the next start of the game. ||| Formas opcionales de lograr una imagen más estable, para cualquier tarjeta gráfica. Todas están desactivadas hasta que las actives, y cada una se aplica en el próximo inicio del juego.
Newest DLSS: a runner that uses DLSS gets its newest version in place of the one it came with. A sharper picture; it can cost a little speed on older cards. ||| DLSS más reciente: un runner que usa DLSS recibe su versión más nueva en lugar de la que traía. Una imagen más nítida; puede costar algo de velocidad en tarjetas antiguas.
Variable refresh off: G-Sync is not used for the game. For X11 desktops: on Wayland the desktop decides. ||| Frecuencia variable desactivada: no se usa G-Sync para el juego. Para escritorios X11: en Wayland decide el escritorio.
Performance cores only: on a processor with fast and slow cores, the game runs on the fast ones only, which can stop stutter. ||| Solo núcleos de rendimiento: en un procesador con núcleos rápidos y lentos, el juego se ejecuta solo en los rápidos, lo que puede evitar tirones.
Low input delay: at most one finished frame waits to be shown, so the game answers sooner. It can cost a little speed. ||| Bajo retraso de entrada: como máximo un fotograma terminado espera a mostrarse, así el juego responde antes. Puede costar algo de velocidad.
Wine's Wayland driver: the game draws straight to a Wayland desktop, without XWayland. Experimental; not used inside gamescope. ||| Controlador Wayland de Wine: el juego dibuja directamente en un escritorio Wayland, sin XWayland. Experimental; no se usa dentro de gamescope.
This processor has fast and slow cores: with Performance cores only on, the game runs on cores {0}. ||| Este procesador tiene núcleos rápidos y lentos: con «Solo núcleos de rendimiento» activado, el juego se ejecuta en los núcleos {0}.
This processor has one kind of core: Performance cores only changes nothing here. ||| Este procesador tiene un solo tipo de núcleo: «Solo núcleos de rendimiento» no cambia nada aquí.
No NVIDIA graphics card was found on this PC: the switches of this card do nothing here. ||| No se encontró ninguna tarjeta gráfica NVIDIA en este PC: los interruptores de esta tarjeta no hacen nada aquí.
{0} of {1} GB already in use by other programs. Close programs that use the graphics card (browsers, video, other games) for a smoother game. The most is held by: {2}. ||| {0} de {1} GB ya en uso por otros programas. Cierra los programas que usan la tarjeta gráfica (navegadores, vídeo, otros juegos) para que el juego vaya más fluido. Los que más ocupan: {2}.
# lsfg-vk frame generation
Frame generation (lsfg-vk): shows this many frames for every frame the game draws, on any graphics card. Needs lsfg-vk and Lossless Scaling from Steam: ||| Generación de fotogramas (lsfg-vk): muestra esta cantidad de fotogramas por cada fotograma que dibuja el juego, en cualquier tarjeta gráfica. Necesita lsfg-vk y Lossless Scaling de Steam:
2, 3 or 4. With 2, one frame is added between every two of the game. ||| 2, 3 o 4. Con 2, se añade un fotograma entre cada dos del juego.
Lighter frame generation: a faster model with a slightly worse picture, for a graphics card that is already busy. ||| Generación de fotogramas más ligera: un modelo más rápido con una imagen algo peor, para una tarjeta gráfica que ya está ocupada.
lsfg-vk is installed. It turns vertical sync on for the game, and an overlay such as MangoHud may show the wrong frame rate with it. ||| lsfg-vk está instalado. Activa la sincronización vertical para el juego, y una superposición como MangoHud puede mostrar con él una tasa de fotogramas incorrecta.
lsfg-vk is not installed on this PC, so this switch does nothing yet. Get it from lsfg-vk.dev, and Lossless Scaling from Steam. ||| lsfg-vk no está instalado en este PC, así que este interruptor aún no hace nada. Consíguelo en lsfg-vk.dev, y Lossless Scaling en Steam.
# the lsfg-vk install button
Install lsfg-vk ||| Instalar lsfg-vk
Remove lsfg-vk ||| Quitar lsfg-vk
Lossless Scaling on Steam ||| Lossless Scaling en Steam
Downloads the newest lsfg-vk release from builds.lsfg-vk.dev and unpacks it into ~/.local. Nothing needs sudo. ||| Descarga la versión más reciente de lsfg-vk desde builds.lsfg-vk.dev y la descomprime en ~/.local. No hace falta sudo.
Opens the Steam page of Lossless Scaling, which lsfg-vk takes its frame generation from. ||| Abre la página de Steam de Lossless Scaling, de donde lsfg-vk toma su generación de fotogramas.
Remove the lsfg-vk files the launcher unpacked into ~/.local? ||| ¿Quitar los archivos de lsfg-vk que el launcher descomprimió en ~/.local?
Download lsfg-vk from builds.lsfg-vk.dev and unpack it into ~/.local? ||| ¿Descargar lsfg-vk desde builds.lsfg-vk.dev y descomprimirlo en ~/.local?
Its Vulkan layer is then loaded by every Vulkan program of yours, and stays idle until it is told to work. Nothing needs sudo, and the same button takes it away again. ||| Su capa de Vulkan la cargan entonces todos tus programas Vulkan, y permanece inactiva hasta que se le dice que trabaje. No hace falta sudo, y el mismo botón lo quita de nuevo.
Looking for the newest lsfg-vk release... ||| Buscando la versión más reciente de lsfg-vk...
Could not install lsfg-vk: {0} ||| No se pudo instalar lsfg-vk: {0}
Could not remove lsfg-vk: {0} ||| No se pudo quitar lsfg-vk: {0}
lsfg-vk is installed, but Lossless Scaling was not found in a Steam library. Frame generation is left out of the start until it is installed from Steam. ||| lsfg-vk está instalado, pero no se encontró Lossless Scaling en ninguna biblioteca de Steam. La generación de fotogramas se deja fuera del inicio hasta que se instale desde Steam.
# ---- CNF page, its community fix and game settings (from upstream)
GitHub ||| GitHub
Running... ||| Ejecutándose...
1.5. Get Community Fix ||| 1.5. Obtener el Community Fix
3. Game settings ||| 3. Ajustes del juego
A community patch/fix for larp.exe, but it is not required. When you update the runner normally, you need to apply this patch again. ||| Un parche/fix de la comunidad para larp.exe, pero no es obligatorio. Al actualizar el runner normalmente, tienes que volver a aplicar este parche.
(Patch applied) ||| (Parche aplicado)
(Not applied, but not required) ||| (No aplicado, pero no es necesario)
Install V ||| Instalar V
Delete Community fix ||| Eliminar Community Fix
Change game folder ||| Cambiar carpeta del juego
Pick the game folder. It is also the Game Folder in Settings, and game-dir.txt is rewritten with it. ||| Elige la carpeta del juego. También es la Game Folder de Ajustes, y game-dir.txt se reescribe con ella.
Choose the game folder ||| Elige la carpeta del juego
Choose a fix release (newest first): ||| Elige una versión del fix (primero las más nuevas):
Choose a CNF release to download: ||| Elige una versión de CNF para descargar:
Download the normal runner first: 1. Get the runner. ||| Descarga primero el runner normal: 1. Obtener el runner.
Not applied yet. Click Install V. ||| Aún no aplicado. Haz clic en Instalar V.
Puts back the normal larp.exe (larp-original.exe). Works only while the fix is applied. ||| Restaura el larp.exe normal (larp-original.exe). Solo funciona mientras el fix esté aplicado.
Pipeline / shared cache for CNF ||| Pipeline / caché compartida de CNF
Mods for CNF may not work yet. This has not been tested. ||| Los mods de CNF puede que aún no funcionen. No se ha probado.
%LOCALAPPDATA%\CNF-Larp\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\CNF-Larp\mods. El launcher la crea si falta. La carpeta no se puede cambiar aquí.
Found automatically: %LOCALAPPDATA%\CNF-Larp\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Se encuentra automáticamente: %LOCALAPPDATA%\CNF-Larp\data\<TITLE_ID>\saves. El ID del título es distinto en cada ordenador, así que el launcher lo busca por ti. La carpeta no se puede cambiar aquí.
Not found yet. Start CNF once so its data\TITLE_ID\saves folder is created, then press Refresh. ||| Aún no se encuentra. Inicia CNF una vez para que se cree la carpeta data\TITLE_ID\saves y luego pulsa Refresh.
Not found yet. Start CNF once, so its data\TITLE_ID folder is made, then open this page again. ||| Aún no se encuentra. Inicia CNF una vez para que se cree la carpeta data\TITLE_ID y vuelve a abrir esta página.
Play Series S ||| Jugar Series S
Play Series X ||| Jugar Series X
Wait until CNF has finished. ||| Espera a que CNF termine.
Set the Game Folder in Settings first. game-dir.txt is written with it. ||| Primero define la Game Folder en Ajustes. Con ella se escribe game-dir.txt.
Install downloads larp.zip, extracts it and writes game-dir.txt with your Game Folder. Play runs series-s.cmd or series-x.cmd. ||| Install descarga larp.zip, lo extrae y escribe game-dir.txt con tu Game Folder. Play ejecuta series-s.cmd o series-x.cmd.
Downloads the newest larp.zip. ||| Descarga el larp.zip más reciente.
Could not load the CNF releases: {0} ||| No se pudieron cargar las versiones de CNF: {0}
Could not load the fix releases: {0} ||| No se pudieron cargar las versiones del fix: {0}
Could not read the CNF release page: {0} ||| No se pudo leer la página de versiones de CNF: {0}
Could not read the fix releases: {0} ||| No se pudieron leer las versiones del fix: {0}
Failed to delete the CNF cache: {0} ||| No se pudo borrar la caché de CNF: {0}
Not written: {0} ||| No se guardó: {0}
Install failed (is the game still running?): {0} ||| Falló la instalación (¿el juego sigue abierto?): {0}
Delete failed (is the game still running?): {0} ||| Falló el borrado (¿el juego sigue abierto?): {0}
Downloading larp.zip... ||| Descargando larp.zip...
No Windows fix was found in the releases. ||| No se encontró ningún fix para Windows en las versiones.
No releases with a larp.zip were found. ||| No se encontraron versiones con larp.zip.
Pick any release. ||| Elige cualquier versión.
CNF Mods Folder ||| Carpeta de mods de CNF
CNF Save folder ||| Carpeta de partidas de CNF
The options of the game's F10 menu. Each change is written to settings.ini. ||| Las opciones del menú F10 del juego. Cada cambio se guarda en settings.ini.
F9 shows the performance panel (frame rate and time, memory); F10 the settings menu: the upscaler (DLSS or FSR) with its mode and sharpening, frame generation (by DLSS or FSR) and Reflex, kept for the next launch. ||| F9 muestra el panel de rendimiento (tasa de fotogramas y tiempo, memoria); F10 el menú de ajustes: el reescalador (DLSS o FSR) con su modo y nitidez, la generación de fotogramas (con DLSS o FSR) y Reflex, que se mantienen para el próximo inicio.
Install from a zip file ||| Instalar desde un archivo zip
Original CNF ||| CNF original
original CNF build ||| compilación original de CNF
Larpcity (Community) ||| Larpcity (Community)
Community CNF-Larp ||| CNF-Larp de la comunidad
Check manually added CNF ||| Comprobar CNF añadido manualmente
Move CNF folder ||| Mover carpeta de CNF
Set default folder ||| Usar carpeta predeterminada
Pick a CNF-Larp folder you put in place yourself. Updates, the shared cache and the saves then use that folder. ||| Elige una carpeta CNF-Larp que hayas puesto tú mismo. Las actualizaciones, la caché compartida y las partidas usarán esa carpeta.
Move the whole CNF-Larp folder to another place. Updates, the shared cache and the saves then use the new place. ||| Mueve toda la carpeta CNF-Larp a otro lugar. Las actualizaciones, la caché compartida y las partidas usarán el nuevo lugar.
Use the standard CNF-Larp folder in your AppData again. Files are not moved. ||| Volver a usar la carpeta estándar de CNF-Larp en AppData. Los archivos no se mueven.
Original CNF save folder ||| Carpeta de guardados de CNF original
Larpcity (Community) save folder ||| Carpeta de guardados de CNF-Larp de la comunidad
Original CNF Mods Folder ||| Carpeta de mods de Original CNF
Larpcity (Community) Mods Folder ||| Carpeta de mods de Larpcity (Community)
Could not connect to git.gtahub.st. The site may be blocked on your network or temporarily unavailable. Check your internet connection (or try a different network), then try again. ||| No se pudo conectar con git.gtahub.st. Es posible que el sitio esté bloqueado en tu red o no esté disponible en este momento. Revisa tu conexión a internet (o prueba otra red) e inténtalo de nuevo.
This folder does not look like CNF-Larp. Pick the folder that contains bin\larp.exe, series-s.cmd or series-x.cmd. ||| Esta carpeta no parece CNF-Larp. Elige la carpeta que contiene bin\larp.exe, series-s.cmd o series-x.cmd.
CNF is not installed here, so there is nothing to move. ||| CNF no está instalado aquí, así que no hay nada que mover.
The CNF-Larp folder will be moved to a new place. Moving it can break system settings that point to the old folder, for example shortcuts or links. Continue carefully? ||| La carpeta CNF-Larp se moverá a otro lugar. Moverla puede romper ajustes del sistema que apuntan a la carpeta antigua, por ejemplo accesos directos o enlaces. ¿Continuar con cuidado?
Pick a place outside the CNF-Larp folder. ||| Elige un lugar fuera de la carpeta CNF-Larp.
A folder named CNF-Larp already exists in {0}. Pick another place. ||| Ya existe una carpeta CNF-Larp en {0}. Elige otro lugar.
Preparing the move... ||| Preparando el traslado...
Moving CNF-Larp: {0}% ({1} of {2}) ||| Moviendo CNF-Larp: {0}% ({1} de {2})
Could not move CNF-Larp: {0} ||| No se pudo mover CNF-Larp: {0}
CNF-Larp was moved to: {0} ||| CNF-Larp se movió a: {0}
Choose the CNF-Larp folder ||| Elige la carpeta CNF-Larp
Choose where to move CNF-Larp ||| Elige dónde mover CNF-Larp
Pick a runner. Its install, Play, game settings and log show under the cards. ||| Elige un runner. Su instalación, Jugar, los ajustes del juego y el registro aparecen bajo las tarjetas.
Downloads the newest release. ||| Descarga la versión más reciente.
Pick a zip of the runner that is on this PC already. ||| Elige un zip del runner que ya esté en este PC.
Found automatically: %LOCALAPPDATA%\CNF-Larp-Community\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Se encuentra automáticamente: %LOCALAPPDATA%\CNF-Larp-Community\data\<TITLE_ID>\saves. El ID del título es distinto en cada ordenador, así que el lanzador lo busca por ti. La carpeta no se puede cambiar aquí.
%LOCALAPPDATA%\CNF-Larp-Community\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\CNF-Larp-Community\mods. El lanzador la crea si falta. La carpeta no se puede cambiar aquí.
Folder: ||| Carpeta:
Install downloads a FULL build from github.com/larpcity/larp, extracts it and writes game-dir.txt with your Game Folder. Play runs series-s.cmd or series-x.cmd. ||| Instalar descarga una versión FULL de github.com/larpcity/larp, la extrae y escribe game-dir.txt con tu carpeta del juego. Jugar ejecuta series-s.cmd o series-x.cmd.
Could not connect to github.com. Check your internet connection, then try again. ||| No se pudo conectar con github.com. Comprueba tu conexión a internet y vuelve a intentarlo.
The download of the original CNF cannot be reached. Larpcity (Community) is the same runner, kept up by the community on GitHub. ||| No se puede acceder a la descarga del CNF original. Larpcity (Community) es el mismo runner, mantenido por la comunidad en GitHub.
Install Larpcity (Community) instead? ||| ¿Instalar Larpcity (Community) en su lugar?
Installed (manual install). ||| Instalado (instalación manual).
New commits: ||| Nuevos commits:
Update available: {0} ||| Actualización disponible: {0}
Tell me when an installed runner has new commits or a new release. Runners with an update get an Update badge in the sidebar either way. ||| Avísame cuando un runner instalado tenga nuevos commits o una nueva versión. Los runners con una actualización muestran una etiqueta Actualizar en la barra lateral en cualquier caso.
# ---- ported from upstream v2.5.0: Auto Save, Export/Import, MFG Unlocker, Pre-launch tips, Discord RPC
Discord RPC: OFF ||| Discord RPC: NO
Discord RPC: ON ||| Discord RPC: SÍ
Show Pre-launch Tips: ON ||| Mostrar consejos antes de jugar: SÍ
Show Pre-launch Tips: OFF ||| Mostrar consejos antes de jugar: NO
Don't show this again ||| No volver a mostrar
Darner Mods Folder ||| Carpeta de mods de Darner
VIctory Based Runners Mods Folder ||| Carpeta de mods de los runners basados en VIctory
Not installed for any runner. ||| No está instalado para ningún runner.
Auto Save ||| Guardado automático
Re-Save ||| Volver a guardar
Darner Save folder ||| Carpeta de guardado de Darner
VIctory Based Runners Save folder ||| Carpeta de guardado de los runners basados en VIctory
Choose at least one runner. ||| Elige al menos un runner.
This backup stays the same from now on, however often you install. To bring your current save back, press Re-Save. ||| Esta copia de seguridad se mantiene igual a partir de ahora, sin importar cuántas veces instales. Para recuperar tu guardado actual, pulsa Re-Save.
VIctory Based Runners ||| Runners basados en VIctory
Installed for: {0} ||| Instalado para: {0}
Latest version: {0} ||| Última versión: {0}
Up to date ({0}). ||| Actualizado ({0}).
Only Install "Update" if you have a full build! ||| Solo instala "Update" si tienes una versión completa.
Export/Import Save ||| Exportar/Importar guardado
Export Save ||| Exportar guardado
Import Save ||| Importar guardado
Choose the runner whose save you want to export. ||| Elige el runner cuyo guardado quieres exportar.
No installed runner has a saves folder yet. ||| Ningún runner instalado tiene todavía una carpeta de guardados.
Exported {0}. ||| Exportado {0}.
Do not select a sub-folder or a parent folder of the saves folder. You must select the saves folder itself. ||| No selecciones una subcarpeta ni una carpeta superior de la carpeta de guardados. Debes seleccionar la carpeta de guardados en sí.
Name this save ||| Nombra este guardado
Give the save a name: ||| Dale un nombre al guardado:
A save with this name already exists. ||| Ya existe un guardado con este nombre.
Imported {0}. ||| Importado {0}.
Export failed: {0} ||| Error al exportar: {0}
Import failed: {0} ||| Error al importar: {0}
The folder must be named "saves". Choose the saves folder itself. ||| La carpeta debe llamarse "saves". Elige la carpeta de guardados en sí.
The name contains characters that are not allowed in a file name. ||| El nombre contiene caracteres no permitidos en un nombre de archivo.
Choose folder ||| Elegir carpeta
MFG Unlocker for Nvidia ||| MFG Unlocker para Nvidia
Unlocks Multi Frame Generation for Nvidia cards. It does NOT work on AMD cards! ||| Desbloquea Multi Frame Generation para tarjetas Nvidia. ¡NO funciona en tarjetas AMD!
Install MFG Unlocker into: ||| Instalar MFG Unlocker en:
Could not read the MFG Unlocker release page: {0} ||| No se pudo leer la página de versiones de MFG Unlocker: {0}
The newest release has no MFGUnlocker zip. ||| La versión más reciente no tiene el zip de MFGUnlocker.
Could not read the MFG Unlocker releases: {0} ||| No se pudieron leer las versiones de MFG Unlocker: {0}
No MFG Unlocker release with a zip was found. ||| No se encontró ninguna versión de MFG Unlocker con zip.
Choose an MFG Unlocker version to download: ||| Elige una versión de MFG Unlocker para descargar:
Install an older MFG Unlocker ||| Instalar una versión anterior de MFG Unlocker
Delete winmm.dll from: {0}? Other mods are not touched. ||| ¿Eliminar winmm.dll de: {0}? Los demás mods no se tocan.
Could not install MFG Unlocker: {0} ||| No se pudo instalar MFG Unlocker: {0}
(newest) ||| (más reciente)
Which runner's saves do you want to bring back? ||| ¿De qué runner quieres recuperar las partidas?
There is no saves.old backup to bring back yet. A backup is made the first time you press Install. ||| Todavía no hay una copia saves.old que restaurar. Se crea la primera vez que pulsas Install.
Choose a save in the list first. ||| Primero elige una partida de la lista.
Loading saves... ||| Cargando partidas...
No saves in the list yet. ||| Todavía no hay partidas en la lista.
Install save ||| Instalar partida
Could not delete everything: {0} ||| No se pudo borrar todo: {0}
""";
}
