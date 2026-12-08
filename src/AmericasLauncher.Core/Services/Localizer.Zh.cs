// SPDX-License-Identifier: GPL-3.0-only
namespace AmericasLauncher.Services;

// English text ||| Simplified Chinese text. {0}, {1}: any text; {n0}: a number. Lines starting with # are comments.
public static partial class Localizer
{
    private const string ZhData = """
# ---- helper profile, logs, sessions page
Shader cache of Wine's helper programs ||| Wine 辅助程序的着色器缓存
The driver's shader cache is off for explorer.exe and xalia.exe, so the game keeps its cache file. ||| 驱动的着色器缓存已对 explorer.exe 和 xalia.exe 关闭，因此游戏能保住自己的缓存文件。
Wine's helper programs (explorer.exe, xalia.exe) each take one of the driver's shader cache files at a start. The game can then get another file than last time and compile its shaders again. A driver profile switches the cache off for those two. ||| Wine 的辅助程序（explorer.exe、xalia.exe）每次启动都会各占用一个驱动的着色器缓存文件。游戏因此可能拿到与上次不同的文件，并重新编译着色器。一个驱动配置可以为这两个程序关闭缓存。
~/.nv/nvidia-application-profiles-rc could not be read, so the launcher leaves it alone. The README says what to add by hand. ||| 无法读取 ~/.nv/nvidia-application-profiles-rc，因此启动器不会改动它。README 说明了需要手动添加的内容。
Add the profile ||| 添加配置
Add a profile to NVIDIA's settings file (~/.nv/nvidia-application-profiles-rc) that switches the shader cache off for Wine's explorer.exe and xalia.exe? ||| 要在 NVIDIA 的设置文件（~/.nv/nvidia-application-profiles-rc）中添加一个配置，为 Wine 的 explorer.exe 和 xalia.exe 关闭着色器缓存吗？
What is in the file stays, and a copy of it as it is now is kept beside it. It applies from the next start of the game. ||| 文件中已有的内容会保留，并在旁边保存一份当前状态的副本。从下次启动游戏起生效。
LOGS ||| 日志
Show every line in the logs, also the ones every start prints that say nothing about the game (Proton looking for SteamVR, game fixes that were skipped). ||| 显示日志中的每一行，包括每次启动都会输出、与游戏无关的那些（Proton 查找 SteamVR、被跳过的游戏修复）。
Every run that was started from this launcher: when, with what, how long, how fast and how it ended. The newest is on top. ||| 从本启动器启动的每一次运行：何时、用什么、多久、多快以及如何结束。最新的在最上面。
No sessions yet. Each run is written down from now on. ||| 还没有会话。从现在起，每次运行都会被记录。
{n0} sessions, {1} played ||| {n0} 个会话，共游玩 {1}
1 session, {0} played ||| 1 个会话，共游玩 {0}
Started ||| 开始时间
Runner ||| Runner
Profile ||| 配置档
Length ||| 时长
How it ended ||| 结束方式
Error code {n0} ||| 错误代码 {n0}
Stopped ||| 已停止
Ended well ||| 正常结束
{0} · with a preload ||| {0} · 含预加载
The newest {n0} are shown. ||| 显示最新的 {n0} 个。
The frame rates are measured by MangoHud: turn it on in Settings > Linux. ||| 帧率由 MangoHud 测量：请在 设置 > Linux 中开启。
Frame rates are measured on Linux only (by MangoHud). ||| 帧率仅在 Linux 上测量（通过 MangoHud）。
# ---- shader cache check
A shader preload is running on the Darner page. Wait for it to finish, or press Stop there, then start the game. ||| Darner 页面正在进行着色器预加载。请等待它完成，或在那里点击“停止”，然后再启动游戏。
A shader preload is running on the Darner page. Wait for it to finish, or press Stop there, then save the profile. ||| Darner 页面正在进行着色器预加载。请等待它完成，或在那里点击“停止”，然后再保存配置档。
Darner is running. Stop it on the Darner page first. ||| Darner 正在运行。请先在 Darner 页面停止它。
NVIDIA shader cache ||| NVIDIA 着色器缓存
{0} GB, far over its limit of 4 GB: the game can then build its shaders anew for minutes at every start. Emptying it costs one slow start. ||| {0} GB，远超 4 GB 的上限：游戏每次启动时可能要花几分钟重新生成着色器。清空后只有一次启动会变慢。
{0} GB of compiled shaders (the limit is 4 GB). ||| {0} GB 已编译的着色器（上限为 4 GB）。
Empty it ||| 清空
Stop the game first: the driver is using its shader cache. ||| 请先停止游戏：驱动正在使用着色器缓存。
Empty the NVIDIA shader cache? ||| 清空 NVIDIA 着色器缓存吗？
The next start of the game is slow once, while the driver fills it again. Nothing else is lost. ||| 下次启动游戏会慢一次，因为驱动要重新填充缓存。不会丢失其他任何东西。
# ---- sessions, profiles, background preload
Darner build ||| Darner 构建
Compare builds ||| 比较构建
Hide the comparison ||| 隐藏比较
How each build ran: its sessions, the time played and, with MangoHud, the frame rate. ||| 每个构建的运行情况：会话、游玩时间，以及启用 MangoHud 时的帧率。
No sessions yet. Each run with Darner is written down from now on. ||| 还没有会话。从现在起，每次用 Darner 运行都会被记录。
Sessions ||| 会话
Played ||| 游玩时间
Average fps ||| 平均帧率
1% low ||| 1% 最低帧
Ended with an error ||| 以错误结束
Last played ||| 上次游玩
under a minute ||| 不到一分钟
{n0} h {n1} min ||| {n0} 小时 {n1} 分钟
{n0} min ||| {n0} 分钟
The frame rates are measured by MangoHud: turn it on in Settings > Linux. Runs shorter than 2 minutes and runs that preloaded are left out of them. The build in use is green. ||| 帧率由 MangoHud 测量：请在 设置 > Linux 中开启。少于 2 分钟的运行和进行了预加载的运行不计入。正在使用的构建显示为绿色。
Frame rates are measured on Linux only (by MangoHud). The build in use is green. ||| 帧率仅在 Linux 上测量（通过 MangoHud）。正在使用的构建显示为绿色。
Preload new builds in the background ||| 在后台预加载新构建
A build you install or add is preloaded right away, without starting the game, so it is ready when you play. Stop ends a preload. ||| 你安装或添加的构建会立即预加载（不启动游戏），这样游玩时就已准备好。“停止”可结束预加载。
Preloading in the background: {0} ({n1} more waiting) ||| 正在后台预加载：{0}（还有 {n1} 个在等待）
Preloading in the background: {0} ||| 正在后台预加载：{0}
Preload ||| 预加载
Waiting ||| 等待中
This build waits for its preload: it starts when nothing else is running. ||| 此构建正在等待预加载：没有其他程序运行时就会开始。
Makes this build's shaders in the background, without starting the game. Takes several minutes; Stop ends it. ||| 在后台生成此构建的着色器，不启动游戏。需要几分钟；“停止”可结束。
Profiles ||| 配置档
A profile keeps a runner with its start tools and, for Darner, the build and its Game Settings. Play puts all of it in place and starts the game. ||| 配置档保存一个 runner 及其启动工具；对于 Darner，还保存构建和游戏设置。“开始游戏”会全部应用并启动游戏。
No profiles yet. Set the launcher up the way you want to play, then save it here. ||| 还没有配置档。按你想要的游玩方式设置好启动器，然后在这里保存。
Save the current setup as a profile ||| 将当前设置保存为配置档
Puts this profile's runner, build, Game Settings and start tools in place and starts the game. ||| 应用此配置档的 runner、构建、游戏设置和启动工具，并启动游戏。
Saves what is set up right now into this profile. ||| 将当前的设置保存到此配置档。
Gives this profile another name. ||| 为此配置档改名。
Deletes this profile. Builds and settings stay as they are. ||| 删除此配置档。构建和设置保持不变。
New profile ||| 新建配置档
Runner: ||| Runner：
The profile keeps what is set up right now: the start tools of Settings > Linux and, for Darner, the build in use and its Game Settings. ||| 配置档保存当前的设置：设置 > Linux 中的启动工具；对于 Darner，还有正在使用的构建及其游戏设置。
Install a runner first: a profile is saved from a setup that can start the game. ||| 请先安装一个 runner：配置档要从能够启动游戏的设置中保存。
There is a profile named "{0}" already. Press Update on it, or choose another name. ||| 已有名为“{0}”的配置档。请在它上面点“更新”，或换一个名称。
Save what is set up right now into "{0}"? ||| 将当前的设置保存到“{0}”吗？
Rename the profile ||| 重命名配置档
Delete the profile "{0}"? ||| 删除配置档“{0}”吗？
"{0}" was not started. {1} ||| “{0}”未启动。{1}
Stop the game (or the preload) first. ||| 请先停止游戏（或预加载）。
Its build "{0}" is no longer kept. Choose a build on the Darner page and press Update on the profile. ||| 它的构建“{0}”已不再保留。请在 Darner 页面选择一个构建，然后在配置档上点“更新”。
darner.exe is not installed yet. Click Install on the Darner page. ||| 尚未安装 darner.exe。请在 Darner 页面点击“安装”。
There is no runner "{0}" any more. ||| runner“{0}”已不存在。
The build "{0}" was not put in use. ||| 构建“{0}”未被启用。
Its Game Settings could not be written: {0} ||| 无法写入它的游戏设置：{0}
# ---- builds, checks, start tools, report (longer patterns first)
Build in use ||| 正在使用的构建
Every darner.exe you install, add or keep in the game folder as darner-NAME.exe is listed here under its own name. Choosing one puts it in the game folder as darner.exe. ||| 你安装、添加或以 darner-名称.exe 的形式保存在游戏文件夹中的每个 darner.exe 都会以各自的名称列在这里。选择其中一个会把它作为 darner.exe 放入游戏文件夹。
Manage builds ||| 管理构建
Hide the list ||| 隐藏列表
Roll back ||| 回退
Add a build from a file ||| 从文件添加构建
Keeps a darner.exe you built or downloaded yourself as a build you can switch to. ||| 把你自己编译或下载的 darner.exe 保存为可以切换的构建。
Shows every build with its notes, to rename or delete one. ||| 显示每个构建及其备注，可重命名或删除。
No build in the game folder: choose one ||| 游戏文件夹中没有构建：请选择一个
Back to the build that was in use before: {0} ||| 回到之前使用的构建：{0}
{0}   ·   preloaded {1}   ·   last played {2} ||| {0}   ·   已于 {1} 预加载   ·   上次游玩 {2}
{0}   ·   not preloaded yet   ·   last played {1} ||| {0}   ·   尚未预加载   ·   上次游玩 {1}
{0}   ·   preloaded {1} ||| {0}   ·   已于 {1} 预加载
{0}   ·   not preloaded yet ||| {0}   ·   尚未预加载
In use ||| 使用中
Preloaded {0} ||| 已于 {0} 预加载
Not preloaded yet ||| 尚未预加载
Last played {0}, {n1} min ||| 上次游玩 {0}，{n1} 分钟
Last started {0} ||| 上次启动 {0}
Release ||| 发布版
Found in the game folder ||| 在游戏文件夹中找到
Added from a file ||| 从文件添加
Use ||| 使用
Puts this build in the game folder as darner.exe. ||| 把这个构建作为 darner.exe 放入游戏文件夹。
Mark as preloaded ||| 标记为已预加载
For a build whose shaders you preloaded before the launcher kept track: it is not asked about again. ||| 用于在启动器开始记录之前就已预加载着色器的构建：之后不会再询问。
Not preloaded ||| 未预加载
Takes the mark away, for when the shader cache was cleared or the graphics driver changed. ||| 取消标记，适用于着色器缓存被清除或显卡驱动更换之后。
Rename ||| 重命名
Gives this build another name. ||| 给这个构建另起一个名称。
The build in use cannot be deleted here. ||| 正在使用的构建不能在这里删除。
Deletes the kept copy of this build. ||| 删除这个构建的保存副本。
Stop the game before switching to another build. ||| 切换到其他构建之前请先停止游戏。
"{0}" has not been preloaded on this PC yet. Its first start needs a shader preload, which takes several minutes. ||| “{0}”尚未在这台电脑上预加载。首次启动需要预加载着色器，耗时几分钟。
Switch to it? ||| 切换到它吗？
Could not switch to this build: {0} ||| 无法切换到这个构建：{0}
Rename the build ||| 重命名构建
Name: ||| 名称：
Delete the kept copy of "{0}"? ||| 删除“{0}”的保存副本吗？
Choose the darner.exe builds to keep ||| 选择要保存的 darner.exe 构建
"{0}" has not been preloaded on this PC yet. Without a preload the game makes its shaders while you play, which stutters. ||| “{0}”尚未在这台电脑上预加载。不预加载的话，游戏会在你游玩时生成着色器，造成卡顿。
Preload the shaders first? It takes several minutes, then the game starts. ||| 先预加载着色器吗？需要几分钟，之后游戏会启动。
You changed Game Settings but did not save them, so the game would start with the old ones. ||| 你更改了游戏设置但没有保存，游戏将使用旧设置启动。
Save them now? ||| 现在保存吗？
Installed: {0} (build {1}) ||| 已安装：{0}（构建 {1}）
No darner.exe in the game folder. Click Install, or Use on a build. ||| 游戏文件夹中没有 darner.exe。请点击“安装”，或在某个构建上点击“使用”。
Starting the preload ||| 正在开始预加载
Step 1 of 3: translating shaders ||| 第 1 步，共 3 步：转换着色器
Step 2 of 3: building pipelines ||| 第 2 步，共 3 步：构建管线
Step 3 of 3: storing the pipelines the game loads first ||| 第 3 步，共 3 步：保存游戏最先加载的管线
Done. ||| 完成。
Reading what earlier runs left. The first count can take a minute to show. ||| 正在读取之前运行留下的内容。第一个计数可能需要一分钟才会显示。
{0} of {1} files · about a minute left for this step ||| {0} / {1} 个文件 · 这一步大约还剩一分钟
{0} of {1} files · about {n2} min left for this step ||| {0} / {1} 个文件 · 这一步大约还剩 {n2} 分钟
{0} of {1} files ||| {0} / {1} 个文件
{0} of {1} pipelines · about a minute left for this step ||| {0} / {1} 条管线 · 这一步大约还剩一分钟
{0} of {1} pipelines · about {n2} min left for this step ||| {0} / {1} 条管线 · 这一步大约还剩 {n2} 分钟
{0} of {1} pipelines ||| {0} / {1} 条管线
Checks ||| 检查
What the launcher checks before a start: graphics driver, Direct3D 12, DXC, graphics memory, other runners. ||| 启动器在启动前检查的内容：显卡驱动、Direct3D 12、DXC、显存、其他运行器。
✕  Checks: {n0} problem ||| ✕  检查：{n0} 个问题
✕  Checks: {n0} problems ||| ✕  检查：{n0} 个问题
!  Checks: {n0} to know ||| !  检查：{n0} 条提示
✓  Checks passed ||| ✓  检查通过
Checks before a start ||| 启动前检查
Check again ||| 重新检查
Working... ||| 处理中...
Fix ||| 修复
umu-run is installed: it starts the runners through Proton. ||| umu-run 已安装：它通过 Proton 启动运行器。
umu-run was not found. ||| 未找到 umu-run。
"{0}" is not on this PC yet: umu-run downloads it at the first start, which takes a few minutes. ||| “{0}”还不在这台电脑上：umu-run 会在首次启动时下载它，需要几分钟。
Vulkan graphics driver ||| Vulkan 显卡驱动
Could not be checked: vulkaninfo is not installed (package vulkan-tools). ||| 无法检查：未安装 vulkaninfo（软件包 vulkan-tools）。
Only a software renderer was found ({0}): the graphics card's Vulkan driver is not installed or not working. ||| 只找到软件渲染器（{0}）：显卡的 Vulkan 驱动未安装或无法工作。
No Vulkan device was found: install your graphics card's Vulkan driver. ||| 未找到 Vulkan 设备：请安装显卡的 Vulkan 驱动。
The Wine prefix does not exist yet: it is set up at the first start (about ten seconds). ||| Wine 前缀尚不存在：会在首次启动时创建（约十秒）。
d3d12.dll or d3d12core.dll is missing from the Wine prefix: choose a current GE-Proton in Settings > Linux, or Reset the prefix there. ||| Wine 前缀中缺少 d3d12.dll 或 d3d12core.dll：请在“设置 > Linux”中选择较新的 GE-Proton，或在那里重置前缀。
The prefix has Wine's own D3D12, which the runners cannot use ("no D3D12 device"): choose a current GE-Proton in Settings > Linux. ||| 前缀中是 Wine 自带的 D3D12，运行器无法使用（"no D3D12 device"）：请在“设置 > Linux”中选择较新的 GE-Proton。
vkd3d-proton is in the Wine prefix. ||| vkd3d-proton 已在 Wine 前缀中。
Installed in the Wine prefix. ||| 已安装在 Wine 前缀中。
Not in the Wine prefix. Darner does not need it; the VIctory forks build their overlay shaders with it. ||| 不在 Wine 前缀中。Darner 不需要它；VIctory 的分支用它编译叠加层着色器。
Install it ||| 安装
DXC shader compiler ||| DXC 着色器编译器
dxcompiler.dll and dxil.dll are installed. ||| dxcompiler.dll 和 dxil.dll 已安装。
Not installed: the runner cannot build its shaders and the screen stays black. ||| 未安装：运行器无法编译着色器，屏幕会一直黑屏。
Download DXC ||| 下载 DXC
Graphics memory ||| 显存
Could not be read from nvidia-smi. ||| 无法从 nvidia-smi 读取。
{0} of {1} GB already in use by other programs. Close programs that use the graphics card (browsers, video, other games) for a smoother game. ||| {1} GB 中已有 {0} GB 被其他程序占用。关闭使用显卡的程序（浏览器、视频、其他游戏）可让游戏更流畅。
{0} of {1} GB already in use by other programs. ||| {1} GB 中已有 {0} GB 被其他程序占用。
Disk space ||| 磁盘空间
Could not be read for the shader cache. ||| 无法读取着色器缓存所在磁盘的空间。
{n0} GB free for the shader cache. Compiled shaders cannot be kept: free some space. ||| 着色器缓存可用空间 {n0} GB。无法保存编译好的着色器：请释放空间。
{n0} GB free for the shader cache. A full preload can take several GB. ||| 着色器缓存可用空间 {n0} GB。完整预加载可能占用数 GB。
{n0} GB free for the shader cache. ||| 着色器缓存可用空间 {n0} GB。
No other runner open ||| 没有其他运行器在运行
Nothing else is using the graphics card's memory for the game. ||| 没有其他程序占用游戏所需的显存。
Another runner is open ||| 另一个运行器正在运行
{0} is still running: the graphics card has no memory for two. ||| {0} 仍在运行：显卡的显存不够两个同时使用。
Stop it ||| 停止它
The checks found a problem: ||| 检查发现一个问题：
The checks found {n0} problems: ||| 检查发现 {n0} 个问题：
The Checks button has a fix for the ones the launcher can fix. Start anyway? ||| “检查”按钮中有启动器可以修复的那些问题的修复方法。仍要启动吗？
START THE GAME WITH ||| 启动游戏时使用
MangoHud: an overlay with the frame rate, frame times and the load of the processor and graphics card. ||| MangoHud：显示帧率、帧时间以及处理器和显卡负载的叠加层。
GameMode: asks the system for its performance settings while the game runs. ||| GameMode：在游戏运行期间请求系统启用性能设置。
gamescope: runs the game in its own display session, with these options: ||| gamescope：在独立的显示会话中运行游戏，使用以下选项：
gamescope's own options, for example: -f (fullscreen), -W 2560 -H 1440 (output size), -r 120 (refresh rate). ||| gamescope 自身的选项，例如：-f（全屏）、-W 2560 -H 1440（输出分辨率）、-r 120（刷新率）。
Not installed, so left out of the start: {0}. Install with your package manager, e.g. sudo dnf install {1} ||| 未安装，因此启动时已跳过：{0}。请用软件包管理器安装，例如 sudo dnf install {1}
Saved as soon as you switch them. They apply to every runner at its next start. Inside gamescope, MangoHud is shown by gamescope itself (--mangoapp). ||| 切换后会立即保存。它们会在每个运行器下次启动时生效。在 gamescope 中，MangoHud 由 gamescope 自己显示（--mangoapp）。
Saved as soon as you switch them. They apply to every runner at its next start. ||| 切换后会立即保存。它们会在每个运行器下次启动时生效。
Save report ||| 保存报告
Writes a file with the last run, the checks and the end of this log: what is needed to find out why a start went wrong. ||| 写入一个文件，包含上次运行、检查结果和这份日志的结尾：用于查明启动出错的原因。
- New Update available ||| - 有新的更新可用
Minimize ||| 最小化
Maximize / Restore ||| 最大化 / 还原
Close ||| 关闭
Github Page ||| GitHub 页面
Home ||| 主页
Launch ||| 启动
Save ||| 存档
Mods ||| 模组
Port Status ||| 移植进度
Runners ||| 运行器
Settings ||| 设置
Language ||| 语言
A new launcher update is available ||| 启动器有新版本可用
Questions & Requests? ||| 有问题与建议？
Click here ||| 点击这里
Rename this runner ||| 重命名此运行器
Launch options for this runner ||| 此运行器的启动选项
Runner Status ||| 运行器状态
Please select a runner ||| 请选择运行器
Runner Settings ||| 运行器设置
GPU: Off ||| GPU：关闭
Console: OFF ||| 主机：关闭
Console: N/A ||| 主机：不适用
Choose your graphics card (AMD, Nvidia, or Off). When Off, recommended settings are disabled. ||| 选择你的显卡（AMD、Nvidia 或关闭）。关闭时，推荐设置将被禁用。
Click to cycle between Xbox Series X, Xbox Series S, and OFF for this runner. ||| 点击可在此运行器的 Xbox Series X、Xbox Series S 和关闭之间循环切换。
↻  Update Source ||| ↻  更新源码
Download or update the runner's source with git. Nothing is built or run. ||| 使用 git 下载或更新运行器的源码。不会构建或运行任何内容。
Install / Update ||| 安装 / 更新
⚙  Build ||| ⚙  构建
Build the source that is already downloaded. The source is not updated. ||| 构建已下载的源码。不会更新源码。
▶  Launch Game ||| ▶  启动游戏
Emulator version: - ||| 模拟器版本：-
Emulator version: not installed ||| 模拟器版本：未安装
Emulator version: unknown ||| 模拟器版本：未知
Emulator version: {0} ||| 模拟器版本：{0}
Source: {0} · not built yet ||| 源码：{0} · 尚未构建
Source: {0} · built: {1} ||| 源码：{0} · 已构建：{1}
Game Folder and Game Exe are not selected. Please select them in Settings. ||| 尚未选择游戏文件夹和游戏可执行文件。请在设置中选择。
Send ||| 发送
Git is unavailable ||| Git 不可用
Downloaded, not built ||| 已下载，未构建
Not installed ||| 未安装
Checking for updates... ||| 正在检查更新...
Source newer than build ||| 源码比构建版本新
Up to date ||| 已是最新
New update available ||| 有新的更新可用
Could not check for updates ||| 无法检查更新
Best with Both ||| 最佳搭配：两者
Best with AMD ||| 最佳搭配：AMD
Best with Nvidia ||| 最佳搭配：Nvidia
Best with Unknown ||| 最佳搭配：未知
Custom GitHub Repository ||| 自定义 GitHub 仓库
Green: Runner is installed and up to date. ||| 绿色：运行器已安装且为最新。
Red: Runner repository was deleted or is no longer working. ||| 红色：运行器仓库已被删除或已失效。
Yellow: New source upstream (Update Source), or downloaded but not built yet (Build). ||| 黄色：上游有新源码（更新源码），或已下载但尚未构建（构建）。
Yellow: Runner is installed, but an update is available. ||| 黄色：运行器已安装，但有可用更新。
Black: Runner is not built yet. ||| 黑色：运行器尚未构建。
Black: Runner is not installed yet. ||| 黑色：运行器尚未安装。
Welcome to Americas Launcher ||| 欢迎使用 Americas Launcher
Install a runner, choose your settings and launch your own copy of the game. The Launcher is free and will always remain free. ||| 安装一个运行器，选择你的设置，然后启动你自己的游戏副本。本启动器永久免费。
Quick Play ||| 快速开始
Start setup ||| 开始配置
Check Update ||| 检查更新
Build ||| 构建
Play ||| 开始游戏
Update ||| 更新
Quick Play settings ||| 快速开始设置
Change Settings ||| 更改设置
New Setup ||| 新建配置
Delete Setup ||| 删除配置
Planned / Future Updates ||| 计划 / 未来更新
•  More launcher languages will be added over time (English, Russian, Spanish, French, Turkish, Polish, Portuguese and Simplified Chinese are already available). ||| •  更多启动器语言将陆续添加（英语、俄语、西班牙语、法语、土耳其语、波兰语、葡萄牙语和简体中文已可用）。
•  The Kelvaroq runner will be added. It is still being built by its own developer and will be added here once it is published. ||| •  将加入 Kelvaroq 运行器。它仍由其开发者制作中，发布后会加入这里。
•  Runner updates will be supported, and the launcher will be kept up to date with them. ||| •  将支持运行器更新，启动器也会随之保持最新。
Release Notes ||| 更新日志
Buy me a coffee ||| 请我喝杯咖啡
Runner: {0}. Check Update, Build, then Play. ||| 运行器：{0}。请依次检查更新、构建，然后开始游戏。
Set up once: pick a runner and its settings. After that it is just Check Update, Build and Play. ||| 只需配置一次：选择运行器及其设置。之后只需检查更新、构建和开始游戏。
Darner has nothing to build: Update downloads darner.exe. ||| Darner 无需构建：更新会直接下载 darner.exe。
Setup saved. Press Check Update. ||| 配置已保存。请按检查更新。
This setup uses the build "{0}". There is nothing to update. ||| 此配置使用构建“{0}”。没有可更新的内容。
The build "{0}" is no longer kept. Use the gear > New Setup. ||| 构建“{0}”已不再保留。请使用齿轮 > 新建配置。
Checking... ||| 正在检查...
darner.exe is not downloaded yet. Press Update. ||| darner.exe 尚未下载。请按更新。
A new release is available ({0}). Press Update. ||| 有新版本可用（{0}）。请按更新。
A new release is available. Press Update. ||| 有新版本可用。请按更新。
Up to date. ||| 已是最新。
Not installed yet. Press Update to download it, then Build. ||| 尚未安装。请按更新下载，然后构建。
This Custom Runner has no GitHub URL yet. Use the gear > Change Settings. ||| 此自定义运行器还没有 GitHub 网址。请使用齿轮 > 更改设置。
Could not read the latest release. ||| 无法读取最新版本。
Could not check (offline or git missing). ||| 无法检查（离线或缺少 git）。
Could not check: {0} ||| 无法检查：{0}
Rename runner ||| 重命名运行器
Name for this Custom Runner: ||| 此自定义运行器的名称：
OK ||| 确定
Cancel ||| 取消
Next ||| 下一步
1. Choose the runner for Quick Play: ||| 1. 选择用于快速开始的运行器：
Darner: DLSS settings ||| Darner：DLSS 设置
{0}: Custom Runner settings ||| {0}：自定义运行器设置
{0}: Recommended settings & Launch options ||| {0}：推荐设置与启动选项
Save and finish setup ||| 保存并完成配置
Save and close ||| 保存并关闭
Enter the GitHub URL of this Custom Runner first. ||| 请先输入此自定义运行器的 GitHub 网址。
Delete the Quick Play setup? Installed runners and their settings are kept. ||| 删除快速开始配置？已安装的运行器及其设置会保留。
Start a new setup? It replaces the current one. ||| 开始新的配置？它将替换当前配置。
  by TrustNo1-Coder |||   作者：TrustNo1-Coder
Formerly Nvidia - VIctory: renamed to Darner, but it still runs the same. Best with Nvidia. Install downloads the newest darner.exe from the Darner releases on Codefloe; Play with Framegen starts it and shows its log below. ||| 原为 Nvidia - VIctory：已更名为 Darner，但运行方式不变。搭配 Nvidia 效果最佳。安装会从 Codefloe 上的 Darner 发布页下载最新的 darner.exe；使用帧生成开始游戏会启动它并在下方显示日志。
1. Get the runner ||| 1. 获取运行器
Install ▾ ||| 安装 ▾
Install last ||| 安装最新版
Install old ||| 安装旧版
Downloads the newest darner.exe. ||| 下载最新的 darner.exe。
Install last downloads the newest darner.exe. Install old lets you pick an earlier release. Both ask where to save it. ||| 安装最新版会下载最新的 darner.exe。安装旧版可选择较早的版本。两者都会询问保存位置。
Pick an earlier release of darner.exe, for when the newest one is broken. ||| 选择较早的 darner.exe 版本，用于最新版出现问题时。
Install an older version ||| 安装旧版本
Choose a release of darner.exe to download: ||| 选择要下载的 darner.exe 版本：
Loading releases... ||| 正在加载版本列表...
Could not load the releases: {0} ||| 无法加载版本列表：{0}
No releases with a darner.exe were found. ||| 未找到包含 darner.exe 的版本。
{0}  (installed) ||| {0}  （已安装）
Check for Updates ||| 检查更新
Checks whether the runner has a newer release. ||| 检查运行器是否有更新的版本。
2. Play ||| 2. 开始游戏
Play with Framegen ||| 使用帧生成开始游戏
Starts the downloaded darner.exe. ||| 启动已下载的 darner.exe。
Stop ||| 停止
3. DLSS settings ||| 3. DLSS 设置
The same settings as the game's F1 menu, saved to darner-settings.txt (only these are changed; the rest of the file stays as it is). Applies at the next start. ||| 与游戏内 F1 菜单相同的设置，保存到 darner-settings.txt（只修改这些项，文件其余内容保持不变）。在下次启动时生效。
To change these settings, install the Darner runner and run the game once. The settings file is created automatically when it runs. ||| 要更改这些设置，请安装 Darner 运行器并运行一次游戏。运行时设置文件会自动创建。
Frame generation ||| 帧生成
FRAME GEN TYPE ||| 帧生成类型
FRAME RATE CAP ||| 帧率上限
CONSOLE ||| 主机模式
SERIES X PICTURE ||| Series X 画面
SERIES S PICTURE (sets the DLSS mode) ||| Series S 画面（设置 DLSS 模式）
DLSS MODEL ||| DLSS 模型
MFG Unlocker (mod, RTX 20/30) ||| 多帧生成（MFG）解锁器（模组，RTX 20/30）
A mod, not from this project: DLSS frame generation on RTX 20 and 30 cards. ||| 非本项目提供的模组：在 RTX 20/30 系列显卡上启用 DLSS 帧生成。
FPS at the top ||| 顶部显示帧率
Shows the frame rate at the top of the picture. ||| 在画面顶部显示帧率。
Stats panel (F3) ||| 统计面板（F3）
The stats panel in the game. ||| 游戏内的统计面板。
Fullscreen (no border) ||| 全屏（无边框）
Mouse capture ||| 鼠标捕获
Mouse and keyboard ||| 鼠标和键盘
Plays with mouse and keyboard (F1 > KEY BINDINGS in the game changes the keys). ||| 使用鼠标和键盘游玩（游戏内 F1 > 按键绑定可更改按键）。
Keybinds ||| 按键绑定
Preload shaders (next start only) ||| 预加载着色器（仅下次启动）
Makes every shader before the game starts: takes a while, maybe a long time. Done once, at the next Play with Framegen. ||| 在游戏启动前生成所有着色器：需要一些时间，可能很久。仅在下次使用帧生成开始游戏时执行一次。
Other settings ||| 其他设置
The rest of the game's F1 menu: picture tweaks, controls and performance switches. Saved with the same Save button. ||| 游戏 F1 菜单的其余部分：画面微调、控制方式和性能开关，使用同一个“保存设置”按钮保存。
Save settings ||| 保存设置
Tip: once you are inside the game, press F1 to open the game's own settings menu (DLSS, frame generation, frame rate cap and more). ||| 提示：进入游戏后，按 F1 打开游戏自身的设置菜单（DLSS、帧生成、帧率上限等）。
Log ||| 日志
Installed: {0} (release {1}) ||| 已安装：{0}（版本 {1}）
Installed: {0} ||| 已安装：{0}
Not installed yet. Click Install. ||| 尚未安装。请点击安装。
Downloading darner.exe... ||| 正在下载 darner.exe...
Downloading darner.exe... {n0}% ||| 正在下载 darner.exe... {n0}%
Downloading darner.exe... {n0} MB ||| 正在下载 darner.exe... {n0} MB
Install failed: {0} ||| 安装失败：{0}
Latest release: {0}. The installed version is unknown: click Install to update. ||| 最新版本：{0}。已安装版本未知：点击安装以更新。
Up to date (release {0}). ||| 已是最新（版本 {0}）。
An update is available ({0} -> {1}). Click Install to update. ||| 有可用更新（{0} -> {1}）。点击安装以更新。
Could not check (offline?). ||| 无法检查（离线？）。
Loaded from {0} ||| 已从 {0} 加载
Saved. Applies at the next start of darner.exe. ||| 已保存。在下次启动 darner.exe 时生效。
Could not save: {0} ||| 无法保存：{0}
Choose the folder with your game files and exe ||| 选择包含游戏文件和可执行文件的文件夹
darner.exe must be downloaded into the folder where your game files and the game's exe are (the folder that contains game_scarlett_master.exe). ||| darner.exe 必须下载到包含游戏文件和游戏可执行文件的文件夹（即包含 game_scarlett_master.exe 的文件夹）。
Next, choose that folder. ||| 接下来，选择该文件夹。
Mouse and keyboard defaults (Darner) ||| 鼠标和键盘默认值（Darner）
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. They are saved in bindings.ini in {0}. ||| 开启“鼠标和键盘”并保存。在游戏内按 F1 > 按键绑定（鼠标和键盘）更改按键。按键保存在 {0} 的 bindings.ini 中。
Sensitivity ||| 灵敏度
Move up ||| 向上移动
Move down ||| 向下移动
Move left ||| 向左移动
Move right ||| 向右移动
Right trigger (RT) ||| 右扳机（RT）
Left trigger (LT) ||| 左扳机（LT）
Left bumper (LB) ||| 左肩键（LB）
Right bumper (RB) ||| 右肩键（RB）
Left stick click (LS) ||| 左摇杆按下（LS）
Right stick click (RS) ||| 右摇杆按下（RS）
Menu ||| 菜单
View ||| 视图
D-pad up ||| 方向键上
D-pad down ||| 方向键下
D-pad left ||| 方向键左
D-pad right ||| 方向键右
Data is fetched live from  ||| 数据实时获取自 
Loading... ||| 正在加载...
Refresh ||| 刷新
Overall progress · closest effort to playable ||| 总体进度 · 最接近可玩程度
Top 3 avg: --% ||| 前 3 平均：--%
Top 3 avg: {0}% · Reached: {1} ||| 前 3 平均：{0}% · 已达成：{1}
Story progress ||| 剧情进度
Rendering ||| 渲染
Performance ||| 性能
Stability ||| 稳定性
What changed ||| 更新内容
Click any runner to open its GitHub repository in your browser. ||| 点击任意运行器，在浏览器中打开其 GitHub 仓库。
Open GitHub ↗ ||| 打开 GitHub ↗
Standalone program. Opens its GitHub repository. ||| 独立程序。打开其 GitHub 仓库。
Report a test ||| 报告测试结果
Failed to load: {0} ||| 加载失败：{0}
All Victory-based runners support this page. ||| 所有基于 Victory 的运行器都支持此页面。
Save folder ||| 存档文件夹
Found automatically: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| 自动查找：%LOCALAPPDATA%\darner\data\<TITLE_ID>\saves。每台电脑的标题 ID 不同，因此启动器会为你查找。此处无法更改文件夹。
Open save folder ||| 打开存档文件夹
No save folder yet. Install the Darner runner and run the game once; the folder is created automatically. ||| 还没有存档文件夹。请安装 Darner 运行器并运行一次游戏；文件夹会自动创建。
Only works with the Darner based runner. ||| 仅适用于基于 Darner 的运行器。
Mods folder ||| 模组文件夹
%LOCALAPPDATA%\darner\mods. The launcher creates it if it is missing. The runner loads every .dll in it at the next start. The folder cannot be changed here. ||| %LOCALAPPDATA%\darner\mods。若不存在，启动器会创建它。运行器会在下次启动时加载其中的每个 .dll。此处无法更改文件夹。
Open mods folder ||| 打开模组文件夹
No mods are installed. ||| 未安装任何模组。
Installed in the mods folder: {0} ||| 模组文件夹中已安装：{0}
The mods folder could not be created: {0} ||| 无法创建模组文件夹：{0}
Open folder ||| 打开文件夹
Could not open the folder: {0} ||| 无法打开文件夹：{0}
Configure your game directory, executable path, storage, and launcher updates. ||| 配置游戏目录、可执行文件路径、存储和启动器更新。
Auto Update: OFF ||| 自动更新：关闭
Auto Update: ON ||| 自动更新：开启
Current version ||| 当前版本
Current version: v{0} ||| 当前版本：v{0}
Update Now ||| 立即更新
Game Folder ||| 游戏文件夹
Select Game Folder ||| 选择游戏文件夹
Game Executable ||| 游戏可执行文件
Select Game Exe ||| 选择游戏可执行文件
Custom Runners ||| 自定义运行器
Three slots for your own runners. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| 三个自定义运行器槽位。输入 GitHub 仓库网址，末尾不要带 .git。示例：https://github.com/Marvisak/VIctory
Recommended Settings & Launch Options ||| 推荐设置与启动选项
What each runner's project recommends (pick your GPU on the Launch screen) and your own extra arguments and variables for it. Yours win over the recommended ones. ||| 各运行器项目推荐的设置（在启动页面选择你的 GPU），以及你自己为其添加的额外参数和变量。你的设置优先于推荐设置。
Recommended settings ||| 推荐设置
Recommended settings: ON ||| 推荐设置：开启
Recommended settings: OFF ||| 推荐设置：关闭
Launch options ||| 启动选项
RUNNER ||| 运行器
EXTRA ARGUMENTS ||| 额外参数
Added after the runner's own arguments, e.g. --console series-s ||| 添加在运行器自身参数之后，例如 --console series-s
ENVIRONMENT VARIABLES ||| 环境变量
Name ||| 名称
Value ||| 值
Remove ||| 移除
None yet. Add one, or paste a list of NAME=value lines. ||| 还没有。添加一个，或粘贴多行 NAME=value 列表。
+ Add ||| + 添加
Add a variable ||| 添加变量
Paste list ||| 粘贴列表
Add NAME=value lines from the clipboard ||| 从剪贴板添加 NAME=value 行
Copy list ||| 复制列表
Copy these variables as NAME=value lines ||| 将这些变量复制为 NAME=value 行
Remove all ||| 全部移除
Remove every variable for this runner ||| 移除此运行器的所有变量
Storage & Cache ||| 存储与缓存
Installed runners, the pipeline / shader cache and custom folders. Cool Start resets everything. ||| 已安装的运行器、管线 / 着色器缓存和自定义文件夹。酷启会重置所有内容。
Cool Start (Reset) ||| 酷启（重置）
Delete all runners, cache, and Americas Launcher local files to start fresh ||| 删除所有运行器、缓存和 Americas Launcher 本地文件，以全新状态开始
Refresh Sizes ||| 刷新大小
Custom Directories ||| 自定义目录
Runners Folder ||| 运行器文件夹
Browse... ||| 浏览...
Reset ||| 重置
Pipeline Cache ||| 管线缓存
Pipeline / Shader Cache ||| 管线 / 着色器缓存
Delete Cache ||| 删除缓存
Installed Runners ||| 已安装的运行器
Delete ||| 删除
Review Before Build: OFF ||| 构建前审查：关闭
Review Before Build: ON ||| 构建前审查：开启
Splits Install / Update into Update Source (downloads the runner with git, builds and runs nothing) and Build (builds the downloaded source without updating it), so a runner's new code can be checked before it is built. ||| 将安装 / 更新拆分为“更新源码”（用 git 下载运行器，不构建也不运行）和“构建”（构建已下载的源码，不更新），以便在构建前检查运行器的新代码。
Select Custom Runners Directory ||| 选择自定义运行器目录
Select Custom Pipeline / Shader Cache Directory ||| 选择自定义管线 / 着色器缓存目录
Select the game folder ||| 选择游戏文件夹
Select the game exe (Game.exe) ||| 选择游戏可执行文件（Game.exe）
Recommended settings are disabled for Darner (the runner manages its own settings). ||| Darner 的推荐设置已禁用（运行器自行管理设置）。
GPU is set to Off — recommended settings are disabled. ||| GPU 已设为关闭——推荐设置已禁用。
This runner has no recommended settings. ||| 此运行器没有推荐设置。
Arguments: {0} ||| 参数：{0}
Environment variables: none. ||| 环境变量：无。
Environment variables: ||| 环境变量：
No runners are installed yet. Install one on the Launch page first. ||| 尚未安装任何运行器。请先在启动页面安装一个。
Nothing to paste: copy lines like NAME=value first. ||| 没有可粘贴的内容：请先复制 NAME=value 格式的行。
Nothing to copy yet. ||| 还没有可复制的内容。
Copied {n0} variable(s) to the clipboard. ||| 已将 {n0} 个变量复制到剪贴板。
Could not copy: {0} ||| 无法复制：{0}
Not saved: {0} ||| 未保存：{0}
Saved. No launch options. It starts normally. ||| 已保存。没有启动选项。将正常启动。
No launch options. It starts normally. ||| 没有启动选项。将正常启动。
Saved. {n0} variable(s), arguments: {1}. ||| 已保存。{n0} 个变量，参数：{1}。
Saved. {n0} variable(s). ||| 已保存。{n0} 个变量。
{n0} variable(s), arguments: {1}. ||| {n0} 个变量，参数：{1}。
{n0} variable(s). ||| {n0} 个变量。
Add a name. ||| 请输入名称。
A name cannot contain =. ||| 名称不能包含 =。
This name is already in a row above. ||| 该名称已在上方某行中存在。
No releases published yet (current: v{0}). ||| 尚未发布任何版本（当前：v{0}）。
Update available: {0} (current: v{1}). ||| 有可用更新：{0}（当前：v{1}）。
You are up to date (v{0}). ||| 已是最新（v{0}）。
Latest release: {0} (current: v{1}). ||| 最新版本：{0}（当前：v{1}）。
Could not check for updates: {0} ||| 无法检查更新：{0}
Update failed: {0} ||| 更新失败：{0}
Update {0} found, but its download is not ready yet. ||| 发现更新 {0}，但其下载尚未准备好。
Updating to {0}... the launcher restarts by itself. ||| 正在更新到 {0}... 启动器会自动重启。
Updating to {0}: {1} ||| 正在更新到 {0}：{1}
Auto Update failed: {0} ||| 自动更新失败：{0}
Downloading update... ||| 正在下载更新...
Extracting update... ||| 正在解压更新...
Restarting launcher... ||| 正在重启启动器...
Error ||| 错误
Cool Start (Clean Reset) ||| 酷启（完全重置）
Cool Start will delete all installed runners (Victory / XCL), pipeline/shader cache, and reset Americas Launcher local files. ||| 酷启将删除所有已安装的运行器（Victory / XCL）、管线/着色器缓存，并重置 Americas Launcher 本地文件。
Are you sure you want to start fresh? ||| 确定要重新开始吗？
Cool Start complete. All runners and local files have been reset. ||| 酷启完成。所有运行器和本地文件已重置。
Cool Start failed: {0} ||| 酷启失败：{0}
Remove all {n0} environment variable(s) for {1}? ||| 要移除 {n0} 个环境变量（{1}）吗？
Remove all variables ||| 移除所有变量
Failed to delete pipeline cache: {0} ||| 删除管线缓存失败：{0}
Failed to delete {0}: {1} ||| 删除 {0} 失败：{1}
No GitHub URL is set for this runner yet. ||| 此运行器尚未设置 GitHub 网址。
Could not open browser: {0} ||| 无法打开浏览器：{0}
Before you launch ||| 启动之前
Before the game starts: ||| 游戏开始前：
• The Pipeline option no longer exists. The game already collects its cache while you play. By the second or third time you play, the pipelines are built. ||| • 管线选项已不存在。游戏会在游玩时自行收集缓存。到第二次或第三次游玩时，管线就已构建完成。
• The Xbox Series S / X option does not work with some runners. If you get a black screen or a crash, try the other Xbox Series version. ||| • Xbox Series S / X 选项在某些运行器上无效。如果出现黑屏或崩溃，请尝试另一个 Xbox Series 版本。
• Using each runner's recommended settings is advised. You can see the recommended settings and what they do in Settings. ||| • 建议使用各运行器的推荐设置。可在设置中查看推荐设置及其作用。
What limits FPS (F2) ||| 帧率瓶颈提示（F2）
A line at the top says what holds the frame rate back (the card, the CPU, shaders still being made) and what may help. F2 turns it on or off while you play. ||| 屏幕顶部会显示当前限制帧率的因素（显卡、CPU、仍在编译的着色器）以及可尝试的优化方向；游戏中按 F2 开关。
Controls ||| 控制方式
Auto: Controller prompts, keyboard ones when mouse and keyboard is on. Gamepad, DualSense: Controllers only. Keyboard: The game always sees the keyboard and mouse. ||| 自动：根据当前输入设备显示手柄或键鼠提示。手柄 / DualSense：只显示手柄提示。键盘：游戏始终接收键盘和鼠标输入。
Vehicle auto-center ||| 载具镜头自动回正
On: The game swings the camera back behind a vehicle you drive. Off: The camera stays where you turned it. ||| 开启：驾驶载具时，镜头会自动摆回车尾方向。关闭：镜头停在你转动到的位置。
English keyboard ||| 英文键盘布局
On: An english keyboard layout is used in the game window, so another language input does not take the keys. ||| 开启：游戏窗口使用英文键盘布局，避免其他输入法截获按键。
GPU (part of its name) ||| 显卡（名称片段）
Which graphics card runs the game, on a pc with more than one. Auto lets windows and the game pick. ||| 多显卡电脑上指定由哪块显卡运行游戏。自动：交给 Windows 和游戏选择。
Frame gen paused in movies ||| 过场动画暂停帧生成
On: Frame generation pauses while the game plays a movie. In the world the game works on a movie nearly every frame, so on may leave frame generation off the whole time. ||| 开启：播放过场动画时暂停帧生成。由于世界场景中几乎每帧都在处理类似过场的数据，开启后可能导致帧生成长时间无法启用。
Force 3x on RTX 40 (mod) ||| RTX 40 强制 3 倍帧生成（模组）
RTX 40: 3x DLSS frame gen through MFG unlocker (a mod). No flip metering on RTX 40: Pacing is less even than 2x. If the card gives fewer, 2x stays. Applies at next start. ||| RTX 40 显卡通过 MFG 解锁器（模组）实现 3 倍 DLSS 帧生成。RTX 40 不支持翻转计量，帧节奏不如 2 倍均匀；显卡性能不足时会回退到 2 倍。下次启动生效。
Light estimate ||| 光照估算
Light for places the game lights with its ray tracing, made without it. Higher is brighter in shade. Off: None, so rooms and shadows are darker. ||| 为开启光线追踪的区域生成替代光照，数值越高阴影处越亮。关闭：不生成替代光照，房间和阴影会更暗。
Gray shadow lift ||| 暗部阴影提亮
Brightens dark scene pixels before the interface. 0% is off, 100% is the maximum gray lift. Applies live and saves without restarting. ||| 在界面绘制前提亮画面中的暗部像素。0% 关闭，100% 为最大提亮幅度；实时生效，无需重启。
Neutral probe light ||| 中性补光
On: Plain gray light where the light estimate has none, in place of a coloured cast. No effect with ray tracing on or light estimate off. ||| 开启：光照估算没有光照时，用纯灰色光代替带色偏的光。开启光线追踪或关闭光照估算时无效。
Reflection estimate ||| 反射估算
On: Reflections get a stand-in for what they would show, in place of the sky. It can take odd colours: Off if reflections look wrong. ||| 开启：用替代内容代替天空反射。可能出现颜色异常；反射不正确时请关闭。
Fog cap ||| 雾气亮度上限
The most light the fog and haze may have. Lower keeps fog from glowing too bright. None: As the game makes it. ||| 雾和霾允许的最大亮度。数值越低，雾气越不容易过亮；无：保持游戏默认。
Ray tracing ||| 光线追踪
The ray tracing of the game: Light, shadows, reflections. Looks best, but slower, and it needs more card memory. Off: Light estimate stands in. ||| 游戏的光线追踪：光照、阴影、反射。画质最好，但速度较慢且占用更多显存。关闭：由光照估算替代。
Water light ||| 水面光照
On: The water gets the light of its own depth. Off: The water is darker and bluer, a little faster. ||| 开启：水面会根据自身深度获得光照。关闭：水面更暗、更蓝，速度略快。
Face relocation and heat haze ||| 面部重定位与热浪
Left out: Two steps of the game are skipped, the face relocation and the heat haze. Faster, and they broke the picture on some cards. Run: The game does both. ||| 省略：跳过游戏的两个后处理步骤——面部重定位与热浪扭曲。速度更快，但部分显卡上会破坏画面。运行：执行这两个步骤。
Repainted textures ||| 纹理重绘检测
Textures the game paints again without saying so are looked at this often. Oftener shows changes sooner, but costs time. Off: The usual checks. ||| 检查游戏静默重绘纹理的频率。频率越高，变化显示越及时，但更耗时；关闭：使用默认检查频率。
Early depth test ||| 提前深度测试
On: Pixels hidden behind others are dropped before they are coloured, as on the console. Faster. Off is for tests. ||| 开启：被其他物体遮挡的像素在着色前就被剔除，与主机版一致，速度更快。关闭仅用于测试。
Skip big copy-backs ||| 跳过大缓冲回读
On: What shaders write into big buffers stays on the card, not copied back to the pc each frame. Faster. Off only to test a missing part of the picture. ||| 开启：着色器写入大缓冲的内容留在显卡上，不再每帧回读到内存，速度更快。仅在排查画面缺失时关闭。
Soft views (no cut freezes) ||| 软视图（过场不卡死）
On: Memory the game maps twice is kept as copies, not as windows views, which froze the game at cuts. ||| 开启：游戏重复映射的内存保存为副本，而不是窗口视图；窗口视图曾导致过场动画卡死。
Texture no wait ||| 纹理异步加载
On: A texture still loading is shown with what is there, not waited for. Fewer stalls, a blurry texture for a moment. ||| 开启：仍在加载的纹理先显示已有内容，不阻塞等待，可减少卡顿；纹理可能短暂模糊。
Relay (speed, triangles) ||| 绘制中继（提速，可能三角形异常）
Sends the drawing of the game to the card from a thread of ours. Higher stages are faster, and may show broken triangles on some pcs: Lower it if they do. ||| 用独立线程把游戏的绘制指令提交给显卡。级别越高越快，但部分电脑可能出现三角形破损；出现异常时调低。
Card steps ||| GPU 端步骤
Steps that waited for the card on the CPU are done on the card in order. Higher stages are faster: Lower it if the picture breaks. ||| 原本在 CPU 上等待显卡的步骤改为在显卡上按顺序执行。级别越高越快；画面异常时调低。
Constants after placed copies ||| 副本写入后常量直读
On: A fill that reads what a copy just wrote takes it from the card, not after a wait. Faster on some pcs. ||| 开启：填充操作读取刚写入副本的数据时直接从显卡读取，不再等待。部分电脑上更快。
Narrow GPU barriers ||| 精简 GPU 同步屏障
On: The waits between GPU work cover only what is used, not everything. Can be faster. A test: Off if the picture breaks. ||| 开启：GPU 任务之间的等待只覆盖实际用到的资源，而不是全部。可能更快；属于试验项，画面异常时关闭。
Indirect batch ||| 间接绘制批处理
Draws the game has the card work out are sent in batches. Higher stages batch more: Faster. Lower it if parts of the picture go missing. ||| 由显卡计算的绘制指令会分批提交。级别越高批处理越多、速度越快；画面缺失时调低。
Card compares from (KB) ||| GPU 端变更检测阈值（KB）
The smallest game buffer checked for changes on the card in place of the CPU. 64 checks more of them there: Less CPU time, more card memory. ||| 改为在显卡上检测变化的最小缓冲大小。64 表示更多缓冲交给显卡检测：减少 CPU 占用，但增加显存占用。
Constants heap in place ||| 常量堆原地驻留
On: The small graphics heap of the game lives in card memory in place, not as copies. A test: Off if the picture breaks. ||| 开启：游戏的小型图形常量堆直接驻留在显存中，而不是创建副本。属于试验项，画面异常时关闭。
Thin lists ||| 精简绘制列表
Video memory limit ||| 显存上限
Caps the video memory the game uses, leaving room for other programs. A number in MB, at least 2048. Empty: Windows' budget. ||| 限制游戏可用的显存，为其他程序留出空间。输入 MB 数值，至少 2048；留空则使用 Windows 的默认预算。
Clear shader cache ||| 清除着色器缓存
On: Deletes the translated shaders at start, so they are built again. Use after an update breaks the picture. ||| 开启：启动时删除已转换的着色器并重新构建。更新导致画面异常后使用。
Preload shaders ||| 预加载着色器
On: Builds all shaders before the game starts. Fewer stutters later, but a long first wait. ||| 开启：在游戏启动前编译全部着色器。之后卡顿更少，但首次启动等待较久。
On: The drawing calls of the game are recorded on our threads. Usually faster. Frame generation needs it, or async submit. ||| 开启：游戏的绘制调用记录在独立线程上，通常更快。帧生成需要它，或改用异步提交。
Join parts ||| 合并提交批次
How many parts of the game work are sent to the card as one. 8 sends fewer, bigger pieces: Less CPU time. ||| 把多少份游戏工作合并为一次提交给显卡。8 表示更少、更大的批次：减少 CPU 占用。
Async submit (frame gen without thin) ||| 异步提交（无需精简列表的帧生成）
On: Work for the card is sent from a thread of ours, in order. Lets frame generation run with thin lists off. ||| 开启：发往显卡的工作由独立线程按顺序提交。可在关闭精简绘制列表时启用帧生成。
Controls and display ||| 控制与显示
Performance (advanced) ||| 性能（高级）
Picture ||| 画面
Hardware ray tracing ||| 硬件光线追踪
The rays of the game on the ray tracing cores of the card. A trial: in place of Ray tracing above, not with it. The ray tracing shaders are translated again. ||| 使用显卡的光线追踪核心处理游戏光线。试验项：替代上方的光线追踪，不能同时使用。光线追踪着色器会重新转换。
More options ||| 更多选项
Delete darner.exe in folder ||| 删除文件夹中的 darner.exe
Deletes the darner.exe in the folder you chose. ||| 删除你所选文件夹中的 darner.exe。
Stop the game before deleting darner.exe. ||| 删除 darner.exe 前请先停止游戏。
There is no darner.exe to delete yet. Install the runner first. ||| 还没有可删除的 darner.exe。请先安装运行器。
Could not delete darner.exe: {0} ||| 无法删除 darner.exe：{0}
1. Custom Runner 1 ||| 1. 自定义运行器 1
2. Custom Runner 2 ||| 2. 自定义运行器 2
3. Custom Runner 3 ||| 3. 自定义运行器 3
1. Get FoxHound ||| 1. 获取 FoxHound
1080p to 1440p ||| 1080p 到 1440p
1113x626 (Balanced) ||| 1113x626（均衡）
1280x720 (Quality) ||| 1280x720（质量）
2. Game Settings ||| 2. 游戏设置
3. Settings ||| 3. 设置
30 (the game) ||| 30（游戏默认）
640x360 (Ultra Performance, fastest) ||| 640x360（超级性能，最快）
6x (most) ||| 6 倍（最高）
960x540 (Performance) ||| 960x540（性能）
Auto ||| 自动
Auto (by mode) ||| 自动（按模式）
Balanced ||| 均衡
DARK AREAS (number, e.g. 0.8) ||| 暗部区域（数值，例如 0.8）
DISPLAY ||| 显示
DLAA (native) ||| DLAA（原生）
Default ||| 默认
Downloads foxhound-windows-x64.zip from the latest release and unpacks it. ||| 从最新版本下载 foxhound-windows-x64.zip 并解压。
FRAME RATE ||| 帧率
FSR 3 (older cards) ||| FSR 3（较旧显卡）
Full (default) ||| 完整（默认）
Game exe (game_scarlett_master.exe) ||| 游戏可执行文件（game_scarlett_master.exe）
Half ||| 一半
High ||| 高
Install ||| 安装
LOG (e.g. warn) ||| 日志（例如 warn）
Launch Game ||| 启动游戏
Low ||| 低
Medium ||| 中
Needs a restart. Loading screens and menu art stay at full resolution on every setting. ||| 需要重启。无论何种设置，加载界面和菜单美术都保持完整分辨率。
None ||| 无
Off ||| 关闭
Open FoxHound ||| 打开 FoxHound
PROCESS PRIORITY ||| 进程优先级
PROFILE ||| 配置文件
Quality ||| 质量
RESOLUTION ||| 分辨率
Releases page ||| 发布页面
Runs standalone. Install downloads the FoxHound zip and unpacks it; Open FoxHound starts Foxhound.exe, which has its own settings window (press F1 in the game for its settings). ||| 独立运行。安装会下载 FoxHound 压缩包并解压；打开 FoxHound 会启动 Foxhound.exe，它有自己的设置窗口（在游戏中按 F1 打开其设置）。
STREAMLINE FOLDER (for DLSS; bin\x64 of NVIDIA's Streamline SDK) ||| STREAMLINE 文件夹（用于 DLSS；NVIDIA Streamline SDK 的 bin\x64）
Series S (faster) ||| Series S（更快）
Starts Foxhound.exe. Its settings (resolution, DLSS, folders ...) are in its own window. ||| 启动 Foxhound.exe。其设置（分辨率、DLSS、文件夹等）在其自己的窗口中。
TEXTURE LOADING ||| 纹理加载
TEXTURE QUALITY (lower uses less video memory) ||| 纹理质量（越低占用显存越少）
Ultra Performance ||| 超级性能
VRAM LIMIT (GB, or auto) ||| 显存限制（GB，或自动）
WATER (value from launcher.ini) ||| 水面（取自 launcher.ini 的值）
Written as it is. Use the value your launcher.ini already has. ||| 按原样写入。请使用 launcher.ini 中已有的值。
Americas Launcher crashed ||| Americas Launcher 意外退出
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. ||| 开启“鼠标和键盘”并保存。在游戏内按 F1 > 按键绑定（鼠标和键盘）更改按键。
Could not save: ||| 无法保存：
Downloading FoxHound... ||| 正在下载 FoxHound...
Run Foxhound.exe once first: the settings file is created then. ||| 请先运行一次 Foxhound.exe：设置文件会在那时创建。
Saved. FoxHound uses them the next time it starts. ||| 已保存。FoxHound 下次启动时会使用这些设置。
Streamline folder (bin\x64) ||| Streamline 文件夹（bin\x64）
Unpacking... ||| 正在解压...
The mods folder could not be created: ||| 无法创建模组文件夹：
Could not check: ||| 无法检查：
Custom Runner ||| 自定义运行器
Auto Update failed: ||| 自动更新失败：
Could not check for updates: ||| 无法检查更新：
Failed to load: ||| 加载失败：
Install failed: ||| 安装失败：
Loaded from ||| 已从以下位置加载
Update failed: ||| 更新失败：
Checking the download... ||| 正在校验下载文件…
Downloading update... {0}% ||| 正在下载更新… {0}%
Installing update... ||| 正在安装更新…
Launch options could not be opened ({0}). Changes will not be saved until the launcher is restarted. ||| 无法打开启动选项（{0}）。重启启动器之前，所做的更改不会保存。
Launch options could not be read ({0}). Changes will not be saved until the launcher is restarted. ||| 无法读取启动选项（{0}）。重启启动器之前，所做的更改不会保存。
Launch options could not be read ({0}). The file was kept as {1}. ||| 无法读取启动选项（{0}）。原文件已保留为 {1}。
The launch options file was damaged; it was kept as {0} and rewritten. ||| 启动选项文件已损坏。原文件已保留为 {0}，并已重新生成配置。
Unknown error ||| 未知错误
# Darner settings: drop-down values and the extra groups of the F1 menu page.
On ||| 开启
2x ||| 2 倍
3x ||| 3 倍
4x ||| 4 倍
5x ||| 5 倍
FSR 4 (experimental) ||| FSR 4（实验性）
1920x1080 (DLAA) ||| 1920x1080（DLAA）
Memory ||| 显存
Tools ||| 工具
Keyboard ||| 键盘
Gamepad ||| 手柄
DualSense (native) ||| DualSense（原生）
Left out ||| 省略
Run (slower, smears) ||| 运行（较慢，有拖影）
Every frame ||| 每帧
Every 4 frames ||| 每 4 帧
0% (off) ||| 0%（关闭）
10% ||| 10%
20% ||| 20%
30% ||| 30%
40% ||| 40%
50% ||| 50%
60% ||| 60%
70% ||| 70%
80% ||| 80%
90% ||| 90%
100% (max) ||| 100%（最大）
1 (off) ||| 1（关闭）
0 (off) ||| 0（关闭）
# FoxHound page: values filled by MainWindow.FoxHound.cs.
1080p class: Series S (lightest) ||| 1080p 档：Series S（最轻量）
1440p: Series X (tested) ||| 1440p：Series X（已测试）
4K: Series X profile ||| 4K：Series X 配置
Fullscreen (borderless) ||| 全屏（无边框）
Borderless window ||| 无边框窗口
Window with a title bar ||| 带标题栏的窗口
30 fps (the title's own) ||| 30 fps（游戏自带）
60 fps (experimental) ||| 60 fps（实验性）
Detail on demand ||| 按需加载细节
All detail loaded ||| 全部细节已加载
Normal ||| 普通
Above normal ||| 高于普通
Profile 1 ||| 配置文件 1
Profile 2 ||| 配置文件 2
Profile 3 ||| 配置文件 3
Profile 4 ||| 配置文件 4
Saved in {0}. FoxHound reads them when it starts. Keys this page does not show are kept as they are. ||| 已保存至 {0}。FoxHound 启动时会读取这些设置；本页未显示的键保持原样。
No FoxHound settings yet. Run Foxhound.exe once and choose its game folder; then these settings appear here. ||| 还没有 FoxHound 设置。请先运行一次 Foxhound.exe 并选择游戏文件夹，然后这些设置会显示在这里。
Check for updates ||| 检查更新
Custom Runner 1 ||| 自定义 runner 1
Custom Runner 2 ||| 自定义 runner 2
Custom Runner 3 ||| 自定义 runner 3
FRAME GENERATION ||| 帧生成
GAME EXE (game_scarlett_master.exe) ||| 游戏可执行文件 (game_scarlett_master.exe)
Prebuilt: Install last or Install old downloads leila.exe. Nothing is built. ||| 预编译文件：“安装最新版”或“安装旧版”会下载 leila.exe，不会编译任何内容。
Could not load the FoxHound releases: {0} ||| 无法加载 FoxHound 版本列表：{0}
(experimental) ||| （实验性）
(installed) ||| （已安装）
No releases with a foxhound zip were found. ||| 未找到包含 foxhound zip 的版本。
Choose a FoxHound release to download: ||| 选择要下载的 FoxHound 版本：
Install last downloads the newest stable FoxHound. Install old lets you pick any release, experimental ones included. ||| “安装最新版”下载最新的稳定版 FoxHound。“安装旧版”可选择任意版本，包括实验版。
Downloads the newest stable foxhound-windows-x64.zip. Experimental releases are not used. ||| 下载最新的稳定版 foxhound-windows-x64.zip。不会使用实验版。
Pick any FoxHound release, including experimental ones. ||| 选择任意 FoxHound 版本，包括实验版。
Darner Save ||| Darner 存档
VIctory Based Runners Save ||| 基于 VIctory 的运行器存档
Darner Mods ||| Darner 模组
VIctory Based Runners Mods ||| 基于 VIctory 的运行器模组
Works with the Victory based runners. ||| 适用于基于 Victory 的运行器。
No save folder yet. Run a Victory-based runner once; the folder is created automatically. ||| 尚无存档文件夹。运行一次基于 Victory 的运行器，文件夹会自动创建。
Found automatically: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| 自动查找：%LOCALAPPDATA%\victory\data\<TITLE_ID>\saves。每台电脑的 title ID 不同，启动器会为您查找。此处无法更改该文件夹。
%LOCALAPPDATA%\victory\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\victory\mods。缺失时启动器会自动创建。此处无法更改该文件夹。
# a problem in the question before a start: its title and what it says, each translated on its own
• {0}: {1} ||| • {0}：{1}
# Proton manager, Intel preset, notifications, and the slower-build warning
Manage Proton ||| 管理 Proton
Download a GE-Proton release, or delete one that is on this PC. ||| 下载一个 GE-Proton 版本，或删除这台电脑上已有的版本。
INTEL GRAPHICS ||| INTEL 显卡
Intel preset: Mesa's shader cache gets its own folder and 10 GB instead of 1 GB, and on a PC with a second graphics card the game runs on the Intel one. ||| Intel 预设：Mesa 的着色器缓存使用自己的文件夹，容量为 10 GB 而不是 1 GB；在有第二块显卡的电脑上，游戏在 Intel 显卡上运行。
No Intel graphics card was found on this PC: turned on, only the shader cache settings are set, and other drivers ignore them. ||| 这台电脑上没有找到 Intel 显卡：开启后只会设置着色器缓存，其他驱动会忽略这些设置。
This PC has an Intel graphics card and another one: turned on, the game runs on the Intel one. ||| 这台电脑有一块 Intel 显卡和另一块显卡：开启后，游戏在 Intel 显卡上运行。
This PC has an Intel graphics card: turned on, its shader cache gets more room. ||| 这台电脑有一块 Intel 显卡：开启后，它的着色器缓存有更多空间。
NOTIFICATIONS ||| 通知
Tell me when a port I follow on the Port Status page reaches another stage. ||| 当我在移植进度页面关注的移植进入新阶段时通知我。
Tell me when an installed runner has new commits. ||| 当已安装的运行器有新提交时通知我。
notify-send is not installed, so no notification can be shown. Install it with your package manager, e.g. sudo dnf install libnotify ||| 未安装 notify-send，因此无法显示通知。请用包管理器安装，例如 sudo dnf install libnotify
The launcher looks every 30 minutes while it is open. Follow a port with the Follow button on its card on the Port Status page. ||| 启动器打开时每 30 分钟检查一次。在移植进度页面的卡片上点击“关注”按钮即可关注一个移植。
★ Following ||| ★ 已关注
☆ Follow ||| ☆ 关注
Follow this build: a desktop notification says so when it reaches another stage. ||| 关注这个构建：它进入新阶段时会有桌面通知。
Loading the GE-Proton releases... ||| 正在加载 GE-Proton 版本...
ON THIS PC ||| 这台电脑上
No Proton build was found. ||| 没有找到 Proton 构建。
GE-PROTON RELEASES ||| GE-PROTON 版本
Installed ||| 已安装
In use · {0} ||| 使用中 · {0}
{0} is installed. Choose it in the Proton list. ||| {0} 已安装。请在 Proton 列表中选择它。
Could not install {0}: {1} ||| 无法安装 {0}：{1}
Delete {0} from this PC? ||| 从这台电脑删除 {0}？
{0} was deleted. ||| {0} 已删除。
Could not delete {0}: {1} ||| 无法删除 {0}：{1}
A download goes to {0}, where Steam and umu-run keep theirs. ||| 下载内容保存到 {0}，Steam 和 umu-run 也把它们的放在这里。
Could not load the GE-Proton releases: {0} ||| 无法加载 GE-Proton 版本：{0}
Downloading {0}: {n1}% ||| 正在下载 {0}：{1}%
Downloading {0}... ||| 正在下载 {0}...
Checking {0}... ||| 正在检查 {0}...
Unpacking {0}... ||| 正在解压 {0}...
{0} runs slower than {1}: {2}. ||| {0} 比 {1} 运行得慢：{2}。
average {0} fps, was {1} (-{n2}%); 1% low {3} fps, was {4} (-{n5}%) ||| 平均 {0} fps，之前 {1}（-{2}%）；1% 最低帧 {3} fps，之前 {4}（-{5}%）
average {0} fps, was {1} (-{n2}%) ||| 平均 {0} fps，之前 {1}（-{2}%）
1% low {0} fps, was {1} (-{n2}%) ||| 1% 最低帧 {0} fps，之前 {1}（-{2}%）
Measured by MangoHud over the sessions of each build. Other Game Settings or another place in the game change the frame rate too. ||| 由 MangoHud 在每个构建的会话中测得。其他游戏设置或游戏中的其他位置也会改变帧率。
Go back to {0} ||| 回到 {0}
Puts the build that ran faster in the game folder as darner.exe. The slower build stays kept. ||| 把运行更快的构建作为 darner.exe 放入游戏文件夹。较慢的构建仍会保留。
Its Proton "{0}" is no longer on this PC. Install it in Settings > Linux > Manage Proton, or press Update on the profile. ||| 它的 Proton“{0}”已不在这台电脑上。请在 设置 > Linux > 管理 Proton 中安装，或在配置档上点击更新。
# NVIDIA switches, the frame rate limit and the driver check
NVIDIA GRAPHICS ||| NVIDIA 显卡
Run on the NVIDIA card: on a PC with a second graphics card, the game and the shader preload run on the NVIDIA one. ||| 在 NVIDIA 显卡上运行：在有第二块显卡的电脑上，游戏和着色器预加载都在 NVIDIA 显卡上运行。
Smooth Motion: the driver adds a frame between every two frames of the game, for a smoother picture. RTX 40 series and newer. ||| Smooth Motion：驱动程序在游戏的每两帧之间插入一帧，让画面更流畅。适用于 RTX 40 系列及更新的显卡。
NVIDIA's driver does this itself (NVPRESENT_ENABLE_SMOOTH_MOTION). It can clash with an overlay such as MangoHud: turn one of them off if the picture breaks. ||| 这是 NVIDIA 驱动程序自身的功能（NVPRESENT_ENABLE_SMOOTH_MOTION）。它可能与 MangoHud 这类叠加层冲突：如果画面出错，请关闭其中一个。
The Intel preset is on and shows the game the Intel card only: turn it off to run the game on the NVIDIA card. ||| Intel 预设已开启，只向游戏显示 Intel 显卡：要在 NVIDIA 显卡上运行游戏，请关闭它。
This PC has an NVIDIA graphics card and another one: with the first switch on, the game runs on the NVIDIA one. ||| 这台电脑有一块 NVIDIA 显卡和另一块显卡：打开第一个开关后，游戏在 NVIDIA 显卡上运行。
The NVIDIA card is the only graphics card of this PC: the game runs on it already, so the first switch changes nothing. ||| NVIDIA 显卡是这台电脑唯一的显卡：游戏已经在它上面运行，所以第一个开关不会改变任何东西。
Frame rate limit: the game draws at most this many frames a second, which keeps frame times even: ||| 帧率限制：游戏每秒最多绘制这么多帧，使帧时间保持平稳：
A number from 10 to 1000. A limit a little under what the graphics card reaches gives the steadiest picture. ||| 10 到 1000 之间的数字。限制略低于显卡能达到的帧率时，画面最平稳。
NVIDIA driver ||| NVIDIA 驱动程序
The driver was updated but its old kernel part is still loaded: the game finds no graphics card until the PC is restarted. ||| 驱动程序已更新，但旧的内核部分仍在加载中：在重启电脑之前，游戏找不到显卡。
{0}, driver {1}. Drivers older than {2} can show frames out of order on Wayland: update the driver. ||| {0}，驱动程序 {1}。早于 {2} 的驱动程序在 Wayland 上可能会乱序显示帧：请更新驱动程序。
{0}, driver {1}. ||| {0}，驱动程序 {1}。
# NVIDIA and Performance cards, and the programs that hold the graphics memory
Switches for NVIDIA graphics cards. All are off until you turn them on, and each applies at the next start of the game. ||| 用于 NVIDIA 显卡的开关。在你打开之前全部是关闭的，每一项都从下次启动游戏时生效。
Optional ways to a steadier picture, for any graphics card. All are off until you turn them on, and each applies at the next start of the game. ||| 让画面更平稳的可选方法，适用于任何显卡。在你打开之前全部是关闭的，每一项都从下次启动游戏时生效。
Newest DLSS: a runner that uses DLSS gets its newest version in place of the one it came with. A sharper picture; it can cost a little speed on older cards. ||| 最新 DLSS：使用 DLSS 的 runner 会得到最新版本，而不是它自带的版本。画面更清晰；在较旧的显卡上可能会稍微降低速度。
Variable refresh off: G-Sync is not used for the game. For X11 desktops: on Wayland the desktop decides. ||| 关闭可变刷新率：游戏不使用 G-Sync。适用于 X11 桌面：在 Wayland 上由桌面决定。
Performance cores only: on a processor with fast and slow cores, the game runs on the fast ones only, which can stop stutter. ||| 仅使用性能核心：在同时有快核心和慢核心的处理器上，游戏只在快核心上运行，这可以消除卡顿。
Low input delay: at most one finished frame waits to be shown, so the game answers sooner. It can cost a little speed. ||| 低输入延迟：最多只有一帧已完成的画面等待显示，因此游戏响应更快。可能会稍微降低速度。
Wine's Wayland driver: the game draws straight to a Wayland desktop, without XWayland. Experimental; not used inside gamescope. ||| Wine 的 Wayland 驱动：游戏直接绘制到 Wayland 桌面，不经过 XWayland。实验性功能；在 gamescope 内不使用。
This processor has fast and slow cores: with Performance cores only on, the game runs on cores {0}. ||| 这个处理器有快核心和慢核心：打开“仅使用性能核心”后，游戏在核心 {0} 上运行。
This processor has one kind of core: Performance cores only changes nothing here. ||| 这个处理器只有一种核心：“仅使用性能核心”在这里不会改变任何东西。
No NVIDIA graphics card was found on this PC: the switches of this card do nothing here. ||| 在这台电脑上没有找到 NVIDIA 显卡：这张卡片里的开关在这里不起作用。
{0} of {1} GB already in use by other programs. Close programs that use the graphics card (browsers, video, other games) for a smoother game. The most is held by: {2}. ||| {1} GB 中已有 {0} GB 被其他程序占用。关闭使用显卡的程序（浏览器、视频、其他游戏）可让游戏更流畅。占用最多的是：{2}。
# lsfg-vk frame generation
Frame generation (lsfg-vk): shows this many frames for every frame the game draws, on any graphics card. Needs lsfg-vk and Lossless Scaling from Steam: ||| 帧生成（lsfg-vk）：游戏每绘制一帧就显示这么多帧，适用于任何显卡。需要 lsfg-vk 和 Steam 上的 Lossless Scaling：
2, 3 or 4. With 2, one frame is added between every two of the game. ||| 2、3 或 4。设为 2 时，在游戏的每两帧之间插入一帧。
Lighter frame generation: a faster model with a slightly worse picture, for a graphics card that is already busy. ||| 更轻量的帧生成：速度更快、画面略差的模型，适合已经很忙的显卡。
lsfg-vk is installed. It turns vertical sync on for the game, and an overlay such as MangoHud may show the wrong frame rate with it. ||| lsfg-vk 已安装。它会为游戏开启垂直同步，MangoHud 这类叠加层在使用它时可能显示错误的帧率。
lsfg-vk is not installed on this PC, so this switch does nothing yet. Get it from lsfg-vk.dev, and Lossless Scaling from Steam. ||| 这台电脑上没有安装 lsfg-vk，所以这个开关现在不起作用。请从 lsfg-vk.dev 获取它，并从 Steam 获取 Lossless Scaling。
# the lsfg-vk install button
Install lsfg-vk ||| 安装 lsfg-vk
Remove lsfg-vk ||| 移除 lsfg-vk
Lossless Scaling on Steam ||| Steam 上的 Lossless Scaling
Downloads the newest lsfg-vk release from builds.lsfg-vk.dev and unpacks it into ~/.local. Nothing needs sudo. ||| 从 builds.lsfg-vk.dev 下载最新的 lsfg-vk 版本并解压到 ~/.local。不需要 sudo。
Opens the Steam page of Lossless Scaling, which lsfg-vk takes its frame generation from. ||| 打开 Lossless Scaling 的 Steam 页面，lsfg-vk 的帧生成来自它。
Remove the lsfg-vk files the launcher unpacked into ~/.local? ||| 要移除启动器解压到 ~/.local 的 lsfg-vk 文件吗？
Download lsfg-vk from builds.lsfg-vk.dev and unpack it into ~/.local? ||| 要从 builds.lsfg-vk.dev 下载 lsfg-vk 并解压到 ~/.local 吗？
Its Vulkan layer is then loaded by every Vulkan program of yours, and stays idle until it is told to work. Nothing needs sudo, and the same button takes it away again. ||| 之后你的所有 Vulkan 程序都会加载它的 Vulkan 层，在被要求工作之前它保持空闲。不需要 sudo，同一个按钮可以再把它移除。
Looking for the newest lsfg-vk release... ||| 正在查找最新的 lsfg-vk 版本...
Could not install lsfg-vk: {0} ||| 无法安装 lsfg-vk：{0}
Could not remove lsfg-vk: {0} ||| 无法移除 lsfg-vk：{0}
lsfg-vk is installed, but Lossless Scaling was not found in a Steam library. Frame generation is left out of the start until it is installed from Steam. ||| lsfg-vk 已安装，但在 Steam 库中没有找到 Lossless Scaling。在从 Steam 安装它之前，启动游戏时不会使用帧生成。
# ---- CNF page, its community fix and game settings (from upstream)
GitHub ||| GitHub
Running... ||| 运行中...
1.5. Get Community Fix ||| 1.5. 获取社区补丁
3. Game settings ||| 3. 游戏设置
A community patch/fix for larp.exe, but it is not required. When you update the runner normally, you need to apply this patch again. ||| larp.exe 的社区补丁/修复，但不是必需的。正常更新 runner 后，需要重新应用此补丁。
(Patch applied) ||| （已应用补丁）
(Not applied, but not required) ||| （未应用，但不是必需的）
Install V ||| 安装 V
Delete Community fix ||| 删除社区补丁
Change game folder ||| 更改游戏文件夹
Pick the game folder. It is also the Game Folder in Settings, and game-dir.txt is rewritten with it. ||| 选择游戏文件夹。它同时也是设置中的 Game Folder，并会用它重写 game-dir.txt。
Choose the game folder ||| 选择游戏文件夹
Choose a fix release (newest first): ||| 选择一个修复版本（最新的在前）：
Choose a CNF release to download: ||| 选择要下载的 CNF 版本：
Download the normal runner first: 1. Get the runner. ||| 请先下载普通 runner：1. 获取 runner。
Not applied yet. Click Install V. ||| 尚未应用。请点击“安装 V”。
Puts back the normal larp.exe (larp-original.exe). Works only while the fix is applied. ||| 恢复普通的 larp.exe（larp-original.exe）。仅在已应用补丁时可用。
Pipeline / shared cache for CNF ||| CNF 的管线/共享缓存
Mods for CNF may not work yet. This has not been tested. ||| CNF 的模组可能暂时无法使用，尚未测试。
%LOCALAPPDATA%\CNF-Larp\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\CNF-Larp\mods。如果缺失，启动器会创建它。此处无法更改该文件夹。
Found automatically: %LOCALAPPDATA%\CNF-Larp\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| 自动查找：%LOCALAPPDATA%\CNF-Larp\data\<TITLE_ID>\saves。每台电脑的标题 ID 不同，因此启动器会自动为你查找。此处无法更改该文件夹。
Not found yet. Start CNF once so its data\TITLE_ID\saves folder is created, then press Refresh. ||| 尚未找到。请先启动一次 CNF 以创建 data\TITLE_ID\saves 文件夹，然后点击 Refresh。
Not found yet. Start CNF once, so its data\TITLE_ID folder is made, then open this page again. ||| 尚未找到。请先启动一次 CNF 以创建 data\TITLE_ID 文件夹，然后重新打开此页面。
Play Series S ||| 运行 Series S
Play Series X ||| 运行 Series X
Wait until CNF has finished. ||| 请等待 CNF 完成。
Set the Game Folder in Settings first. game-dir.txt is written with it. ||| 请先在设置中设置 Game Folder，game-dir.txt 将据此写入。
Install downloads larp.zip, extracts it and writes game-dir.txt with your Game Folder. Play runs series-s.cmd or series-x.cmd. ||| Install 会下载 larp.zip 并解压，同时用你的 Game Folder 写入 game-dir.txt。Play 会运行 series-s.cmd 或 series-x.cmd。
Downloads the newest larp.zip. ||| 下载最新的 larp.zip。
Could not load the CNF releases: {0} ||| 无法加载 CNF 版本：{0}
Could not load the fix releases: {0} ||| 无法加载修复版本：{0}
Could not read the CNF release page: {0} ||| 无法读取 CNF 发布页面：{0}
Could not read the fix releases: {0} ||| 无法读取修复版本：{0}
Failed to delete the CNF cache: {0} ||| 无法删除 CNF 缓存：{0}
Not written: {0} ||| 未写入：{0}
Install failed (is the game still running?): {0} ||| 安装失败（游戏是否仍在运行？）：{0}
Delete failed (is the game still running?): {0} ||| 删除失败（游戏是否仍在运行？）：{0}
Downloading larp.zip... ||| 正在下载 larp.zip...
No Windows fix was found in the releases. ||| 发布中未找到适用于 Windows 的修复。
No releases with a larp.zip were found. ||| 未找到包含 larp.zip 的发布。
Pick any release. ||| 选择任意发布。
CNF Mods Folder ||| CNF 模组文件夹
CNF Save folder ||| CNF 存档文件夹
The options of the game's F10 menu. Each change is written to settings.ini. ||| 游戏 F10 菜单的选项。每次更改都会写入 settings.ini。
F9 shows the performance panel (frame rate and time, memory); F10 the settings menu: the upscaler (DLSS or FSR) with its mode and sharpening, frame generation (by DLSS or FSR) and Reflex, kept for the next launch. ||| F9 显示性能面板（帧率、时间、内存）；F10 显示设置菜单：超分辨率（DLSS 或 FSR）及其模式和锐化、帧生成（DLSS 或 FSR）和 Reflex，并保留到下次启动。
Install from a zip file ||| 从 zip 文件安装
Original CNF ||| 原版 CNF
original CNF build ||| 原版 CNF 构建
Larpcity (Community) ||| Larpcity (Community)
Community CNF-Larp ||| 社区 CNF-Larp
Check manually added CNF ||| 检查手动添加的 CNF
Move CNF folder ||| 移动 CNF 文件夹
Set default folder ||| 设置默认文件夹
Pick a CNF-Larp folder you put in place yourself. Updates, the shared cache and the saves then use that folder. ||| 选择你自己放置的 CNF-Larp 文件夹。之后的更新、共享缓存和存档都将使用该文件夹。
Move the whole CNF-Larp folder to another place. Updates, the shared cache and the saves then use the new place. ||| 将整个 CNF-Larp 文件夹移动到其他位置。之后的更新、共享缓存和存档都将使用新位置。
Use the standard CNF-Larp folder in your AppData again. Files are not moved. ||| 重新使用 AppData 中的标准 CNF-Larp 文件夹。文件不会被移动。
Original CNF save folder ||| 原版 CNF 存档文件夹
Larpcity (Community) save folder ||| 社区 CNF-Larp 存档文件夹
Original CNF Mods Folder ||| Original CNF 模组文件夹
Larpcity (Community) Mods Folder ||| Larpcity (Community) 模组文件夹
Could not connect to git.gtahub.st. The site may be blocked on your network or temporarily unavailable. Check your internet connection (or try a different network), then try again. ||| 无法连接到 git.gtahub.st。该网站可能在你的网络中被屏蔽，或暂时无法访问。请检查网络连接（或尝试其他网络）后重试。
This folder does not look like CNF-Larp. Pick the folder that contains bin\larp.exe, series-s.cmd or series-x.cmd. ||| 此文件夹看起来不像 CNF-Larp。请选择包含 bin\larp.exe、series-s.cmd 或 series-x.cmd 的文件夹。
CNF is not installed here, so there is nothing to move. ||| 此处未安装 CNF，因此没有可移动的内容。
The CNF-Larp folder will be moved to a new place. Moving it can break system settings that point to the old folder, for example shortcuts or links. Continue carefully? ||| CNF-Larp 文件夹将被移动到新位置。移动可能会破坏指向旧文件夹的系统设置，例如快捷方式或链接。请谨慎继续吗？
Pick a place outside the CNF-Larp folder. ||| 请选择 CNF-Larp 文件夹之外的位置。
A folder named CNF-Larp already exists in {0}. Pick another place. ||| {0} 中已存在名为 CNF-Larp 的文件夹。请选择其他位置。
Preparing the move... ||| 正在准备移动...
Moving CNF-Larp: {0}% ({1} of {2}) ||| 正在移动 CNF-Larp：{0}%（{1} / {2}）
Could not move CNF-Larp: {0} ||| 无法移动 CNF-Larp：{0}
CNF-Larp was moved to: {0} ||| CNF-Larp 已移动到：{0}
Choose the CNF-Larp folder ||| 选择 CNF-Larp 文件夹
Choose where to move CNF-Larp ||| 选择 CNF-Larp 的移动位置
Pick a runner. Its install, Play, game settings and log show under the cards. ||| 选择一个运行器。它的安装、开始游戏、游戏设置和日志会显示在卡片下方。
Downloads the newest release. ||| 下载最新版本。
Pick a zip of the runner that is on this PC already. ||| 选择这台电脑上已有的运行器 zip。
Found automatically: %LOCALAPPDATA%\CNF-Larp-Community\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| 自动查找：%LOCALAPPDATA%\CNF-Larp-Community\data\<TITLE_ID>\saves。每台电脑的游戏 ID 都不同，所以启动器会替你查找。此处无法更改该文件夹。
%LOCALAPPDATA%\CNF-Larp-Community\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\CNF-Larp-Community\mods。缺失时启动器会创建它。此处无法更改该文件夹。
Folder: ||| 文件夹：
Install downloads a FULL build from github.com/larpcity/larp, extracts it and writes game-dir.txt with your Game Folder. Play runs series-s.cmd or series-x.cmd. ||| 安装会从 github.com/larpcity/larp 下载 FULL 版本，解压并将你的游戏文件夹写入 game-dir.txt。开始游戏会运行 series-s.cmd 或 series-x.cmd。
Could not connect to github.com. Check your internet connection, then try again. ||| 无法连接到 github.com。请检查网络连接，然后重试。
The download of the original CNF cannot be reached. Larpcity (Community) is the same runner, kept up by the community on GitHub. ||| 无法访问原版 CNF 的下载。Larpcity (Community) 是同一个运行器，由社区在 GitHub 上维护。
Install Larpcity (Community) instead? ||| 改为安装 Larpcity (Community)？
Installed (manual install). ||| 已安装（手动安装）。
New commits: ||| 新提交：
Update available: {0} ||| 有可用更新：{0}
Tell me when an installed runner has new commits or a new release. Runners with an update get an Update badge in the sidebar either way. ||| 已安装的运行器有新提交或新版本时通知我。无论如何，有更新的运行器都会在侧边栏显示“更新”标记。
# ---- ported from upstream v2.5.0: Auto Save, Export/Import, MFG Unlocker, Pre-launch tips, Discord RPC
Discord RPC: OFF ||| Discord RPC：关闭
Discord RPC: ON ||| Discord RPC：开启
Show Pre-launch Tips: ON ||| 显示启动前提示：开启
Show Pre-launch Tips: OFF ||| 显示启动前提示：关闭
Don't show this again ||| 不再显示
Darner Mods Folder ||| Darner 模组文件夹
VIctory Based Runners Mods Folder ||| VIctory 系列运行器模组文件夹
Not installed for any runner. ||| 未安装到任何运行器。
Auto Save ||| 自动存档
Re-Save ||| 恢复存档
Darner Save folder ||| Darner 存档文件夹
VIctory Based Runners Save folder ||| VIctory 系列运行器存档文件夹
Choose at least one runner. ||| 请至少选择一个运行器。
This backup stays the same from now on, however often you install. To bring your current save back, press Re-Save. ||| 此后无论安装多少次，此备份都保持不变。要恢复当前存档，请按 Re-Save。
VIctory Based Runners ||| 基于 VIctory 的运行器
Installed for: {0} ||| 已安装到：{0}
Latest version: {0} ||| 最新版本：{0}
Up to date ({0}). ||| 已是最新（{0}）。
Only Install "Update" if you have a full build! ||| 只有在已安装完整版时才安装 "Update"！
Export/Import Save ||| 导出/导入存档
Export Save ||| 导出存档
Import Save ||| 导入存档
Choose the runner whose save you want to export. ||| 请选择要导出存档的运行器。
No installed runner has a saves folder yet. ||| 已安装的运行器中尚无存档文件夹。
Exported {0}. ||| 已导出 {0}。
Do not select a sub-folder or a parent folder of the saves folder. You must select the saves folder itself. ||| 请勿选择存档文件夹的子文件夹或父文件夹，必须直接选择存档文件夹本身。
Name this save ||| 为此存档命名
Give the save a name: ||| 请为存档命名：
A save with this name already exists. ||| 已存在同名存档。
Imported {0}. ||| 已导入 {0}。
Export failed: {0} ||| 导出失败：{0}
Import failed: {0} ||| 导入失败：{0}
The folder must be named "saves". Choose the saves folder itself. ||| 文件夹必须名为 "saves"。请选择存档文件夹本身。
The name contains characters that are not allowed in a file name. ||| 名称包含文件名中不允许的字符。
Choose folder ||| 选择文件夹
MFG Unlocker for Nvidia ||| 适用于 Nvidia 的 MFG Unlocker
Unlocks Multi Frame Generation for Nvidia cards. It does NOT work on AMD cards! ||| 为 Nvidia 显卡解锁多帧生成。AMD 显卡无法使用！
Install MFG Unlocker into: ||| 将 MFG Unlocker 安装到：
Could not read the MFG Unlocker release page: {0} ||| 无法读取 MFG Unlocker 发布页面：{0}
The newest release has no MFGUnlocker zip. ||| 最新版本没有 MFGUnlocker 压缩包。
Could not read the MFG Unlocker releases: {0} ||| 无法读取 MFG Unlocker 的发布版本：{0}
No MFG Unlocker release with a zip was found. ||| 未找到带压缩包的 MFG Unlocker 版本。
Choose an MFG Unlocker version to download: ||| 选择要下载的 MFG Unlocker 版本：
Install an older MFG Unlocker ||| 安装较早的 MFG Unlocker 版本
Delete winmm.dll from: {0}? Other mods are not touched. ||| 从 {0} 删除 winmm.dll？其他模组不会受影响。
Could not install MFG Unlocker: {0} ||| 无法安装 MFG Unlocker：{0}
(newest) ||| （最新）
Which runner's saves do you want to bring back? ||| 要恢复哪个 runner 的存档？
There is no saves.old backup to bring back yet. A backup is made the first time you press Install. ||| 尚没有可恢复的 saves.old 备份。第一次点击 Install 时会创建备份。
Choose a save in the list first. ||| 请先在列表中选择一个存档。
Loading saves... ||| 正在加载存档...
No saves in the list yet. ||| 列表中暂无存档。
Install save ||| 安装存档
Could not delete everything: {0} ||| 无法全部删除：{0}
""";
}
