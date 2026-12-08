// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Services;

// English text ||| French text. {0}, {1}: any text; {n0}: a number. Lines starting with # are comments.
public static partial class Localizer
{
    private const string FrData = """
# ---- helper profile, logs, sessions page
Shader cache of Wine's helper programs ||| Cache de shaders des programmes auxiliaires de Wine
The driver's shader cache is off for explorer.exe and xalia.exe, so the game keeps its cache file. ||| Le cache de shaders du pilote est désactivé pour explorer.exe et xalia.exe, le jeu garde donc son fichier de cache.
Wine's helper programs (explorer.exe, xalia.exe) each take one of the driver's shader cache files at a start. The game can then get another file than last time and compile its shaders again. A driver profile switches the cache off for those two. ||| Les programmes auxiliaires de Wine (explorer.exe, xalia.exe) prennent chacun un fichier du cache de shaders du pilote à chaque démarrage. Le jeu peut alors recevoir un autre fichier que la dernière fois et recompiler ses shaders. Un profil du pilote désactive le cache pour ces deux-là.
~/.nv/nvidia-application-profiles-rc could not be read, so the launcher leaves it alone. The README says what to add by hand. ||| ~/.nv/nvidia-application-profiles-rc n'a pas pu être lu, le launcher n'y touche donc pas. Le README indique quoi ajouter à la main.
Add the profile ||| Ajouter le profil
Add a profile to NVIDIA's settings file (~/.nv/nvidia-application-profiles-rc) that switches the shader cache off for Wine's explorer.exe and xalia.exe? ||| Ajouter au fichier de réglages de NVIDIA (~/.nv/nvidia-application-profiles-rc) un profil qui désactive le cache de shaders pour explorer.exe et xalia.exe de Wine ?
What is in the file stays, and a copy of it as it is now is kept beside it. It applies from the next start of the game. ||| Ce que contient le fichier est conservé, et une copie de son état actuel est gardée à côté. Cela s'applique dès le prochain démarrage du jeu.
LOGS ||| JOURNAUX
Show every line in the logs, also the ones every start prints that say nothing about the game (Proton looking for SteamVR, game fixes that were skipped). ||| Afficher toutes les lignes des journaux, y compris celles que chaque démarrage écrit et qui ne disent rien du jeu (Proton cherchant SteamVR, correctifs de jeu ignorés).
Every run that was started from this launcher: when, with what, how long, how fast and how it ended. The newest is on top. ||| Chaque lancement fait depuis ce launcher : quand, avec quoi, combien de temps, à quelle vitesse et comment il s'est terminé. Le plus récent est en haut.
No sessions yet. Each run is written down from now on. ||| Aucune session pour l'instant. Chaque lancement est désormais noté.
{n0} sessions, {1} played ||| {n0} sessions, {1} de jeu
1 session, {0} played ||| 1 session, {0} de jeu
Started ||| Début
Runner ||| Runner
Profile ||| Profil
Length ||| Durée
How it ended ||| Fin
Error code {n0} ||| Code d'erreur {n0}
Stopped ||| Arrêté
Ended well ||| Terminé normalement
{0} · with a preload ||| {0} · avec préchargement
The newest {n0} are shown. ||| Les {n0} plus récentes sont affichées.
The frame rates are measured by MangoHud: turn it on in Settings > Linux. ||| Les FPS sont mesurés par MangoHud : activez-le dans Paramètres > Linux.
Frame rates are measured on Linux only (by MangoHud). ||| Les FPS ne sont mesurés que sous Linux (par MangoHud).
# ---- shader cache check
A shader preload is running on the Darner page. Wait for it to finish, or press Stop there, then start the game. ||| Un préchargement des shaders est en cours sur la page Darner. Attendez qu'il se termine, ou cliquez sur « Arrêter » là-bas, puis lancez le jeu.
A shader preload is running on the Darner page. Wait for it to finish, or press Stop there, then save the profile. ||| Un préchargement des shaders est en cours sur la page Darner. Attendez qu'il se termine, ou cliquez sur « Arrêter » là-bas, puis enregistrez le profil.
Darner is running. Stop it on the Darner page first. ||| Darner est en cours d'exécution. Arrêtez-le d'abord sur la page Darner.
NVIDIA shader cache ||| Cache de shaders NVIDIA
{0} GB, far over its limit of 4 GB: the game can then build its shaders anew for minutes at every start. Emptying it costs one slow start. ||| {0} Go, bien au-delà de sa limite de 4 Go : le jeu peut alors recréer ses shaders pendant des minutes à chaque démarrage. Le vider coûte un démarrage lent.
{0} GB of compiled shaders (the limit is 4 GB). ||| {0} Go de shaders compilés (la limite est de 4 Go).
Empty it ||| Le vider
Stop the game first: the driver is using its shader cache. ||| Arrêtez d'abord le jeu : le pilote utilise son cache de shaders.
Empty the NVIDIA shader cache? ||| Vider le cache de shaders NVIDIA ?
The next start of the game is slow once, while the driver fills it again. Nothing else is lost. ||| Le prochain démarrage du jeu sera lent une fois, le temps que le pilote le remplisse à nouveau. Rien d'autre n'est perdu.
# ---- sessions, profiles, background preload
Darner build ||| Build Darner
Compare builds ||| Comparer les builds
Hide the comparison ||| Masquer la comparaison
How each build ran: its sessions, the time played and, with MangoHud, the frame rate. ||| Comment chaque build a tourné : ses sessions, le temps de jeu et, avec MangoHud, les images par seconde.
No sessions yet. Each run with Darner is written down from now on. ||| Aucune session pour l'instant. Chaque lancement avec Darner est désormais noté.
Sessions ||| Sessions
Played ||| Temps de jeu
Average fps ||| FPS moyens
1% low ||| 1 % bas
Ended with an error ||| Terminé avec une erreur
Last played ||| Dernière partie
under a minute ||| moins d'une minute
{n0} h {n1} min ||| {n0} h {n1} min
{n0} min ||| {n0} min
The frame rates are measured by MangoHud: turn it on in Settings > Linux. Runs shorter than 2 minutes and runs that preloaded are left out of them. The build in use is green. ||| Les FPS sont mesurés par MangoHud : activez-le dans Paramètres > Linux. Les lancements de moins de 2 minutes et ceux qui ont préchargé les shaders ne comptent pas. Le build utilisé est en vert.
Frame rates are measured on Linux only (by MangoHud). The build in use is green. ||| Les FPS ne sont mesurés que sous Linux (par MangoHud). Le build utilisé est en vert.
Preload new builds in the background ||| Précharger les nouveaux builds en arrière-plan
A build you install or add is preloaded right away, without starting the game, so it is ready when you play. Stop ends a preload. ||| Un build que vous installez ou ajoutez est préchargé aussitôt, sans lancer le jeu, pour être prêt quand vous jouez. « Arrêter » met fin au préchargement.
Preloading in the background: {0} ({n1} more waiting) ||| Préchargement en arrière-plan : {0} ({n1} autres en attente)
Preloading in the background: {0} ||| Préchargement en arrière-plan : {0}
Preload ||| Précharger
Waiting ||| En attente
This build waits for its preload: it starts when nothing else is running. ||| Ce build attend son préchargement : il commence quand rien d'autre ne tourne.
Makes this build's shaders in the background, without starting the game. Takes several minutes; Stop ends it. ||| Crée les shaders de ce build en arrière-plan, sans lancer le jeu. Cela prend plusieurs minutes ; « Arrêter » y met fin.
Profiles ||| Profils
A profile keeps a runner with its start tools and, for Darner, the build and its Game Settings. Play puts all of it in place and starts the game. ||| Un profil garde un runner avec ses outils de démarrage et, pour Darner, le build et ses réglages du jeu. « Jouer » met tout en place et lance le jeu.
No profiles yet. Set the launcher up the way you want to play, then save it here. ||| Aucun profil pour l'instant. Réglez le launcher comme vous voulez jouer, puis enregistrez-le ici.
Save the current setup as a profile ||| Enregistrer la configuration actuelle comme profil
Puts this profile's runner, build, Game Settings and start tools in place and starts the game. ||| Met en place le runner, le build, les réglages du jeu et les outils de démarrage de ce profil, puis lance le jeu.
Saves what is set up right now into this profile. ||| Enregistre dans ce profil ce qui est réglé en ce moment.
Gives this profile another name. ||| Donne un autre nom à ce profil.
Deletes this profile. Builds and settings stay as they are. ||| Supprime ce profil. Les builds et les réglages restent tels quels.
New profile ||| Nouveau profil
Runner: ||| Runner :
The profile keeps what is set up right now: the start tools of Settings > Linux and, for Darner, the build in use and its Game Settings. ||| Le profil garde ce qui est réglé en ce moment : les outils de démarrage de Paramètres > Linux et, pour Darner, le build utilisé et ses réglages du jeu.
Install a runner first: a profile is saved from a setup that can start the game. ||| Installez d'abord un runner : un profil s'enregistre à partir d'une configuration capable de lancer le jeu.
There is a profile named "{0}" already. Press Update on it, or choose another name. ||| Il existe déjà un profil nommé « {0} ». Cliquez sur « Mettre à jour » sur celui-ci, ou choisissez un autre nom.
Save what is set up right now into "{0}"? ||| Enregistrer dans « {0} » ce qui est réglé en ce moment ?
Rename the profile ||| Renommer le profil
Delete the profile "{0}"? ||| Supprimer le profil « {0} » ?
"{0}" was not started. {1} ||| « {0} » n'a pas été lancé. {1}
Stop the game (or the preload) first. ||| Arrêtez d'abord le jeu (ou le préchargement).
Its build "{0}" is no longer kept. Choose a build on the Darner page and press Update on the profile. ||| Son build « {0} » n'est plus conservé. Choisissez un build sur la page Darner et cliquez sur « Mettre à jour » sur le profil.
darner.exe is not installed yet. Click Install on the Darner page. ||| darner.exe n'est pas encore installé. Cliquez sur « Installer » sur la page Darner.
There is no runner "{0}" any more. ||| Le runner « {0} » n'existe plus.
The build "{0}" was not put in use. ||| Le build « {0} » n'a pas été mis en service.
Its Game Settings could not be written: {0} ||| Ses réglages du jeu n'ont pas pu être écrits : {0}
# ---- builds, checks, start tools, report (longer patterns first)
Build in use ||| Build utilisé
Every darner.exe you install, add or keep in the game folder as darner-NAME.exe is listed here under its own name. Choosing one puts it in the game folder as darner.exe. ||| Chaque darner.exe que vous installez, ajoutez ou gardez dans le dossier du jeu sous le nom darner-NOM.exe apparaît ici sous son propre nom. En choisir un le place dans le dossier du jeu en tant que darner.exe.
Manage builds ||| Gérer les builds
Hide the list ||| Masquer la liste
Roll back ||| Revenir au précédent
Add a build from a file ||| Ajouter un build depuis un fichier
Keeps a darner.exe you built or downloaded yourself as a build you can switch to. ||| Garde un darner.exe que vous avez compilé ou téléchargé vous-même comme build vers lequel vous pouvez basculer.
Shows every build with its notes, to rename or delete one. ||| Affiche chaque build avec ses notes, pour le renommer ou le supprimer.
No build in the game folder: choose one ||| Aucun build dans le dossier du jeu : choisissez-en un
Back to the build that was in use before: {0} ||| Revenir au build utilisé auparavant : {0}
{0}   ·   preloaded {1}   ·   last played {2} ||| {0}   ·   préchargé le {1}   ·   dernière partie le {2}
{0}   ·   not preloaded yet   ·   last played {1} ||| {0}   ·   pas encore préchargé   ·   dernière partie le {1}
{0}   ·   preloaded {1} ||| {0}   ·   préchargé le {1}
{0}   ·   not preloaded yet ||| {0}   ·   pas encore préchargé
In use ||| Utilisé
Preloaded {0} ||| Préchargé le {0}
Not preloaded yet ||| Pas encore préchargé
Last played {0}, {n1} min ||| Dernière partie le {0}, {n1} min
Last started {0} ||| Dernier lancement le {0}
Release ||| Version publiée
Found in the game folder ||| Trouvé dans le dossier du jeu
Added from a file ||| Ajouté depuis un fichier
Use ||| Utiliser
Puts this build in the game folder as darner.exe. ||| Place ce build dans le dossier du jeu en tant que darner.exe.
Mark as preloaded ||| Marquer comme préchargé
For a build whose shaders you preloaded before the launcher kept track: it is not asked about again. ||| Pour un build dont vous avez préchargé les shaders avant que le launcher n'en garde la trace : la question n'est plus posée pour lui.
Not preloaded ||| Non préchargé
Takes the mark away, for when the shader cache was cleared or the graphics driver changed. ||| Retire la marque, par exemple quand le cache de shaders a été vidé ou que le pilote graphique a changé.
Rename ||| Renommer
Gives this build another name. ||| Donne un autre nom à ce build.
The build in use cannot be deleted here. ||| Le build utilisé ne peut pas être supprimé ici.
Deletes the kept copy of this build. ||| Supprime la copie gardée de ce build.
Stop the game before switching to another build. ||| Arrêtez le jeu avant de passer à un autre build.
"{0}" has not been preloaded on this PC yet. Its first start needs a shader preload, which takes several minutes. ||| « {0} » n'a pas encore été préchargé sur ce PC. Son premier lancement nécessite un préchargement des shaders, qui prend plusieurs minutes.
Switch to it? ||| Basculer vers ce build ?
Could not switch to this build: {0} ||| Impossible de passer à ce build : {0}
Rename the build ||| Renommer le build
Name: ||| Nom :
Delete the kept copy of "{0}"? ||| Supprimer la copie gardée de « {0} » ?
Choose the darner.exe builds to keep ||| Choisissez les builds darner.exe à garder
"{0}" has not been preloaded on this PC yet. Without a preload the game makes its shaders while you play, which stutters. ||| « {0} » n'a pas encore été préchargé sur ce PC. Sans préchargement, le jeu crée ses shaders pendant que vous jouez, ce qui provoque des saccades.
Preload the shaders first? It takes several minutes, then the game starts. ||| Précharger les shaders d'abord ? Cela prend plusieurs minutes, puis le jeu démarre.
You changed Game Settings but did not save them, so the game would start with the old ones. ||| Vous avez modifié les Réglages du jeu sans les enregistrer : le jeu démarrerait donc avec les anciens.
Save them now? ||| Les enregistrer maintenant ?
Installed: {0} (build {1}) ||| Installée : {0} (build {1})
No darner.exe in the game folder. Click Install, or Use on a build. ||| Aucun darner.exe dans le dossier du jeu. Cliquez sur Installer, ou sur Utiliser pour un build.
Starting the preload ||| Démarrage du préchargement
Step 1 of 3: translating shaders ||| Étape 1 sur 3 : traduction des shaders
Step 2 of 3: building pipelines ||| Étape 2 sur 3 : création des pipelines
Step 3 of 3: storing the pipelines the game loads first ||| Étape 3 sur 3 : stockage des pipelines que le jeu charge en premier
Done. ||| Terminé.
Reading what earlier runs left. The first count can take a minute to show. ||| Lecture de ce que les lancements précédents ont laissé. Le premier décompte peut mettre une minute à s'afficher.
{0} of {1} files · about a minute left for this step ||| {0} sur {1} fichiers · environ une minute restante pour cette étape
{0} of {1} files · about {n2} min left for this step ||| {0} sur {1} fichiers · environ {n2} min restantes pour cette étape
{0} of {1} files ||| {0} sur {1} fichiers
{0} of {1} pipelines · about a minute left for this step ||| {0} sur {1} pipelines · environ une minute restante pour cette étape
{0} of {1} pipelines · about {n2} min left for this step ||| {0} sur {1} pipelines · environ {n2} min restantes pour cette étape
{0} of {1} pipelines ||| {0} sur {1} pipelines
Checks ||| Vérifications
What the launcher checks before a start: graphics driver, Direct3D 12, DXC, graphics memory, other runners. ||| Ce que le launcher vérifie avant un lancement : pilote graphique, Direct3D 12, DXC, mémoire graphique, autres runners.
✕  Checks: {n0} problem ||| ✕  Vérifications : {n0} problème
✕  Checks: {n0} problems ||| ✕  Vérifications : {n0} problèmes
!  Checks: {n0} to know ||| !  Vérifications : {n0} à savoir
✓  Checks passed ||| ✓  Vérifications réussies
Checks before a start ||| Vérifications avant un lancement
Check again ||| Vérifier à nouveau
Working... ||| En cours...
Fix ||| Corriger
umu-run is installed: it starts the runners through Proton. ||| umu-run est installé : il lance les runners via Proton.
umu-run was not found. ||| umu-run est introuvable.
"{0}" is not on this PC yet: umu-run downloads it at the first start, which takes a few minutes. ||| « {0} » n'est pas encore sur ce PC : umu-run le télécharge au premier lancement, ce qui prend quelques minutes.
Vulkan graphics driver ||| Pilote graphique Vulkan
Could not be checked: vulkaninfo is not installed (package vulkan-tools). ||| Vérification impossible : vulkaninfo n'est pas installé (paquet vulkan-tools).
Only a software renderer was found ({0}): the graphics card's Vulkan driver is not installed or not working. ||| Seul un moteur de rendu logiciel a été trouvé ({0}) : le pilote Vulkan de la carte graphique n'est pas installé ou ne fonctionne pas.
No Vulkan device was found: install your graphics card's Vulkan driver. ||| Aucun périphérique Vulkan trouvé : installez le pilote Vulkan de votre carte graphique.
The Wine prefix does not exist yet: it is set up at the first start (about ten seconds). ||| Le préfixe Wine n'existe pas encore : il est créé au premier lancement (une dizaine de secondes).
d3d12.dll or d3d12core.dll is missing from the Wine prefix: choose a current GE-Proton in Settings > Linux, or Reset the prefix there. ||| d3d12.dll ou d3d12core.dll est absent du préfixe Wine : choisissez un GE-Proton récent dans Réglages > Linux, ou réinitialisez-y le préfixe.
The prefix has Wine's own D3D12, which the runners cannot use ("no D3D12 device"): choose a current GE-Proton in Settings > Linux. ||| Le préfixe contient le D3D12 propre à Wine, que les runners ne peuvent pas utiliser ("no D3D12 device") : choisissez un GE-Proton récent dans Réglages > Linux.
vkd3d-proton is in the Wine prefix. ||| vkd3d-proton est dans le préfixe Wine.
Installed in the Wine prefix. ||| Installé dans le préfixe Wine.
Not in the Wine prefix. Darner does not need it; the VIctory forks build their overlay shaders with it. ||| Absent du préfixe Wine. Darner n'en a pas besoin ; les forks de VIctory compilent avec lui les shaders de leur overlay.
Install it ||| L'installer
DXC shader compiler ||| Compilateur de shaders DXC
dxcompiler.dll and dxil.dll are installed. ||| dxcompiler.dll et dxil.dll sont installés.
Not installed: the runner cannot build its shaders and the screen stays black. ||| Non installé : le runner ne peut pas compiler ses shaders et l'écran reste noir.
Download DXC ||| Télécharger DXC
Graphics memory ||| Mémoire graphique
Could not be read from nvidia-smi. ||| Lecture impossible depuis nvidia-smi.
{0} of {1} GB already in use by other programs. Close programs that use the graphics card (browsers, video, other games) for a smoother game. ||| {0} sur {1} Go déjà utilisés par d'autres programmes. Fermez les programmes qui utilisent la carte graphique (navigateurs, vidéo, autres jeux) pour un jeu plus fluide.
{0} of {1} GB already in use by other programs. ||| {0} sur {1} Go déjà utilisés par d'autres programmes.
Disk space ||| Espace disque
Could not be read for the shader cache. ||| Lecture impossible pour le cache de shaders.
{n0} GB free for the shader cache. Compiled shaders cannot be kept: free some space. ||| {n0} Go libres pour le cache de shaders. Les shaders compilés ne peuvent pas être gardés : libérez de l'espace.
{n0} GB free for the shader cache. A full preload can take several GB. ||| {n0} Go libres pour le cache de shaders. Un préchargement complet peut prendre plusieurs Go.
{n0} GB free for the shader cache. ||| {n0} Go libres pour le cache de shaders.
No other runner open ||| Aucun autre runner ouvert
Nothing else is using the graphics card's memory for the game. ||| Rien d'autre n'utilise la mémoire de la carte graphique pour le jeu.
Another runner is open ||| Un autre runner est ouvert
{0} is still running: the graphics card has no memory for two. ||| {0} est toujours en cours d'exécution : la carte graphique n'a pas assez de mémoire pour deux.
Stop it ||| L'arrêter
The checks found a problem: ||| Les vérifications ont trouvé un problème :
The checks found {n0} problems: ||| Les vérifications ont trouvé {n0} problèmes :
The Checks button has a fix for the ones the launcher can fix. Start anyway? ||| Le bouton Vérifications propose une correction pour ceux que le launcher peut corriger. Lancer quand même ?
START THE GAME WITH ||| LANCER LE JEU AVEC
MangoHud: an overlay with the frame rate, frame times and the load of the processor and graphics card. ||| MangoHud : une surcouche avec les images par seconde, les temps d'image et la charge du processeur et de la carte graphique.
GameMode: asks the system for its performance settings while the game runs. ||| GameMode : demande au système ses réglages de performance pendant que le jeu tourne.
gamescope: runs the game in its own display session, with these options: ||| gamescope : lance le jeu dans sa propre session d'affichage, avec ces options :
gamescope's own options, for example: -f (fullscreen), -W 2560 -H 1440 (output size), -r 120 (refresh rate). ||| Options propres à gamescope, par exemple : -f (plein écran), -W 2560 -H 1440 (taille de sortie), -r 120 (fréquence de rafraîchissement).
Not installed, so left out of the start: {0}. Install with your package manager, e.g. sudo dnf install {1} ||| Non installé, donc laissé de côté au lancement : {0}. Installez-le avec votre gestionnaire de paquets, p. ex. sudo dnf install {1}
Saved as soon as you switch them. They apply to every runner at its next start. Inside gamescope, MangoHud is shown by gamescope itself (--mangoapp). ||| Enregistrés dès que vous les changez. Ils s'appliquent à chaque runner à son prochain lancement. Dans gamescope, MangoHud est affiché par gamescope lui-même (--mangoapp).
Saved as soon as you switch them. They apply to every runner at its next start. ||| Enregistrés dès que vous les changez. Ils s'appliquent à chaque runner à son prochain lancement.
Save report ||| Enregistrer un rapport
Writes a file with the last run, the checks and the end of this log: what is needed to find out why a start went wrong. ||| Écrit un fichier avec le dernier lancement, les vérifications et la fin de ce journal : ce qu'il faut pour comprendre pourquoi un lancement a échoué.
# ---- sidebar and window
- New Update available ||| - Mise à jour disponible
Minimize ||| Réduire
Maximize / Restore ||| Agrandir / Restaurer
Close ||| Fermer
Github Page ||| Page GitHub
Home ||| Accueil
Launch ||| Lancer
Save ||| Sauvegardes
Mods ||| Mods
Port Status ||| État du port
Runners ||| Runners
Settings ||| Paramètres
Language ||| Langue
A new launcher update is available ||| Une nouvelle mise à jour du launcher est disponible
Questions & Requests? ||| Questions et suggestions ?
Click here ||| Cliquez ici
# ---- launch page
Rename this runner ||| Renommer ce runner
Launch options for this runner ||| Options de lancement de ce runner
Runner Status ||| État du runner
Please select a runner ||| Sélectionnez un runner
Runner Settings ||| Paramètres du runner
GPU: Off ||| GPU : désact.
Console: OFF ||| Console : NON
Console: N/A ||| Console : n/d
Choose your graphics card (AMD, Nvidia, or Off). When Off, recommended settings are disabled. ||| Choisissez votre carte graphique (AMD, Nvidia ou désactivée). Si elle est désactivée, les réglages recommandés sont désactivés.
Click to cycle between Xbox Series X, Xbox Series S, and OFF for this runner. ||| Cliquez pour passer entre Xbox Series X, Xbox Series S et NON pour ce runner.
↻  Update Source ||| ↻  Mettre à jour le code
Download or update the runner's source with git. Nothing is built or run. ||| Télécharge ou met à jour le code source du runner avec git. Rien n'est compilé ni lancé.
Install / Update ||| Installer / Mettre à jour
⚙  Build ||| ⚙  Compiler
Build the source that is already downloaded. The source is not updated. ||| Compile le code déjà téléchargé. Le code n'est pas mis à jour.
▶  Launch Game ||| ▶  Lancer le jeu
Emulator version: - ||| Version de l'émulateur : -
Emulator version: not installed ||| Version de l'émulateur : non installée
Emulator version: unknown ||| Version de l'émulateur : inconnue
Emulator version: {0} ||| Version de l'émulateur : {0}
Source: {0} · not built yet ||| Code : {0} · pas encore compilé
Source: {0} · built: {1} ||| Code : {0} · compilé : {1}
Game Folder and Game Exe are not selected. Please select them in Settings. ||| Le dossier du jeu et l'exe du jeu ne sont pas sélectionnés. Sélectionnez-les dans les paramètres.
Send ||| Envoyer
Git is unavailable ||| Git est indisponible
Downloaded, not built ||| Téléchargé, non compilé
Not installed ||| Non installé
Checking for updates... ||| Recherche de mises à jour...
Source newer than build ||| Code plus récent que la compilation
Up to date ||| À jour
New update available ||| Mise à jour disponible
Could not check for updates ||| Impossible de rechercher les mises à jour
Best with Both ||| Idéal avec les deux
Best with AMD ||| Idéal avec AMD
Best with Nvidia ||| Idéal avec Nvidia
Best with Unknown ||| Idéal avec inconnu
Custom GitHub Repository ||| Dépôt GitHub personnalisé
Green: Runner is installed and up to date. ||| Vert : le runner est installé et à jour.
Red: Runner repository was deleted or is no longer working. ||| Rouge : le dépôt du runner a été supprimé ou ne fonctionne plus.
Yellow: New source upstream (Update Source), or downloaded but not built yet (Build). ||| Jaune : nouveau code disponible sur le dépôt (Mettre à jour le code) ou téléchargé mais pas encore compilé (Compiler).
Yellow: Runner is installed, but an update is available. ||| Jaune : le runner est installé, mais une mise à jour est disponible.
Black: Runner is not built yet. ||| Noir : le runner n'est pas encore compilé.
Black: Runner is not installed yet. ||| Noir : le runner n'est pas encore installé.
# ---- home
Welcome to Americas Launcher ||| Bienvenue dans Americas Launcher
Install a runner, choose your settings and launch your own copy of the game. The Launcher is free and will always remain free. ||| Installez un runner, choisissez vos réglages et lancez votre propre copie du jeu. Le launcher est gratuit et le restera toujours.
Quick Play ||| Jeu rapide
Start setup ||| Démarrer la configuration
Check Update ||| Vérifier les mises à jour
Build ||| Compiler
Play ||| Jouer
Update ||| Mettre à jour
Quick Play settings ||| Réglages du jeu rapide
Change Settings ||| Modifier les réglages
New Setup ||| Nouvelle configuration
Delete Setup ||| Supprimer la configuration
Planned / Future Updates ||| Mises à jour prévues / à venir
•  More launcher languages will be added over time (English, Russian, Spanish, French, Turkish, Polish, Portuguese and Simplified Chinese are already available). ||| •  D'autres langues seront ajoutées au lanceur (anglais, russe, espagnol, français, turc, polonais, portugais et chinois simplifié sont déjà disponibles).
•  The Kelvaroq runner will be added. It is still being built by its own developer and will be added here once it is published. ||| •  Le runner Kelvaroq sera ajouté. Son développeur travaille encore dessus, il sera ajouté ici une fois publié.
•  Runner updates will be supported, and the launcher will be kept up to date with them. ||| •  Les mises à jour des runners seront prises en charge, et le lanceur sera maintenu à jour en conséquence.
Release Notes ||| Notes de version
Buy me a coffee ||| Offrez-moi un café
Runner: {0}. Check Update, Build, then Play. ||| Runner : {0}. Vérifier les mises à jour, Compiler, puis Jouer.
Set up once: pick a runner and its settings. After that it is just Check Update, Build and Play. ||| Configurez une fois : choisissez un runner et ses réglages. Ensuite, il ne reste que Vérifier les mises à jour, Compiler et Jouer.
Darner has nothing to build: Update downloads darner.exe. ||| Darner n'a rien à compiler : Mettre à jour télécharge darner.exe.
Setup saved. Press Check Update. ||| Configuration enregistrée. Appuyez sur Vérifier les mises à jour.
This setup uses the build "{0}". There is nothing to update. ||| Cette configuration utilise le build « {0} ». Il n'y a rien à mettre à jour.
The build "{0}" is no longer kept. Use the gear > New Setup. ||| Le build « {0} » n'est plus conservé. Utilisez l'engrenage > Nouvelle configuration.
Checking... ||| Vérification...
darner.exe is not downloaded yet. Press Update. ||| darner.exe n'est pas encore téléchargé. Appuyez sur Mettre à jour.
A new release is available ({0}). Press Update. ||| Une nouvelle version est disponible ({0}). Appuyez sur Mettre à jour.
A new release is available. Press Update. ||| Une nouvelle version est disponible. Appuyez sur Mettre à jour.
Up to date. ||| À jour.
Not installed yet. Press Update to download it, then Build. ||| Pas encore installé. Appuyez sur Mettre à jour pour le télécharger, puis sur Compiler.
This Custom Runner has no GitHub URL yet. Use the gear > Change Settings. ||| Ce Custom Runner n'a pas encore d'URL GitHub. Utilisez l'engrenage > Modifier les réglages.
Could not read the latest release. ||| Impossible de lire la dernière version.
Could not check (offline or git missing). ||| Impossible de vérifier (hors ligne ou git absent).
Could not check: {0} ||| Impossible de vérifier : {0}
Rename runner ||| Renommer le runner
Name for this Custom Runner: ||| Nom de ce Custom Runner :
OK ||| OK
Cancel ||| Annuler
Next ||| Suivant
1. Choose the runner for Quick Play: ||| 1. Choisissez le runner pour le jeu rapide :
Darner: DLSS settings ||| Darner : réglages DLSS
{0}: Custom Runner settings ||| {0} : réglages du Custom Runner
{0}: Recommended settings & Launch options ||| {0} : réglages recommandés et options de lancement
Save and finish setup ||| Enregistrer et terminer la configuration
Save and close ||| Enregistrer et fermer
Enter the GitHub URL of this Custom Runner first. ||| Saisissez d'abord l'URL GitHub de ce Custom Runner.
Delete the Quick Play setup? Installed runners and their settings are kept. ||| Supprimer la configuration du jeu rapide ? Les runners installés et leurs réglages sont conservés.
Start a new setup? It replaces the current one. ||| Démarrer une nouvelle configuration ? Elle remplacera la configuration actuelle.
# ---- nvidia page
  by TrustNo1-Coder |||   par TrustNo1-Coder
Formerly Nvidia - VIctory: renamed to Darner, but it still runs the same. Best with Nvidia. Install downloads the newest darner.exe from the Darner releases on Codefloe; Play with Framegen starts it and shows its log below. ||| Anciennement Nvidia - VIctory : renommé Darner, mais il fonctionne de la même façon. Idéal avec Nvidia. Installer télécharge le darner.exe le plus récent depuis les versions de Darner sur Codefloe ; Jouer avec Framegen le lance et affiche son journal ci-dessous.
1. Get the runner ||| 1. Obtenir le runner
Install ▾ ||| Installer ▾
Install last ||| Installer la dernière
Install old ||| Installer une ancienne
Downloads the newest darner.exe. ||| Télécharge le darner.exe le plus récent.
Install last downloads the newest darner.exe. Install old lets you pick an earlier release. Both ask where to save it. ||| « Installer la dernière » télécharge le darner.exe le plus récent. « Installer une ancienne » vous laisse choisir une version antérieure. Les deux demandent où l'enregistrer.
Pick an earlier release of darner.exe, for when the newest one is broken. ||| Choisissez une version antérieure de darner.exe, au cas où la plus récente ne fonctionne pas.
Install an older version ||| Installer une version antérieure
Choose a release of darner.exe to download: ||| Choisissez une version de darner.exe à télécharger :
Loading releases... ||| Chargement des versions...
Could not load the releases: {0} ||| Impossible de charger les versions : {0}
No releases with a darner.exe were found. ||| Aucune version avec un darner.exe n'a été trouvée.
{0}  (installed) ||| {0}  (installée)
Install old ||| Installer une ancienne
Check for updates ||| Vérifier les mises à jour
Checks whether the runner has a newer release. ||| Vérifie si le runner a une version plus récente.
2. Play ||| 2. Jouer
Play with Framegen ||| Jouer avec Framegen
Starts the downloaded darner.exe. ||| Lance le darner.exe téléchargé.
Stop ||| Arrêter
3. DLSS settings ||| 3. Réglages DLSS
The same settings as the game's F1 menu, saved to darner-settings.txt (only these are changed; the rest of the file stays as it is). Applies at the next start. ||| Les mêmes réglages que le menu F1 du jeu, enregistrés dans darner-settings.txt (seuls ceux-ci sont modifiés ; le reste du fichier reste tel quel). Ils s'appliquent au prochain démarrage.
To change these settings, install the Darner runner and run the game once. The settings file is created automatically when it runs. ||| Pour modifier ces réglages, installez le runner Darner et lancez le jeu une fois. Le fichier de réglages est créé automatiquement au lancement.
FRAME GENERATION ||| GÉNÉRATION D'IMAGES
FRAME GEN TYPE ||| TYPE DE GÉNÉRATION D'IMAGES
FRAME RATE CAP ||| LIMITE DE FPS
CONSOLE ||| CONSOLE
SERIES X PICTURE ||| IMAGE SERIES X
SERIES S PICTURE (sets the DLSS mode) ||| IMAGE SERIES S (définit le mode DLSS)
DLSS MODEL ||| MODÈLE DLSS
MFG Unlocker (mod, RTX 20/30) ||| MFG Unlocker (mod, RTX 20/30)
A mod, not from this project: DLSS frame generation on RTX 20 and 30 cards. ||| Un mod qui ne vient pas de ce projet : génération d'images DLSS sur les cartes RTX 20 et 30.
FPS at the top ||| FPS en haut
Shows the frame rate at the top of the picture. ||| Affiche la fréquence d'images en haut de l'image.
Stats panel (F3) ||| Panneau de statistiques (F3)
The stats panel in the game. ||| Le panneau de statistiques du jeu.
Fullscreen (no border) ||| Plein écran (sans bordure)
Mouse capture ||| Capture de la souris
Mouse and keyboard ||| Souris et clavier
Plays with mouse and keyboard (F1 > KEY BINDINGS in the game changes the keys). ||| Jouer à la souris et au clavier (les touches se modifient dans le jeu : F1 > KEY BINDINGS).
Keybinds ||| Touches
Preload shaders (next start only) ||| Précharger les shaders (au prochain démarrage uniquement)
Makes every shader before the game starts: takes a while, maybe a long time. Done once, at the next Play with Framegen. ||| Crée tous les shaders avant le lancement du jeu : cela prend un moment, peut-être longtemps. Fait une seule fois, au prochain Jouer avec Framegen.
Other settings ||| Autres réglages
The rest of the game's F1 menu: picture tweaks, controls and performance switches. Saved with the same Save button. ||| Le reste du menu F1 du jeu : réglages d'image, commandes et interrupteurs de performance. Enregistrés avec le même bouton Enregistrer.
Save settings ||| Enregistrer les réglages
Tip: once you are inside the game, press F1 to open the game's own settings menu (DLSS, frame generation, frame rate cap and more). ||| Astuce : une fois dans le jeu, appuyez sur F1 pour ouvrir son propre menu de réglages (DLSS, génération d'images, limite de FPS et plus).
Log ||| Journal
Installed: {0} (release {1}) ||| Installée : {0} (version {1})
Installed: {0} ||| Installée : {0}
Not installed yet. Click Install. ||| Pas encore installé. Cliquez sur Installer.
Downloading darner.exe... ||| Téléchargement de darner.exe...
Downloading darner.exe... {n0}% ||| Téléchargement de darner.exe... {n0} %
Downloading darner.exe... {n0} MB ||| Téléchargement de darner.exe... {n0} Mo
Install failed: {0} ||| Échec de l'installation : {0}
Latest release: {0}. The installed version is unknown: click Install to update. ||| Dernière version : {0}. La version installée est inconnue : cliquez sur Installer pour mettre à jour.
Up to date (release {0}). ||| À jour (version {0}).
An update is available ({0} -> {1}). Click Install to update. ||| Une mise à jour est disponible ({0} -> {1}). Cliquez sur Installer pour mettre à jour.
Could not check (offline?). ||| Impossible de vérifier (hors ligne ?).
Loaded from {0} ||| Chargé depuis {0}
Saved. Applies at the next start of darner.exe. ||| Enregistré. S'appliquera au prochain lancement de darner.exe.
Could not save: {0} ||| Impossible d'enregistrer : {0}
Choose the folder with your game files and exe ||| Choisissez le dossier contenant les fichiers et l'exe du jeu
darner.exe must be downloaded into the folder where your game files and the game's exe are (the folder that contains game_scarlett_master.exe). ||| darner.exe doit être téléchargé dans le dossier où se trouvent les fichiers et l'exe du jeu (le dossier qui contient game_scarlett_master.exe).
Next, choose that folder. ||| Ensuite, choisissez ce dossier.
# ---- keybinds window
Mouse and keyboard defaults (Darner) ||| Touches souris et clavier par défaut (Darner)
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. They are saved in bindings.ini in {0}. ||| Activez « Souris et clavier » et enregistrez. Dans le jeu, appuyez sur F1 > Key bindings (mouse and keyboard) pour modifier les touches. Elles sont enregistrées dans bindings.ini dans {0}.
Sensitivity ||| Sensibilité
Move up ||| Avancer
Move down ||| Reculer
Move left ||| Aller à gauche
Move right ||| Aller à droite
Right trigger (RT) ||| Gâchette droite (RT)
Left trigger (LT) ||| Gâchette gauche (LT)
Left bumper (LB) ||| Bouton gauche (LB)
Right bumper (RB) ||| Bouton droit (RB)
Left stick click (LS) ||| Clic du stick gauche (LS)
Right stick click (RS) ||| Clic du stick droit (RS)
Menu ||| Menu
View ||| Vue
D-pad up ||| Croix directionnelle haut
D-pad down ||| Croix directionnelle bas
D-pad left ||| Croix directionnelle gauche
D-pad right ||| Croix directionnelle droite
# ---- port status
Data is fetched live from  ||| Les données sont récupérées en direct depuis
Loading... ||| Chargement...
Refresh ||| Actualiser
Overall progress · closest effort to playable ||| Progression globale · le projet le plus proche d'être jouable
Top 3 avg: --% ||| Moyenne du top 3 : --%
Top 3 avg: {0}% · Reached: {1} ||| Moyenne du top 3 : {0} % · Atteint : {1}
Story progress ||| Progression de l'histoire
Rendering ||| Rendu
Performance ||| Performance
Stability ||| Stabilité
What changed ||| Ce qui a changé
Click any runner to open its GitHub repository in your browser. ||| Cliquez sur un runner pour ouvrir son dépôt GitHub dans le navigateur.
Open GitHub ↗ ||| Ouvrir GitHub ↗
Standalone program. Opens its GitHub repository. ||| Programme autonome. Ouvre son dépôt GitHub.
Report a test ||| Signaler un test
Failed to load: {0} ||| Échec du chargement : {0}
# ---- save and mods
All Victory-based runners support this page. ||| Tous les runners basés sur Victory prennent en charge cette page.
Save folder ||| Dossier des sauvegardes
Found automatically: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Trouvé automatiquement : %LOCALAPPDATA%\\darner\\data\\<TITLE_ID>\\saves. L'ID du titre est différent sur chaque ordinateur, le launcher le recherche donc pour vous. Le dossier ne peut pas être modifié ici.
Open save folder ||| Ouvrir le dossier des sauvegardes
No save folder yet. Install the Darner runner and run the game once; the folder is created automatically. ||| Pas encore de dossier de sauvegardes. Installez le runner Darner et lancez le jeu une fois ; le dossier est créé automatiquement.
Only works with the Darner based runner. ||| Ne fonctionne qu'avec le runner basé sur Darner.
Mods folder ||| Dossier des mods
%LOCALAPPDATA%\darner\mods. The launcher creates it if it is missing. The runner loads every .dll in it at the next start. The folder cannot be changed here. ||| %LOCALAPPDATA%\\darner\\mods. Le launcher le crée s'il est absent. Le runner charge tous les .dll qu'il contient au prochain démarrage. Le dossier ne peut pas être modifié ici.
Open mods folder ||| Ouvrir le dossier des mods
No mods are installed. ||| Aucun mod n'est installé.
Installed in the mods folder: {0} ||| Installés dans le dossier des mods : {0}
The mods folder could not be created: {0} ||| Impossible de créer le dossier des mods : {0}
Open folder ||| Ouvrir le dossier
Could not open the folder: {0} ||| Impossible d'ouvrir le dossier : {0}
# ---- settings
Configure your game directory, executable path, storage, and launcher updates. ||| Configurez le dossier du jeu, le chemin de l'exécutable, le stockage et les mises à jour du launcher.
Check for Updates ||| Vérifier les mises à jour
Auto Update: OFF ||| Mise à jour automatique : NON
Auto Update: ON ||| Mise à jour automatique : OUI
Current version ||| Version actuelle
Current version: v{0} ||| Version actuelle : v{0}
Update Now ||| Mettre à jour maintenant
Game Folder ||| Dossier du jeu
Select Game Folder ||| Choisir le dossier du jeu
Game Executable ||| Exécutable du jeu
Select Game Exe ||| Choisir l'exe du jeu
Custom Runners ||| Runners personnalisés
Three slots for your own runners. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| Trois emplacements pour vos propres runners. Saisissez l'URL du dépôt GitHub sans « .git » à la fin. Exemple : https://github.com/Marvisak/VIctory
Recommended Settings & Launch Options ||| Réglages recommandés et options de lancement
What each runner's project recommends (pick your GPU on the Launch screen) and your own extra arguments and variables for it. Yours win over the recommended ones. ||| Ce que recommande le projet de chaque runner (choisissez votre GPU sur l'écran de lancement), ainsi que vos propres arguments et variables supplémentaires. Les vôtres ont la priorité sur les réglages recommandés.
Recommended settings ||| Réglages recommandés
Recommended settings: ON ||| Réglages recommandés : OUI
Recommended settings: OFF ||| Réglages recommandés : NON
Launch options ||| Options de lancement
RUNNER ||| RUNNER
EXTRA ARGUMENTS ||| ARGUMENTS SUPPLÉMENTAIRES
Added after the runner's own arguments, e.g. --console series-s ||| Ajoutés après les arguments propres du runner, p. ex. --console series-s
ENVIRONMENT VARIABLES ||| VARIABLES D'ENVIRONNEMENT
Name ||| Nom
Value ||| Valeur
Remove ||| Retirer
None yet. Add one, or paste a list of NAME=value lines. ||| Aucune pour l'instant. Ajoutez-en une, ou collez une liste de lignes NAME=value.
+ Add ||| + Ajouter
Add a variable ||| Ajouter une variable
Paste list ||| Coller la liste
Add NAME=value lines from the clipboard ||| Ajoute des lignes NAME=value depuis le presse-papiers
Copy list ||| Copier la liste
Copy these variables as NAME=value lines ||| Copie ces variables sous forme de lignes NAME=value
Remove all ||| Tout retirer
Remove every variable for this runner ||| Retire toutes les variables de ce runner
Storage & Cache ||| Stockage et cache
Installed runners, the pipeline / shader cache and custom folders. Cool Start resets everything. ||| Runners installés, cache des pipelines / shaders et dossiers personnalisés. Cool Start réinitialise tout.
Cool Start (Reset) ||| Cool Start (réinitialiser)
Delete all runners, cache, and Americas Launcher local files to start fresh ||| Supprime tous les runners, le cache et les fichiers locaux d'Americas Launcher pour repartir de zéro
Refresh Sizes ||| Actualiser les tailles
Custom Directories ||| Dossiers personnalisés
Runners Folder ||| Dossier des runners
Browse... ||| Parcourir...
Reset ||| Réinitialiser
Pipeline Cache ||| Cache des pipelines
Pipeline / Shader Cache ||| Cache des pipelines / shaders
Delete Cache ||| Supprimer le cache
Installed Runners ||| Runners installés
Delete ||| Supprimer
Review Before Build: OFF ||| Vérifier avant compilation : NON
Review Before Build: ON ||| Vérifier avant compilation : OUI
Splits Install / Update into Update Source (downloads the runner with git, builds and runs nothing) and Build (builds the downloaded source without updating it), so a runner's new code can be checked before it is built. ||| Sépare Installer / Mettre à jour en Mettre à jour le code (télécharge le runner avec git, ne compile ni ne lance rien) et Compiler (compile le code téléchargé sans le mettre à jour), afin de pouvoir vérifier le nouveau code d'un runner avant de le compiler.
Select Custom Runners Directory ||| Sélectionnez le dossier des runners personnalisés
Select Custom Pipeline / Shader Cache Directory ||| Sélectionnez le dossier du cache des pipelines / shaders
Select the game folder ||| Sélectionnez le dossier du jeu
Select the game exe (Game.exe) ||| Sélectionnez l'exe du jeu (Game.exe)
Recommended settings are disabled for Darner (the runner manages its own settings). ||| Les réglages recommandés sont désactivés pour Darner (le runner gère ses propres réglages).
GPU is set to Off — recommended settings are disabled. ||| Le GPU est désactivé : les réglages recommandés sont désactivés.
This runner has no recommended settings. ||| Ce runner n'a pas de réglages recommandés.
Arguments: {0} ||| Arguments : {0}
Environment variables: none. ||| Variables d'environnement : aucune.
Environment variables: ||| Variables d'environnement :
No runners are installed yet. Install one on the Launch page first. ||| Aucun runner n'est encore installé. Installez-en un d'abord sur la page de lancement.
Nothing to paste: copy lines like NAME=value first. ||| Rien à coller : copiez d'abord des lignes comme NAME=value.
Nothing to copy yet. ||| Rien à copier pour l'instant.
Copied {n0} variable(s) to the clipboard. ||| {n0} variable(s) copiée(s) dans le presse-papiers.
Could not copy: {0} ||| Impossible de copier : {0}
Not saved: {0} ||| Non enregistré : {0}
Saved. No launch options. It starts normally. ||| Enregistré. Aucune option de lancement. Il démarre normalement.
No launch options. It starts normally. ||| Aucune option de lancement. Il démarre normalement.
Saved. {n0} variable(s), arguments: {1}. ||| Enregistré. {n0} variable(s), arguments : {1}.
Saved. {n0} variable(s). ||| Enregistré. {n0} variable(s).
{n0} variable(s), arguments: {1}. ||| {n0} variable(s), arguments : {1}.
{n0} variable(s). ||| {n0} variable(s).
Add a name. ||| Ajoutez un nom.
A name cannot contain =. ||| Un nom ne peut pas contenir « = ».
This name is already in a row above. ||| Ce nom est déjà présent dans une ligne au-dessus.
# ---- launcher update
Checking for updates... ||| Recherche de mises à jour...
No releases published yet (current: v{0}). ||| Aucune version publiée pour l'instant (actuelle : v{0}).
Update available: {0} (current: v{1}). ||| Mise à jour disponible : {0} (actuelle : v{1}).
You are up to date (v{0}). ||| Vous êtes à jour (v{0}).
Latest release: {0} (current: v{1}). ||| Dernière version : {0} (actuelle : v{1}).
Could not check for updates: {0} ||| Impossible de rechercher les mises à jour : {0}
Update failed: {0} ||| Échec de la mise à jour : {0}
Update {0} found, but its download is not ready yet. ||| La mise à jour {0} a été trouvée, mais son téléchargement n'est pas encore prêt.
Updating to {0}... the launcher restarts by itself. ||| Mise à jour vers {0}... le launcher redémarre tout seul.
Updating to {0}: {1} ||| Mise à jour vers {0} : {1}
Auto Update failed: {0} ||| Échec de la mise à jour automatique : {0}
Downloading update... ||| Téléchargement de la mise à jour...
Extracting update... ||| Extraction de la mise à jour...
Restarting launcher... ||| Redémarrage du launcher...
Downloading update... {0}% ||| Téléchargement de la mise à jour... {0} %
Checking the download... ||| Vérification du téléchargement...
Installing update... ||| Installation de la mise à jour...
# ---- dialogs
Error ||| Erreur
Cool Start (Clean Reset) ||| Cool Start (réinitialisation complète)
Cool Start will delete all installed runners (Victory / XCL), pipeline/shader cache, and reset Americas Launcher local files. ||| Cool Start supprimera tous les runners installés (Victory / XCL), le cache des pipelines/shaders et réinitialisera les fichiers locaux d'Americas Launcher.
Are you sure you want to start fresh? ||| Voulez-vous vraiment repartir de zéro ?
Cool Start complete. All runners and local files have been reset. ||| Cool Start terminé. Tous les runners et fichiers locaux ont été réinitialisés.
Cool Start failed: {0} ||| Échec de Cool Start : {0}
Remove all {n0} environment variable(s) for {1}? ||| Retirer les {n0} variable(s) d'environnement de {1} ?
Remove all variables ||| Retirer toutes les variables
Failed to delete pipeline cache: {0} ||| Impossible de supprimer le cache des pipelines : {0}
Failed to delete {0}: {1} ||| Impossible de supprimer {0} : {1}
No GitHub URL is set for this runner yet. ||| Aucune URL GitHub n'est encore définie pour ce runner.
Could not open browser: {0} ||| Impossible d'ouvrir le navigateur : {0}
Before you launch ||| Avant de lancer
Before the game starts: ||| Avant le lancement du jeu :
• The Pipeline option no longer exists. The game already collects its cache while you play. By the second or third time you play, the pipelines are built. ||| • L'option Pipeline n'existe plus. Le jeu collecte déjà son cache pendant que vous jouez. À la deuxième ou troisième partie, les pipelines sont construits.
• The Xbox Series S / X option does not work with some runners. If you get a black screen or a crash, try the other Xbox Series version. ||| • L'option Xbox Series S / X ne fonctionne pas avec certains runners. Si vous avez un écran noir ou un plantage, essayez l'autre version de Xbox Series.
• Using each runner's recommended settings is advised. You can see the recommended settings and what they do in Settings. ||| • Il est conseillé d'utiliser les réglages recommandés de chaque runner. Vous pouvez voir lesquels sont recommandés et ce qu'ils font dans les paramètres.
What limits FPS (F2) ||| Ce qui limite les FPS (F2)
A line at the top says what holds the frame rate back (the card, the CPU, shaders still being made) and what may help. F2 turns it on or off while you play. ||| Une ligne en haut indique ce qui freine la fréquence d'images (la carte, le processeur, les shaders encore en création) et ce qui peut aider. F2 l'active ou la désactive pendant le jeu.
Controls ||| Commandes
Auto: Controller prompts, keyboard ones when mouse and keyboard is on. Gamepad, DualSense: Controllers only. Keyboard: The game always sees the keyboard and mouse. ||| Auto : indications de manette et, avec souris et clavier activés, celles du clavier. Gamepad, DualSense : manettes uniquement. Keyboard : le jeu voit toujours le clavier et la souris.
Vehicle auto-center ||| Centrage automatique des véhicules
On: The game swings the camera back behind a vehicle you drive. Off: The camera stays where you turned it. ||| Oui : le jeu replace la caméra derrière le véhicule que vous conduisez. Non : la caméra reste là où vous l'avez tournée.
English keyboard ||| Clavier anglais
On: An english keyboard layout is used in the game window, so another language input does not take the keys. ||| Oui : une disposition de clavier anglaise est utilisée dans la fenêtre du jeu, pour qu'une autre langue de saisie ne capte pas les touches.
GPU (part of its name) ||| GPU (partie de son nom)
Which graphics card runs the game, on a pc with more than one. Auto lets windows and the game pick. ||| Quelle carte graphique fait tourner le jeu, sur un PC qui en a plusieurs. Auto laisse Windows et le jeu choisir.
Frame gen paused in movies ||| Génération d'images suspendue dans les vidéos
On: Frame generation pauses while the game plays a movie. In the world the game works on a movie nearly every frame, so on may leave frame generation off the whole time. ||| Oui : la génération d'images se met en pause pendant la lecture d'une vidéo. Dans le monde du jeu, le jeu travaille avec une vidéo presque à chaque image, donc « oui » peut laisser la génération d'images désactivée en permanence.
Force 3x on RTX 40 (mod) ||| Forcer 3x sur RTX 40 (mod)
RTX 40: 3x DLSS frame gen through MFG unlocker (a mod). No flip metering on RTX 40: Pacing is less even than 2x. If the card gives fewer, 2x stays. Applies at next start. ||| RTX 40 : génération d'images DLSS 3x via MFG Unlocker (un mod). Pas de flip metering sur RTX 40 : le rythme est moins régulier qu'en 2x. Si la carte en donne moins, on reste en 2x. S'applique au prochain démarrage.
Light estimate ||| Estimation de la lumière
Light for places the game lights with its ray tracing, made without it. Higher is brighter in shade. Off: None, so rooms and shadows are darker. ||| Lumière pour les endroits que le jeu éclaire avec son ray tracing, créée sans lui. Plus haut, plus lumineux à l'ombre. Off : aucune, donc les pièces et les ombres sont plus sombres.
Gray shadow lift ||| Éclaircissement des ombres grises
Brightens dark scene pixels before the interface. 0% is off, 100% is the maximum gray lift. Applies live and saves without restarting. ||| Éclaircit les pixels sombres de la scène avant l'interface. 0 % est désactivé, 100 % est l'éclaircissement maximal. S'applique immédiatement et s'enregistre sans redémarrer.
Neutral probe light ||| Lumière neutre des sondes
On: Plain gray light where the light estimate has none, in place of a coloured cast. No effect with ray tracing on or light estimate off. ||| Oui : lumière grise neutre là où l'estimation de la lumière n'en a pas, à la place d'une dominante colorée. Sans effet avec le ray tracing activé ou l'estimation désactivée.
Reflection estimate ||| Estimation des reflets
On: Reflections get a stand-in for what they would show, in place of the sky. It can take odd colours: Off if reflections look wrong. ||| Oui : les reflets reçoivent un substitut de ce qu'ils devraient montrer, à la place du ciel. Les couleurs peuvent être bizarres : désactivez si les reflets semblent faux.
Fog cap ||| Plafond de lumière du brouillard
The most light the fog and haze may have. Lower keeps fog from glowing too bright. None: As the game makes it. ||| La lumière maximale que peuvent avoir le brouillard et la brume. Plus bas, le brouillard ne brille pas trop. None : tel que le fait le jeu.
Ray tracing ||| Ray tracing
The ray tracing of the game: Light, shadows, reflections. Looks best, but slower, and it needs more card memory. Off: Light estimate stands in. ||| Le ray tracing du jeu : lumière, ombres, reflets. C'est le plus beau, mais plus lent, et il demande plus de mémoire graphique. Off : l'estimation de la lumière le remplace.
Water light ||| Lumière de l'eau
On: The water gets the light of its own depth. Off: The water is darker and bluer, a little faster. ||| Oui : l'eau reçoit la lumière de sa propre profondeur. Non : l'eau est plus sombre et plus bleue, et un peu plus rapide.
Face relocation and heat haze ||| Relocalisation des visages et brume de chaleur
Left out: Two steps of the game are skipped, the face relocation and the heat haze. Faster, and they broke the picture on some cards. Run: The game does both. ||| Left out : deux étapes du jeu sont sautées, la relocalisation des visages et la brume de chaleur. Plus rapide ; sur certaines cartes, elles abîmaient l'image. Run : le jeu fait les deux.
Repainted textures ||| Textures repeintes
Textures the game paints again without saying so are looked at this often. Oftener shows changes sooner, but costs time. Off: The usual checks. ||| Les textures que le jeu repeint sans le signaler sont contrôlées à cette fréquence. Plus souvent, les changements apparaissent plus tôt, mais cela coûte du temps. Off : les contrôles habituels.
Early depth test ||| Test de profondeur précoce
On: Pixels hidden behind others are dropped before they are coloured, as on the console. Faster. Off is for tests. ||| Oui : les pixels cachés derrière d'autres sont supprimés avant d'être colorés, comme sur la console. Plus rapide. Non sert aux tests.
Skip big copy-backs ||| Ignorer les grandes copies retour
On: What shaders write into big buffers stays on the card, not copied back to the pc each frame. Faster. Off only to test a missing part of the picture. ||| Oui : ce que les shaders écrivent dans de grands tampons reste sur la carte, et n'est pas recopié vers le PC à chaque image. Plus rapide. Non seulement pour tester une partie manquante de l'image.
Soft views (no cut freezes) ||| Vues souples (sans gel aux coupures)
On: Memory the game maps twice is kept as copies, not as windows views, which froze the game at cuts. ||| Oui : la mémoire que le jeu mappe deux fois est conservée sous forme de copies, et non de vues de fenêtre, qui gelaient le jeu aux coupures.
Texture no wait ||| Textures sans attente
On: A texture still loading is shown with what is there, not waited for. Fewer stalls, a blurry texture for a moment. ||| Oui : une texture encore en chargement est affichée avec ce qui est disponible, sans attendre. Moins de saccades, mais une texture floue un instant.
Relay (speed, triangles) ||| Relais (vitesse, triangles)
Sends the drawing of the game to the card from a thread of ours. Higher stages are faster, and may show broken triangles on some pcs: Lower it if they do. ||| Envoie le dessin du jeu à la carte depuis un de nos threads. Les niveaux plus élevés sont plus rapides, mais peuvent afficher des triangles cassés sur certains PC : baissez-le si c'est le cas.
Card steps ||| Étapes sur la carte
Steps that waited for the card on the CPU are done on the card in order. Higher stages are faster: Lower it if the picture breaks. ||| Les étapes qui attendaient la carte sur le processeur sont faites sur la carte, dans l'ordre. Les niveaux plus élevés sont plus rapides : baissez-le si l'image se casse.
Constants after placed copies ||| Constantes après les copies placées
On: A fill that reads what a copy just wrote takes it from the card, not after a wait. Faster on some pcs. ||| Oui : un remplissage qui lit ce qu'une copie vient d'écrire le prend sur la carte, sans attendre. Plus rapide sur certains PC.
Narrow GPU barriers ||| Barrières GPU étroites
On: The waits between GPU work cover only what is used, not everything. Can be faster. A test: Off if the picture breaks. ||| Oui : les attentes entre les travaux GPU ne couvrent que ce qui est utilisé, et non tout. Peut être plus rapide. Un test : désactivez si l'image se casse.
Indirect batch ||| Lot indirect
Draws the game has the card work out are sent in batches. Higher stages batch more: Faster. Lower it if parts of the picture go missing. ||| Les dessins que le jeu confie à la carte sont envoyés par lots. Les niveaux plus élevés regroupent davantage : plus rapide. Baissez-le si des parties de l'image disparaissent.
Card compares from (KB) ||| Comparaison sur la carte à partir de (Ko)
The smallest game buffer checked for changes on the card in place of the CPU. 64 checks more of them there: Less CPU time, more card memory. ||| Le plus petit tampon du jeu dont les changements sont vérifiés sur la carte au lieu du processeur. Avec 64, davantage de tampons sont vérifiés : moins de temps processeur, plus de mémoire graphique.
Constants heap in place ||| Tas de constantes en place
On: The small graphics heap of the game lives in card memory in place, not as copies. A test: Off if the picture breaks. ||| Oui : le petit tas graphique du jeu vit dans la mémoire de la carte, sur place, et non sous forme de copies. Un test : désactivez si l'image se casse.
Thin lists ||| Listes fines
Video memory limit ||| Limite de mémoire vidéo
Caps the video memory the game uses, leaving room for other programs. A number in MB, at least 2048. Empty: Windows' budget. ||| Limite la mémoire vidéo utilisée par le jeu, pour laisser de la place aux autres programmes. Un nombre en Mo, au moins 2048. Vide : le budget de Windows.
Clear shader cache ||| Vider le cache des shaders
On: Deletes the translated shaders at start, so they are built again. Use after an update breaks the picture. ||| Oui : supprime les shaders traduits au démarrage pour qu'ils soient reconstruits. À utiliser si une mise à jour casse l'image.
Preload shaders ||| Précharger les shaders
On: Builds all shaders before the game starts. Fewer stutters later, but a long first wait. ||| Oui : construit tous les shaders avant le lancement du jeu. Moins de saccades ensuite, mais une longue attente au départ.
On: The drawing calls of the game are recorded on our threads. Usually faster. Frame generation needs it, or async submit. ||| Oui : les appels de dessin du jeu sont enregistrés sur nos threads. Généralement plus rapide. La génération d'images en a besoin, ou l'envoi asynchrone.
Join parts ||| Regrouper les parties
How many parts of the game work are sent to the card as one. 8 sends fewer, bigger pieces: Less CPU time. ||| Combien de parties du travail du jeu sont envoyées à la carte d'un seul coup. 8 envoie moins de morceaux, plus gros : moins de temps processeur.
Async submit (frame gen without thin) ||| Envoi asynchrone (génération d'images sans listes fines)
On: Work for the card is sent from a thread of ours, in order. Lets frame generation run with thin lists off. ||| Oui : le travail pour la carte est envoyé depuis un de nos threads, dans l'ordre. Permet à la génération d'images de fonctionner avec les listes fines désactivées.
Controls and display ||| Commandes et affichage
Frame generation ||| Génération d'images
Performance (advanced) ||| Performance (avancé)
Picture ||| Image
Hardware ray tracing ||| Ray tracing matériel
The rays of the game on the ray tracing cores of the card. A trial: in place of Ray tracing above, not with it. The ray tracing shaders are translated again. ||| Les rayons du jeu sur les cœurs de ray tracing de la carte. Un essai : à la place du ray tracing ci-dessus, et non avec lui. Les shaders de ray tracing sont de nouveau traduits.
More options ||| Plus d'options
Delete darner.exe in folder ||| Supprimer darner.exe du dossier
Deletes the darner.exe in the folder you chose. ||| Supprime le darner.exe du dossier que vous avez choisi.
Stop the game before deleting darner.exe. ||| Arrêtez le jeu avant de supprimer darner.exe.
There is no darner.exe to delete yet. Install the runner first. ||| Il n'y a pas encore de darner.exe à supprimer. Installez d'abord le runner.
Could not delete darner.exe: {0} ||| Impossible de supprimer darner.exe : {0}
1. Custom Runner 1 ||| 1. Runner personnalisé 1
2. Custom Runner 2 ||| 2. Runner personnalisé 2
3. Custom Runner 3 ||| 3. Runner personnalisé 3
1. Get FoxHound ||| 1. Obtenir FoxHound
1080p to 1440p ||| 1080p vers 1440p
1113x626 (Balanced) ||| 1113x626 (Équilibré)
1280x720 (Quality) ||| 1280x720 (Qualité)
2. Game Settings ||| 2. Réglages du jeu
3. Settings ||| 3. Paramètres
30 (the game) ||| 30 (le jeu)
640x360 (Ultra Performance, fastest) ||| 640x360 (Ultra performance, le plus rapide)
6x (most) ||| 6x (maximum)
960x540 (Performance) ||| 960x540 (Performance)
Auto ||| Automatique
Auto (by mode) ||| Automatique (selon le mode)
Balanced ||| Équilibré
DARK AREAS (number, e.g. 0.8) ||| ZONES SOMBRES (nombre, p. ex. 0.8)
DISPLAY ||| AFFICHAGE
DLAA (native) ||| DLAA (natif)
Default ||| Par défaut
Downloads foxhound-windows-x64.zip from the latest release and unpacks it. ||| Télécharge foxhound-windows-x64.zip depuis la dernière version et le décompresse.
FRAME RATE ||| FRÉQUENCE D'IMAGES
FSR 3 (older cards) ||| FSR 3 (cartes anciennes)
Full (default) ||| Complète (par défaut)
GAME EXE (game_scarlett_master.exe) ||| EXE DU JEU (game_scarlett_master.exe)
Half ||| Moitié
High ||| Élevée
Install ||| Installer
LOG (e.g. warn) ||| JOURNAL (p. ex. warn)
Launch Game ||| Lancer le jeu
Low ||| Basse
Medium ||| Moyenne
Needs a restart. Loading screens and menu art stay at full resolution on every setting. ||| Nécessite un redémarrage. Les écrans de chargement et les illustrations des menus restent en pleine résolution à chaque réglage.
None ||| Aucune
Off ||| Désactivé
Open FoxHound ||| Ouvrir FoxHound
PROCESS PRIORITY ||| PRIORITÉ DU PROCESSUS
PROFILE ||| PROFIL
Quality ||| Qualité
RESOLUTION ||| RÉSOLUTION
Releases page ||| Page des versions
Runs standalone. Install downloads the FoxHound zip and unpacks it; Open FoxHound starts Foxhound.exe, which has its own settings window (press F1 in the game for its settings). ||| Fonctionne en autonome. Installer télécharge le zip de FoxHound et le décompresse ; Ouvrir FoxHound lance Foxhound.exe, qui a sa propre fenêtre de réglages (appuyez sur F1 dans le jeu pour ses réglages).
STREAMLINE FOLDER (for DLSS; bin\x64 of NVIDIA's Streamline SDK) ||| DOSSIER STREAMLINE (pour DLSS ; bin\\x64 du SDK Streamline de NVIDIA)
Series S (faster) ||| Series S (plus rapide)
Starts Foxhound.exe. Its settings (resolution, DLSS, folders ...) are in its own window. ||| Lance Foxhound.exe. Ses réglages (résolution, DLSS, dossiers...) sont dans sa propre fenêtre.
TEXTURE LOADING ||| CHARGEMENT DES TEXTURES
TEXTURE QUALITY (lower uses less video memory) ||| QUALITÉ DES TEXTURES (les plus basses utilisent moins de mémoire vidéo)
Ultra Performance ||| Ultra performance
VRAM LIMIT (GB, or auto) ||| LIMITE DE VRAM (Go, ou automatique)
WATER (value from launcher.ini) ||| EAU (valeur de launcher.ini)
Written as it is. Use the value your launcher.ini already has. ||| Écrit tel quel. Utilisez la valeur que votre launcher.ini contient déjà.
Americas Launcher crashed ||| Americas Launcher s'est fermé de façon inattendue
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. ||| Activez « Souris et clavier » et enregistrez. Dans le jeu, appuyez sur F1 > Commandes (souris et clavier) pour modifier les touches.
Could not save: ||| Impossible d'enregistrer :
Downloading FoxHound... ||| Téléchargement de FoxHound...
Game exe (game_scarlett_master.exe) ||| Exe du jeu (game_scarlett_master.exe)
Run Foxhound.exe once first: the settings file is created then. ||| Lancez d'abord Foxhound.exe une fois : le fichier de réglages est alors créé.
Saved. FoxHound uses them the next time it starts. ||| Enregistré. FoxHound les utilisera au prochain démarrage.
Streamline folder (bin\x64) ||| Dossier Streamline (bin\\x64)
Unpacking... ||| Décompression...
The mods folder could not be created: ||| Impossible de créer le dossier des mods :
Could not check: ||| Impossible de vérifier :
Custom Runner ||| Runner personnalisé
Auto Update failed: ||| Échec de la mise à jour automatique :
Could not check for updates: ||| Impossible de rechercher les mises à jour :
Failed to load: ||| Échec du chargement :
Install failed: ||| Échec de l'installation :
Loaded from ||| Chargé depuis
Update failed: ||| Échec de la mise à jour :
Custom Runner 1 ||| Runner personnalisé 1
Custom Runner 2 ||| Runner personnalisé 2
Custom Runner 3 ||| Runner personnalisé 3
Prebuilt: Install last or Install old downloads leila.exe. Nothing is built. ||| Fichier prêt à l'emploi : « Installer la dernière » ou « Installer une ancienne » télécharge leila.exe. Rien n'est compilé.
Could not load the FoxHound releases: {0} ||| Impossible de charger les versions de FoxHound : {0}
(experimental) ||| (expérimentale)
(installed) ||| (installée)
No releases with a foxhound zip were found. ||| Aucune version avec le zip de foxhound n'a été trouvée.
Choose a FoxHound release to download: ||| Choisissez une version de FoxHound à télécharger :
Install last downloads the newest stable FoxHound. Install old lets you pick any release, experimental ones included. ||| « Installer la dernière » télécharge la dernière version stable de FoxHound. « Installer une ancienne » vous laisse choisir n'importe quelle version, expérimentales comprises.
Downloads the newest stable foxhound-windows-x64.zip. Experimental releases are not used. ||| Télécharge le foxhound-windows-x64.zip stable le plus récent. Les versions expérimentales ne sont pas utilisées.
Pick any FoxHound release, including experimental ones. ||| Choisissez n'importe quelle version de FoxHound, expérimentales comprises.
Darner Save ||| Sauvegardes Darner
VIctory Based Runners Save ||| Sauvegardes des runners basés sur VIctory
Darner Mods ||| Mods Darner
VIctory Based Runners Mods ||| Mods des runners basés sur VIctory
Works with the Victory based runners. ||| Fonctionne avec les runners basés sur Victory.
No save folder yet. Run a Victory-based runner once; the folder is created automatically. ||| Pas encore de dossier de sauvegarde. Lancez un runner basé sur Victory une fois ; le dossier est créé automatiquement.
Found automatically: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Trouvé automatiquement : %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. Le title ID est différent sur chaque ordinateur, le launcher le recherche donc pour vous. Le dossier ne peut pas être modifié ici.
%LOCALAPPDATA%\victory\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\victory\mods. Le launcher le crée s'il manque. Le dossier ne peut pas être modifié ici.
# a problem in the question before a start: its title and what it says, each translated on its own
• {0}: {1} ||| • {0} : {1}
# Proton manager, Intel preset, notifications, and the slower-build warning
Manage Proton ||| Gérer Proton
Download a GE-Proton release, or delete one that is on this PC. ||| Télécharge une version de GE-Proton, ou supprime-en une présente sur ce PC.
INTEL GRAPHICS ||| CARTE GRAPHIQUE INTEL
Intel preset: Mesa's shader cache gets its own folder and 10 GB instead of 1 GB, and on a PC with a second graphics card the game runs on the Intel one. ||| Préréglage Intel : le cache de shaders de Mesa a son propre dossier et 10 Go au lieu de 1 Go, et sur un PC avec une deuxième carte graphique le jeu tourne sur la carte Intel.
No Intel graphics card was found on this PC: turned on, only the shader cache settings are set, and other drivers ignore them. ||| Aucune carte graphique Intel n'a été trouvée sur ce PC : activé, seuls les réglages du cache de shaders sont appliqués, et les autres pilotes les ignorent.
This PC has an Intel graphics card and another one: turned on, the game runs on the Intel one. ||| Ce PC a une carte graphique Intel et une autre : activé, le jeu tourne sur la carte Intel.
This PC has an Intel graphics card: turned on, its shader cache gets more room. ||| Ce PC a une carte graphique Intel : activé, son cache de shaders a plus de place.
NOTIFICATIONS ||| NOTIFICATIONS
Tell me when a port I follow on the Port Status page reaches another stage. ||| Me prévenir quand un port que je suis sur la page État du port atteint une autre étape.
Tell me when an installed runner has new commits. ||| Me prévenir quand un runner installé a de nouveaux commits.
notify-send is not installed, so no notification can be shown. Install it with your package manager, e.g. sudo dnf install libnotify ||| notify-send n'est pas installé, aucune notification ne peut donc être affichée. Installe-le avec ton gestionnaire de paquets, p. ex. sudo dnf install libnotify
The launcher looks every 30 minutes while it is open. Follow a port with the Follow button on its card on the Port Status page. ||| Le launcher vérifie toutes les 30 minutes tant qu'il est ouvert. Suis un port avec le bouton Suivre de sa carte sur la page État du port.
★ Following ||| ★ Suivi
☆ Follow ||| ☆ Suivre
Follow this build: a desktop notification says so when it reaches another stage. ||| Suivre ce build : une notification de bureau prévient quand il atteint une autre étape.
Loading the GE-Proton releases... ||| Chargement des versions de GE-Proton...
ON THIS PC ||| SUR CE PC
No Proton build was found. ||| Aucun build de Proton n'a été trouvé.
GE-PROTON RELEASES ||| VERSIONS DE GE-PROTON
Installed ||| Installé
In use · {0} ||| Utilisé · {0}
{0} is installed. Choose it in the Proton list. ||| {0} est installé. Choisis-le dans la liste Proton.
Could not install {0}: {1} ||| Impossible d'installer {0} : {1}
Delete {0} from this PC? ||| Supprimer {0} de ce PC ?
{0} was deleted. ||| {0} a été supprimé.
Could not delete {0}: {1} ||| Impossible de supprimer {0} : {1}
A download goes to {0}, where Steam and umu-run keep theirs. ||| Un téléchargement va dans {0}, là où Steam et umu-run gardent les leurs.
Could not load the GE-Proton releases: {0} ||| Impossible de charger les versions de GE-Proton : {0}
Downloading {0}: {n1}% ||| Téléchargement de {0} : {1} %
Downloading {0}... ||| Téléchargement de {0}...
Checking {0}... ||| Vérification de {0}...
Unpacking {0}... ||| Décompression de {0}...
{0} runs slower than {1}: {2}. ||| {0} tourne plus lentement que {1} : {2}.
average {0} fps, was {1} (-{n2}%); 1% low {3} fps, was {4} (-{n5}%) ||| moyenne {0} fps, avant {1} (-{2} %) ; 1 % bas {3} fps, avant {4} (-{5} %)
average {0} fps, was {1} (-{n2}%) ||| moyenne {0} fps, avant {1} (-{2} %)
1% low {0} fps, was {1} (-{n2}%) ||| 1 % bas {0} fps, avant {1} (-{2} %)
Measured by MangoHud over the sessions of each build. Other Game Settings or another place in the game change the frame rate too. ||| Mesuré par MangoHud sur les sessions de chaque build. D'autres réglages du jeu ou un autre endroit du jeu changent aussi la fréquence d'images.
Go back to {0} ||| Revenir à {0}
Puts the build that ran faster in the game folder as darner.exe. The slower build stays kept. ||| Met le build qui tournait plus vite dans le dossier du jeu en tant que darner.exe. Le build plus lent reste conservé.
Its Proton "{0}" is no longer on this PC. Install it in Settings > Linux > Manage Proton, or press Update on the profile. ||| Son Proton « {0} » n'est plus sur ce PC. Installe-le dans Paramètres > Linux > Gérer Proton, ou appuie sur Mettre à jour sur le profil.
# NVIDIA switches, the frame rate limit and the driver check
NVIDIA GRAPHICS ||| CARTE GRAPHIQUE NVIDIA
Run on the NVIDIA card: on a PC with a second graphics card, the game and the shader preload run on the NVIDIA one. ||| Utiliser la carte NVIDIA : sur un PC avec une deuxième carte graphique, le jeu et le préchargement des shaders tournent sur la carte NVIDIA.
Smooth Motion: the driver adds a frame between every two frames of the game, for a smoother picture. RTX 40 series and newer. ||| Smooth Motion : le pilote ajoute une image entre deux images du jeu, pour un affichage plus fluide. Série RTX 40 et plus récentes.
NVIDIA's driver does this itself (NVPRESENT_ENABLE_SMOOTH_MOTION). It can clash with an overlay such as MangoHud: turn one of them off if the picture breaks. ||| Le pilote NVIDIA le fait lui-même (NVPRESENT_ENABLE_SMOOTH_MOTION). Cela peut entrer en conflit avec une surcouche comme MangoHud : désactivez l'un des deux si l'image est abîmée.
The Intel preset is on and shows the game the Intel card only: turn it off to run the game on the NVIDIA card. ||| Le préréglage Intel est activé et ne montre au jeu que la carte Intel : désactivez-le pour faire tourner le jeu sur la carte NVIDIA.
This PC has an NVIDIA graphics card and another one: with the first switch on, the game runs on the NVIDIA one. ||| Ce PC a une carte graphique NVIDIA et une autre : avec le premier interrupteur activé, le jeu tourne sur la carte NVIDIA.
The NVIDIA card is the only graphics card of this PC: the game runs on it already, so the first switch changes nothing. ||| La carte NVIDIA est la seule carte graphique de ce PC : le jeu tourne déjà dessus, le premier interrupteur ne change donc rien.
Frame rate limit: the game draws at most this many frames a second, which keeps frame times even: ||| Limite d'images par seconde : le jeu dessine au plus ce nombre d'images par seconde, ce qui garde des temps d'image réguliers :
A number from 10 to 1000. A limit a little under what the graphics card reaches gives the steadiest picture. ||| Un nombre de 10 à 1000. Une limite un peu en dessous de ce qu'atteint la carte graphique donne l'image la plus régulière.
NVIDIA driver ||| Pilote NVIDIA
The driver was updated but its old kernel part is still loaded: the game finds no graphics card until the PC is restarted. ||| Le pilote a été mis à jour mais son ancienne partie noyau est encore chargée : le jeu ne trouve aucune carte graphique tant que le PC n'est pas redémarré.
{0}, driver {1}. Drivers older than {2} can show frames out of order on Wayland: update the driver. ||| {0}, pilote {1}. Les pilotes antérieurs à {2} peuvent afficher les images dans le désordre sous Wayland : mettez le pilote à jour.
{0}, driver {1}. ||| {0}, pilote {1}.
# NVIDIA and Performance cards, and the programs that hold the graphics memory
Switches for NVIDIA graphics cards. All are off until you turn them on, and each applies at the next start of the game. ||| Interrupteurs pour les cartes graphiques NVIDIA. Tous sont désactivés tant que vous ne les activez pas, et chacun s'applique au prochain démarrage du jeu.
Optional ways to a steadier picture, for any graphics card. All are off until you turn them on, and each applies at the next start of the game. ||| Moyens facultatifs d'obtenir une image plus régulière, pour toute carte graphique. Tous sont désactivés tant que vous ne les activez pas, et chacun s'applique au prochain démarrage du jeu.
Newest DLSS: a runner that uses DLSS gets its newest version in place of the one it came with. A sharper picture; it can cost a little speed on older cards. ||| DLSS le plus récent : un runner qui utilise DLSS reçoit sa version la plus récente à la place de celle fournie. Une image plus nette ; cela peut coûter un peu de vitesse sur les cartes anciennes.
Variable refresh off: G-Sync is not used for the game. For X11 desktops: on Wayland the desktop decides. ||| Fréquence variable désactivée : G-Sync n'est pas utilisé pour le jeu. Pour les bureaux X11 : sous Wayland, c'est le bureau qui décide.
Performance cores only: on a processor with fast and slow cores, the game runs on the fast ones only, which can stop stutter. ||| Cœurs performants uniquement : sur un processeur avec des cœurs rapides et des cœurs lents, le jeu tourne seulement sur les rapides, ce qui peut supprimer des saccades.
Low input delay: at most one finished frame waits to be shown, so the game answers sooner. It can cost a little speed. ||| Faible délai d'entrée : au plus une image terminée attend d'être affichée, le jeu répond donc plus vite. Cela peut coûter un peu de vitesse.
Wine's Wayland driver: the game draws straight to a Wayland desktop, without XWayland. Experimental; not used inside gamescope. ||| Pilote Wayland de Wine : le jeu dessine directement sur un bureau Wayland, sans XWayland. Expérimental ; non utilisé dans gamescope.
This processor has fast and slow cores: with Performance cores only on, the game runs on cores {0}. ||| Ce processeur a des cœurs rapides et des cœurs lents : avec « Cœurs performants uniquement » activé, le jeu tourne sur les cœurs {0}.
This processor has one kind of core: Performance cores only changes nothing here. ||| Ce processeur n'a qu'un seul type de cœur : « Cœurs performants uniquement » ne change rien ici.
No NVIDIA graphics card was found on this PC: the switches of this card do nothing here. ||| Aucune carte graphique NVIDIA n'a été trouvée sur ce PC : les interrupteurs de cette carte ne font rien ici.
{0} of {1} GB already in use by other programs. Close programs that use the graphics card (browsers, video, other games) for a smoother game. The most is held by: {2}. ||| {0} sur {1} Go déjà utilisés par d'autres programmes. Fermez les programmes qui utilisent la carte graphique (navigateurs, vidéo, autres jeux) pour un jeu plus fluide. Ceux qui en occupent le plus : {2}.
# lsfg-vk frame generation
Frame generation (lsfg-vk): shows this many frames for every frame the game draws, on any graphics card. Needs lsfg-vk and Lossless Scaling from Steam: ||| Génération d'images (lsfg-vk) : affiche ce nombre d'images pour chaque image dessinée par le jeu, sur n'importe quelle carte graphique. Nécessite lsfg-vk et Lossless Scaling de Steam :
2, 3 or 4. With 2, one frame is added between every two of the game. ||| 2, 3 ou 4. Avec 2, une image est ajoutée entre deux images du jeu.
Lighter frame generation: a faster model with a slightly worse picture, for a graphics card that is already busy. ||| Génération d'images allégée : un modèle plus rapide avec une image un peu moins bonne, pour une carte graphique déjà très sollicitée.
lsfg-vk is installed. It turns vertical sync on for the game, and an overlay such as MangoHud may show the wrong frame rate with it. ||| lsfg-vk est installé. Il active la synchronisation verticale pour le jeu, et une surcouche comme MangoHud peut alors afficher un nombre d'images par seconde erroné.
lsfg-vk is not installed on this PC, so this switch does nothing yet. Get it from lsfg-vk.dev, and Lossless Scaling from Steam. ||| lsfg-vk n'est pas installé sur ce PC, cet interrupteur ne fait donc rien pour l'instant. Obtenez-le sur lsfg-vk.dev, et Lossless Scaling sur Steam.
# the lsfg-vk install button
Install lsfg-vk ||| Installer lsfg-vk
Remove lsfg-vk ||| Supprimer lsfg-vk
Lossless Scaling on Steam ||| Lossless Scaling sur Steam
Downloads the newest lsfg-vk release from builds.lsfg-vk.dev and unpacks it into ~/.local. Nothing needs sudo. ||| Télécharge la dernière version de lsfg-vk depuis builds.lsfg-vk.dev et la décompresse dans ~/.local. Pas besoin de sudo.
Opens the Steam page of Lossless Scaling, which lsfg-vk takes its frame generation from. ||| Ouvre la page Steam de Lossless Scaling, dont lsfg-vk tire sa génération d'images.
Remove the lsfg-vk files the launcher unpacked into ~/.local? ||| Supprimer les fichiers de lsfg-vk que le launcher a décompressés dans ~/.local ?
Download lsfg-vk from builds.lsfg-vk.dev and unpack it into ~/.local? ||| Télécharger lsfg-vk depuis builds.lsfg-vk.dev et le décompresser dans ~/.local ?
Its Vulkan layer is then loaded by every Vulkan program of yours, and stays idle until it is told to work. Nothing needs sudo, and the same button takes it away again. ||| Sa couche Vulkan est alors chargée par tous vos programmes Vulkan, et reste inactive tant qu'on ne lui demande pas de travailler. Pas besoin de sudo, et le même bouton le retire à nouveau.
Looking for the newest lsfg-vk release... ||| Recherche de la dernière version de lsfg-vk...
Could not install lsfg-vk: {0} ||| Impossible d'installer lsfg-vk : {0}
Could not remove lsfg-vk: {0} ||| Impossible de supprimer lsfg-vk : {0}
lsfg-vk is installed, but Lossless Scaling was not found in a Steam library. Frame generation is left out of the start until it is installed from Steam. ||| lsfg-vk est installé, mais Lossless Scaling est introuvable dans les bibliothèques Steam. La génération d'images est laissée de côté au démarrage tant qu'il n'est pas installé depuis Steam.
# ---- CNF page, its community fix and game settings (from upstream)
GitHub ||| GitHub
Running... ||| En cours...
1.5. Get Community Fix ||| 1.5. Obtenir le Community Fix
3. Game settings ||| 3. Paramètres du jeu
A community patch/fix for larp.exe, but it is not required. When you update the runner normally, you need to apply this patch again. ||| Un correctif communautaire pour larp.exe, mais il n'est pas obligatoire. Quand vous mettez à jour le runner normalement, il faut réappliquer ce patch.
(Patch applied) ||| (Patch appliqué)
(Not applied, but not required) ||| (Non appliqué, mais pas obligatoire)
Install V ||| Installer V
Delete Community fix ||| Supprimer le Community Fix
Change game folder ||| Changer le dossier du jeu
Pick the game folder. It is also the Game Folder in Settings, and game-dir.txt is rewritten with it. ||| Choisissez le dossier du jeu. C'est aussi le Game Folder des Paramètres, et game-dir.txt est réécrit avec lui.
Choose the game folder ||| Choisissez le dossier du jeu
Choose a fix release (newest first): ||| Choisissez une version du fix (les plus récentes d'abord) :
Choose a CNF release to download: ||| Choisissez une version de CNF à télécharger :
Download the normal runner first: 1. Get the runner. ||| Téléchargez d'abord le runner normal : 1. Obtenir le runner.
Not applied yet. Click Install V. ||| Pas encore appliqué. Cliquez sur Installer V.
Puts back the normal larp.exe (larp-original.exe). Works only while the fix is applied. ||| Remet le larp.exe normal (larp-original.exe). Ne fonctionne que tant que le fix est appliqué.
Pipeline / shared cache for CNF ||| Pipeline / cache partagé pour CNF
Mods for CNF may not work yet. This has not been tested. ||| Les mods pour CNF ne fonctionnent peut-être pas encore. Cela n'a pas été testé.
%LOCALAPPDATA%\CNF-Larp\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\CNF-Larp\mods. Le lanceur la crée si elle manque. Le dossier ne peut pas être modifié ici.
Found automatically: %LOCALAPPDATA%\CNF-Larp\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Trouvé automatiquement : %LOCALAPPDATA%\CNF-Larp\data\<TITLE_ID>\saves. L'ID du jeu est différent sur chaque ordinateur, le lanceur le cherche donc pour vous. Le dossier ne peut pas être modifié ici.
Not found yet. Start CNF once so its data\TITLE_ID\saves folder is created, then press Refresh. ||| Pas encore trouvé. Lancez CNF une fois pour créer le dossier data\TITLE_ID\saves, puis cliquez sur Refresh.
Not found yet. Start CNF once, so its data\TITLE_ID folder is made, then open this page again. ||| Pas encore trouvé. Lancez CNF une fois pour créer le dossier data\TITLE_ID, puis rouvrez cette page.
Play Series S ||| Jouer Series S
Play Series X ||| Jouer Series X
Wait until CNF has finished. ||| Attendez que CNF ait terminé.
Set the Game Folder in Settings first. game-dir.txt is written with it. ||| Définissez d'abord le Game Folder dans les Paramètres. game-dir.txt y sera écrit.
Install downloads larp.zip, extracts it and writes game-dir.txt with your Game Folder. Play runs series-s.cmd or series-x.cmd. ||| Install télécharge larp.zip, l'extrait et écrit game-dir.txt avec votre Game Folder. Play lance series-s.cmd ou series-x.cmd.
Downloads the newest larp.zip. ||| Télécharge le larp.zip le plus récent.
Could not load the CNF releases: {0} ||| Impossible de charger les versions de CNF : {0}
Could not load the fix releases: {0} ||| Impossible de charger les versions du fix : {0}
Could not read the CNF release page: {0} ||| Impossible de lire la page des versions de CNF : {0}
Could not read the fix releases: {0} ||| Impossible de lire les versions du fix : {0}
Failed to delete the CNF cache: {0} ||| Impossible de supprimer le cache de CNF : {0}
Not written: {0} ||| Non écrit : {0}
Install failed (is the game still running?): {0} ||| Échec de l'installation (le jeu tourne-t-il encore ?) : {0}
Delete failed (is the game still running?): {0} ||| Échec de la suppression (le jeu tourne-t-il encore ?) : {0}
Downloading larp.zip... ||| Téléchargement de larp.zip...
No Windows fix was found in the releases. ||| Aucun fix Windows trouvé dans les versions.
No releases with a larp.zip were found. ||| Aucune version avec larp.zip trouvée.
Pick any release. ||| Choisissez n'importe quelle version.
CNF Mods Folder ||| Dossier des mods CNF
CNF Save folder ||| Dossier des sauvegardes CNF
The options of the game's F10 menu. Each change is written to settings.ini. ||| Les options du menu F10 du jeu. Chaque modification est écrite dans settings.ini.
F9 shows the performance panel (frame rate and time, memory); F10 the settings menu: the upscaler (DLSS or FSR) with its mode and sharpening, frame generation (by DLSS or FSR) and Reflex, kept for the next launch. ||| F9 affiche le panneau de performance (fréquence d'images et temps, mémoire) ; F10 le menu des paramètres : l'upscaler (DLSS ou FSR) avec son mode et sa netteté, la génération d'images (par DLSS ou FSR) et Reflex, conservés pour le prochain lancement.
Install from a zip file ||| Installer depuis un fichier zip
Original CNF ||| CNF original
original CNF build ||| build CNF original
Larpcity (Community) ||| Larpcity (Community)
Community CNF-Larp ||| CNF-Larp communautaire
Check manually added CNF ||| Vérifier un CNF ajouté manuellement
Move CNF folder ||| Déplacer le dossier CNF
Set default folder ||| Définir le dossier par défaut
Pick a CNF-Larp folder you put in place yourself. Updates, the shared cache and the saves then use that folder. ||| Choisissez un dossier CNF-Larp que vous avez installé vous-même. Les mises à jour, le cache partagé et les sauvegardes utiliseront ce dossier.
Move the whole CNF-Larp folder to another place. Updates, the shared cache and the saves then use the new place. ||| Déplacez tout le dossier CNF-Larp ailleurs. Les mises à jour, le cache partagé et les sauvegardes utiliseront le nouvel emplacement.
Use the standard CNF-Larp folder in your AppData again. Files are not moved. ||| Revenir au dossier standard de CNF-Larp dans AppData. Les fichiers ne sont pas déplacés.
Original CNF save folder ||| Dossier des sauvegardes de CNF original
Larpcity (Community) save folder ||| Dossier des sauvegardes de CNF-Larp communautaire
Original CNF Mods Folder ||| Dossier de mods Original CNF
Larpcity (Community) Mods Folder ||| Dossier de mods Larpcity (Community)
Could not connect to git.gtahub.st. The site may be blocked on your network or temporarily unavailable. Check your internet connection (or try a different network), then try again. ||| Impossible de se connecter à git.gtahub.st. Le site est peut-être bloqué sur votre réseau ou temporairement indisponible. Vérifiez votre connexion internet (ou essayez un autre réseau) puis réessayez.
This folder does not look like CNF-Larp. Pick the folder that contains bin\larp.exe, series-s.cmd or series-x.cmd. ||| Ce dossier ne ressemble pas à CNF-Larp. Choisissez le dossier qui contient bin\larp.exe, series-s.cmd ou series-x.cmd.
CNF is not installed here, so there is nothing to move. ||| CNF n'est pas installé ici, il n'y a donc rien à déplacer.
The CNF-Larp folder will be moved to a new place. Moving it can break system settings that point to the old folder, for example shortcuts or links. Continue carefully? ||| Le dossier CNF-Larp va être déplacé. Ce déplacement peut casser des paramètres système qui pointent vers l'ancien dossier, par exemple des raccourcis ou des liens. Continuer avec prudence ?
Pick a place outside the CNF-Larp folder. ||| Choisissez un emplacement en dehors du dossier CNF-Larp.
A folder named CNF-Larp already exists in {0}. Pick another place. ||| Un dossier CNF-Larp existe déjà dans {0}. Choisissez un autre emplacement.
Preparing the move... ||| Préparation du déplacement...
Moving CNF-Larp: {0}% ({1} of {2}) ||| Déplacement de CNF-Larp : {0} % ({1} sur {2})
Could not move CNF-Larp: {0} ||| Impossible de déplacer CNF-Larp : {0}
CNF-Larp was moved to: {0} ||| CNF-Larp a été déplacé vers : {0}
Choose the CNF-Larp folder ||| Choisissez le dossier CNF-Larp
Choose where to move CNF-Larp ||| Choisissez où déplacer CNF-Larp
Pick a runner. Its install, Play, game settings and log show under the cards. ||| Choisissez un runner. Son installation, Jouer, les réglages du jeu et le journal s'affichent sous les cartes.
Downloads the newest release. ||| Télécharge la version la plus récente.
Pick a zip of the runner that is on this PC already. ||| Choisissez un zip du runner déjà présent sur ce PC.
Found automatically: %LOCALAPPDATA%\CNF-Larp-Community\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Trouvé automatiquement : %LOCALAPPDATA%\CNF-Larp-Community\data\<TITLE_ID>\saves. L'ID du titre diffère sur chaque ordinateur, le lanceur le cherche donc pour vous. Le dossier ne peut pas être changé ici.
%LOCALAPPDATA%\CNF-Larp-Community\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\CNF-Larp-Community\mods. Le lanceur le crée s'il manque. Le dossier ne peut pas être changé ici.
Folder: ||| Dossier :
Install downloads a FULL build from github.com/larpcity/larp, extracts it and writes game-dir.txt with your Game Folder. Play runs series-s.cmd or series-x.cmd. ||| Installer télécharge une version FULL depuis github.com/larpcity/larp, l'extrait et écrit game-dir.txt avec votre dossier du jeu. Jouer lance series-s.cmd ou series-x.cmd.
Could not connect to github.com. Check your internet connection, then try again. ||| Impossible de se connecter à github.com. Vérifiez votre connexion internet, puis réessayez.
The download of the original CNF cannot be reached. Larpcity (Community) is the same runner, kept up by the community on GitHub. ||| Le téléchargement du CNF original est injoignable. Larpcity (Community) est le même runner, maintenu par la communauté sur GitHub.
Install Larpcity (Community) instead? ||| Installer Larpcity (Community) à la place ?
Installed (manual install). ||| Installé (installation manuelle).
New commits: ||| Nouveaux commits :
Update available: {0} ||| Mise à jour disponible : {0}
Tell me when an installed runner has new commits or a new release. Runners with an update get an Update badge in the sidebar either way. ||| Me prévenir quand un runner installé a de nouveaux commits ou une nouvelle version. Les runners avec une mise à jour ont un badge Mettre à jour dans la barre latérale dans tous les cas.
# ---- ported from upstream v2.5.0: Auto Save, Export/Import, MFG Unlocker, Pre-launch tips, Discord RPC
Discord RPC: OFF ||| Discord RPC: NON
Discord RPC: ON ||| Discord RPC: OUI
Show Pre-launch Tips: ON ||| Afficher les conseils avant lancement : OUI
Show Pre-launch Tips: OFF ||| Afficher les conseils avant lancement : NON
Don't show this again ||| Ne plus afficher
Darner Mods Folder ||| Dossier des mods de Darner
VIctory Based Runners Mods Folder ||| Dossier des mods des runners basés sur VIctory
Not installed for any runner. ||| Non installé pour aucun runner.
Auto Save ||| Sauvegarde automatique
Re-Save ||| Restaurer la sauvegarde
Darner Save folder ||| Dossier de sauvegarde de Darner
VIctory Based Runners Save folder ||| Dossier de sauvegarde des runners basés sur VIctory
Choose at least one runner. ||| Choisissez au moins un runner.
This backup stays the same from now on, however often you install. To bring your current save back, press Re-Save. ||| Cette sauvegarde reste identique désormais, quel que soit le nombre d'installations. Pour restaurer votre sauvegarde actuelle, appuyez sur Re-Save.
VIctory Based Runners ||| Runners basés sur VIctory
Installed for: {0} ||| Installé pour : {0}
Latest version: {0} ||| Dernière version : {0}
Up to date ({0}). ||| À jour ({0}).
Only Install "Update" if you have a full build! ||| N'installez « Update » que si vous avez une version complète !
Export/Import Save ||| Exporter/Importer une sauvegarde
Export Save ||| Exporter la sauvegarde
Import Save ||| Importer une sauvegarde
Choose the runner whose save you want to export. ||| Choisissez le runner dont vous voulez exporter la sauvegarde.
No installed runner has a saves folder yet. ||| Aucun runner installé n'a encore de dossier de sauvegardes.
Exported {0}. ||| {0} exporté.
Do not select a sub-folder or a parent folder of the saves folder. You must select the saves folder itself. ||| Ne sélectionnez ni un sous-dossier ni un dossier parent du dossier de sauvegardes. Vous devez sélectionner le dossier de sauvegardes lui-même.
Name this save ||| Nommer cette sauvegarde
Give the save a name: ||| Donnez un nom à la sauvegarde :
A save with this name already exists. ||| Une sauvegarde portant ce nom existe déjà.
Imported {0}. ||| {0} importé.
Export failed: {0} ||| Échec de l'exportation : {0}
Import failed: {0} ||| Échec de l'importation : {0}
The folder must be named "saves". Choose the saves folder itself. ||| Le dossier doit s'appeler « saves ». Choisissez le dossier de sauvegardes lui-même.
The name contains characters that are not allowed in a file name. ||| Le nom contient des caractères interdits dans un nom de fichier.
Choose folder ||| Choisir le dossier
MFG Unlocker for Nvidia ||| MFG Unlocker pour Nvidia
Unlocks Multi Frame Generation for Nvidia cards. It does NOT work on AMD cards! ||| Débloque le Multi Frame Generation pour les cartes Nvidia. Il NE fonctionne PAS sur les cartes AMD !
Install MFG Unlocker into: ||| Installer MFG Unlocker dans :
Could not read the MFG Unlocker release page: {0} ||| Impossible de lire la page des versions de MFG Unlocker : {0}
The newest release has no MFGUnlocker zip. ||| La dernière version n'a pas de zip MFGUnlocker.
Could not read the MFG Unlocker releases: {0} ||| Impossible de lire les versions de MFG Unlocker : {0}
No MFG Unlocker release with a zip was found. ||| Aucune version de MFG Unlocker avec un zip n'a été trouvée.
Choose an MFG Unlocker version to download: ||| Choisissez une version de MFG Unlocker à télécharger :
Install an older MFG Unlocker ||| Installer une ancienne version de MFG Unlocker
Delete winmm.dll from: {0}? Other mods are not touched. ||| Supprimer winmm.dll de : {0} ? Les autres mods ne sont pas touchés.
Could not install MFG Unlocker: {0} ||| Impossible d'installer MFG Unlocker : {0}
(newest) ||| (la plus récente)
Which runner's saves do you want to bring back? ||| Les sauvegardes de quel runner voulez-vous restaurer ?
There is no saves.old backup to bring back yet. A backup is made the first time you press Install. ||| Aucune sauvegarde saves.old à restaurer pour l'instant. Elle est créée la première fois que vous cliquez sur Install.
Choose a save in the list first. ||| Choisissez d'abord une sauvegarde dans la liste.
Loading saves... ||| Chargement des sauvegardes...
No saves in the list yet. ||| Aucune sauvegarde dans la liste pour l'instant.
Install save ||| Installer la sauvegarde
Could not delete everything: {0} ||| Impossible de tout supprimer : {0}
""";
}
