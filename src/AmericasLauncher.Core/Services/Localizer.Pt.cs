// SPDX-License-Identifier: GPL-3.0-only
namespace AmericasLauncher.Services;

// English text ||| Brazilian Portuguese text. {0}, {1}: any text; {n0}: a number. Lines starting with # are comments.
public static partial class Localizer
{
    private const string PtData = """
# ---- helper profile, logs, sessions page
Shader cache of Wine's helper programs ||| Cache de shaders dos programas auxiliares do Wine
The driver's shader cache is off for explorer.exe and xalia.exe, so the game keeps its cache file. ||| O cache de shaders do driver está desativado para explorer.exe e xalia.exe, então o jogo mantém o arquivo de cache dele.
Wine's helper programs (explorer.exe, xalia.exe) each take one of the driver's shader cache files at a start. The game can then get another file than last time and compile its shaders again. A driver profile switches the cache off for those two. ||| Os programas auxiliares do Wine (explorer.exe, xalia.exe) pegam cada um um arquivo do cache de shaders do driver a cada início. O jogo pode então receber um arquivo diferente do da última vez e compilar os shaders de novo. Um perfil do driver desativa o cache para esses dois.
~/.nv/nvidia-application-profiles-rc could not be read, so the launcher leaves it alone. The README says what to add by hand. ||| Não foi possível ler ~/.nv/nvidia-application-profiles-rc, então o launcher não mexe nele. O README diz o que adicionar à mão.
Add the profile ||| Adicionar o perfil
Add a profile to NVIDIA's settings file (~/.nv/nvidia-application-profiles-rc) that switches the shader cache off for Wine's explorer.exe and xalia.exe? ||| Adicionar ao arquivo de configurações da NVIDIA (~/.nv/nvidia-application-profiles-rc) um perfil que desativa o cache de shaders para explorer.exe e xalia.exe do Wine?
What is in the file stays, and a copy of it as it is now is kept beside it. It applies from the next start of the game. ||| O que está no arquivo permanece, e uma cópia dele como está agora fica guardada ao lado. Vale a partir do próximo início do jogo.
LOGS ||| LOGS
Show every line in the logs, also the ones every start prints that say nothing about the game (Proton looking for SteamVR, game fixes that were skipped). ||| Mostrar todas as linhas dos logs, inclusive as que todo início imprime e que não dizem nada sobre o jogo (o Proton procurando o SteamVR, correções de jogo ignoradas).
Every run that was started from this launcher: when, with what, how long, how fast and how it ended. The newest is on top. ||| Cada execução iniciada por este launcher: quando, com o quê, por quanto tempo, com que velocidade e como terminou. A mais recente fica no topo.
No sessions yet. Each run is written down from now on. ||| Ainda não há sessões. A partir de agora, cada execução é registrada.
{n0} sessions, {1} played ||| {n0} sessões, {1} jogado
1 session, {0} played ||| 1 sessão, {0} jogado
Started ||| Início
Runner ||| Runner
Profile ||| Perfil
Length ||| Duração
How it ended ||| Como terminou
Error code {n0} ||| Código de erro {n0}
Stopped ||| Parado
Ended well ||| Terminou bem
{0} · with a preload ||| {0} · com pré-carregamento
The newest {n0} are shown. ||| As {n0} mais recentes são mostradas.
The frame rates are measured by MangoHud: turn it on in Settings > Linux. ||| Os FPS são medidos pelo MangoHud: ative-o em Configurações > Linux.
Frame rates are measured on Linux only (by MangoHud). ||| Os FPS só são medidos no Linux (pelo MangoHud).
# ---- shader cache check
A shader preload is running on the Darner page. Wait for it to finish, or press Stop there, then start the game. ||| Há um pré-carregamento de shaders em andamento na página do Darner. Espere terminar, ou clique em «Parar» lá, e então inicie o jogo.
A shader preload is running on the Darner page. Wait for it to finish, or press Stop there, then save the profile. ||| Há um pré-carregamento de shaders em andamento na página do Darner. Espere terminar, ou clique em «Parar» lá, e então salve o perfil.
Darner is running. Stop it on the Darner page first. ||| O Darner está em execução. Pare-o primeiro na página do Darner.
NVIDIA shader cache ||| Cache de shaders da NVIDIA
{0} GB, far over its limit of 4 GB: the game can then build its shaders anew for minutes at every start. Emptying it costs one slow start. ||| {0} GB, muito acima do limite de 4 GB: o jogo pode recriar os shaders por minutos a cada início. Esvaziar custa um início lento.
{0} GB of compiled shaders (the limit is 4 GB). ||| {0} GB de shaders compilados (o limite é 4 GB).
Empty it ||| Esvaziar
Stop the game first: the driver is using its shader cache. ||| Pare o jogo primeiro: o driver está usando o cache de shaders.
Empty the NVIDIA shader cache? ||| Esvaziar o cache de shaders da NVIDIA?
The next start of the game is slow once, while the driver fills it again. Nothing else is lost. ||| O próximo início do jogo será lento uma vez, enquanto o driver o preenche de novo. Nada mais se perde.
# ---- sessions, profiles, background preload
Darner build ||| Build do Darner
Compare builds ||| Comparar builds
Hide the comparison ||| Ocultar a comparação
How each build ran: its sessions, the time played and, with MangoHud, the frame rate. ||| Como cada build rodou: suas sessões, o tempo jogado e, com o MangoHud, os quadros por segundo.
No sessions yet. Each run with Darner is written down from now on. ||| Ainda não há sessões. A partir de agora, cada execução com o Darner é registrada.
Sessions ||| Sessões
Played ||| Jogado
Average fps ||| FPS médio
1% low ||| 1% mais baixo
Ended with an error ||| Terminou com erro
Last played ||| Última vez
under a minute ||| menos de um minuto
{n0} h {n1} min ||| {n0} h {n1} min
{n0} min ||| {n0} min
The frame rates are measured by MangoHud: turn it on in Settings > Linux. Runs shorter than 2 minutes and runs that preloaded are left out of them. The build in use is green. ||| Os FPS são medidos pelo MangoHud: ative-o em Configurações > Linux. Execuções com menos de 2 minutos e as que pré-carregaram shaders não entram na conta. O build em uso está em verde.
Frame rates are measured on Linux only (by MangoHud). The build in use is green. ||| Os FPS só são medidos no Linux (pelo MangoHud). O build em uso está em verde.
Preload new builds in the background ||| Pré-carregar builds novos em segundo plano
A build you install or add is preloaded right away, without starting the game, so it is ready when you play. Stop ends a preload. ||| Um build que você instala ou adiciona é pré-carregado na hora, sem iniciar o jogo, para estar pronto quando você jogar. «Parar» encerra o pré-carregamento.
Preloading in the background: {0} ({n1} more waiting) ||| Pré-carregando em segundo plano: {0} (mais {n1} aguardando)
Preloading in the background: {0} ||| Pré-carregando em segundo plano: {0}
Preload ||| Pré-carregar
Waiting ||| Aguardando
This build waits for its preload: it starts when nothing else is running. ||| Este build aguarda o pré-carregamento: ele começa quando nada mais estiver rodando.
Makes this build's shaders in the background, without starting the game. Takes several minutes; Stop ends it. ||| Cria os shaders deste build em segundo plano, sem iniciar o jogo. Leva vários minutos; «Parar» encerra.
Profiles ||| Perfis
A profile keeps a runner with its start tools and, for Darner, the build and its Game Settings. Play puts all of it in place and starts the game. ||| Um perfil guarda um runner com suas ferramentas de início e, para o Darner, o build e suas configurações do jogo. «Jogar» aplica tudo e inicia o jogo.
No profiles yet. Set the launcher up the way you want to play, then save it here. ||| Ainda não há perfis. Configure o launcher do jeito que você quer jogar e salve aqui.
Save the current setup as a profile ||| Salvar a configuração atual como perfil
Puts this profile's runner, build, Game Settings and start tools in place and starts the game. ||| Aplica o runner, o build, as configurações do jogo e as ferramentas de início deste perfil e inicia o jogo.
Saves what is set up right now into this profile. ||| Salva neste perfil o que está configurado agora.
Gives this profile another name. ||| Dá outro nome a este perfil.
Deletes this profile. Builds and settings stay as they are. ||| Exclui este perfil. Os builds e as configurações ficam como estão.
New profile ||| Novo perfil
Runner: ||| Runner:
The profile keeps what is set up right now: the start tools of Settings > Linux and, for Darner, the build in use and its Game Settings. ||| O perfil guarda o que está configurado agora: as ferramentas de início de Configurações > Linux e, para o Darner, o build em uso e suas configurações do jogo.
Install a runner first: a profile is saved from a setup that can start the game. ||| Instale um runner primeiro: um perfil é salvo a partir de uma configuração que consegue iniciar o jogo.
There is a profile named "{0}" already. Press Update on it, or choose another name. ||| Já existe um perfil chamado «{0}». Clique em «Atualizar» nele ou escolha outro nome.
Save what is set up right now into "{0}"? ||| Salvar em «{0}» o que está configurado agora?
Rename the profile ||| Renomear o perfil
Delete the profile "{0}"? ||| Excluir o perfil «{0}»?
"{0}" was not started. {1} ||| «{0}» não foi iniciado. {1}
Stop the game (or the preload) first. ||| Pare primeiro o jogo (ou o pré-carregamento).
Its build "{0}" is no longer kept. Choose a build on the Darner page and press Update on the profile. ||| O build «{0}» dele não está mais guardado. Escolha um build na página do Darner e clique em «Atualizar» no perfil.
darner.exe is not installed yet. Click Install on the Darner page. ||| O darner.exe ainda não está instalado. Clique em «Instalar» na página do Darner.
There is no runner "{0}" any more. ||| O runner «{0}» não existe mais.
The build "{0}" was not put in use. ||| O build «{0}» não foi colocado em uso.
Its Game Settings could not be written: {0} ||| Não foi possível gravar as configurações do jogo dele: {0}
# ---- builds, checks, start tools, report (longer patterns first)
Build in use ||| Build em uso
Every darner.exe you install, add or keep in the game folder as darner-NAME.exe is listed here under its own name. Choosing one puts it in the game folder as darner.exe. ||| Cada darner.exe que você instala, adiciona ou mantém na pasta do jogo como darner-NOME.exe aparece aqui com seu próprio nome. Escolher um coloca-o na pasta do jogo como darner.exe.
Manage builds ||| Gerenciar builds
Hide the list ||| Ocultar a lista
Roll back ||| Voltar ao anterior
Add a build from a file ||| Adicionar um build de um arquivo
Keeps a darner.exe you built or downloaded yourself as a build you can switch to. ||| Guarda um darner.exe que você compilou ou baixou como um build para o qual pode alternar.
Shows every build with its notes, to rename or delete one. ||| Mostra cada build com suas notas, para renomear ou excluir.
No build in the game folder: choose one ||| Nenhum build na pasta do jogo: escolha um
Back to the build that was in use before: {0} ||| Voltar ao build que estava em uso antes: {0}
{0}   ·   preloaded {1}   ·   last played {2} ||| {0}   ·   pré-carregado em {1}   ·   jogado pela última vez em {2}
{0}   ·   not preloaded yet   ·   last played {1} ||| {0}   ·   ainda não pré-carregado   ·   jogado pela última vez em {1}
{0}   ·   preloaded {1} ||| {0}   ·   pré-carregado em {1}
{0}   ·   not preloaded yet ||| {0}   ·   ainda não pré-carregado
In use ||| Em uso
Preloaded {0} ||| Pré-carregado em {0}
Not preloaded yet ||| Ainda não pré-carregado
Last played {0}, {n1} min ||| Jogado pela última vez em {0}, {n1} min
Last started {0} ||| Iniciado pela última vez em {0}
Release ||| Versão publicada
Found in the game folder ||| Encontrado na pasta do jogo
Added from a file ||| Adicionado de um arquivo
Use ||| Usar
Puts this build in the game folder as darner.exe. ||| Coloca este build na pasta do jogo como darner.exe.
Mark as preloaded ||| Marcar como pré-carregado
For a build whose shaders you preloaded before the launcher kept track: it is not asked about again. ||| Para um build cujos shaders você pré-carregou antes de o launcher passar a registrar: não se pergunta mais sobre ele.
Not preloaded ||| Não pré-carregado
Takes the mark away, for when the shader cache was cleared or the graphics driver changed. ||| Remove a marca, para quando o cache de shaders foi limpo ou o driver de vídeo mudou.
Rename ||| Renomear
Gives this build another name. ||| Dá outro nome a este build.
The build in use cannot be deleted here. ||| O build em uso não pode ser excluído aqui.
Deletes the kept copy of this build. ||| Exclui a cópia guardada deste build.
Stop the game before switching to another build. ||| Pare o jogo antes de mudar para outro build.
"{0}" has not been preloaded on this PC yet. Its first start needs a shader preload, which takes several minutes. ||| "{0}" ainda não foi pré-carregado neste PC. O primeiro início precisa de um pré-carregamento de shaders, que leva vários minutos.
Switch to it? ||| Mudar para ele?
Could not switch to this build: {0} ||| Não foi possível mudar para este build: {0}
Rename the build ||| Renomear o build
Name: ||| Nome:
Delete the kept copy of "{0}"? ||| Excluir a cópia guardada de "{0}"?
Choose the darner.exe builds to keep ||| Escolha os builds de darner.exe a guardar
"{0}" has not been preloaded on this PC yet. Without a preload the game makes its shaders while you play, which stutters. ||| "{0}" ainda não foi pré-carregado neste PC. Sem pré-carregamento, o jogo cria os shaders enquanto você joga, o que causa travadinhas.
Preload the shaders first? It takes several minutes, then the game starts. ||| Pré-carregar os shaders primeiro? Leva vários minutos e depois o jogo inicia.
You changed Game Settings but did not save them, so the game would start with the old ones. ||| Você alterou as Configurações do jogo, mas não as salvou; o jogo iniciaria com as antigas.
Save them now? ||| Salvar agora?
Installed: {0} (build {1}) ||| Instalado: {0} (build {1})
No darner.exe in the game folder. Click Install, or Use on a build. ||| Nenhum darner.exe na pasta do jogo. Clique em Instalar, ou em Usar em um build.
Starting the preload ||| Iniciando o pré-carregamento
Step 1 of 3: translating shaders ||| Etapa 1 de 3: traduzindo shaders
Step 2 of 3: building pipelines ||| Etapa 2 de 3: criando pipelines
Step 3 of 3: storing the pipelines the game loads first ||| Etapa 3 de 3: guardando os pipelines que o jogo carrega primeiro
Done. ||| Concluído.
Reading what earlier runs left. The first count can take a minute to show. ||| Lendo o que as execuções anteriores deixaram. A primeira contagem pode levar um minuto para aparecer.
{0} of {1} files · about a minute left for this step ||| {0} de {1} arquivos · cerca de um minuto restante nesta etapa
{0} of {1} files · about {n2} min left for this step ||| {0} de {1} arquivos · cerca de {n2} min restantes nesta etapa
{0} of {1} files ||| {0} de {1} arquivos
{0} of {1} pipelines · about a minute left for this step ||| {0} de {1} pipelines · cerca de um minuto restante nesta etapa
{0} of {1} pipelines · about {n2} min left for this step ||| {0} de {1} pipelines · cerca de {n2} min restantes nesta etapa
{0} of {1} pipelines ||| {0} de {1} pipelines
Checks ||| Verificações
What the launcher checks before a start: graphics driver, Direct3D 12, DXC, graphics memory, other runners. ||| O que o launcher verifica antes de iniciar: driver de vídeo, Direct3D 12, DXC, memória de vídeo, outros runners.
✕  Checks: {n0} problem ||| ✕  Verificações: {n0} problema
✕  Checks: {n0} problems ||| ✕  Verificações: {n0} problemas
!  Checks: {n0} to know ||| !  Verificações: {n0} avisos
✓  Checks passed ||| ✓  Verificações aprovadas
Checks before a start ||| Verificações antes de iniciar
Check again ||| Verificar novamente
Working... ||| Trabalhando...
Fix ||| Corrigir
umu-run is installed: it starts the runners through Proton. ||| umu-run está instalado: ele inicia os runners pelo Proton.
umu-run was not found. ||| umu-run não foi encontrado.
"{0}" is not on this PC yet: umu-run downloads it at the first start, which takes a few minutes. ||| "{0}" ainda não está neste PC: o umu-run o baixa no primeiro início, o que leva alguns minutos.
Vulkan graphics driver ||| Driver de vídeo Vulkan
Could not be checked: vulkaninfo is not installed (package vulkan-tools). ||| Não foi possível verificar: vulkaninfo não está instalado (pacote vulkan-tools).
Only a software renderer was found ({0}): the graphics card's Vulkan driver is not installed or not working. ||| Só foi encontrado um renderizador por software ({0}): o driver Vulkan da placa de vídeo não está instalado ou não funciona.
No Vulkan device was found: install your graphics card's Vulkan driver. ||| Nenhum dispositivo Vulkan encontrado: instale o driver Vulkan da sua placa de vídeo.
The Wine prefix does not exist yet: it is set up at the first start (about ten seconds). ||| O prefixo do Wine ainda não existe: ele é criado no primeiro início (cerca de dez segundos).
d3d12.dll or d3d12core.dll is missing from the Wine prefix: choose a current GE-Proton in Settings > Linux, or Reset the prefix there. ||| d3d12.dll ou d3d12core.dll não está no prefixo do Wine: escolha um GE-Proton atual em Configurações > Linux, ou redefina o prefixo lá.
The prefix has Wine's own D3D12, which the runners cannot use ("no D3D12 device"): choose a current GE-Proton in Settings > Linux. ||| O prefixo tem o D3D12 do próprio Wine, que os runners não conseguem usar ("no D3D12 device"): escolha um GE-Proton atual em Configurações > Linux.
vkd3d-proton is in the Wine prefix. ||| vkd3d-proton está no prefixo do Wine.
Installed in the Wine prefix. ||| Instalado no prefixo do Wine.
Not in the Wine prefix. Darner does not need it; the VIctory forks build their overlay shaders with it. ||| Não está no prefixo do Wine. O Darner não precisa dele; os forks do VIctory compilam com ele os shaders do overlay.
Install it ||| Instalar
DXC shader compiler ||| Compilador de shaders DXC
dxcompiler.dll and dxil.dll are installed. ||| dxcompiler.dll e dxil.dll estão instalados.
Not installed: the runner cannot build its shaders and the screen stays black. ||| Não instalado: o runner não consegue compilar seus shaders e a tela fica preta.
Download DXC ||| Baixar DXC
Graphics memory ||| Memória de vídeo
Could not be read from nvidia-smi. ||| Não foi possível ler do nvidia-smi.
{0} of {1} GB already in use by other programs. Close programs that use the graphics card (browsers, video, other games) for a smoother game. ||| {0} de {1} GB já em uso por outros programas. Feche os programas que usam a placa de vídeo (navegadores, vídeo, outros jogos) para um jogo mais fluido.
{0} of {1} GB already in use by other programs. ||| {0} de {1} GB já em uso por outros programas.
Disk space ||| Espaço em disco
Could not be read for the shader cache. ||| Não foi possível ler para o cache de shaders.
{n0} GB free for the shader cache. Compiled shaders cannot be kept: free some space. ||| {n0} GB livres para o cache de shaders. Os shaders compilados não podem ser guardados: libere espaço.
{n0} GB free for the shader cache. A full preload can take several GB. ||| {n0} GB livres para o cache de shaders. Um pré-carregamento completo pode ocupar vários GB.
{n0} GB free for the shader cache. ||| {n0} GB livres para o cache de shaders.
No other runner open ||| Nenhum outro runner aberto
Nothing else is using the graphics card's memory for the game. ||| Nada mais está usando a memória da placa de vídeo para o jogo.
Another runner is open ||| Outro runner está aberto
{0} is still running: the graphics card has no memory for two. ||| {0} ainda está em execução: a placa de vídeo não tem memória para dois.
Stop it ||| Parar
The checks found a problem: ||| As verificações encontraram um problema:
The checks found {n0} problems: ||| As verificações encontraram {n0} problemas:
The Checks button has a fix for the ones the launcher can fix. Start anyway? ||| O botão Verificações tem uma correção para os que o launcher consegue corrigir. Iniciar mesmo assim?
START THE GAME WITH ||| INICIAR O JOGO COM
MangoHud: an overlay with the frame rate, frame times and the load of the processor and graphics card. ||| MangoHud: uma sobreposição com a taxa de quadros, os tempos de quadro e a carga do processador e da placa de vídeo.
GameMode: asks the system for its performance settings while the game runs. ||| GameMode: pede ao sistema suas configurações de desempenho enquanto o jogo está em execução.
gamescope: runs the game in its own display session, with these options: ||| gamescope: executa o jogo em sua própria sessão de tela, com estas opções:
gamescope's own options, for example: -f (fullscreen), -W 2560 -H 1440 (output size), -r 120 (refresh rate). ||| Opções do próprio gamescope, por exemplo: -f (tela cheia), -W 2560 -H 1440 (tamanho de saída), -r 120 (taxa de atualização).
Not installed, so left out of the start: {0}. Install with your package manager, e.g. sudo dnf install {1} ||| Não instalado, por isso deixado de fora do início: {0}. Instale com seu gerenciador de pacotes, p. ex. sudo dnf install {1}
Saved as soon as you switch them. They apply to every runner at its next start. Inside gamescope, MangoHud is shown by gamescope itself (--mangoapp). ||| São salvos assim que você os altera. Aplicam-se a todos os runners no próximo início. Dentro do gamescope, o MangoHud é exibido pelo próprio gamescope (--mangoapp).
Saved as soon as you switch them. They apply to every runner at its next start. ||| São salvos assim que você os altera. Aplicam-se a todos os runners no próximo início.
Save report ||| Salvar relatório
Writes a file with the last run, the checks and the end of this log: what is needed to find out why a start went wrong. ||| Grava um arquivo com a última execução, as verificações e o fim deste log: o necessário para descobrir por que um início deu errado.
# ---- sidebar and window
- New Update available ||| - Nova atualização disponível
Minimize ||| Minimizar
Maximize / Restore ||| Maximizar / Restaurar
Close ||| Fechar
Github Page ||| Página do GitHub
Home ||| Início
Launch ||| Iniciar
Save ||| Saves
Mods ||| Mods
Port Status ||| Status do port
Runners ||| Runners
Settings ||| Configurações
Language ||| Idioma
A new launcher update is available ||| Há uma nova atualização do launcher disponível
Questions & Requests? ||| Perguntas e sugestões?
Click here ||| Clique aqui
# ---- launch page
Rename this runner ||| Renomear este runner
Launch options for this runner ||| Opções de inicialização deste runner
Runner Status ||| Status do runner
Please select a runner ||| Selecione um runner
Runner Settings ||| Configurações do runner
GPU: Off ||| GPU: desat.
Console: OFF ||| Console: NÃO
Console: N/A ||| Console: n/d
Choose your graphics card (AMD, Nvidia, or Off). When Off, recommended settings are disabled. ||| Escolha sua placa de vídeo (AMD, Nvidia ou desativada). Quando desativada, as configurações recomendadas ficam desativadas.
Click to cycle between Xbox Series X, Xbox Series S, and OFF for this runner. ||| Clique para alternar entre Xbox Series X, Xbox Series S e NÃO para este runner.
↻  Update Source ||| ↻  Atualizar código
Download or update the runner's source with git. Nothing is built or run. ||| Baixa ou atualiza o código-fonte do runner com o git. Nada é compilado nem executado.
Install / Update ||| Instalar / Atualizar
⚙  Build ||| ⚙  Compilar
Build the source that is already downloaded. The source is not updated. ||| Compila o código-fonte já baixado. O código não é atualizado.
▶  Launch Game ||| ▶  Iniciar jogo
Emulator version: - ||| Versão do emulador: -
Emulator version: not installed ||| Versão do emulador: não instalado
Emulator version: unknown ||| Versão do emulador: desconhecida
Emulator version: {0} ||| Versão do emulador: {0}
Source: {0} · not built yet ||| Código: {0} · ainda não compilado
Source: {0} · built: {1} ||| Código: {0} · compilado: {1}
Game Folder and Game Exe are not selected. Please select them in Settings. ||| A pasta do jogo e o executável do jogo não foram selecionados. Selecione-os em Configurações.
Send ||| Enviar
Git is unavailable ||| O Git não está disponível
Downloaded, not built ||| Baixado, não compilado
Not installed ||| Não instalado
Checking for updates... ||| Verificando atualizações...
Source newer than build ||| Código mais novo que a compilação
Up to date ||| Em dia
New update available ||| Nova atualização disponível
Could not check for updates ||| Não foi possível verificar atualizações
Best with Both ||| Melhor com ambas
Best with AMD ||| Melhor com AMD
Best with Nvidia ||| Melhor com Nvidia
Best with Unknown ||| Melhor com: desconhecido
Custom GitHub Repository ||| Repositório do GitHub personalizado
Green: Runner is installed and up to date. ||| Verde: o runner está instalado e em dia.
Red: Runner repository was deleted or is no longer working. ||| Vermelho: o repositório do runner foi excluído ou não funciona mais.
Yellow: New source upstream (Update Source), or downloaded but not built yet (Build). ||| Amarelo: há código novo no repositório (Atualizar código), ou ele foi baixado mas ainda não compilado (Compilar).
Yellow: Runner is installed, but an update is available. ||| Amarelo: o runner está instalado, mas há uma atualização disponível.
Black: Runner is not built yet. ||| Preto: o runner ainda não foi compilado.
Black: Runner is not installed yet. ||| Preto: o runner ainda não foi instalado.
# ---- home
Welcome to Americas Launcher ||| Boas-vindas ao Americas Launcher
Install a runner, choose your settings and launch your own copy of the game. The Launcher is free and will always remain free. ||| Instale um runner, escolha suas configurações e inicie sua própria cópia do jogo. O launcher é gratuito e sempre será.
Quick Play ||| Jogo rápido
Start setup ||| Iniciar configuração
Check Update ||| Verificar atualização
Build ||| Compilar
Play ||| Jogar
Update ||| Atualizar
Quick Play settings ||| Configurações do jogo rápido
Change Settings ||| Alterar configurações
New Setup ||| Nova configuração
Delete Setup ||| Excluir configuração
Planned / Future Updates ||| Atualizações planejadas / futuras
•  More launcher languages will be added over time (English, Russian, Spanish, French, Turkish, Polish, Portuguese and Simplified Chinese are already available). ||| •  Mais idiomas serão adicionados ao launcher com o tempo (inglês, russo, espanhol, francês, turco, polonês, português e chinês simplificado já estão disponíveis).
•  The Kelvaroq runner will be added. It is still being built by its own developer and will be added here once it is published. ||| •  O runner Kelvaroq será adicionado. Ele ainda está sendo criado pelo próprio desenvolvedor e será adicionado aqui quando for publicado.
•  Runner updates will be supported, and the launcher will be kept up to date with them. ||| •  As atualizações dos runners terão suporte, e o launcher será mantido em dia com elas.
Release Notes ||| Notas da versão
Buy me a coffee ||| Me pague um café
Runner: {0}. Check Update, Build, then Play. ||| Runner: {0}. Verificar atualização, Compilar e depois Jogar.
Set up once: pick a runner and its settings. After that it is just Check Update, Build and Play. ||| Configure uma vez: escolha um runner e suas configurações. Depois disso, é só Verificar atualização, Compilar e Jogar.
Darner has nothing to build: Update downloads darner.exe. ||| O Darner não tem nada para compilar: Atualizar baixa o darner.exe.
Setup saved. Press Check Update. ||| Configuração salva. Pressione Verificar atualização.
This setup uses the build "{0}". There is nothing to update. ||| Esta configuração usa a build "{0}". Não há nada para atualizar.
The build "{0}" is no longer kept. Use the gear > New Setup. ||| A build "{0}" não está mais guardada. Use a engrenagem > Nova configuração.
Checking... ||| Verificando...
darner.exe is not downloaded yet. Press Update. ||| O darner.exe ainda não foi baixado. Pressione Atualizar.
A new release is available ({0}). Press Update. ||| Há uma nova versão disponível ({0}). Pressione Atualizar.
A new release is available. Press Update. ||| Há uma nova versão disponível. Pressione Atualizar.
Up to date. ||| Em dia.
Not installed yet. Press Update to download it, then Build. ||| Ainda não instalado. Pressione Atualizar para baixar e depois Compilar.
This Custom Runner has no GitHub URL yet. Use the gear > Change Settings. ||| Este runner personalizado ainda não tem URL do GitHub. Use a engrenagem > Alterar configurações.
Could not read the latest release. ||| Não foi possível ler a versão mais recente.
Could not check (offline or git missing). ||| Não foi possível verificar (sem conexão ou falta o git).
Could not check: {0} ||| Não foi possível verificar: {0}
Rename runner ||| Renomear runner
Name for this Custom Runner: ||| Nome deste runner personalizado:
OK ||| OK
Cancel ||| Cancelar
Next ||| Avançar
1. Choose the runner for Quick Play: ||| 1. Escolha o runner do jogo rápido:
Darner: DLSS settings ||| Darner: configurações de DLSS
{0}: Custom Runner settings ||| {0}: configurações do runner personalizado
{0}: Recommended settings & Launch options ||| {0}: configurações recomendadas e opções de inicialização
Save and finish setup ||| Salvar e concluir a configuração
Save and close ||| Salvar e fechar
Enter the GitHub URL of this Custom Runner first. ||| Informe primeiro a URL do GitHub deste runner personalizado.
Delete the Quick Play setup? Installed runners and their settings are kept. ||| Excluir a configuração do jogo rápido? Os runners instalados e suas configurações são mantidos.
Start a new setup? It replaces the current one. ||| Iniciar uma nova configuração? Ela substitui a atual.
# ---- nvidia page
  by TrustNo1-Coder |||   por TrustNo1-Coder
Formerly Nvidia - VIctory: renamed to Darner, but it still runs the same. Best with Nvidia. Install downloads the newest darner.exe from the Darner releases on Codefloe; Play with Framegen starts it and shows its log below. ||| Antigo Nvidia - VIctory: agora se chama Darner, mas continua funcionando igual. Melhor com Nvidia. Instalar baixa o darner.exe mais recente das versões do Darner no Codefloe; Jogar com Framegen o inicia e mostra o log dele abaixo.
1. Get the runner ||| 1. Obter o runner
Install ▾ ||| Instalar ▾
Install last ||| Instalar a mais recente
Install old ||| Instalar uma antiga
Downloads the newest darner.exe. ||| Baixa o darner.exe mais recente.
Install last downloads the newest darner.exe. Install old lets you pick an earlier release. Both ask where to save it. ||| "Instalar a mais recente" baixa o darner.exe mais recente. "Instalar uma antiga" permite escolher uma versão anterior. As duas perguntam onde salvar.
Pick an earlier release of darner.exe, for when the newest one is broken. ||| Escolha uma versão anterior do darner.exe, caso a mais recente esteja com problema.
Install an older version ||| Instalar uma versão antiga
Choose a release of darner.exe to download: ||| Escolha uma versão do darner.exe para baixar:
Loading releases... ||| Carregando versões...
Could not load the releases: {0} ||| Não foi possível carregar as versões: {0}
No releases with a darner.exe were found. ||| Nenhuma versão com darner.exe foi encontrada.
{0}  (installed) ||| {0}  (instalada)
Check for updates ||| Verificar atualizações
Checks whether the runner has a newer release. ||| Verifica se o runner tem uma versão mais recente.
2. Play ||| 2. Jogar
Play with Framegen ||| Jogar com Framegen
Starts the downloaded darner.exe. ||| Inicia o darner.exe baixado.
Stop ||| Parar
3. DLSS settings ||| 3. Configurações de DLSS
The same settings as the game's F1 menu, saved to darner-settings.txt (only these are changed; the rest of the file stays as it is). Applies at the next start. ||| As mesmas configurações do menu F1 do jogo, salvas em darner-settings.txt (só estas são alteradas; o resto do arquivo fica como está). Aplicam-se na próxima inicialização.
To change these settings, install the Darner runner and run the game once. The settings file is created automatically when it runs. ||| Para alterar estas configurações, instale o runner Darner e execute o jogo uma vez. O arquivo de configurações é criado automaticamente ao executá-lo.
FRAME GENERATION ||| GERAÇÃO DE QUADROS
FRAME GEN TYPE ||| TIPO DE GERAÇÃO DE QUADROS
FRAME RATE CAP ||| LIMITE DE FPS
CONSOLE ||| CONSOLE
SERIES X PICTURE ||| IMAGEM SERIES X
SERIES S PICTURE (sets the DLSS mode) ||| IMAGEM SERIES S (define o modo DLSS)
DLSS MODEL ||| MODELO DLSS
MFG Unlocker (mod, RTX 20/30) ||| MFG Unlocker (mod, RTX 20/30)
A mod, not from this project: DLSS frame generation on RTX 20 and 30 cards. ||| Um mod que não é deste projeto: geração de quadros DLSS em placas RTX 20 e 30.
FPS at the top ||| FPS no topo
Shows the frame rate at the top of the picture. ||| Mostra a taxa de quadros no topo da imagem.
Stats panel (F3) ||| Painel de estatísticas (F3)
The stats panel in the game. ||| O painel de estatísticas dentro do jogo.
Fullscreen (no border) ||| Tela cheia (sem bordas)
Mouse capture ||| Captura do mouse
Mouse and keyboard ||| Mouse e teclado
Plays with mouse and keyboard (F1 > KEY BINDINGS in the game changes the keys). ||| Joga com mouse e teclado (F1 > KEY BINDINGS no jogo altera as teclas).
Keybinds ||| Teclas
Preload shaders (next start only) ||| Pré-carregar shaders (só na próxima inicialização)
Makes every shader before the game starts: takes a while, maybe a long time. Done once, at the next Play with Framegen. ||| Cria todos os shaders antes de o jogo iniciar: demora um pouco, talvez bastante. Feito uma vez, no próximo Jogar com Framegen.
Other settings ||| Outras configurações
The rest of the game's F1 menu: picture tweaks, controls and performance switches. Saved with the same Save button. ||| O restante do menu F1 do jogo: ajustes de imagem, controles e opções de desempenho. Salvo com o mesmo botão Salvar.
Save settings ||| Salvar configurações
Tip: once you are inside the game, press F1 to open the game's own settings menu (DLSS, frame generation, frame rate cap and more). ||| Dica: dentro do jogo, pressione F1 para abrir o menu de configurações do próprio jogo (DLSS, geração de quadros, limite de FPS e mais).
Log ||| Log
Installed: {0} (release {1}) ||| Instalado: {0} (versão {1})
Installed: {0} ||| Instalado: {0}
Not installed yet. Click Install. ||| Ainda não instalado. Clique em Instalar.
Downloading darner.exe... ||| Baixando darner.exe...
Downloading darner.exe... {n0}% ||| Baixando darner.exe... {n0}%
Downloading darner.exe... {n0} MB ||| Baixando darner.exe... {n0} MB
Install failed: {0} ||| Falha na instalação: {0}
Latest release: {0}. The installed version is unknown: click Install to update. ||| Versão mais recente: {0}. A versão instalada é desconhecida: clique em Instalar para atualizar.
Up to date (release {0}). ||| Em dia (versão {0}).
An update is available ({0} -> {1}). Click Install to update. ||| Há uma atualização disponível ({0} -> {1}). Clique em Instalar para atualizar.
Could not check (offline?). ||| Não foi possível verificar (sem conexão?).
Loaded from {0} ||| Carregado de {0}
Saved. Applies at the next start of darner.exe. ||| Salvo. Aplica-se na próxima inicialização do darner.exe.
Could not save: {0} ||| Não foi possível salvar: {0}
Choose the folder with your game files and exe ||| Escolha a pasta com os arquivos e o exe do jogo
darner.exe must be downloaded into the folder where your game files and the game's exe are (the folder that contains game_scarlett_master.exe). ||| O darner.exe precisa ser baixado na pasta onde estão os arquivos do jogo e o exe do jogo (a pasta que contém game_scarlett_master.exe).
Next, choose that folder. ||| Em seguida, escolha essa pasta.
# ---- keybinds window
Mouse and keyboard defaults (Darner) ||| Padrões de mouse e teclado (Darner)
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. They are saved in bindings.ini in {0}. ||| Ative "Mouse e teclado" e salve. No jogo, pressione F1 > Key bindings (mouse and keyboard) para alterar as teclas. Elas são salvas em bindings.ini em {0}.
Sensitivity ||| Sensibilidade
Move up ||| Mover para a frente
Move down ||| Mover para trás
Move left ||| Mover para a esquerda
Move right ||| Mover para a direita
Right trigger (RT) ||| Gatilho direito (RT)
Left trigger (LT) ||| Gatilho esquerdo (LT)
Left bumper (LB) ||| Botão superior esquerdo (LB)
Right bumper (RB) ||| Botão superior direito (RB)
Left stick click (LS) ||| Clique do analógico esquerdo (LS)
Right stick click (RS) ||| Clique do analógico direito (RS)
Menu ||| Menu
View ||| View
D-pad up ||| Direcional para cima
D-pad down ||| Direcional para baixo
D-pad left ||| Direcional para a esquerda
D-pad right ||| Direcional para a direita
# ---- port status
Data is fetched live from  ||| Os dados são obtidos ao vivo de
Loading... ||| Carregando...
Refresh ||| Recarregar
Overall progress · closest effort to playable ||| Progresso geral · projeto mais próximo de ser jogável
Top 3 avg: --% ||| Média do top 3: --%
Top 3 avg: {0}% · Reached: {1} ||| Média do top 3: {0}% · Alcançado: {1}
Story progress ||| Progresso da história
Rendering ||| Renderização
Performance ||| Desempenho
Stability ||| Estabilidade
What changed ||| O que mudou
Click any runner to open its GitHub repository in your browser. ||| Clique em qualquer runner para abrir o repositório dele no GitHub no seu navegador.
Open GitHub ↗ ||| Abrir GitHub ↗
Standalone program. Opens its GitHub repository. ||| Programa independente. Abre o repositório dele no GitHub.
Report a test ||| Relatar um teste
Failed to load: {0} ||| Falha ao carregar: {0}
# ---- save and mods
All Victory-based runners support this page. ||| Todos os runners baseados no Victory têm suporte a esta página.
Save folder ||| Pasta de saves
Found automatically: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Encontrada automaticamente: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. O title ID é diferente em cada computador, então o launcher o procura para você. A pasta não pode ser alterada aqui.
Open save folder ||| Abrir pasta de saves
No save folder yet. Install the Darner runner and run the game once; the folder is created automatically. ||| Ainda não há pasta de saves. Instale o runner Darner e execute o jogo uma vez; a pasta é criada automaticamente.
Only works with the Darner based runner. ||| Funciona apenas com o runner baseado no Darner.
Mods folder ||| Pasta de mods
%LOCALAPPDATA%\darner\mods. The launcher creates it if it is missing. The runner loads every .dll in it at the next start. The folder cannot be changed here. ||| %LOCALAPPDATA%\darner\mods. O launcher a cria se não existir. O runner carrega todos os .dll dela na próxima inicialização. A pasta não pode ser alterada aqui.
Open mods folder ||| Abrir pasta de mods
No mods are installed. ||| Nenhum mod instalado.
Installed in the mods folder: {0} ||| Instalados na pasta de mods: {0}
The mods folder could not be created: {0} ||| Não foi possível criar a pasta de mods: {0}
Open folder ||| Abrir pasta
Could not open the folder: {0} ||| Não foi possível abrir a pasta: {0}
# ---- settings
Configure your game directory, executable path, storage, and launcher updates. ||| Configure a pasta do jogo, o caminho do executável, o armazenamento e as atualizações do launcher.
Check for Updates ||| Verificar atualizações
Auto Update: OFF ||| Atualização automática: NÃO
Auto Update: ON ||| Atualização automática: SIM
Current version ||| Versão atual
Current version: v{0} ||| Versão atual: v{0}
Update Now ||| Atualizar agora
Game Folder ||| Pasta do jogo
Select Game Folder ||| Selecionar pasta do jogo
Game Executable ||| Executável do jogo
Select Game Exe ||| Selecionar exe do jogo
Custom Runners ||| Runners personalizados
Three slots for your own runners. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| Três espaços para seus próprios runners. Informe a URL do repositório do GitHub sem .git no final. Exemplo: https://github.com/Marvisak/VIctory
Recommended Settings & Launch Options ||| Configurações recomendadas e opções de inicialização
What each runner's project recommends (pick your GPU on the Launch screen) and your own extra arguments and variables for it. Yours win over the recommended ones. ||| O que o projeto de cada runner recomenda (escolha sua GPU na tela Iniciar) e seus próprios argumentos e variáveis extras para ele. Os seus têm prioridade sobre os recomendados.
Recommended settings ||| Configurações recomendadas
Recommended settings: ON ||| Configurações recomendadas: SIM
Recommended settings: OFF ||| Configurações recomendadas: NÃO
Launch options ||| Opções de inicialização
RUNNER ||| RUNNER
EXTRA ARGUMENTS ||| ARGUMENTOS EXTRAS
Added after the runner's own arguments, e.g. --console series-s ||| Adicionados depois dos argumentos do próprio runner, ex.: --console series-s
ENVIRONMENT VARIABLES ||| VARIÁVEIS DE AMBIENTE
Name ||| Nome
Value ||| Valor
Remove ||| Remover
None yet. Add one, or paste a list of NAME=value lines. ||| Nenhuma ainda. Adicione uma ou cole uma lista de linhas NAME=value.
+ Add ||| + Adicionar
Add a variable ||| Adicionar uma variável
Paste list ||| Colar lista
Add NAME=value lines from the clipboard ||| Adiciona linhas NAME=value da área de transferência
Copy list ||| Copiar lista
Copy these variables as NAME=value lines ||| Copia estas variáveis como linhas NAME=value
Remove all ||| Remover todas
Remove every variable for this runner ||| Remove todas as variáveis deste runner
Storage & Cache ||| Armazenamento e cache
Installed runners, the pipeline / shader cache and custom folders. Cool Start resets everything. ||| Runners instalados, cache de pipelines / shaders e pastas personalizadas. O Cool Start redefine tudo.
Cool Start (Reset) ||| Cool Start (redefinir)
Delete all runners, cache, and Americas Launcher local files to start fresh ||| Exclui todos os runners, o cache e os arquivos locais do Americas Launcher para começar do zero
Refresh Sizes ||| Recalcular tamanhos
Custom Directories ||| Pastas personalizadas
Runners Folder ||| Pasta de runners
Browse... ||| Procurar...
Reset ||| Redefinir
Pipeline Cache ||| Cache de pipelines
Pipeline / Shader Cache ||| Cache de pipelines / shaders
Delete Cache ||| Excluir cache
Installed Runners ||| Runners instalados
Delete ||| Excluir
Review Before Build: OFF ||| Revisar antes de compilar: NÃO
Review Before Build: ON ||| Revisar antes de compilar: SIM
Splits Install / Update into Update Source (downloads the runner with git, builds and runs nothing) and Build (builds the downloaded source without updating it), so a runner's new code can be checked before it is built. ||| Divide Instalar / Atualizar em Atualizar código (baixa o runner com o git, sem compilar nem executar nada) e Compilar (compila o código baixado sem atualizá-lo), para que o código novo de um runner possa ser conferido antes de ser compilado.
Select Custom Runners Directory ||| Selecione a pasta de runners personalizada
Select Custom Pipeline / Shader Cache Directory ||| Selecione a pasta personalizada do cache de pipelines / shaders
Select the game folder ||| Selecione a pasta do jogo
Select the game exe (Game.exe) ||| Selecione o exe do jogo (Game.exe)
Recommended settings are disabled for Darner (the runner manages its own settings). ||| As configurações recomendadas ficam desativadas para o Darner (o runner gerencia as próprias configurações).
GPU is set to Off — recommended settings are disabled. ||| A GPU está desativada: as configurações recomendadas ficam desativadas.
This runner has no recommended settings. ||| Este runner não tem configurações recomendadas.
Arguments: {0} ||| Argumentos: {0}
Environment variables: none. ||| Variáveis de ambiente: nenhuma.
Environment variables: ||| Variáveis de ambiente:
No runners are installed yet. Install one on the Launch page first. ||| Ainda não há runners instalados. Instale um primeiro na página Iniciar.
Nothing to paste: copy lines like NAME=value first. ||| Nada para colar: copie antes linhas como NAME=value.
Nothing to copy yet. ||| Ainda não há nada para copiar.
Copied {n0} variable(s) to the clipboard. ||| {n0} variável(is) copiada(s) para a área de transferência.
Could not copy: {0} ||| Não foi possível copiar: {0}
Not saved: {0} ||| Não salvo: {0}
Saved. No launch options. It starts normally. ||| Salvo. Sem opções de inicialização. Inicia normalmente.
No launch options. It starts normally. ||| Sem opções de inicialização. Inicia normalmente.
Saved. {n0} variable(s), arguments: {1}. ||| Salvo. {n0} variável(is), argumentos: {1}.
Saved. {n0} variable(s). ||| Salvo. {n0} variável(is).
{n0} variable(s), arguments: {1}. ||| {n0} variável(is), argumentos: {1}.
{n0} variable(s). ||| {n0} variável(is).
Add a name. ||| Adicione um nome.
A name cannot contain =. ||| Um nome não pode conter =.
This name is already in a row above. ||| Este nome já está em uma linha acima.
# ---- launcher update
No releases published yet (current: v{0}). ||| Nenhuma versão publicada ainda (atual: v{0}).
Update available: {0} (current: v{1}). ||| Atualização disponível: {0} (atual: v{1}).
You are up to date (v{0}). ||| Você está em dia (v{0}).
Latest release: {0} (current: v{1}). ||| Versão mais recente: {0} (atual: v{1}).
Could not check for updates: {0} ||| Não foi possível verificar atualizações: {0}
Update failed: {0} ||| Falha na atualização: {0}
Update {0} found, but its download is not ready yet. ||| Atualização {0} encontrada, mas o download dela ainda não está pronto.
Updating to {0}... the launcher restarts by itself. ||| Atualizando para {0}... o launcher reinicia sozinho.
Updating to {0}: {1} ||| Atualizando para {0}: {1}
Auto Update failed: {0} ||| Falha na atualização automática: {0}
Downloading update... ||| Baixando atualização...
Extracting update... ||| Extraindo atualização...
Restarting launcher... ||| Reiniciando o launcher...
Downloading update... {0}% ||| Baixando atualização... {0}%
Checking the download... ||| Verificando o download...
Installing update... ||| Instalando atualização...
# ---- dialogs
Error ||| Erro
Cool Start (Clean Reset) ||| Cool Start (redefinição completa)
Cool Start will delete all installed runners (Victory / XCL), pipeline/shader cache, and reset Americas Launcher local files. ||| O Cool Start vai excluir todos os runners instalados (Victory / XCL) e o cache de pipelines/shaders, e redefinir os arquivos locais do Americas Launcher.
Are you sure you want to start fresh? ||| Tem certeza de que deseja começar do zero?
Cool Start complete. All runners and local files have been reset. ||| Cool Start concluído. Todos os runners e arquivos locais foram redefinidos.
Cool Start failed: {0} ||| Falha no Cool Start: {0}
Remove all {n0} environment variable(s) for {1}? ||| Remover todas as {n0} variável(is) de ambiente de {1}?
Remove all variables ||| Remover todas as variáveis
Failed to delete pipeline cache: {0} ||| Não foi possível excluir o cache de pipelines: {0}
Failed to delete {0}: {1} ||| Não foi possível excluir {0}: {1}
No GitHub URL is set for this runner yet. ||| Ainda não há URL do GitHub definida para este runner.
Could not open browser: {0} ||| Não foi possível abrir o navegador: {0}
Before you launch ||| Antes de iniciar
Before the game starts: ||| Antes de o jogo começar:
• The Pipeline option no longer exists. The game already collects its cache while you play. By the second or third time you play, the pipelines are built. ||| • A opção Pipeline não existe mais. O jogo já cria o cache enquanto você joga. Na segunda ou terceira vez que jogar, os pipelines já estarão prontos.
• The Xbox Series S / X option does not work with some runners. If you get a black screen or a crash, try the other Xbox Series version. ||| • A opção Xbox Series S / X não funciona com alguns runners. Se aparecer uma tela preta ou o jogo travar, tente a outra versão do Xbox Series.
• Using each runner's recommended settings is advised. You can see the recommended settings and what they do in Settings. ||| • É recomendável usar as configurações recomendadas de cada runner. Você pode ver quais são e o que fazem em Configurações.
What limits FPS (F2) ||| O que limita os FPS (F2)
A line at the top says what holds the frame rate back (the card, the CPU, shaders still being made) and what may help. F2 turns it on or off while you play. ||| Uma linha no topo mostra o que está segurando a taxa de quadros (a placa, a CPU, shaders ainda sendo criados) e o que pode ajudar. F2 a liga ou desliga enquanto você joga.
Controls ||| Controles
Auto: Controller prompts, keyboard ones when mouse and keyboard is on. Gamepad, DualSense: Controllers only. Keyboard: The game always sees the keyboard and mouse. ||| Auto: indicações de controle, ou de teclado quando mouse e teclado estão ativados. Gamepad, DualSense: só controles. Keyboard: o jogo sempre vê o teclado e o mouse.
Vehicle auto-center ||| Centralização automática em veículos
On: The game swings the camera back behind a vehicle you drive. Off: The camera stays where you turned it. ||| Sim: o jogo volta a câmera para trás do veículo que você dirige. Não: a câmera fica onde você a virou.
English keyboard ||| Teclado em inglês
On: An english keyboard layout is used in the game window, so another language input does not take the keys. ||| Sim: a janela do jogo usa o layout de teclado em inglês, para que a entrada de outro idioma não capture as teclas.
GPU (part of its name) ||| GPU (parte do nome)
Which graphics card runs the game, on a pc with more than one. Auto lets windows and the game pick. ||| Qual placa de vídeo roda o jogo em um PC com mais de uma. Auto deixa o Windows e o jogo escolherem.
Frame gen paused in movies ||| Geração de quadros pausada em vídeos
On: Frame generation pauses while the game plays a movie. In the world the game works on a movie nearly every frame, so on may leave frame generation off the whole time. ||| Sim: a geração de quadros pausa enquanto o jogo exibe um vídeo. No mundo aberto, o jogo trabalha com um vídeo em quase todo quadro, então ativar pode deixar a geração de quadros desligada o tempo todo.
Force 3x on RTX 40 (mod) ||| Forçar 3x em RTX 40 (mod)
RTX 40: 3x DLSS frame gen through MFG unlocker (a mod). No flip metering on RTX 40: Pacing is less even than 2x. If the card gives fewer, 2x stays. Applies at next start. ||| RTX 40: geração de quadros DLSS 3x pelo MFG Unlocker (um mod). Sem flip metering na RTX 40: o ritmo é menos uniforme que em 2x. Se a placa entregar menos, fica em 2x. Aplica-se na próxima inicialização.
Light estimate ||| Estimativa de luz
Light for places the game lights with its ray tracing, made without it. Higher is brighter in shade. Off: None, so rooms and shadows are darker. ||| Luz para lugares que o jogo ilumina com ray tracing, feita sem ele. Mais alto deixa as sombras mais claras. Off: nenhuma, então ambientes internos e sombras ficam mais escuros.
Gray shadow lift ||| Realce de sombras cinza
Brightens dark scene pixels before the interface. 0% is off, 100% is the maximum gray lift. Applies live and saves without restarting. ||| Clareia os pixels escuros da cena antes da interface. 0% é desligado, 100% é o realce máximo de cinza. Aplica na hora e salva sem reiniciar.
Neutral probe light ||| Luz neutra de sondas
On: Plain gray light where the light estimate has none, in place of a coloured cast. No effect with ray tracing on or light estimate off. ||| Sim: luz cinza simples onde a estimativa de luz não tem nenhuma, em vez de um tom colorido. Sem efeito com ray tracing ligado ou estimativa de luz desligada.
Reflection estimate ||| Estimativa de reflexos
On: Reflections get a stand-in for what they would show, in place of the sky. It can take odd colours: Off if reflections look wrong. ||| Sim: os reflexos recebem um substituto do que mostrariam, em vez do céu. Pode pegar cores estranhas: desative se os reflexos parecerem errados.
Fog cap ||| Limite de luz da névoa
The most light the fog and haze may have. Lower keeps fog from glowing too bright. None: As the game makes it. ||| O máximo de luz que a névoa e a neblina podem ter. Mais baixo evita que a névoa brilhe demais. None: como o jogo a faz.
Ray tracing ||| Ray tracing
The ray tracing of the game: Light, shadows, reflections. Looks best, but slower, and it needs more card memory. Off: Light estimate stands in. ||| O ray tracing do jogo: luz, sombras, reflexos. Fica mais bonito, mas é mais lento e exige mais memória da placa. Off: a estimativa de luz o substitui.
Water light ||| Luz da água
On: The water gets the light of its own depth. Off: The water is darker and bluer, a little faster. ||| Sim: a água recebe a luz da própria profundidade. Não: a água fica mais escura e azulada, e um pouco mais rápida.
Face relocation and heat haze ||| Realocação de rostos e distorção de calor
Left out: Two steps of the game are skipped, the face relocation and the heat haze. Faster, and they broke the picture on some cards. Run: The game does both. ||| Left out: duas etapas do jogo são puladas, a realocação de rostos e a distorção de calor. Mais rápido, e elas quebravam a imagem em algumas placas. Run: o jogo faz as duas.
Repainted textures ||| Texturas repintadas
Textures the game paints again without saying so are looked at this often. Oftener shows changes sooner, but costs time. Off: The usual checks. ||| Texturas que o jogo repinta sem avisar são verificadas com esta frequência. Mais vezes mostra as mudanças antes, mas custa tempo. Off: as verificações normais.
Early depth test ||| Teste de profundidade antecipado
On: Pixels hidden behind others are dropped before they are coloured, as on the console. Faster. Off is for tests. ||| Sim: pixels escondidos atrás de outros são descartados antes de serem coloridos, como no console. Mais rápido. Desativar serve para testes.
Skip big copy-backs ||| Pular cópias de volta grandes
On: What shaders write into big buffers stays on the card, not copied back to the pc each frame. Faster. Off only to test a missing part of the picture. ||| Sim: o que os shaders escrevem em buffers grandes fica na placa e não é copiado de volta ao PC a cada quadro. Mais rápido. Desative só para testar se falta uma parte da imagem.
Soft views (no cut freezes) ||| Visões suaves (sem travar nos cortes)
On: Memory the game maps twice is kept as copies, not as windows views, which froze the game at cuts. ||| Sim: a memória que o jogo mapeia duas vezes é mantida como cópias, e não como visões do Windows, que travavam o jogo nos cortes.
Texture no wait ||| Texturas sem espera
On: A texture still loading is shown with what is there, not waited for. Fewer stalls, a blurry texture for a moment. ||| Sim: uma textura ainda carregando é mostrada com o que já existe, sem esperar. Menos travadas, mas uma textura borrada por um momento.
Relay (speed, triangles) ||| Relay (velocidade, triângulos)
Sends the drawing of the game to the card from a thread of ours. Higher stages are faster, and may show broken triangles on some pcs: Lower it if they do. ||| Envia o desenho do jogo para a placa a partir de uma thread nossa. Níveis mais altos são mais rápidos e podem mostrar triângulos quebrados em alguns PCs: reduza se isso acontecer.
Card steps ||| Etapas na placa
Steps that waited for the card on the CPU are done on the card in order. Higher stages are faster: Lower it if the picture breaks. ||| Etapas que esperavam pela placa na CPU são feitas na placa, em ordem. Níveis mais altos são mais rápidos: reduza se a imagem quebrar.
Constants after placed copies ||| Constantes após cópias posicionadas
On: A fill that reads what a copy just wrote takes it from the card, not after a wait. Faster on some pcs. ||| Sim: um preenchimento que lê o que uma cópia acabou de escrever o pega da placa, sem esperar. Mais rápido em alguns PCs.
Narrow GPU barriers ||| Barreiras de GPU estreitas
On: The waits between GPU work cover only what is used, not everything. Can be faster. A test: Off if the picture breaks. ||| Sim: as esperas entre trabalhos da GPU cobrem só o que é usado, e não tudo. Pode ser mais rápido. É um teste: desative se a imagem quebrar.
Indirect batch ||| Lote indireto
Draws the game has the card work out are sent in batches. Higher stages batch more: Faster. Lower it if parts of the picture go missing. ||| Os desenhos que o jogo manda a placa calcular são enviados em lotes. Níveis mais altos agrupam mais: mais rápido. Reduza se partes da imagem sumirem.
Card compares from (KB) ||| Comparação na placa a partir de (KB)
The smallest game buffer checked for changes on the card in place of the CPU. 64 checks more of them there: Less CPU time, more card memory. ||| O menor buffer do jogo cujas mudanças são verificadas na placa em vez da CPU. 64 verifica mais deles lá: menos tempo de CPU, mais memória da placa.
Constants heap in place ||| Heap de constantes no lugar
On: The small graphics heap of the game lives in card memory in place, not as copies. A test: Off if the picture breaks. ||| Sim: o pequeno heap gráfico do jogo fica na memória da placa, no lugar, e não como cópias. É um teste: desative se a imagem quebrar.
Thin lists ||| Listas finas
Video memory limit ||| Limite de memória de vídeo
Caps the video memory the game uses, leaving room for other programs. A number in MB, at least 2048. Empty: Windows' budget. ||| Limita a memória de vídeo que o jogo usa, deixando espaço para outros programas. Um número em MB, no mínimo 2048. Vazio: o limite do Windows.
Clear shader cache ||| Limpar cache de shaders
On: Deletes the translated shaders at start, so they are built again. Use after an update breaks the picture. ||| Sim: exclui os shaders traduzidos ao iniciar, para que sejam criados de novo. Use se uma atualização quebrar a imagem.
Preload shaders ||| Pré-carregar shaders
On: Builds all shaders before the game starts. Fewer stutters later, but a long first wait. ||| Sim: cria todos os shaders antes de o jogo iniciar. Menos travadas depois, mas uma espera inicial longa.
On: The drawing calls of the game are recorded on our threads. Usually faster. Frame generation needs it, or async submit. ||| Sim: as chamadas de desenho do jogo são gravadas nas nossas threads. Costuma ser mais rápido. A geração de quadros precisa disso ou do envio assíncrono.
Join parts ||| Juntar partes
How many parts of the game work are sent to the card as one. 8 sends fewer, bigger pieces: Less CPU time. ||| Quantas partes do trabalho do jogo são enviadas à placa como uma só. 8 envia menos pedaços, porém maiores: menos tempo de CPU.
Async submit (frame gen without thin) ||| Envio assíncrono (geração de quadros sem listas finas)
On: Work for the card is sent from a thread of ours, in order. Lets frame generation run with thin lists off. ||| Sim: o trabalho para a placa é enviado de uma thread nossa, em ordem. Permite que a geração de quadros funcione com as listas finas desativadas.
Controls and display ||| Controles e tela
Frame generation ||| Geração de quadros
Performance (advanced) ||| Desempenho (avançado)
Picture ||| Imagem
Hardware ray tracing ||| Ray tracing por hardware
The rays of the game on the ray tracing cores of the card. A trial: in place of Ray tracing above, not with it. The ray tracing shaders are translated again. ||| Os raios do jogo nos núcleos de ray tracing da placa. Um experimento: no lugar do Ray tracing acima, não junto com ele. Os shaders de ray tracing são traduzidos de novo.
More options ||| Mais opções
Delete darner.exe in folder ||| Excluir darner.exe da pasta
Deletes the darner.exe in the folder you chose. ||| Exclui o darner.exe da pasta que você escolheu.
Stop the game before deleting darner.exe. ||| Pare o jogo antes de excluir o darner.exe.
There is no darner.exe to delete yet. Install the runner first. ||| Ainda não há darner.exe para excluir. Instale o runner primeiro.
Could not delete darner.exe: {0} ||| Não foi possível excluir o darner.exe: {0}
1. Custom Runner 1 ||| 1. Runner personalizado 1
2. Custom Runner 2 ||| 2. Runner personalizado 2
3. Custom Runner 3 ||| 3. Runner personalizado 3
1. Get FoxHound ||| 1. Obter o FoxHound
1080p to 1440p ||| 1080p a 1440p
1113x626 (Balanced) ||| 1113x626 (Equilibrado)
1280x720 (Quality) ||| 1280x720 (Qualidade)
2. Game Settings ||| 2. Configurações do jogo
3. Settings ||| 3. Configurações
30 (the game) ||| 30 (o jogo)
640x360 (Ultra Performance, fastest) ||| 640x360 (Ultra desempenho, o mais rápido)
6x (most) ||| 6x (máximo)
960x540 (Performance) ||| 960x540 (Desempenho)
Auto ||| Automático
Auto (by mode) ||| Automático (conforme o modo)
Balanced ||| Equilibrado
DARK AREAS (number, e.g. 0.8) ||| ÁREAS ESCURAS (número, ex.: 0.8)
DISPLAY ||| TELA
DLAA (native) ||| DLAA (nativo)
Default ||| Padrão
Downloads foxhound-windows-x64.zip from the latest release and unpacks it. ||| Baixa o foxhound-windows-x64.zip da versão mais recente e o descompacta.
FRAME RATE ||| TAXA DE QUADROS
FSR 3 (older cards) ||| FSR 3 (placas antigas)
Full (default) ||| Completa (padrão)
GAME EXE (game_scarlett_master.exe) ||| EXECUTÁVEL DO JOGO (game_scarlett_master.exe)
Half ||| Metade
High ||| Alta
Install ||| Instalar
LOG (e.g. warn) ||| LOG (ex.: warn)
Launch Game ||| Iniciar jogo
Low ||| Baixa
Medium ||| Média
Needs a restart. Loading screens and menu art stay at full resolution on every setting. ||| Requer reinicialização. As telas de carregamento e a arte dos menus ficam em resolução total em qualquer opção.
None ||| Nenhum
Off ||| Desativado
Open FoxHound ||| Abrir FoxHound
PROCESS PRIORITY ||| PRIORIDADE DO PROCESSO
PROFILE ||| PERFIL
Quality ||| Qualidade
RESOLUTION ||| RESOLUÇÃO
Releases page ||| Página de versões
Runs standalone. Install downloads the FoxHound zip and unpacks it; Open FoxHound starts Foxhound.exe, which has its own settings window (press F1 in the game for its settings). ||| Funciona sozinho. Instalar baixa o zip do FoxHound e o descompacta; Abrir FoxHound inicia o Foxhound.exe, que tem a própria janela de configurações (pressione F1 no jogo para as configurações dele).
STREAMLINE FOLDER (for DLSS; bin\x64 of NVIDIA's Streamline SDK) ||| PASTA DO STREAMLINE (para DLSS; bin\x64 do SDK Streamline da NVIDIA)
Series S (faster) ||| Series S (mais rápido)
Starts Foxhound.exe. Its settings (resolution, DLSS, folders ...) are in its own window. ||| Inicia o Foxhound.exe. As configurações dele (resolução, DLSS, pastas...) ficam na própria janela.
TEXTURE LOADING ||| CARREGAMENTO DE TEXTURAS
TEXTURE QUALITY (lower uses less video memory) ||| QUALIDADE DAS TEXTURAS (mais baixa usa menos memória de vídeo)
Ultra Performance ||| Ultra desempenho
VRAM LIMIT (GB, or auto) ||| LIMITE DE VRAM (GB, ou automático)
WATER (value from launcher.ini) ||| ÁGUA (valor do launcher.ini)
Written as it is. Use the value your launcher.ini already has. ||| Gravado como está. Use o valor que o seu launcher.ini já tem.
Americas Launcher crashed ||| O Americas Launcher travou
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. ||| Ative "Mouse e teclado" e salve. No jogo, pressione F1 > Key bindings (mouse and keyboard) para alterar as teclas.
Could not save: ||| Não foi possível salvar:
Downloading FoxHound... ||| Baixando o FoxHound...
Game exe (game_scarlett_master.exe) ||| Executável do jogo (game_scarlett_master.exe)
Run Foxhound.exe once first: the settings file is created then. ||| Execute o Foxhound.exe uma vez primeiro: o arquivo de configurações é criado nesse momento.
Saved. FoxHound uses them the next time it starts. ||| Salvo. O FoxHound as usará na próxima vez que iniciar.
Streamline folder (bin\x64) ||| Pasta do Streamline (bin\x64)
Unpacking... ||| Descompactando...
The mods folder could not be created: ||| Não foi possível criar a pasta de mods:
Could not check: ||| Não foi possível verificar:
Custom Runner ||| Runner personalizado
Auto Update failed: ||| Falha na atualização automática:
Could not check for updates: ||| Não foi possível verificar atualizações:
Failed to load: ||| Falha ao carregar:
Install failed: ||| Falha na instalação:
Loaded from ||| Carregado de
Update failed: ||| Falha na atualização:
Custom Runner 1 ||| Runner personalizado 1
Custom Runner 2 ||| Runner personalizado 2
Custom Runner 3 ||| Runner personalizado 3
Prebuilt: Install last or Install old downloads leila.exe. Nothing is built. ||| Arquivo pronto: «Instalar a última» ou «Instalar uma antiga» baixa o leila.exe. Nada é compilado.
Could not load the FoxHound releases: {0} ||| Não foi possível carregar as versões do FoxHound: {0}
(experimental) ||| (experimental)
(installed) ||| (instalada)
No releases with a foxhound zip were found. ||| Nenhuma versão com o zip do foxhound foi encontrada.
Choose a FoxHound release to download: ||| Escolha uma versão do FoxHound para baixar:
Install last downloads the newest stable FoxHound. Install old lets you pick any release, experimental ones included. ||| «Instalar a última» baixa o FoxHound estável mais recente. «Instalar uma antiga» permite escolher qualquer versão, inclusive as experimentais.
Downloads the newest stable foxhound-windows-x64.zip. Experimental releases are not used. ||| Baixa o foxhound-windows-x64.zip estável mais recente. Versões experimentais não são usadas.
Pick any FoxHound release, including experimental ones. ||| Escolha qualquer versão do FoxHound, inclusive as experimentais.
Darner Save ||| Salvamentos do Darner
VIctory Based Runners Save ||| Salvamentos dos runners baseados em VIctory
Darner Mods ||| Mods do Darner
VIctory Based Runners Mods ||| Mods dos runners baseados em VIctory
Works with the Victory based runners. ||| Funciona com os runners baseados em Victory.
No save folder yet. Run a Victory-based runner once; the folder is created automatically. ||| Ainda não há pasta de salvamentos. Execute um runner baseado em Victory uma vez; a pasta é criada automaticamente.
Found automatically: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Encontrada automaticamente: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. O title ID é diferente em cada computador, por isso o launcher o procura para você. A pasta não pode ser alterada aqui.
%LOCALAPPDATA%\victory\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\victory\mods. O launcher a cria se estiver faltando. A pasta não pode ser alterada aqui.
# a problem in the question before a start: its title and what it says, each translated on its own
• {0}: {1} ||| • {0}: {1}
# Proton manager, Intel preset, notifications, and the slower-build warning
Manage Proton ||| Gerenciar Proton
Download a GE-Proton release, or delete one that is on this PC. ||| Baixa uma versão do GE-Proton ou exclui uma que está neste PC.
INTEL GRAPHICS ||| GRÁFICOS INTEL
Intel preset: Mesa's shader cache gets its own folder and 10 GB instead of 1 GB, and on a PC with a second graphics card the game runs on the Intel one. ||| Predefinição Intel: o cache de shaders do Mesa ganha a própria pasta e 10 GB em vez de 1 GB, e em um PC com uma segunda placa de vídeo o jogo roda na da Intel.
No Intel graphics card was found on this PC: turned on, only the shader cache settings are set, and other drivers ignore them. ||| Nenhuma placa de vídeo Intel foi encontrada neste PC: ativado, só as configurações do cache de shaders são aplicadas, e os outros drivers as ignoram.
This PC has an Intel graphics card and another one: turned on, the game runs on the Intel one. ||| Este PC tem uma placa de vídeo Intel e mais uma: ativado, o jogo roda na da Intel.
This PC has an Intel graphics card: turned on, its shader cache gets more room. ||| Este PC tem uma placa de vídeo Intel: ativado, o cache de shaders dela ganha mais espaço.
NOTIFICATIONS ||| NOTIFICAÇÕES
Tell me when a port I follow on the Port Status page reaches another stage. ||| Avisar quando um port que eu sigo na página Status do port chegar a outra etapa.
Tell me when an installed runner has new commits. ||| Avisar quando um runner instalado tiver commits novos.
notify-send is not installed, so no notification can be shown. Install it with your package manager, e.g. sudo dnf install libnotify ||| O notify-send não está instalado, então nenhuma notificação pode ser mostrada. Instale-o com seu gerenciador de pacotes, p. ex. sudo dnf install libnotify
The launcher looks every 30 minutes while it is open. Follow a port with the Follow button on its card on the Port Status page. ||| O launcher verifica a cada 30 minutos enquanto está aberto. Siga um port com o botão Seguir no cartão dele na página Status do port.
★ Following ||| ★ Seguindo
☆ Follow ||| ☆ Seguir
Follow this build: a desktop notification says so when it reaches another stage. ||| Seguir este build: uma notificação da área de trabalho avisa quando ele chega a outra etapa.
Loading the GE-Proton releases... ||| Carregando as versões do GE-Proton...
ON THIS PC ||| NESTE PC
No Proton build was found. ||| Nenhum build do Proton foi encontrado.
GE-PROTON RELEASES ||| VERSÕES DO GE-PROTON
Installed ||| Instalado
In use · {0} ||| Em uso · {0}
{0} is installed. Choose it in the Proton list. ||| {0} está instalado. Escolha-o na lista de Proton.
Could not install {0}: {1} ||| Não foi possível instalar {0}: {1}
Delete {0} from this PC? ||| Excluir {0} deste PC?
{0} was deleted. ||| {0} foi excluído.
Could not delete {0}: {1} ||| Não foi possível excluir {0}: {1}
A download goes to {0}, where Steam and umu-run keep theirs. ||| Um download vai para {0}, onde o Steam e o umu-run guardam os deles.
Could not load the GE-Proton releases: {0} ||| Não foi possível carregar as versões do GE-Proton: {0}
Downloading {0}: {n1}% ||| Baixando {0}: {1}%
Downloading {0}... ||| Baixando {0}...
Checking {0}... ||| Verificando {0}...
Unpacking {0}... ||| Descompactando {0}...
{0} runs slower than {1}: {2}. ||| {0} roda mais devagar que {1}: {2}.
average {0} fps, was {1} (-{n2}%); 1% low {3} fps, was {4} (-{n5}%) ||| média {0} fps, antes {1} (-{2}%); 1% mais baixo {3} fps, antes {4} (-{5}%)
average {0} fps, was {1} (-{n2}%) ||| média {0} fps, antes {1} (-{2}%)
1% low {0} fps, was {1} (-{n2}%) ||| 1% mais baixo {0} fps, antes {1} (-{2}%)
Measured by MangoHud over the sessions of each build. Other Game Settings or another place in the game change the frame rate too. ||| Medido pelo MangoHud nas sessões de cada build. Outras configurações do jogo ou outro lugar do jogo também mudam a taxa de quadros.
Go back to {0} ||| Voltar para {0}
Puts the build that ran faster in the game folder as darner.exe. The slower build stays kept. ||| Coloca o build que rodava mais rápido na pasta do jogo como darner.exe. O build mais lento continua guardado.
Its Proton "{0}" is no longer on this PC. Install it in Settings > Linux > Manage Proton, or press Update on the profile. ||| O Proton "{0}" dele não está mais neste PC. Instale-o em Configurações > Linux > Gerenciar Proton, ou pressione Atualizar no perfil.
# NVIDIA switches, the frame rate limit and the driver check
NVIDIA GRAPHICS ||| GRÁFICOS NVIDIA
Run on the NVIDIA card: on a PC with a second graphics card, the game and the shader preload run on the NVIDIA one. ||| Rodar na placa NVIDIA: em um PC com uma segunda placa de vídeo, o jogo e o pré-carregamento de shaders rodam na da NVIDIA.
Smooth Motion: the driver adds a frame between every two frames of the game, for a smoother picture. RTX 40 series and newer. ||| Smooth Motion: o driver adiciona um quadro entre cada dois quadros do jogo, para uma imagem mais suave. Série RTX 40 e mais novas.
NVIDIA's driver does this itself (NVPRESENT_ENABLE_SMOOTH_MOTION). It can clash with an overlay such as MangoHud: turn one of them off if the picture breaks. ||| O próprio driver da NVIDIA faz isso (NVPRESENT_ENABLE_SMOOTH_MOTION). Pode entrar em conflito com uma sobreposição como o MangoHud: desative um dos dois se a imagem quebrar.
The Intel preset is on and shows the game the Intel card only: turn it off to run the game on the NVIDIA card. ||| A predefinição Intel está ativada e mostra ao jogo apenas a placa Intel: desative-a para rodar o jogo na placa NVIDIA.
This PC has an NVIDIA graphics card and another one: with the first switch on, the game runs on the NVIDIA one. ||| Este PC tem uma placa de vídeo NVIDIA e mais uma: com o primeiro interruptor ativado, o jogo roda na da NVIDIA.
The NVIDIA card is the only graphics card of this PC: the game runs on it already, so the first switch changes nothing. ||| A placa NVIDIA é a única placa de vídeo deste PC: o jogo já roda nela, então o primeiro interruptor não muda nada.
Frame rate limit: the game draws at most this many frames a second, which keeps frame times even: ||| Limite de quadros: o jogo desenha no máximo esta quantidade de quadros por segundo, o que mantém os tempos de quadro estáveis:
A number from 10 to 1000. A limit a little under what the graphics card reaches gives the steadiest picture. ||| Um número de 10 a 1000. Um limite um pouco abaixo do que a placa de vídeo alcança dá a imagem mais estável.
NVIDIA driver ||| Driver NVIDIA
The driver was updated but its old kernel part is still loaded: the game finds no graphics card until the PC is restarted. ||| O driver foi atualizado, mas a parte antiga dele no kernel ainda está carregada: o jogo não encontra nenhuma placa de vídeo até o PC ser reiniciado.
{0}, driver {1}. Drivers older than {2} can show frames out of order on Wayland: update the driver. ||| {0}, driver {1}. Drivers anteriores ao {2} podem mostrar os quadros fora de ordem no Wayland: atualize o driver.
{0}, driver {1}. ||| {0}, driver {1}.
# NVIDIA and Performance cards, and the programs that hold the graphics memory
Switches for NVIDIA graphics cards. All are off until you turn them on, and each applies at the next start of the game. ||| Interruptores para placas de vídeo NVIDIA. Todos ficam desativados até você ativá-los, e cada um vale a partir do próximo início do jogo.
Optional ways to a steadier picture, for any graphics card. All are off until you turn them on, and each applies at the next start of the game. ||| Formas opcionais de obter uma imagem mais estável, para qualquer placa de vídeo. Todas ficam desativadas até você ativá-las, e cada uma vale a partir do próximo início do jogo.
Newest DLSS: a runner that uses DLSS gets its newest version in place of the one it came with. A sharper picture; it can cost a little speed on older cards. ||| DLSS mais recente: um runner que usa DLSS recebe a versão mais nova no lugar da que veio com ele. Uma imagem mais nítida; pode custar um pouco de velocidade em placas mais antigas.
Variable refresh off: G-Sync is not used for the game. For X11 desktops: on Wayland the desktop decides. ||| Taxa variável desativada: o G-Sync não é usado para o jogo. Para áreas de trabalho X11: no Wayland quem decide é a área de trabalho.
Performance cores only: on a processor with fast and slow cores, the game runs on the fast ones only, which can stop stutter. ||| Somente núcleos de desempenho: em um processador com núcleos rápidos e lentos, o jogo roda só nos rápidos, o que pode acabar com travadinhas.
Low input delay: at most one finished frame waits to be shown, so the game answers sooner. It can cost a little speed. ||| Baixo atraso de entrada: no máximo um quadro pronto espera para ser mostrado, então o jogo responde mais rápido. Pode custar um pouco de velocidade.
Wine's Wayland driver: the game draws straight to a Wayland desktop, without XWayland. Experimental; not used inside gamescope. ||| Driver Wayland do Wine: o jogo desenha direto em uma área de trabalho Wayland, sem XWayland. Experimental; não é usado dentro do gamescope.
This processor has fast and slow cores: with Performance cores only on, the game runs on cores {0}. ||| Este processador tem núcleos rápidos e lentos: com "Somente núcleos de desempenho" ativado, o jogo roda nos núcleos {0}.
This processor has one kind of core: Performance cores only changes nothing here. ||| Este processador tem um só tipo de núcleo: "Somente núcleos de desempenho" não muda nada aqui.
No NVIDIA graphics card was found on this PC: the switches of this card do nothing here. ||| Nenhuma placa de vídeo NVIDIA foi encontrada neste PC: os interruptores deste cartão não fazem nada aqui.
{0} of {1} GB already in use by other programs. Close programs that use the graphics card (browsers, video, other games) for a smoother game. The most is held by: {2}. ||| {0} de {1} GB já em uso por outros programas. Feche os programas que usam a placa de vídeo (navegadores, vídeo, outros jogos) para um jogo mais fluido. Os que mais ocupam: {2}.
# lsfg-vk frame generation
Frame generation (lsfg-vk): shows this many frames for every frame the game draws, on any graphics card. Needs lsfg-vk and Lossless Scaling from Steam: ||| Geração de quadros (lsfg-vk): mostra esta quantidade de quadros para cada quadro que o jogo desenha, em qualquer placa de vídeo. Precisa do lsfg-vk e do Lossless Scaling da Steam:
2, 3 or 4. With 2, one frame is added between every two of the game. ||| 2, 3 ou 4. Com 2, um quadro é adicionado entre cada dois do jogo.
Lighter frame generation: a faster model with a slightly worse picture, for a graphics card that is already busy. ||| Geração de quadros mais leve: um modelo mais rápido com uma imagem um pouco pior, para uma placa de vídeo que já está ocupada.
lsfg-vk is installed. It turns vertical sync on for the game, and an overlay such as MangoHud may show the wrong frame rate with it. ||| O lsfg-vk está instalado. Ele ativa a sincronização vertical para o jogo, e uma sobreposição como o MangoHud pode mostrar a taxa de quadros errada com ele.
lsfg-vk is not installed on this PC, so this switch does nothing yet. Get it from lsfg-vk.dev, and Lossless Scaling from Steam. ||| O lsfg-vk não está instalado neste PC, então este interruptor ainda não faz nada. Obtenha-o em lsfg-vk.dev, e o Lossless Scaling na Steam.
# the lsfg-vk install button
Install lsfg-vk ||| Instalar lsfg-vk
Remove lsfg-vk ||| Remover lsfg-vk
Lossless Scaling on Steam ||| Lossless Scaling na Steam
Downloads the newest lsfg-vk release from builds.lsfg-vk.dev and unpacks it into ~/.local. Nothing needs sudo. ||| Baixa a versão mais recente do lsfg-vk de builds.lsfg-vk.dev e a descompacta em ~/.local. Não precisa de sudo.
Opens the Steam page of Lossless Scaling, which lsfg-vk takes its frame generation from. ||| Abre a página da Steam do Lossless Scaling, de onde o lsfg-vk tira a geração de quadros.
Remove the lsfg-vk files the launcher unpacked into ~/.local? ||| Remover os arquivos do lsfg-vk que o launcher descompactou em ~/.local?
Download lsfg-vk from builds.lsfg-vk.dev and unpack it into ~/.local? ||| Baixar o lsfg-vk de builds.lsfg-vk.dev e descompactá-lo em ~/.local?
Its Vulkan layer is then loaded by every Vulkan program of yours, and stays idle until it is told to work. Nothing needs sudo, and the same button takes it away again. ||| A camada Vulkan dele passa a ser carregada por todos os seus programas Vulkan, e fica parada até receber a ordem de trabalhar. Não precisa de sudo, e o mesmo botão o remove de novo.
Looking for the newest lsfg-vk release... ||| Procurando a versão mais recente do lsfg-vk...
Could not install lsfg-vk: {0} ||| Não foi possível instalar o lsfg-vk: {0}
Could not remove lsfg-vk: {0} ||| Não foi possível remover o lsfg-vk: {0}
lsfg-vk is installed, but Lossless Scaling was not found in a Steam library. Frame generation is left out of the start until it is installed from Steam. ||| O lsfg-vk está instalado, mas o Lossless Scaling não foi encontrado em nenhuma biblioteca da Steam. A geração de quadros fica fora do início até ele ser instalado pela Steam.
# ---- CNF page, its community fix and game settings (from upstream)
GitHub ||| GitHub
Running... ||| Em execução...
1.5. Get Community Fix ||| 1.5. Obter o Community Fix
3. Game settings ||| 3. Configurações do jogo
A community patch/fix for larp.exe, but it is not required. When you update the runner normally, you need to apply this patch again. ||| Um patch/fix da comunidade para o larp.exe, mas não é obrigatório. Ao atualizar o runner normalmente, é preciso aplicar este patch de novo.
(Patch applied) ||| (Patch aplicado)
(Not applied, but not required) ||| (Não aplicado, mas não é obrigatório)
Install V ||| Instalar V
Delete Community fix ||| Excluir o Community Fix
Change game folder ||| Alterar pasta do jogo
Pick the game folder. It is also the Game Folder in Settings, and game-dir.txt is rewritten with it. ||| Escolha a pasta do jogo. Ela também é a Game Folder nas Configurações, e o game-dir.txt é reescrito com ela.
Choose the game folder ||| Escolha a pasta do jogo
Choose a fix release (newest first): ||| Escolha uma versão do fix (mais recentes primeiro):
Choose a CNF release to download: ||| Escolha uma versão do CNF para baixar:
Download the normal runner first: 1. Get the runner. ||| Baixe primeiro o runner normal: 1. Obter o runner.
Not applied yet. Click Install V. ||| Ainda não aplicado. Clique em Instalar V.
Puts back the normal larp.exe (larp-original.exe). Works only while the fix is applied. ||| Restaura o larp.exe normal (larp-original.exe). Funciona só enquanto o fix estiver aplicado.
Pipeline / shared cache for CNF ||| Pipeline / cache compartilhado do CNF
Mods for CNF may not work yet. This has not been tested. ||| Os mods do CNF podem não funcionar ainda. Isso não foi testado.
%LOCALAPPDATA%\CNF-Larp\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\CNF-Larp\mods. O launcher o cria se estiver faltando. A pasta não pode ser alterada aqui.
Found automatically: %LOCALAPPDATA%\CNF-Larp\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Encontrado automaticamente: %LOCALAPPDATA%\CNF-Larp\data\<TITLE_ID>\saves. O ID do título é diferente em cada computador, por isso o launcher o procura para você. A pasta não pode ser alterada aqui.
Not found yet. Start CNF once so its data\TITLE_ID\saves folder is created, then press Refresh. ||| Ainda não encontrado. Abra o CNF uma vez para criar a pasta data\TITLE_ID\saves e depois clique em Refresh.
Not found yet. Start CNF once, so its data\TITLE_ID folder is made, then open this page again. ||| Ainda não encontrado. Abra o CNF uma vez para criar a pasta data\TITLE_ID e depois abra esta página de novo.
Play Series S ||| Jogar Series S
Play Series X ||| Jogar Series X
Wait until CNF has finished. ||| Aguarde o CNF terminar.
Set the Game Folder in Settings first. game-dir.txt is written with it. ||| Defina primeiro a Game Folder nas Configurações. O game-dir.txt é escrito com ela.
Install downloads larp.zip, extracts it and writes game-dir.txt with your Game Folder. Play runs series-s.cmd or series-x.cmd. ||| Install baixa o larp.zip, extrai e escreve o game-dir.txt com a sua Game Folder. Play executa series-s.cmd ou series-x.cmd.
Downloads the newest larp.zip. ||| Baixa o larp.zip mais recente.
Could not load the CNF releases: {0} ||| Não foi possível carregar as versões do CNF: {0}
Could not load the fix releases: {0} ||| Não foi possível carregar as versões do fix: {0}
Could not read the CNF release page: {0} ||| Não foi possível ler a página de versões do CNF: {0}
Could not read the fix releases: {0} ||| Não foi possível ler as versões do fix: {0}
Failed to delete the CNF cache: {0} ||| Não foi possível excluir o cache do CNF: {0}
Not written: {0} ||| Não gravado: {0}
Install failed (is the game still running?): {0} ||| Falha na instalação (o jogo ainda está em execução?): {0}
Delete failed (is the game still running?): {0} ||| Falha na exclusão (o jogo ainda está em execução?): {0}
Downloading larp.zip... ||| Baixando larp.zip...
No Windows fix was found in the releases. ||| Nenhum fix para Windows foi encontrado nas versões.
No releases with a larp.zip were found. ||| Nenhuma versão com larp.zip foi encontrada.
Pick any release. ||| Escolha qualquer versão.
CNF Mods Folder ||| Pasta de mods do CNF
CNF Save folder ||| Pasta de saves do CNF
The options of the game's F10 menu. Each change is written to settings.ini. ||| As opções do menu F10 do jogo. Cada alteração é gravada em settings.ini.
F9 shows the performance panel (frame rate and time, memory); F10 the settings menu: the upscaler (DLSS or FSR) with its mode and sharpening, frame generation (by DLSS or FSR) and Reflex, kept for the next launch. ||| F9 mostra o painel de desempenho (taxa de quadros e tempo, memória); F10 o menu de configurações: o upscaler (DLSS ou FSR) com seu modo e nitidez, a geração de quadros (por DLSS ou FSR) e o Reflex, mantidos para a próxima inicialização.
Install from a zip file ||| Instalar a partir de um arquivo zip
Original CNF ||| CNF original
original CNF build ||| build original do CNF
Larpcity (Community) ||| Larpcity (Community)
Community CNF-Larp ||| CNF-Larp da comunidade
Check manually added CNF ||| Verificar CNF adicionado manualmente
Move CNF folder ||| Mover pasta do CNF
Set default folder ||| Definir pasta padrão
Pick a CNF-Larp folder you put in place yourself. Updates, the shared cache and the saves then use that folder. ||| Escolha uma pasta CNF-Larp que você colocou no lugar. Atualizações, o cache compartilhado e os saves passarão a usar essa pasta.
Move the whole CNF-Larp folder to another place. Updates, the shared cache and the saves then use the new place. ||| Mova toda a pasta CNF-Larp para outro lugar. Atualizações, o cache compartilhado e os saves passarão a usar o novo lugar.
Use the standard CNF-Larp folder in your AppData again. Files are not moved. ||| Voltar a usar a pasta padrão do CNF-Larp no AppData. Os arquivos não são movidos.
Original CNF save folder ||| Pasta de saves do CNF original
Larpcity (Community) save folder ||| Pasta de saves do CNF-Larp da comunidade
Original CNF Mods Folder ||| Pasta de mods do Original CNF
Larpcity (Community) Mods Folder ||| Pasta de mods do Larpcity (Community)
Could not connect to git.gtahub.st. The site may be blocked on your network or temporarily unavailable. Check your internet connection (or try a different network), then try again. ||| Não foi possível conectar a git.gtahub.st. O site pode estar bloqueado na sua rede ou indisponível no momento. Verifique sua conexão com a internet (ou tente outra rede) e tente novamente.
This folder does not look like CNF-Larp. Pick the folder that contains bin\larp.exe, series-s.cmd or series-x.cmd. ||| Esta pasta não parece ser CNF-Larp. Escolha a pasta que contém bin\larp.exe, series-s.cmd ou series-x.cmd.
CNF is not installed here, so there is nothing to move. ||| O CNF não está instalado aqui, então não há nada para mover.
The CNF-Larp folder will be moved to a new place. Moving it can break system settings that point to the old folder, for example shortcuts or links. Continue carefully? ||| A pasta CNF-Larp será movida para outro lugar. Isso pode quebrar configurações do sistema que apontam para a pasta antiga, como atalhos ou links. Continuar com cuidado?
Pick a place outside the CNF-Larp folder. ||| Escolha um lugar fora da pasta CNF-Larp.
A folder named CNF-Larp already exists in {0}. Pick another place. ||| Já existe uma pasta CNF-Larp em {0}. Escolha outro lugar.
Preparing the move... ||| Preparando a movimentação...
Moving CNF-Larp: {0}% ({1} of {2}) ||| Movendo CNF-Larp: {0}% ({1} de {2})
Could not move CNF-Larp: {0} ||| Não foi possível mover o CNF-Larp: {0}
CNF-Larp was moved to: {0} ||| O CNF-Larp foi movido para: {0}
Choose the CNF-Larp folder ||| Escolha a pasta CNF-Larp
Choose where to move CNF-Larp ||| Escolha para onde mover o CNF-Larp
Pick a runner. Its install, Play, game settings and log show under the cards. ||| Escolha um runner. A instalação, Jogar, as configurações do jogo e o registro aparecem abaixo dos cartões.
Downloads the newest release. ||| Baixa a versão mais recente.
Pick a zip of the runner that is on this PC already. ||| Escolha um zip do runner que já está neste PC.
Found automatically: %LOCALAPPDATA%\CNF-Larp-Community\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Encontrada automaticamente: %LOCALAPPDATA%\CNF-Larp-Community\data\<TITLE_ID>\saves. O ID do título é diferente em cada computador, então o launcher o procura para você. A pasta não pode ser alterada aqui.
%LOCALAPPDATA%\CNF-Larp-Community\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\CNF-Larp-Community\mods. O launcher a cria se estiver faltando. A pasta não pode ser alterada aqui.
Folder: ||| Pasta:
Install downloads a FULL build from github.com/larpcity/larp, extracts it and writes game-dir.txt with your Game Folder. Play runs series-s.cmd or series-x.cmd. ||| Instalar baixa uma versão FULL de github.com/larpcity/larp, extrai e grava game-dir.txt com a sua pasta do jogo. Jogar executa series-s.cmd ou series-x.cmd.
Could not connect to github.com. Check your internet connection, then try again. ||| Não foi possível conectar ao github.com. Verifique sua conexão com a internet e tente novamente.
The download of the original CNF cannot be reached. Larpcity (Community) is the same runner, kept up by the community on GitHub. ||| O download do CNF original não pode ser acessado. Larpcity (Community) é o mesmo runner, mantido pela comunidade no GitHub.
Install Larpcity (Community) instead? ||| Instalar o Larpcity (Community) em vez disso?
Installed (manual install). ||| Instalado (instalação manual).
New commits: ||| Novos commits:
Update available: {0} ||| Atualização disponível: {0}
Tell me when an installed runner has new commits or a new release. Runners with an update get an Update badge in the sidebar either way. ||| Avise-me quando um runner instalado tiver novos commits ou uma nova versão. Runners com atualização recebem um selo Atualizar na barra lateral de qualquer forma.
# ---- ported from upstream v2.5.0: Auto Save, Export/Import, MFG Unlocker, Pre-launch tips, Discord RPC
Discord RPC: OFF ||| Discord RPC: NÃO
Discord RPC: ON ||| Discord RPC: SIM
Show Pre-launch Tips: ON ||| Mostrar dicas antes de jogar: SIM
Show Pre-launch Tips: OFF ||| Mostrar dicas antes de jogar: NÃO
Don't show this again ||| Não mostrar novamente
Darner Mods Folder ||| Pasta de mods do Darner
VIctory Based Runners Mods Folder ||| Pasta de mods dos runners baseados em VIctory
Not installed for any runner. ||| Não instalado para nenhum runner.
Auto Save ||| Salvamento automático
Re-Save ||| Restaurar salvamento
Darner Save folder ||| Pasta de salvamentos do Darner
VIctory Based Runners Save folder ||| Pasta de salvamentos dos runners baseados em VIctory
Choose at least one runner. ||| Escolha pelo menos um runner.
This backup stays the same from now on, however often you install. To bring your current save back, press Re-Save. ||| Este backup permanece o mesmo daqui em diante, não importa quantas vezes você instale. Para trazer seu save atual de volta, pressione Re-Save.
VIctory Based Runners ||| Runners baseados em VIctory
Installed for: {0} ||| Instalado para: {0}
Latest version: {0} ||| Última versão: {0}
Up to date ({0}). ||| Atualizado ({0}).
Only Install "Update" if you have a full build! ||| Instale "Update" somente se você tiver uma versão completa!
Export/Import Save ||| Exportar/Importar save
Export Save ||| Exportar save
Import Save ||| Importar save
Choose the runner whose save you want to export. ||| Escolha o runner cujo save você quer exportar.
No installed runner has a saves folder yet. ||| Nenhum runner instalado tem uma pasta de saves ainda.
Exported {0}. ||| {0} exportado.
Do not select a sub-folder or a parent folder of the saves folder. You must select the saves folder itself. ||| Não selecione uma subpasta nem uma pasta superior da pasta de saves. Você deve selecionar a própria pasta de saves.
Name this save ||| Nomear este save
Give the save a name: ||| Dê um nome ao save:
A save with this name already exists. ||| Já existe um save com este nome.
Imported {0}. ||| {0} importado.
Export failed: {0} ||| Falha na exportação: {0}
Import failed: {0} ||| Falha na importação: {0}
The folder must be named "saves". Choose the saves folder itself. ||| A pasta deve se chamar "saves". Escolha a própria pasta de saves.
The name contains characters that are not allowed in a file name. ||| O nome contém caracteres não permitidos em nomes de arquivo.
Choose folder ||| Escolher pasta
MFG Unlocker for Nvidia ||| MFG Unlocker para Nvidia
Unlocks Multi Frame Generation for Nvidia cards. It does NOT work on AMD cards! ||| Desbloqueia o Multi Frame Generation para placas Nvidia. NÃO funciona em placas AMD!
Install MFG Unlocker into: ||| Instalar MFG Unlocker em:
Could not read the MFG Unlocker release page: {0} ||| Não foi possível ler a página de versões do MFG Unlocker: {0}
The newest release has no MFGUnlocker zip. ||| A versão mais recente não tem o zip do MFGUnlocker.
Could not read the MFG Unlocker releases: {0} ||| Não foi possível ler as versões do MFG Unlocker: {0}
No MFG Unlocker release with a zip was found. ||| Nenhuma versão do MFG Unlocker com zip foi encontrada.
Choose an MFG Unlocker version to download: ||| Escolha uma versão do MFG Unlocker para baixar:
Install an older MFG Unlocker ||| Instalar uma versão anterior do MFG Unlocker
Delete winmm.dll from: {0}? Other mods are not touched. ||| Excluir winmm.dll de: {0}? Outros mods não são alterados.
Could not install MFG Unlocker: {0} ||| Não foi possível instalar o MFG Unlocker: {0}
(newest) ||| (mais recente)
Which runner's saves do you want to bring back? ||| Os saves de qual runner você quer restaurar?
There is no saves.old backup to bring back yet. A backup is made the first time you press Install. ||| Ainda não há backup saves.old para restaurar. O backup é feito na primeira vez que você clica em Install.
Choose a save in the list first. ||| Escolha primeiro um save na lista.
Loading saves... ||| Carregando saves...
No saves in the list yet. ||| Ainda não há saves na lista.
Install save ||| Instalar save
Could not delete everything: {0} ||| Não foi possível excluir tudo: {0}
""";
}
