// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Services;

// English text ||| Turkish text. {0}, {1}: any text; {n0}: a number. Lines starting with # are comments.
public static partial class Localizer
{
    private const string TrData = """
# ---- helper profile, logs, sessions page
Shader cache of Wine's helper programs ||| Wine yardımcı programlarının shader önbelleği
The driver's shader cache is off for explorer.exe and xalia.exe, so the game keeps its cache file. ||| Sürücünün shader önbelleği explorer.exe ve xalia.exe için kapalı; böylece oyun kendi önbellek dosyasını korur.
Wine's helper programs (explorer.exe, xalia.exe) each take one of the driver's shader cache files at a start. The game can then get another file than last time and compile its shaders again. A driver profile switches the cache off for those two. ||| Wine'ın yardımcı programları (explorer.exe, xalia.exe) her başlatmada sürücünün shader önbellek dosyalarından birini alır. Oyun o zaman geçen seferkinden farklı bir dosya alabilir ve shader'larını yeniden derleyebilir. Bir sürücü profili bu ikisi için önbelleği kapatır.
~/.nv/nvidia-application-profiles-rc could not be read, so the launcher leaves it alone. The README says what to add by hand. ||| ~/.nv/nvidia-application-profiles-rc okunamadı, bu yüzden launcher ona dokunmuyor. README elle ne eklenmesi gerektiğini anlatır.
Add the profile ||| Profili ekle
Add a profile to NVIDIA's settings file (~/.nv/nvidia-application-profiles-rc) that switches the shader cache off for Wine's explorer.exe and xalia.exe? ||| NVIDIA'nın ayar dosyasına (~/.nv/nvidia-application-profiles-rc), Wine'ın explorer.exe ve xalia.exe programları için shader önbelleğini kapatan bir profil eklensin mi?
What is in the file stays, and a copy of it as it is now is kept beside it. It applies from the next start of the game. ||| Dosyadaki her şey kalır ve şimdiki halinin bir kopyası yanında saklanır. Oyunun bir sonraki başlatmasından itibaren geçerlidir.
LOGS ||| GÜNLÜKLER
Show every line in the logs, also the ones every start prints that say nothing about the game (Proton looking for SteamVR, game fixes that were skipped). ||| Günlüklerdeki her satırı göster; her başlatmanın yazdığı ve oyun hakkında bir şey söylemeyenler de dahil (SteamVR'ı arayan Proton, atlanan oyun düzeltmeleri).
Every run that was started from this launcher: when, with what, how long, how fast and how it ended. The newest is on top. ||| Bu launcher'dan başlatılan her çalıştırma: ne zaman, neyle, ne kadar sürdü, ne kadar hızlıydı ve nasıl bitti. En yenisi en üsttedir.
No sessions yet. Each run is written down from now on. ||| Henüz oturum yok. Bundan sonra her çalıştırma kaydedilir.
{n0} sessions, {1} played ||| {n0} oturum, {1} oynandı
1 session, {0} played ||| 1 oturum, {0} oynandı
Started ||| Başlangıç
Runner ||| Runner
Profile ||| Profil
Length ||| Süre
How it ended ||| Nasıl bitti
Error code {n0} ||| Hata kodu {n0}
Stopped ||| Durduruldu
Ended well ||| Sorunsuz bitti
{0} · with a preload ||| {0} · ön yüklemeli
The newest {n0} are shown. ||| En yeni {n0} tanesi gösteriliyor.
The frame rates are measured by MangoHud: turn it on in Settings > Linux. ||| FPS değerlerini MangoHud ölçer: Ayarlar > Linux bölümünden açın.
Frame rates are measured on Linux only (by MangoHud). ||| FPS yalnızca Linux'ta (MangoHud ile) ölçülür.
# ---- shader cache check
A shader preload is running on the Darner page. Wait for it to finish, or press Stop there, then start the game. ||| Darner sayfasında bir shader ön yüklemesi çalışıyor. Bitmesini bekleyin veya orada «Durdur»a basın, sonra oyunu başlatın.
A shader preload is running on the Darner page. Wait for it to finish, or press Stop there, then save the profile. ||| Darner sayfasında bir shader ön yüklemesi çalışıyor. Bitmesini bekleyin veya orada «Durdur»a basın, sonra profili kaydedin.
Darner is running. Stop it on the Darner page first. ||| Darner çalışıyor. Önce Darner sayfasında durdurun.
NVIDIA shader cache ||| NVIDIA shader önbelleği
{0} GB, far over its limit of 4 GB: the game can then build its shaders anew for minutes at every start. Emptying it costs one slow start. ||| {0} GB, 4 GB sınırının çok üzerinde: oyun her başlatmada shader'larını dakikalarca yeniden oluşturabilir. Boşaltmak bir yavaş başlatmaya mal olur.
{0} GB of compiled shaders (the limit is 4 GB). ||| {0} GB derlenmiş shader (sınır 4 GB).
Empty it ||| Boşalt
Stop the game first: the driver is using its shader cache. ||| Önce oyunu durdurun: sürücü shader önbelleğini kullanıyor.
Empty the NVIDIA shader cache? ||| NVIDIA shader önbelleği boşaltılsın mı?
The next start of the game is slow once, while the driver fills it again. Nothing else is lost. ||| Sürücü önbelleği yeniden doldururken oyunun bir sonraki başlatması bir kez yavaş olur. Başka hiçbir şey kaybolmaz.
# ---- sessions, profiles, background preload
Darner build ||| Darner derlemesi
Compare builds ||| Derlemeleri karşılaştır
Hide the comparison ||| Karşılaştırmayı gizle
How each build ran: its sessions, the time played and, with MangoHud, the frame rate. ||| Her derlemenin nasıl çalıştığı: oturumları, oynanan süre ve MangoHud ile saniyedeki kare sayısı.
No sessions yet. Each run with Darner is written down from now on. ||| Henüz oturum yok. Bundan sonra Darner ile her çalıştırma kaydedilir.
Sessions ||| Oturumlar
Played ||| Oynanan süre
Average fps ||| Ortalama FPS
1% low ||| En düşük %1
Ended with an error ||| Hatayla bitti
Last played ||| Son oynama
under a minute ||| bir dakikadan az
{n0} h {n1} min ||| {n0} sa {n1} dk
{n0} min ||| {n0} dk
The frame rates are measured by MangoHud: turn it on in Settings > Linux. Runs shorter than 2 minutes and runs that preloaded are left out of them. The build in use is green. ||| FPS değerlerini MangoHud ölçer: Ayarlar > Linux bölümünden açın. 2 dakikadan kısa çalıştırmalar ve shader ön yüklemesi yapanlar hesaba katılmaz. Kullanılan derleme yeşildir.
Frame rates are measured on Linux only (by MangoHud). The build in use is green. ||| FPS yalnızca Linux'ta (MangoHud ile) ölçülür. Kullanılan derleme yeşildir.
Preload new builds in the background ||| Yeni derlemeleri arka planda önceden yükle
A build you install or add is preloaded right away, without starting the game, so it is ready when you play. Stop ends a preload. ||| Kurduğunuz veya eklediğiniz derleme, oyunu başlatmadan hemen önceden yüklenir; böylece oynarken hazır olur. «Durdur» ön yüklemeyi bitirir.
Preloading in the background: {0} ({n1} more waiting) ||| Arka planda önceden yükleniyor: {0} ({n1} tane daha bekliyor)
Preloading in the background: {0} ||| Arka planda önceden yükleniyor: {0}
Preload ||| Önceden yükle
Waiting ||| Bekliyor
This build waits for its preload: it starts when nothing else is running. ||| Bu derleme ön yüklemesini bekliyor: başka bir şey çalışmadığında başlar.
Makes this build's shaders in the background, without starting the game. Takes several minutes; Stop ends it. ||| Bu derlemenin shader'larını oyunu başlatmadan arka planda oluşturur. Birkaç dakika sürer; «Durdur» bitirir.
Profiles ||| Profiller
A profile keeps a runner with its start tools and, for Darner, the build and its Game Settings. Play puts all of it in place and starts the game. ||| Bir profil, bir runner'ı başlatma araçlarıyla ve Darner için derlemeyi ve oyun ayarlarını saklar. «Oyna» hepsini uygular ve oyunu başlatır.
No profiles yet. Set the launcher up the way you want to play, then save it here. ||| Henüz profil yok. Launcher'ı oynamak istediğiniz gibi ayarlayın, sonra buraya kaydedin.
Save the current setup as a profile ||| Geçerli kurulumu profil olarak kaydet
Puts this profile's runner, build, Game Settings and start tools in place and starts the game. ||| Bu profilin runner'ını, derlemesini, oyun ayarlarını ve başlatma araçlarını uygular ve oyunu başlatır.
Saves what is set up right now into this profile. ||| Şu anda ayarlı olanı bu profile kaydeder.
Gives this profile another name. ||| Bu profile başka bir ad verir.
Deletes this profile. Builds and settings stay as they are. ||| Bu profili siler. Derlemeler ve ayarlar olduğu gibi kalır.
New profile ||| Yeni profil
Runner: ||| Runner:
The profile keeps what is set up right now: the start tools of Settings > Linux and, for Darner, the build in use and its Game Settings. ||| Profil şu anda ayarlı olanı saklar: Ayarlar > Linux'taki başlatma araçlarını ve Darner için kullanılan derlemeyi ve oyun ayarlarını.
Install a runner first: a profile is saved from a setup that can start the game. ||| Önce bir runner kurun: profil, oyunu başlatabilen bir kurulumdan kaydedilir.
There is a profile named "{0}" already. Press Update on it, or choose another name. ||| «{0}» adında bir profil zaten var. Onda «Güncelle»ye basın veya başka bir ad seçin.
Save what is set up right now into "{0}"? ||| Şu anda ayarlı olan «{0}» profiline kaydedilsin mi?
Rename the profile ||| Profili yeniden adlandır
Delete the profile "{0}"? ||| «{0}» profili silinsin mi?
"{0}" was not started. {1} ||| «{0}» başlatılmadı. {1}
Stop the game (or the preload) first. ||| Önce oyunu (veya ön yüklemeyi) durdurun.
Its build "{0}" is no longer kept. Choose a build on the Darner page and press Update on the profile. ||| «{0}» derlemesi artık saklanmıyor. Darner sayfasında bir derleme seçin ve profilde «Güncelle»ye basın.
darner.exe is not installed yet. Click Install on the Darner page. ||| darner.exe henüz kurulu değil. Darner sayfasında «Kur»a tıklayın.
There is no runner "{0}" any more. ||| «{0}» runner'ı artık yok.
The build "{0}" was not put in use. ||| «{0}» derlemesi kullanıma alınmadı.
Its Game Settings could not be written: {0} ||| Oyun ayarları yazılamadı: {0}
# ---- builds, checks, start tools, report (longer patterns first)
Build in use ||| Kullanılan derleme
Every darner.exe you install, add or keep in the game folder as darner-NAME.exe is listed here under its own name. Choosing one puts it in the game folder as darner.exe. ||| Kurduğunuz, eklediğiniz veya oyun klasöründe darner-AD.exe olarak tuttuğunuz her darner.exe burada kendi adıyla listelenir. Birini seçmek onu oyun klasörüne darner.exe olarak koyar.
Manage builds ||| Derlemeleri yönet
Hide the list ||| Listeyi gizle
Roll back ||| Öncekine dön
Add a build from a file ||| Dosyadan derleme ekle
Keeps a darner.exe you built or downloaded yourself as a build you can switch to. ||| Kendi derlediğiniz veya indirdiğiniz bir darner.exe'yi, geçiş yapabileceğiniz bir derleme olarak saklar.
Shows every build with its notes, to rename or delete one. ||| Her derlemeyi notlarıyla gösterir; yeniden adlandırabilir veya silebilirsiniz.
No build in the game folder: choose one ||| Oyun klasöründe derleme yok: birini seçin
Back to the build that was in use before: {0} ||| Daha önce kullanılan derlemeye dön: {0}
{0}   ·   preloaded {1}   ·   last played {2} ||| {0}   ·   önceden yüklendi: {1}   ·   son oynama: {2}
{0}   ·   not preloaded yet   ·   last played {1} ||| {0}   ·   henüz önceden yüklenmedi   ·   son oynama: {1}
{0}   ·   preloaded {1} ||| {0}   ·   önceden yüklendi: {1}
{0}   ·   not preloaded yet ||| {0}   ·   henüz önceden yüklenmedi
In use ||| Kullanımda
Preloaded {0} ||| Önceden yüklendi: {0}
Not preloaded yet ||| Henüz önceden yüklenmedi
Last played {0}, {n1} min ||| Son oynama: {0}, {n1} dk
Last started {0} ||| Son başlatma: {0}
Release ||| Sürüm
Found in the game folder ||| Oyun klasöründe bulundu
Added from a file ||| Dosyadan eklendi
Use ||| Kullan
Puts this build in the game folder as darner.exe. ||| Bu derlemeyi oyun klasörüne darner.exe olarak koyar.
Mark as preloaded ||| Önceden yüklendi olarak işaretle
For a build whose shaders you preloaded before the launcher kept track: it is not asked about again. ||| Shader'larını launcher kayıt tutmaya başlamadan önce yüklediğiniz bir derleme için: bir daha sorulmaz.
Not preloaded ||| Önceden yüklenmedi
Takes the mark away, for when the shader cache was cleared or the graphics driver changed. ||| İşareti kaldırır; shader önbelleği temizlendiğinde veya ekran kartı sürücüsü değiştiğinde kullanın.
Rename ||| Yeniden adlandır
Gives this build another name. ||| Bu derlemeye başka bir ad verir.
The build in use cannot be deleted here. ||| Kullanılan derleme buradan silinemez.
Deletes the kept copy of this build. ||| Bu derlemenin saklanan kopyasını siler.
Stop the game before switching to another build. ||| Başka bir derlemeye geçmeden önce oyunu durdurun.
"{0}" has not been preloaded on this PC yet. Its first start needs a shader preload, which takes several minutes. ||| "{0}" bu bilgisayarda henüz önceden yüklenmedi. İlk başlatması birkaç dakika süren bir shader ön yüklemesi gerektirir.
Switch to it? ||| Bu derlemeye geçilsin mi?
Could not switch to this build: {0} ||| Bu derlemeye geçilemedi: {0}
Rename the build ||| Derlemeyi yeniden adlandır
Name: ||| Ad:
Delete the kept copy of "{0}"? ||| "{0}" derlemesinin saklanan kopyası silinsin mi?
Choose the darner.exe builds to keep ||| Saklanacak darner.exe derlemelerini seçin
"{0}" has not been preloaded on this PC yet. Without a preload the game makes its shaders while you play, which stutters. ||| "{0}" bu bilgisayarda henüz önceden yüklenmedi. Ön yükleme olmadan oyun shader'larını siz oynarken oluşturur ve bu takılmalara yol açar.
Preload the shaders first? It takes several minutes, then the game starts. ||| Önce shader'lar yüklensin mi? Birkaç dakika sürer, sonra oyun başlar.
You changed Game Settings but did not save them, so the game would start with the old ones. ||| Oyun ayarlarını değiştirdiniz ama kaydetmediniz; oyun eski ayarlarla başlayacak.
Save them now? ||| Şimdi kaydedilsin mi?
Installed: {0} (build {1}) ||| Kurulu: {0} (derleme {1})
No darner.exe in the game folder. Click Install, or Use on a build. ||| Oyun klasöründe darner.exe yok. Kur'a veya bir derlemede Kullan'a tıklayın.
Starting the preload ||| Ön yükleme başlatılıyor
Step 1 of 3: translating shaders ||| Adım 1/3: shader'lar çevriliyor
Step 2 of 3: building pipelines ||| Adım 2/3: pipeline'lar oluşturuluyor
Step 3 of 3: storing the pipelines the game loads first ||| Adım 3/3: oyunun ilk yüklediği pipeline'lar saklanıyor
Done. ||| Tamamlandı.
Reading what earlier runs left. The first count can take a minute to show. ||| Önceki çalıştırmalardan kalanlar okunuyor. İlk sayımın görünmesi bir dakika sürebilir.
{0} of {1} files · about a minute left for this step ||| {0} / {1} dosya · bu adım için yaklaşık bir dakika kaldı
{0} of {1} files · about {n2} min left for this step ||| {0} / {1} dosya · bu adım için yaklaşık {n2} dk kaldı
{0} of {1} files ||| {0} / {1} dosya
{0} of {1} pipelines · about a minute left for this step ||| {0} / {1} pipeline · bu adım için yaklaşık bir dakika kaldı
{0} of {1} pipelines · about {n2} min left for this step ||| {0} / {1} pipeline · bu adım için yaklaşık {n2} dk kaldı
{0} of {1} pipelines ||| {0} / {1} pipeline
Checks ||| Denetimler
What the launcher checks before a start: graphics driver, Direct3D 12, DXC, graphics memory, other runners. ||| Launcher'ın başlatmadan önce denetledikleri: ekran kartı sürücüsü, Direct3D 12, DXC, ekran kartı belleği, diğer runner'lar.
✕  Checks: {n0} problem ||| ✕  Denetimler: {n0} sorun
✕  Checks: {n0} problems ||| ✕  Denetimler: {n0} sorun
!  Checks: {n0} to know ||| !  Denetimler: {n0} bilgi
✓  Checks passed ||| ✓  Denetimler başarılı
Checks before a start ||| Başlatma öncesi denetimler
Check again ||| Yeniden denetle
Working... ||| Çalışıyor...
Fix ||| Düzelt
umu-run is installed: it starts the runners through Proton. ||| umu-run kurulu: runner'ları Proton üzerinden başlatır.
umu-run was not found. ||| umu-run bulunamadı.
"{0}" is not on this PC yet: umu-run downloads it at the first start, which takes a few minutes. ||| "{0}" henüz bu bilgisayarda yok: umu-run onu ilk başlatmada indirir, bu birkaç dakika sürer.
Vulkan graphics driver ||| Vulkan ekran kartı sürücüsü
Could not be checked: vulkaninfo is not installed (package vulkan-tools). ||| Denetlenemedi: vulkaninfo kurulu değil (vulkan-tools paketi).
Only a software renderer was found ({0}): the graphics card's Vulkan driver is not installed or not working. ||| Yalnızca yazılım tabanlı bir işleyici bulundu ({0}): ekran kartının Vulkan sürücüsü kurulu değil veya çalışmıyor.
No Vulkan device was found: install your graphics card's Vulkan driver. ||| Vulkan aygıtı bulunamadı: ekran kartınızın Vulkan sürücüsünü kurun.
The Wine prefix does not exist yet: it is set up at the first start (about ten seconds). ||| Wine ön eki henüz yok: ilk başlatmada oluşturulur (yaklaşık on saniye).
d3d12.dll or d3d12core.dll is missing from the Wine prefix: choose a current GE-Proton in Settings > Linux, or Reset the prefix there. ||| Wine ön ekinde d3d12.dll veya d3d12core.dll eksik: Ayarlar > Linux'ta güncel bir GE-Proton seçin veya ön eki orada sıfırlayın.
The prefix has Wine's own D3D12, which the runners cannot use ("no D3D12 device"): choose a current GE-Proton in Settings > Linux. ||| Ön ekte Wine'ın kendi D3D12'si var ve runner'lar bunu kullanamaz ("no D3D12 device"): Ayarlar > Linux'ta güncel bir GE-Proton seçin.
vkd3d-proton is in the Wine prefix. ||| vkd3d-proton Wine ön ekinde.
Installed in the Wine prefix. ||| Wine ön ekine kurulu.
Not in the Wine prefix. Darner does not need it; the VIctory forks build their overlay shaders with it. ||| Wine ön ekinde yok. Darner buna ihtiyaç duymaz; VIctory fork'ları overlay shader'larını bununla derler.
Install it ||| Kur
DXC shader compiler ||| DXC shader derleyicisi
dxcompiler.dll and dxil.dll are installed. ||| dxcompiler.dll ve dxil.dll kurulu.
Not installed: the runner cannot build its shaders and the screen stays black. ||| Kurulu değil: runner shader'larını derleyemez ve ekran siyah kalır.
Download DXC ||| DXC'yi indir
Graphics memory ||| Ekran kartı belleği
Could not be read from nvidia-smi. ||| nvidia-smi'den okunamadı.
{0} of {1} GB already in use by other programs. Close programs that use the graphics card (browsers, video, other games) for a smoother game. ||| {1} GB'ın {0} GB'ı başka programlar tarafından kullanılıyor. Daha akıcı bir oyun için ekran kartını kullanan programları (tarayıcılar, video, diğer oyunlar) kapatın.
{0} of {1} GB already in use by other programs. ||| {1} GB'ın {0} GB'ı başka programlar tarafından kullanılıyor.
Disk space ||| Disk alanı
Could not be read for the shader cache. ||| Shader önbelleği için okunamadı.
{n0} GB free for the shader cache. Compiled shaders cannot be kept: free some space. ||| Shader önbelleği için {n0} GB boş. Derlenen shader'lar saklanamaz: yer açın.
{n0} GB free for the shader cache. A full preload can take several GB. ||| Shader önbelleği için {n0} GB boş. Tam bir ön yükleme birkaç GB tutabilir.
{n0} GB free for the shader cache. ||| Shader önbelleği için {n0} GB boş.
No other runner open ||| Açık başka runner yok
Nothing else is using the graphics card's memory for the game. ||| Oyun için ekran kartı belleğini kullanan başka bir şey yok.
Another runner is open ||| Başka bir runner açık
{0} is still running: the graphics card has no memory for two. ||| {0} hâlâ çalışıyor: ekran kartında ikisi için bellek yok.
Stop it ||| Durdur
The checks found a problem: ||| Denetimler bir sorun buldu:
The checks found {n0} problems: ||| Denetimler {n0} sorun buldu:
The Checks button has a fix for the ones the launcher can fix. Start anyway? ||| Denetimler düğmesinde, launcher'ın düzeltebildikleri için bir düzeltme var. Yine de başlatılsın mı?
START THE GAME WITH ||| OYUNU ŞUNLARLA BAŞLAT
MangoHud: an overlay with the frame rate, frame times and the load of the processor and graphics card. ||| MangoHud: kare hızını, kare sürelerini ve işlemci ile ekran kartı yükünü gösteren bir katman.
GameMode: asks the system for its performance settings while the game runs. ||| GameMode: oyun çalışırken sistemden performans ayarlarını ister.
gamescope: runs the game in its own display session, with these options: ||| gamescope: oyunu kendi görüntü oturumunda şu seçeneklerle çalıştırır:
gamescope's own options, for example: -f (fullscreen), -W 2560 -H 1440 (output size), -r 120 (refresh rate). ||| gamescope'un kendi seçenekleri, örneğin: -f (tam ekran), -W 2560 -H 1440 (çıkış boyutu), -r 120 (yenileme hızı).
Not installed, so left out of the start: {0}. Install with your package manager, e.g. sudo dnf install {1} ||| Kurulu değil, bu yüzden başlatmaya dahil edilmedi: {0}. Paket yöneticinizle kurun, örn. sudo dnf install {1}
Saved as soon as you switch them. They apply to every runner at its next start. Inside gamescope, MangoHud is shown by gamescope itself (--mangoapp). ||| Değiştirdiğiniz anda kaydedilir. Her runner'a bir sonraki başlatmasında uygulanır. gamescope içinde MangoHud'u gamescope'un kendisi gösterir (--mangoapp).
Saved as soon as you switch them. They apply to every runner at its next start. ||| Değiştirdiğiniz anda kaydedilir. Her runner'a bir sonraki başlatmasında uygulanır.
Save report ||| Rapor kaydet
Writes a file with the last run, the checks and the end of this log: what is needed to find out why a start went wrong. ||| Son çalıştırmayı, denetimleri ve bu günlüğün sonunu içeren bir dosya yazar: bir başlatmanın neden başarısız olduğunu bulmak için gerekenler.
- New Update available ||| Yeni güncelleme var
Minimize ||| Küçült
Maximize / Restore ||| Büyüt / Geri yükle
Close ||| Kapat
Github Page ||| GitHub sayfası
Home ||| Ana sayfa
Launch ||| Başlat
Save ||| Kayıtlar
Mods ||| Modlar
Port Status ||| Port durumu
Runners ||| Runner'lar
Settings ||| Ayarlar
Language ||| Dil
A new launcher update is available ||| Yeni bir launcher güncellemesi mevcut
Questions & Requests? ||| Sorular ve istekler?
Click here ||| Buraya tıkla
Rename this runner ||| Bu runner'ı yeniden adlandır
Launch options for this runner ||| Bu runner için başlatma seçenekleri
Runner Status ||| Runner durumu
Please select a runner ||| Lütfen bir runner seçin
Runner Settings ||| Runner ayarları
GPU: Off ||| GPU: Kapalı
Console: OFF ||| Konsol: KAPALI
Console: N/A ||| Konsol: Yok
Choose your graphics card (AMD, Nvidia, or Off). When Off, recommended settings are disabled. ||| Ekran kartınızı seçin (AMD, Nvidia veya Kapalı). Kapalıyken önerilen ayarlar devre dışı kalır.
Click to cycle between Xbox Series X, Xbox Series S, and OFF for this runner. ||| Bu runner için Xbox Series X, Xbox Series S ve KAPALI arasında geçiş yapmak için tıklayın.
↻  Update Source ||| ↻  Kaynağı güncelle
Download or update the runner's source with git. Nothing is built or run. ||| Runner'ın kaynağını git ile indirin veya güncelleyin. Hiçbir şey derlenmez veya çalıştırılmaz.
Install / Update ||| Kur / Güncelle
⚙  Build ||| ⚙  Derle
Build the source that is already downloaded. The source is not updated. ||| Zaten indirilmiş kaynağı derleyin. Kaynak güncellenmez.
▶  Launch Game ||| ▶  Oyunu başlat
Emulator version: - ||| Emülatör sürümü: -
Emulator version: not installed ||| Emülatör sürümü: kurulu değil
Emulator version: unknown ||| Emülatör sürümü: bilinmiyor
Emulator version: {0} ||| Emülatör sürümü: {0}
Source: {0} · not built yet ||| Kaynak: {0} · henüz derlenmedi
Source: {0} · built: {1} ||| Kaynak: {0} · derlendi: {1}
Game Folder and Game Exe are not selected. Please select them in Settings. ||| Oyun klasörü ve oyun exe'si seçilmedi. Lütfen Ayarlar'dan seçin.
Send ||| Gönder
Git is unavailable ||| Git kullanılamıyor
Downloaded, not built ||| İndirildi, derlenmedi
Not installed ||| Kurulu değil
Checking for updates... ||| Güncellemeler kontrol ediliyor...
Source newer than build ||| Kaynak, derlemeden daha yeni
Up to date ||| Güncel
New update available ||| Yeni güncelleme var
Could not check for updates ||| Güncellemeler kontrol edilemedi
Best with Both ||| En iyisi: İkisi de
Best with AMD ||| En iyisi: AMD
Best with Nvidia ||| En iyisi: Nvidia
Best with Unknown ||| En iyisi: Bilinmiyor
Custom GitHub Repository ||| Özel GitHub deposu
Green: Runner is installed and up to date. ||| Yeşil: Runner kurulu ve güncel.
Red: Runner repository was deleted or is no longer working. ||| Kırmızı: Runner deposu silinmiş veya artık çalışmıyor.
Yellow: New source upstream (Update Source), or downloaded but not built yet (Build). ||| Sarı: Üst akışta yeni kaynak var (Kaynağı güncelle) ya da indirildi ama henüz derlenmedi (Derle).
Yellow: Runner is installed, but an update is available. ||| Sarı: Runner kurulu, ama bir güncelleme var.
Black: Runner is not built yet. ||| Siyah: Runner henüz derlenmedi.
Black: Runner is not installed yet. ||| Siyah: Runner henüz kurulu değil.
Welcome to Americas Launcher ||| Americas Launcher'a hoş geldiniz
Install a runner, choose your settings and launch your own copy of the game. The Launcher is free and will always remain free. ||| Bir runner kurun, ayarlarınızı seçin ve oyunun kendi kopyanızı başlatın. Launcher ücretsizdir ve her zaman ücretsiz kalacaktır.
Quick Play ||| Hızlı oyun
Start setup ||| Kurulumu başlat
Check Update ||| Güncellemeyi kontrol et
Build ||| Derle
Play ||| Oyna
Update ||| Güncelle
Quick Play settings ||| Hızlı oyun ayarları
Change Settings ||| Ayarları değiştir
New Setup ||| Yeni kurulum
Delete Setup ||| Kurulumu sil
Planned / Future Updates ||| Planlanan / gelecek güncellemeler
•  More launcher languages will be added over time (English, Russian, Spanish, French, Turkish, Polish, Portuguese and Simplified Chinese are already available). ||| •  Zamanla daha fazla launcher dili eklenecek (İngilizce, Rusça, İspanyolca, Fransızca, Türkçe, Lehçe, Portekizce ve Basitleştirilmiş Çince zaten mevcut).
•  The Kelvaroq runner will be added. It is still being built by its own developer and will be added here once it is published. ||| •  Kelvaroq runner'ı eklenecek. Hâlâ geliştiricisi tarafından yapılıyor ve yayınlandığında buraya eklenecek.
•  Runner updates will be supported, and the launcher will be kept up to date with them. ||| •  Runner güncellemeleri desteklenecek ve launcher bunlarla güncel tutulacak.
Release Notes ||| Sürüm notları
Buy me a coffee ||| Bana bir kahve ısmarla
Runner: {0}. Check Update, Build, then Play. ||| Runner: {0}. Güncellemeyi kontrol et, derle, sonra oyna.
Set up once: pick a runner and its settings. After that it is just Check Update, Build and Play. ||| Bir kez kurun: bir runner ve ayarlarını seçin. Bundan sonra yalnızca Güncellemeyi kontrol et, Derle ve Oyna.
Darner has nothing to build: Update downloads darner.exe. ||| Darner'ın derlenecek bir şeyi yok: Güncelle, darner.exe'yi indirir.
Setup saved. Press Check Update. ||| Kurulum kaydedildi. Güncellemeyi kontrol et'e basın.
This setup uses the build "{0}". There is nothing to update. ||| Bu kurulum "{0}" derlemesini kullanıyor. Güncellenecek bir şey yok.
The build "{0}" is no longer kept. Use the gear > New Setup. ||| "{0}" derlemesi artık saklanmıyor. Dişli > Yeni kurulum'u kullanın.
Checking... ||| Kontrol ediliyor...
darner.exe is not downloaded yet. Press Update. ||| darner.exe henüz indirilmedi. Güncelle'ye basın.
A new release is available ({0}). Press Update. ||| Yeni bir sürüm var ({0}). Güncelle'ye basın.
A new release is available. Press Update. ||| Yeni bir sürüm var. Güncelle'ye basın.
Up to date. ||| Güncel.
Not installed yet. Press Update to download it, then Build. ||| Henüz kurulu değil. İndirmek için Güncelle'ye, sonra Derle'ye basın.
This Custom Runner has no GitHub URL yet. Use the gear > Change Settings. ||| Bu Özel Runner'ın henüz bir GitHub adresi yok. Dişli > Ayarları değiştir'i kullanın.
Could not read the latest release. ||| En son sürüm okunamadı.
Could not check (offline or git missing). ||| Kontrol edilemedi (çevrimdışı veya git yok).
Could not check: {0} ||| Kontrol edilemedi: {0}
Rename runner ||| Runner'ı yeniden adlandır
Name for this Custom Runner: ||| Bu Özel Runner için ad:
OK ||| Tamam
Cancel ||| İptal
Next ||| İleri
1. Choose the runner for Quick Play: ||| 1. Hızlı oyun için runner'ı seçin:
Darner: DLSS settings ||| Darner: DLSS ayarları
{0}: Custom Runner settings ||| {0}: Özel Runner ayarları
{0}: Recommended settings & Launch options ||| {0}: Önerilen ayarlar ve başlatma seçenekleri
Save and finish setup ||| Kaydet ve kurulumu bitir
Save and close ||| Kaydet ve kapat
Enter the GitHub URL of this Custom Runner first. ||| Önce bu Özel Runner'ın GitHub adresini girin.
Delete the Quick Play setup? Installed runners and their settings are kept. ||| Hızlı oyun kurulumu silinsin mi? Kurulu runner'lar ve ayarları korunur.
Start a new setup? It replaces the current one. ||| Yeni bir kurulum başlatılsın mı? Mevcut kurulumun yerini alır.
  by TrustNo1-Coder |||   by TrustNo1-Coder
Formerly Nvidia - VIctory: renamed to Darner, but it still runs the same. Best with Nvidia. Install downloads the newest darner.exe from the Darner releases on Codefloe; Play with Framegen starts it and shows its log below. ||| Eski adı Nvidia - VIctory: Darner olarak yeniden adlandırıldı, ama aynı şekilde çalışıyor. En iyisi: Nvidia. Kur, Codefloe'deki Darner sürümlerinden en yeni darner.exe'yi indirir; Play with Framegen bunu başlatır ve günlüğünü aşağıda gösterir.
1. Get the runner ||| 1. Runner'ı al
Install ▾ ||| Kur ▾
Install last ||| Son sürümü kur
Install old ||| Eski sürümü kur
Downloads the newest darner.exe. ||| En yeni darner.exe'yi indirir.
Install last downloads the newest darner.exe. Install old lets you pick an earlier release. Both ask where to save it. ||| Son sürümü kur en yeni darner.exe'yi indirir. Eski sürümü kur daha önceki bir sürümü seçmenizi sağlar. İkisi de nereye kaydedileceğini sorar.
Pick an earlier release of darner.exe, for when the newest one is broken. ||| En yeni sürüm bozuksa darner.exe'nin önceki bir sürümünü seçin.
Install an older version ||| Eski bir sürümü kur
Choose a release of darner.exe to download: ||| İndirmek için bir darner.exe sürümü seçin:
Loading releases... ||| Sürümler yükleniyor...
Could not load the releases: {0} ||| Sürümler yüklenemedi: {0}
No releases with a darner.exe were found. ||| darner.exe içeren hiçbir sürüm bulunamadı.
{0}  (installed) ||| {0}  (kurulu)
Install old ||| Eski sürümü kur
Check for updates ||| Güncellemeleri kontrol et
Checks whether the runner has a newer release. ||| Runner'ın daha yeni bir sürümü olup olmadığını kontrol eder.
2. Play ||| 2. Oyna
Play with Framegen ||| Framegen ile oyna
Starts the downloaded darner.exe. ||| İndirilen darner.exe'yi başlatır.
Stop ||| Durdur
3. DLSS settings ||| 3. DLSS ayarları
The same settings as the game's F1 menu, saved to darner-settings.txt (only these are changed; the rest of the file stays as it is). Applies at the next start. ||| Oyunun F1 menüsüyle aynı ayarlar, darner-settings.txt dosyasına kaydedilir (yalnızca bunlar değişir; dosyanın geri kalanı olduğu gibi kalır). Bir sonraki başlatmada uygulanır.
To change these settings, install the Darner runner and run the game once. The settings file is created automatically when it runs. ||| Bu ayarları değiştirmek için Darner runner'ını kurun ve oyunu bir kez çalıştırın. Ayar dosyası çalıştığında otomatik oluşturulur.
FRAME GENERATION ||| KARE ÜRETİMİ
FRAME GEN TYPE ||| KARE ÜRETİM TÜRÜ
FRAME RATE CAP ||| KARE HIZI SINIRI
CONSOLE ||| KONSOL
SERIES X PICTURE ||| SERIES X GÖRÜNTÜSÜ
SERIES S PICTURE (sets the DLSS mode) ||| SERIES S GÖRÜNTÜSÜ (DLSS modunu ayarlar)
DLSS MODEL ||| DLSS MODELİ
MFG Unlocker (mod, RTX 20/30) ||| MFG Unlocker (mod, RTX 20/30)
A mod, not from this project: DLSS frame generation on RTX 20 and 30 cards. ||| Bu projeden olmayan bir mod: RTX 20 ve 30 kartlarında DLSS kare üretimi.
FPS at the top ||| Üstte FPS
Shows the frame rate at the top of the picture. ||| Kare hızını görüntünün üstünde gösterir.
Stats panel (F3) ||| İstatistik paneli (F3)
The stats panel in the game. ||| Oyundaki istatistik paneli.
Fullscreen (no border) ||| Tam ekran (kenarlıksız)
Mouse capture ||| Fare yakalama
Mouse and keyboard ||| Fare ve klavye
Plays with mouse and keyboard (F1 > KEY BINDINGS in the game changes the keys). ||| Fare ve klavyeyle oynanır (oyunda F1 > KEY BINDINGS tuşları değiştirir).
Keybinds ||| Tuş atamaları
Preload shaders (next start only) ||| Shader'ları önceden yükle (yalnızca bir sonraki başlatmada)
Makes every shader before the game starts: takes a while, maybe a long time. Done once, at the next Play with Framegen. ||| Oyun başlamadan önce her shader'ı oluşturur: biraz, belki uzun sürer. Bir kez yapılır, bir sonraki Framegen ile oynamada.
Other settings ||| Diğer ayarlar
The rest of the game's F1 menu: picture tweaks, controls and performance switches. Saved with the same Save button. ||| Oyunun F1 menüsünün geri kalanı: görüntü ince ayarları, kontroller ve performans anahtarları. Aynı Kaydet düğmesiyle kaydedilir.
Save settings ||| Ayarları kaydet
Tip: once you are inside the game, press F1 to open the game's own settings menu (DLSS, frame generation, frame rate cap and more). ||| İpucu: oyunun içindeyken, oyunun kendi ayarlar menüsünü açmak için F1'e basın (DLSS, kare üretimi, kare hızı sınırı ve daha fazlası).
Log ||| Günlük
Installed: {0} (release {1}) ||| Kurulu: {0} (sürüm {1})
Installed: {0} ||| Kurulu: {0}
Not installed yet. Click Install. ||| Henüz kurulu değil. Kur'a tıklayın.
Downloading darner.exe... ||| darner.exe indiriliyor...
Downloading darner.exe... {n0}% ||| darner.exe indiriliyor... %{n0}
Downloading darner.exe... {n0} MB ||| darner.exe indiriliyor... {n0} MB
Install failed: {0} ||| Kurulum başarısız: {0}
Latest release: {0}. The installed version is unknown: click Install to update. ||| En son sürüm: {0}. Kurulu sürüm bilinmiyor: güncellemek için Kur'a tıklayın.
Up to date (release {0}). ||| Güncel (sürüm {0}).
An update is available ({0} -> {1}). Click Install to update. ||| Bir güncelleme var ({0} -> {1}). Güncellemek için Kur'a tıklayın.
Could not check (offline?). ||| Kontrol edilemedi (çevrimdışı mı?).
Loaded from {0} ||| {0} konumundan yüklendi
Saved. Applies at the next start of darner.exe. ||| Kaydedildi. darner.exe'nin bir sonraki başlatmasında uygulanır.
Could not save: {0} ||| Kaydedilemedi: {0}
Choose the folder with your game files and exe ||| Oyun dosyalarınızın ve exe'nin bulunduğu klasörü seçin
darner.exe must be downloaded into the folder where your game files and the game's exe are (the folder that contains game_scarlett_master.exe). ||| darner.exe, oyun dosyalarınızın ve oyunun exe'sinin bulunduğu klasöre indirilmelidir (game_scarlett_master.exe'nin bulunduğu klasör).
Next, choose that folder. ||| Ardından bu klasörü seçin.
Mouse and keyboard defaults (Darner) ||| Fare ve klavye varsayılanları (Darner)
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. They are saved in bindings.ini in {0}. ||| "Fare ve klavye" seçeneğini açın ve kaydedin. Oyunda tuşları değiştirmek için F1 > Tuş atamaları (fare ve klavye) yolunu izleyin. {0} içindeki bindings.ini dosyasına kaydedilirler.
Sensitivity ||| Hassasiyet
Move up ||| Yukarı hareket
Move down ||| Aşağı hareket
Move left ||| Sola hareket
Move right ||| Sağa hareket
Right trigger (RT) ||| Sağ tetik (RT)
Left trigger (LT) ||| Sol tetik (LT)
Left bumper (LB) ||| Sol tampon (LB)
Right bumper (RB) ||| Sağ tampon (RB)
Left stick click (LS) ||| Sol analog tıklama (LS)
Right stick click (RS) ||| Sağ analog tıklama (RS)
Menu ||| Menü
View ||| Görünüm
D-pad up ||| D-pad yukarı
D-pad down ||| D-pad aşağı
D-pad left ||| D-pad sol
D-pad right ||| D-pad sağ
Data is fetched live from  ||| Veriler canlı olarak şuradan alınır:
Loading... ||| Yükleniyor...
Refresh ||| Yenile
Overall progress · closest effort to playable ||| Genel ilerleme · oynanabilirliğe en yakın çaba
Top 3 avg: --% ||| İlk 3 ort.: --%
Top 3 avg: {0}% · Reached: {1} ||| İlk 3 ort.: %{0} · Ulaşılan: {1}
Story progress ||| Hikâye ilerlemesi
Rendering ||| Render
Performance ||| Performans
Stability ||| Kararlılık
What changed ||| Neler değişti
Click any runner to open its GitHub repository in your browser. ||| Tarayıcınızda GitHub deposunu açmak için herhangi bir runner'a tıklayın.
Open GitHub ↗ ||| GitHub'ı aç ↗
Standalone program. Opens its GitHub repository. ||| Bağımsız program. GitHub deposunu açar.
Report a test ||| Test bildir
Failed to load: {0} ||| Yüklenemedi: {0}
All Victory-based runners support this page. ||| Tüm Victory tabanlı runner'lar bu sayfayı destekler.
Save folder ||| Kayıt klasörü
Found automatically: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Otomatik bulundu: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. Oyun kimliği her bilgisayarda farklıdır, bu yüzden launcher bunu sizin için bulur. Klasör buradan değiştirilemez.
Open save folder ||| Kayıt klasörünü aç
No save folder yet. Install the Darner runner and run the game once; the folder is created automatically. ||| Henüz kayıt klasörü yok. Darner runner'ını kurun ve oyunu bir kez çalıştırın; klasör otomatik oluşturulur.
Only works with the Darner based runner. ||| Yalnızca Darner tabanlı runner ile çalışır.
Mods folder ||| Mod klasörü
%LOCALAPPDATA%\darner\mods. The launcher creates it if it is missing. The runner loads every .dll in it at the next start. The folder cannot be changed here. ||| %LOCALAPPDATA%\darner\mods. Eksikse launcher bunu oluşturur. Runner bir sonraki başlatmada içindeki her .dll dosyasını yükler. Klasör buradan değiştirilemez.
Open mods folder ||| Mod klasörünü aç
No mods are installed. ||| Hiçbir mod kurulu değil.
Installed in the mods folder: {0} ||| Mod klasöründe kurulu: {0}
The mods folder could not be created: {0} ||| Mod klasörü oluşturulamadı: {0}
Open folder ||| Klasörü aç
Could not open the folder: {0} ||| Klasör açılamadı: {0}
Configure your game directory, executable path, storage, and launcher updates. ||| Oyun dizinini, exe yolunu, depolamayı ve launcher güncellemelerini yapılandırın.
Check for Updates ||| Güncellemeleri kontrol et
Auto Update: OFF ||| Otomatik güncelleme: KAPALI
Auto Update: ON ||| Otomatik güncelleme: AÇIK
Current version ||| Geçerli sürüm
Current version: v{0} ||| Geçerli sürüm: v{0}
Update Now ||| Şimdi güncelle
Game Folder ||| Oyun klasörü
Select Game Folder ||| Oyun klasörünü seç
Game Executable ||| Oyun exe'si
Select Game Exe ||| Oyun exe'sini seç
Custom Runners ||| Özel runner'lar
Three slots for your own runners. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| Kendi runner'larınız için üç yuva. GitHub deposunun adresini sonunda .git olmadan girin. Örnek: https://github.com/Marvisak/VIctory
Recommended Settings & Launch Options ||| Önerilen ayarlar ve başlatma seçenekleri
What each runner's project recommends (pick your GPU on the Launch screen) and your own extra arguments and variables for it. Yours win over the recommended ones. ||| Her runner projesinin önerdikleri (Başlat ekranında ekran kartınızı seçin) ve buna ait kendi ek argümanlarınız ve değişkenleriniz. Sizinkiler önerilenlerin yerine geçer.
Recommended settings ||| Önerilen ayarlar
Recommended settings: ON ||| Önerilen ayarlar: AÇIK
Recommended settings: OFF ||| Önerilen ayarlar: KAPALI
Launch options ||| Başlatma seçenekleri
RUNNER ||| RUNNER
EXTRA ARGUMENTS ||| EK ARGÜMANLAR
Added after the runner's own arguments, e.g. --console series-s ||| Runner'ın kendi argümanlarından sonra eklenir, ör. --console series-s
ENVIRONMENT VARIABLES ||| ORTAM DEĞİŞKENLERİ
Name ||| Ad
Value ||| Değer
Remove ||| Kaldır
None yet. Add one, or paste a list of NAME=value lines. ||| Henüz yok. Bir tane ekleyin veya NAME=value satırlarından oluşan bir liste yapıştırın.
+ Add ||| + Ekle
Add a variable ||| Değişken ekle
Paste list ||| Listeyi yapıştır
Add NAME=value lines from the clipboard ||| Panodan NAME=value satırları ekle
Copy list ||| Listeyi kopyala
Copy these variables as NAME=value lines ||| Bu değişkenleri NAME=value satırları olarak kopyala
Remove all ||| Tümünü kaldır
Remove every variable for this runner ||| Bu runner için tüm değişkenleri kaldır
Storage & Cache ||| Depolama ve önbellek
Installed runners, the pipeline / shader cache and custom folders. Cool Start resets everything. ||| Kurulu runner'lar, pipeline / shader önbelleği ve özel klasörler. Cool Start her şeyi sıfırlar.
Cool Start (Reset) ||| Cool Start (Sıfırla)
Delete all runners, cache, and Americas Launcher local files to start fresh ||| Baştan başlamak için tüm runner'ları, önbelleği ve Americas Launcher yerel dosyalarını sil
Refresh Sizes ||| Boyutları yenile
Custom Directories ||| Özel dizinler
Runners Folder ||| Runner klasörü
Browse... ||| Gözat...
Reset ||| Sıfırla
Pipeline Cache ||| Pipeline önbelleği
Pipeline / Shader Cache ||| Pipeline / shader önbelleği
Delete Cache ||| Önbelleği sil
Installed Runners ||| Kurulu runner'lar
Delete ||| Sil
Review Before Build: OFF ||| Derlemeden önce incele: KAPALI
Review Before Build: ON ||| Derlemeden önce incele: AÇIK
Splits Install / Update into Update Source (downloads the runner with git, builds and runs nothing) and Build (builds the downloaded source without updating it), so a runner's new code can be checked before it is built. ||| Kur / Güncelle'yi, Kaynağı güncelle (runner'ı git ile indirir, hiçbir şey derlemez veya çalıştırmaz) ve Derle (indirilen kaynağı güncellemeden derler) olarak böler; böylece runner'ın yeni kodu derlenmeden önce incelenebilir.
Select Custom Runners Directory ||| Özel runner'lar dizinini seç
Select Custom Pipeline / Shader Cache Directory ||| Özel pipeline / shader önbellek dizinini seç
Select the game folder ||| Oyun klasörünü seçin
Select the game exe (Game.exe) ||| Oyun exe'sini seçin (Game.exe)
Recommended settings are disabled for Darner (the runner manages its own settings). ||| Darner için önerilen ayarlar devre dışı (runner kendi ayarlarını yönetir).
GPU is set to Off — recommended settings are disabled. ||| GPU kapalı olarak ayarlandı — önerilen ayarlar devre dışı.
This runner has no recommended settings. ||| Bu runner'ın önerilen ayarı yok.
Arguments: {0} ||| Argümanlar: {0}
Environment variables: none. ||| Ortam değişkenleri: yok.
Environment variables: ||| Ortam değişkenleri:
No runners are installed yet. Install one on the Launch page first. ||| Henüz hiçbir runner kurulu değil. Önce Başlat sayfasından birini kurun.
Nothing to paste: copy lines like NAME=value first. ||| Yapıştırılacak bir şey yok: önce NAME=value gibi satırlar kopyalayın.
Nothing to copy yet. ||| Henüz kopyalanacak bir şey yok.
Copied {n0} variable(s) to the clipboard. ||| {n0} değişken panoya kopyalandı.
Could not copy: {0} ||| Kopyalanamadı: {0}
Not saved: {0} ||| Kaydedilmedi: {0}
Saved. No launch options. It starts normally. ||| Kaydedildi. Başlatma seçeneği yok. Normal şekilde başlar.
No launch options. It starts normally. ||| Başlatma seçeneği yok. Normal şekilde başlar.
Saved. {n0} variable(s), arguments: {1}. ||| Kaydedildi. {n0} değişken, argümanlar: {1}.
Saved. {n0} variable(s). ||| Kaydedildi. {n0} değişken.
{n0} variable(s), arguments: {1}. ||| {n0} değişken, argümanlar: {1}.
{n0} variable(s). ||| {n0} değişken.
Add a name. ||| Bir ad ekleyin.
A name cannot contain =. ||| Bir ad = içeremez.
This name is already in a row above. ||| Bu ad yukarıdaki bir satırda zaten var.
Checking for updates... ||| Güncellemeler kontrol ediliyor...
No releases published yet (current: v{0}). ||| Henüz yayınlanmış sürüm yok (geçerli: v{0}).
Update available: {0} (current: v{1}). ||| Güncelleme var: {0} (geçerli: v{1}).
You are up to date (v{0}). ||| Güncelsiniz (v{0}).
Latest release: {0} (current: v{1}). ||| En son sürüm: {0} (geçerli: v{1}).
Could not check for updates: {0} ||| Güncellemeler kontrol edilemedi: {0}
Update failed: {0} ||| Güncelleme başarısız: {0}
Update {0} found, but its download is not ready yet. ||| Güncelleme {0} bulundu, ama indirmesi henüz hazır değil.
Updating to {0}... the launcher restarts by itself. ||| {0} sürümüne güncelleniyor... launcher kendi kendini yeniden başlatır.
Updating to {0}: {1} ||| {0} sürümüne güncelleniyor: {1}
Auto Update failed: {0} ||| Otomatik güncelleme başarısız: {0}
Downloading update... ||| Güncelleme indiriliyor...
Extracting update... ||| Güncelleme çıkarılıyor...
Restarting launcher... ||| Launcher yeniden başlatılıyor...
Downloading update... {0}% ||| Güncelleme indiriliyor... %{0}
Checking the download... ||| İndirme kontrol ediliyor...
Installing update... ||| Güncelleme kuruluyor...
Error ||| Hata
Cool Start (Clean Reset) ||| Cool Start (Temiz sıfırlama)
Cool Start will delete all installed runners (Victory / XCL), pipeline/shader cache, and reset Americas Launcher local files. ||| Cool Start, kurulu tüm runner'ları (Victory / XCL), pipeline/shader önbelleğini siler ve Americas Launcher yerel dosyalarını sıfırlar.
Are you sure you want to start fresh? ||| Baştan başlamak istediğinizden emin misiniz?
Cool Start complete. All runners and local files have been reset. ||| Cool Start tamamlandı. Tüm runner'lar ve yerel dosyalar sıfırlandı.
Cool Start failed: {0} ||| Cool Start başarısız: {0}
Remove all {n0} environment variable(s) for {1}? ||| {1} için tüm {n0} ortam değişkeni kaldırılsın mı?
Remove all variables ||| Tüm değişkenleri kaldır
Failed to delete pipeline cache: {0} ||| Pipeline önbelleği silinemedi: {0}
Failed to delete {0}: {1} ||| {0} silinemedi: {1}
No GitHub URL is set for this runner yet. ||| Bu runner için henüz bir GitHub adresi ayarlanmadı.
Could not open browser: {0} ||| Tarayıcı açılamadı: {0}
Before you launch ||| Başlatmadan önce
Before the game starts: ||| Oyun başlamadan önce:
• The Pipeline option no longer exists. The game already collects its cache while you play. By the second or third time you play, the pipelines are built. ||| • Pipeline seçeneği artık yok. Oyun önbelleğini oynarken zaten toplar. İkinci veya üçüncü oynayışta pipeline'lar oluşturulmuş olur.
• The Xbox Series S / X option does not work with some runners. If you get a black screen or a crash, try the other Xbox Series version. ||| • Xbox Series S / X seçeneği bazı runner'larla çalışmaz. Siyah ekran veya çökme alırsanız diğer Xbox Series sürümünü deneyin.
• Using each runner's recommended settings is advised. You can see the recommended settings and what they do in Settings. ||| • Her runner'ın önerilen ayarlarını kullanmanız önerilir. Önerilen ayarları ve ne işe yaradıklarını Ayarlar'da görebilirsiniz.
What limits FPS (F2) ||| Kare hızını ne sınırlıyor (F2)
A line at the top says what holds the frame rate back (the card, the CPU, shaders still being made) and what may help. F2 turns it on or off while you play. ||| Üstteki bir satır kare hızını neyin sınırladığını (kart, işlemci, hâlâ üretilen shader'lar) ve neyin yardımcı olabileceğini gösterir. F2, oynarken bunu açar veya kapatır.
Controls ||| Kontroller
Auto: Controller prompts, keyboard ones when mouse and keyboard is on. Gamepad, DualSense: Controllers only. Keyboard: The game always sees the keyboard and mouse. ||| Otomatik: Kontrolcü ipuçları; fare ve klavye açıkken klavye ipuçları. Gamepad, DualSense: Yalnızca kontrolcüler. Klavye: Oyun her zaman klavye ve fareyi görür.
Vehicle auto-center ||| Araç otomatik ortalama
On: The game swings the camera back behind a vehicle you drive. Off: The camera stays where you turned it. ||| Açık: Oyun, sürdüğünüz aracın arkasına kamerayı geri döndürür. Kapalı: Kamera çevirdiğiniz yerde kalır.
English keyboard ||| İngilizce klavye
On: An english keyboard layout is used in the game window, so another language input does not take the keys. ||| Açık: Oyun penceresinde İngilizce klavye düzeni kullanılır, böylece başka bir dil girişi tuşları almaz.
GPU (part of its name) ||| GPU (adının bir parçası)
Which graphics card runs the game, on a pc with more than one. Auto lets windows and the game pick. ||| Birden fazla ekran kartı olan bir bilgisayarda oyunu hangi kartın çalıştıracağı. Otomatik, Windows ve oyunun seçmesine izin verir.
Frame gen paused in movies ||| Kare üretimi filmlerde duraklatılır
On: Frame generation pauses while the game plays a movie. In the world the game works on a movie nearly every frame, so on may leave frame generation off the whole time. ||| Açık: Oyun bir film oynatırken kare üretimi duraklar. Dünyada oyun neredeyse her karede bir film üzerinde çalışır, bu yüzden açık bırakılırsa kare üretimi sürekli kapalı kalabilir.
Force 3x on RTX 40 (mod) ||| RTX 40'ta 3x'i zorla (mod)
RTX 40: 3x DLSS frame gen through MFG unlocker (a mod). No flip metering on RTX 40: Pacing is less even than 2x. If the card gives fewer, 2x stays. Applies at next start. ||| RTX 40: MFG unlocker (bir mod) üzerinden 3x DLSS kare üretimi. RTX 40'ta flip ölçümü yok: Akış 2x'ten daha az düzenli. Kart daha azını verirse 2x kalır. Bir sonraki başlatmada uygulanır.
Light estimate ||| Işık tahmini
Light for places the game lights with its ray tracing, made without it. Higher is brighter in shade. Off: None, so rooms and shadows are darker. ||| Oyunun ışın izlemesiyle aydınlattığı yerler için ışık; onsuz yapılır. Daha yüksek, gölgede daha parlak. Kapalı: Yok, bu yüzden odalar ve gölgeler daha karanlık olur.
Gray shadow lift ||| Gri gölge yükseltme
Brightens dark scene pixels before the interface. 0% is off, 100% is the maximum gray lift. Applies live and saves without restarting. ||| Arayüzden önce karanlık sahne piksellerini aydınlatır. %0 kapalı, %100 en yüksek gri yükseltmedir. Canlı uygulanır ve yeniden başlatmadan kaydedilir.
Neutral probe light ||| Nötr sonda ışığı
On: Plain gray light where the light estimate has none, in place of a coloured cast. No effect with ray tracing on or light estimate off. ||| Açık: Işık tahmininin olmadığı yerlerde renkli ton yerine düz gri ışık. Işın izleme açıkken veya ışık tahmini kapalıyken etkisi yoktur.
Reflection estimate ||| Yansıma tahmini
On: Reflections get a stand-in for what they would show, in place of the sky. It can take odd colours: Off if reflections look wrong. ||| Açık: Yansımalara, gökyüzü yerine gösterecekleri şeyin yer tutucusu verilir. Garip renkler alabilir: Yansımalar yanlış görünüyorsa kapatın.
Fog cap ||| Sis sınırı
The most light the fog and haze may have. Lower keeps fog from glowing too bright. None: As the game makes it. ||| Sis ve puslu havanın alabileceği en fazla ışık. Düşük değer, sisin çok parlamasını önler. Yok: Oyunun yaptığı gibi.
Ray tracing ||| Işın izleme
The ray tracing of the game: Light, shadows, reflections. Looks best, but slower, and it needs more card memory. Off: Light estimate stands in. ||| Oyunun ışın izlemesi: Işık, gölgeler, yansımalar. En iyi görünür, ama daha yavaştır ve daha fazla kart belleği ister. Kapalı: Işık tahmini yerini alır.
Water light ||| Su ışığı
On: The water gets the light of its own depth. Off: The water is darker and bluer, a little faster. ||| Açık: Su kendi derinliğinin ışığını alır. Kapalı: Su daha koyu ve mavi olur, biraz daha hızlı.
Face relocation and heat haze ||| Yüz yeniden konumlandırma ve sıcak hava bulanıklığı
Left out: Two steps of the game are skipped, the face relocation and the heat haze. Faster, and they broke the picture on some cards. Run: The game does both. ||| Dışarıda bırakılır: Oyunun iki adımı atlanır: yüz yeniden konumlandırma ve sıcak hava bulanıklığı. Daha hızlı, ama bazı kartlarda görüntüyü bozuyorlardı. Çalıştır: Oyun ikisini de yapar.
Repainted textures ||| Yeniden boyanan dokular
Textures the game paints again without saying so are looked at this often. Oftener shows changes sooner, but costs time. Off: The usual checks. ||| Oyunun bunu söylemeden yeniden boyadığı dokulara bu sıklıkta bakılır. Daha sık, değişiklikleri daha erken gösterir ama zaman alır. Kapalı: Olağan kontroller.
Early depth test ||| Erken derinlik testi
On: Pixels hidden behind others are dropped before they are coloured, as on the console. Faster. Off is for tests. ||| Açık: Konsoldaki gibi, arkasında kalan pikseller renklendirilmeden atılır. Daha hızlı. Kapalı yalnızca testler içindir.
Skip big copy-backs ||| Büyük geri kopyalamaları atla
On: What shaders write into big buffers stays on the card, not copied back to the pc each frame. Faster. Off only to test a missing part of the picture. ||| Açık: Shader'ların büyük tamponlara yazdığı veriler her karede bilgisayara geri kopyalanmaz, kartta kalır. Daha hızlı. Kapalı yalnızca görüntünün eksik bir parçasını test etmek içindir.
Soft views (no cut freezes) ||| Yumuşak görünümler (kesmelerde donma yok)
On: Memory the game maps twice is kept as copies, not as windows views, which froze the game at cuts. ||| Açık: Oyunun iki kez eşlediği bellek, pencere görünümleri yerine kopya olarak tutulur; pencere görünümleri kesmelerde oyunu donduruyordu.
Texture no wait ||| Doku beklemesiz
On: A texture still loading is shown with what is there, not waited for. Fewer stalls, a blurry texture for a moment. ||| Açık: Hâlâ yüklenen bir doku, beklenmeden mevcut haliyle gösterilir. Daha az takılma, bir an için bulanık doku.
Relay (speed, triangles) ||| Aktarma (hız, üçgenler)
Sends the drawing of the game to the card from a thread of ours. Higher stages are faster, and may show broken triangles on some pcs: Lower it if they do. ||| Oyunun çizimini bizim iş parçacıklarımızdan birinden karta gönderir. Yüksek aşamalar daha hızlıdır ve bazı bilgisayarlarda bozuk üçgenler gösterebilir: Gösteriyorsa düşürün.
Card steps ||| Kart adımları
Steps that waited for the card on the CPU are done on the card in order. Higher stages are faster: Lower it if the picture breaks. ||| CPU'da kartı bekleyen adımlar, sırayla kartta yapılır. Yüksek aşamalar daha hızlıdır: Görüntü bozulursa düşürün.
Constants after placed copies ||| Yerleştirilmiş kopyalardan sonra sabitler
On: A fill that reads what a copy just wrote takes it from the card, not after a wait. Faster on some pcs. ||| Açık: Bir kopyanın az önce yazdığını okuyan bir doldurma, beklemeden kartın kendisinden alır. Bazı bilgisayarlarda daha hızlı.
Narrow GPU barriers ||| Dar GPU bariyerleri
On: The waits between GPU work cover only what is used, not everything. Can be faster. A test: Off if the picture breaks. ||| Açık: GPU işleri arasındaki beklemeler yalnızca kullanılanı kapsar, her şeyi değil. Daha hızlı olabilir. Bir test: Görüntü bozulursa kapatın.
Indirect batch ||| Dolaylı toplu iş
Draws the game has the card work out are sent in batches. Higher stages batch more: Faster. Lower it if parts of the picture go missing. ||| Kartın hesapladığı oyun çizimleri toplu halde gönderilir. Yüksek aşamalar daha çok toplar: Daha hızlı. Görüntünün parçaları kayboluyorsa düşürün.
Card compares from (KB) ||| Kart karşılaştırmaları (KB'den itibaren)
The smallest game buffer checked for changes on the card in place of the CPU. 64 checks more of them there: Less CPU time, more card memory. ||| Değişiklikler için CPU yerine kartta kontrol edilen en küçük oyun tamponu. 64, orada daha fazla kontrol yapar: Daha az CPU süresi, daha fazla kart belleği.
Constants heap in place ||| Sabitler yığını yerinde
On: The small graphics heap of the game lives in card memory in place, not as copies. A test: Off if the picture breaks. ||| Açık: Oyunun küçük grafik yığını kopya olarak değil, kart belleğinde yerinde yaşar. Bir test: Görüntü bozulursa kapatın.
Thin lists ||| İnce listeler
Video memory limit ||| Video belleği sınırı
Caps the video memory the game uses, leaving room for other programs. A number in MB, at least 2048. Empty: Windows' budget. ||| Oyunun kullandığı video belleğini sınırlar; diğer programlar için yer bırakır. MB cinsinden bir sayı, en az 2048. Boş: Windows'un bütçesi.
Clear shader cache ||| Shader önbelleğini temizle
On: Deletes the translated shaders at start, so they are built again. Use after an update breaks the picture. ||| Açık: Başlangıçta çevrilmiş shader'ları siler, böylece yeniden oluşturulurlar. Bir güncelleme görüntüyü bozduktan sonra kullanın.
Preload shaders ||| Shader'ları önceden yükle
On: Builds all shaders before the game starts. Fewer stutters later, but a long first wait. ||| Açık: Oyun başlamadan önce tüm shader'ları oluşturur. Sonradan daha az takılma, ama ilk beklemesi uzun.
On: The drawing calls of the game are recorded on our threads. Usually faster. Frame generation needs it, or async submit. ||| Açık: Oyunun çizim çağrıları bizim iş parçacıklarımızda kaydedilir. Genellikle daha hızlı. Kare üretimi bunu veya asenkron gönderimi gerektirir.
Join parts ||| Parçaları birleştir
How many parts of the game work are sent to the card as one. 8 sends fewer, bigger pieces: Less CPU time. ||| Oyun işinin kaç parçasının karta tek parça olarak gönderileceği. 8, daha az ama daha büyük parça gönderir: Daha az CPU süresi.
Async submit (frame gen without thin) ||| Asenkron gönderim (ince listeler olmadan kare üretimi)
On: Work for the card is sent from a thread of ours, in order. Lets frame generation run with thin lists off. ||| Açık: Kart için iş, sırayla bizim iş parçacığımızdan gönderilir. Kare üretiminin ince listeler kapalıyken çalışmasını sağlar.
Controls and display ||| Kontroller ve ekran
Frame generation ||| Kare üretimi
Performance (advanced) ||| Performans (gelişmiş)
Picture ||| Görüntü
Hardware ray tracing ||| Donanım ışın izleme
The rays of the game on the ray tracing cores of the card. A trial: in place of Ray tracing above, not with it. The ray tracing shaders are translated again. ||| Oyunun ışınları kartın ışın izleme çekirdeklerinde. Bir deneme: Yukarıdaki Işın izleme yerine, onunla birlikte değil. Işın izleme shader'ları yeniden çevrilir.
More options ||| Diğer seçenekler
Delete darner.exe in folder ||| Klasördeki darner.exe'yi sil
Deletes the darner.exe in the folder you chose. ||| Seçtiğiniz klasördeki darner.exe'yi siler.
Stop the game before deleting darner.exe. ||| darner.exe'yi silmeden önce oyunu durdurun.
There is no darner.exe to delete yet. Install the runner first. ||| Henüz silinecek bir darner.exe yok. Önce runner'ı kurun.
Could not delete darner.exe: {0} ||| darner.exe silinemedi: {0}
1. Custom Runner 1 ||| 1. Özel Runner 1
2. Custom Runner 2 ||| 2. Özel Runner 2
3. Custom Runner 3 ||| 3. Özel Runner 3
1. Get FoxHound ||| 1. FoxHound'u al
1080p to 1440p ||| 1080p'den 1440p'ye
1113x626 (Balanced) ||| 1113x626 (Dengeli)
1280x720 (Quality) ||| 1280x720 (Kalite)
2. Game Settings ||| 2. Oyun ayarları
3. Settings ||| 3. Ayarlar
30 (the game) ||| 30 (oyun)
640x360 (Ultra Performance, fastest) ||| 640x360 (Ultra Performans, en hızlı)
6x (most) ||| 6x (en fazla)
960x540 (Performance) ||| 960x540 (Performans)
Auto ||| Otomatik
Auto (by mode) ||| Otomatik (moda göre)
Balanced ||| Dengeli
DARK AREAS (number, e.g. 0.8) ||| KARANLIK ALANLAR (sayı, ör. 0.8)
DISPLAY ||| EKRAN
DLAA (native) ||| DLAA (yerel)
Default ||| Varsayılan
Downloads foxhound-windows-x64.zip from the latest release and unpacks it. ||| En son sürümden foxhound-windows-x64.zip dosyasını indirir ve açar.
FRAME RATE ||| KARE HIZI
FSR 3 (older cards) ||| FSR 3 (eski kartlar)
Full (default) ||| Tam (varsayılan)
GAME EXE (game_scarlett_master.exe) ||| OYUN EXE'Sİ (game_scarlett_master.exe)
Half ||| Yarım
High ||| Yüksek
Install ||| Kur
LOG (e.g. warn) ||| GÜNLÜK (ör. warn)
Launch Game ||| Oyunu başlat
Low ||| Düşük
Medium ||| Orta
Needs a restart. Loading screens and menu art stay at full resolution on every setting. ||| Yeniden başlatma gerektirir. Yükleme ekranları ve menü grafikleri her ayarda tam çözünürlükte kalır.
None ||| Yok
Off ||| Kapalı
Open FoxHound ||| FoxHound'u aç
PROCESS PRIORITY ||| İŞLEM ÖNCELİĞİ
PROFILE ||| PROFİL
Quality ||| Kalite
RESOLUTION ||| ÇÖZÜNÜRLÜK
Releases page ||| Sürümler sayfası
Runs standalone. Install downloads the FoxHound zip and unpacks it; Open FoxHound starts Foxhound.exe, which has its own settings window (press F1 in the game for its settings). ||| Bağımsız çalışır. Kur, FoxHound zip dosyasını indirir ve açar; FoxHound'u aç, kendi ayarlar penceresi olan Foxhound.exe'yi başlatır (ayarları için oyunda F1'e basın).
STREAMLINE FOLDER (for DLSS; bin\x64 of NVIDIA's Streamline SDK) ||| STREAMLINE KLASÖRÜ (DLSS için; NVIDIA'nın Streamline SDK'sının bin\x64 klasörü)
Series S (faster) ||| Series S (daha hızlı)
Starts Foxhound.exe. Its settings (resolution, DLSS, folders ...) are in its own window. ||| Foxhound.exe'yi başlatır. Ayarları (çözünürlük, DLSS, klasörler...) kendi penceresinde.
TEXTURE LOADING ||| DOKU YÜKLEME
TEXTURE QUALITY (lower uses less video memory) ||| DOKU KALİTESİ (düşük değerler daha az video belleği kullanır)
Ultra Performance ||| Ultra Performans
VRAM LIMIT (GB, or auto) ||| VRAM SINIRI (GB, veya otomatik)
WATER (value from launcher.ini) ||| SU (launcher.ini'deki değer)
Written as it is. Use the value your launcher.ini already has. ||| Olduğu gibi yazılır. launcher.ini dosyanızdaki mevcut değeri kullanın.
Americas Launcher crashed ||| Americas Launcher çöktü
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. ||| "Fare ve klavye"yi açın ve kaydedin. Tuşları değiştirmek için oyunda F1 > Tuş atamaları (fare ve klavye) yolunu izleyin.
Could not save: ||| Kaydedilemedi:
Downloading FoxHound... ||| FoxHound indiriliyor...
Game exe (game_scarlett_master.exe) ||| Oyun exe'si (game_scarlett_master.exe)
Run Foxhound.exe once first: the settings file is created then. ||| Önce Foxhound.exe'yi bir kez çalıştırın: ayar dosyası o zaman oluşur.
Saved. FoxHound uses them the next time it starts. ||| Kaydedildi. FoxHound bunları bir sonraki başlatmasında kullanır.
Streamline folder (bin\x64) ||| Streamline klasörü (bin\x64)
Unpacking... ||| Açılıyor...
The mods folder could not be created: ||| Mod klasörü oluşturulamadı:
Could not check: ||| Kontrol edilemedi:
Custom Runner ||| Özel Runner
Auto Update failed: ||| Otomatik güncelleme başarısız:
Could not check for updates: ||| Güncellemeler kontrol edilemedi:
Failed to load: ||| Yüklenemedi:
Install failed: ||| Kurulum başarısız:
Loaded from ||| Şuradan yüklendi:
Update failed: ||| Güncelleme başarısız:
Custom Runner 1 ||| Özel Runner 1
Custom Runner 2 ||| Özel Runner 2
Custom Runner 3 ||| Özel Runner 3
Prebuilt: Install last or Install old downloads leila.exe. Nothing is built. ||| Hazır dosya: "Son sürümü kur" ya da "Eski sürümü kur" leila.exe indirir. Hiçbir şey derlenmez.
Could not load the FoxHound releases: {0} ||| FoxHound sürümleri yüklenemedi: {0}
(experimental) ||| (deneysel)
(installed) ||| (kurulu)
No releases with a foxhound zip were found. ||| foxhound zip'i içeren hiçbir sürüm bulunamadı.
Choose a FoxHound release to download: ||| İndirmek için bir FoxHound sürümü seçin:
Install last downloads the newest stable FoxHound. Install old lets you pick any release, experimental ones included. ||| «Son sürümü kur» en yeni kararlı FoxHound'u indirir. «Eski sürümü kur» deneysel olanlar dahil her sürümü seçmenizi sağlar.
Downloads the newest stable foxhound-windows-x64.zip. Experimental releases are not used. ||| En yeni kararlı foxhound-windows-x64.zip'i indirir. Deneysel sürümler kullanılmaz.
Pick any FoxHound release, including experimental ones. ||| Deneysel olanlar dahil herhangi bir FoxHound sürümünü seçin.
Darner Save ||| Darner Kayıtları
VIctory Based Runners Save ||| VIctory tabanlı runner'ların kayıtları
Darner Mods ||| Darner Modları
VIctory Based Runners Mods ||| VIctory tabanlı runner'ların modları
Works with the Victory based runners. ||| Victory tabanlı runner'larla çalışır.
No save folder yet. Run a Victory-based runner once; the folder is created automatically. ||| Henüz kayıt klasörü yok. Bir Victory tabanlı runner'ı bir kez çalıştırın; klasör otomatik oluşturulur.
Found automatically: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Otomatik bulunur: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. Title ID her bilgisayarda farklıdır, bu yüzden launcher onu sizin için bulur. Klasör burada değiştirilemez.
%LOCALAPPDATA%\victory\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\victory\mods. Yoksa launcher oluşturur. Klasör burada değiştirilemez.
# a problem in the question before a start: its title and what it says, each translated on its own
• {0}: {1} ||| • {0}: {1}
# Proton manager, Intel preset, notifications, and the slower-build warning
Manage Proton ||| Proton'u yönet
Download a GE-Proton release, or delete one that is on this PC. ||| Bir GE-Proton sürümü indirir veya bu bilgisayardaki bir sürümü siler.
INTEL GRAPHICS ||| INTEL GRAFİK
Intel preset: Mesa's shader cache gets its own folder and 10 GB instead of 1 GB, and on a PC with a second graphics card the game runs on the Intel one. ||| Intel ön ayarı: Mesa'nın shader önbelleği kendi klasörünü ve 1 GB yerine 10 GB alır; ikinci bir ekran kartı olan bilgisayarda oyun Intel kartta çalışır.
No Intel graphics card was found on this PC: turned on, only the shader cache settings are set, and other drivers ignore them. ||| Bu bilgisayarda Intel ekran kartı bulunamadı: açıkken yalnızca shader önbelleği ayarları yapılır ve diğer sürücüler bunları yok sayar.
This PC has an Intel graphics card and another one: turned on, the game runs on the Intel one. ||| Bu bilgisayarda bir Intel ekran kartı ve bir kart daha var: açıkken oyun Intel kartta çalışır.
This PC has an Intel graphics card: turned on, its shader cache gets more room. ||| Bu bilgisayarda bir Intel ekran kartı var: açıkken shader önbelleği daha fazla yer alır.
NOTIFICATIONS ||| BİLDİRİMLER
Tell me when a port I follow on the Port Status page reaches another stage. ||| Port durumu sayfasında takip ettiğim bir port başka bir aşamaya ulaştığında haber ver.
Tell me when an installed runner has new commits. ||| Kurulu bir runner'ın yeni commit'leri olduğunda haber ver.
notify-send is not installed, so no notification can be shown. Install it with your package manager, e.g. sudo dnf install libnotify ||| notify-send kurulu değil, bu yüzden bildirim gösterilemiyor. Paket yöneticinle kur, örn. sudo dnf install libnotify
The launcher looks every 30 minutes while it is open. Follow a port with the Follow button on its card on the Port Status page. ||| Launcher açıkken her 30 dakikada bir bakar. Bir portu, Port durumu sayfasındaki kartında bulunan Takip et düğmesiyle takip et.
★ Following ||| ★ Takip ediliyor
☆ Follow ||| ☆ Takip et
Follow this build: a desktop notification says so when it reaches another stage. ||| Bu derlemeyi takip et: başka bir aşamaya ulaştığında bir masaüstü bildirimi haber verir.
Loading the GE-Proton releases... ||| GE-Proton sürümleri yükleniyor...
ON THIS PC ||| BU BİLGİSAYARDA
No Proton build was found. ||| Hiç Proton derlemesi bulunamadı.
GE-PROTON RELEASES ||| GE-PROTON SÜRÜMLERİ
Installed ||| Kurulu
In use · {0} ||| Kullanımda · {0}
{0} is installed. Choose it in the Proton list. ||| {0} kuruldu. Proton listesinden seç.
Could not install {0}: {1} ||| {0} kurulamadı: {1}
Delete {0} from this PC? ||| {0} bu bilgisayardan silinsin mi?
{0} was deleted. ||| {0} silindi.
Could not delete {0}: {1} ||| {0} silinemedi: {1}
A download goes to {0}, where Steam and umu-run keep theirs. ||| İndirilenler {0} klasörüne gider; Steam ve umu-run da kendilerininkini orada tutar.
Could not load the GE-Proton releases: {0} ||| GE-Proton sürümleri yüklenemedi: {0}
Downloading {0}: {n1}% ||| {0} indiriliyor: %{1}
Downloading {0}... ||| {0} indiriliyor...
Checking {0}... ||| {0} denetleniyor...
Unpacking {0}... ||| {0} açılıyor...
{0} runs slower than {1}: {2}. ||| {0}, {1} derlemesinden daha yavaş çalışıyor: {2}.
average {0} fps, was {1} (-{n2}%); 1% low {3} fps, was {4} (-{n5}%) ||| ortalama {0} fps, önce {1} (-%{2}); en düşük %1 {3} fps, önce {4} (-%{5})
average {0} fps, was {1} (-{n2}%) ||| ortalama {0} fps, önce {1} (-%{2})
1% low {0} fps, was {1} (-{n2}%) ||| en düşük %1 {0} fps, önce {1} (-%{2})
Measured by MangoHud over the sessions of each build. Other Game Settings or another place in the game change the frame rate too. ||| MangoHud tarafından her derlemenin oturumlarında ölçüldü. Başka oyun ayarları veya oyunda başka bir yer de kare hızını değiştirir.
Go back to {0} ||| {0} derlemesine dön
Puts the build that ran faster in the game folder as darner.exe. The slower build stays kept. ||| Daha hızlı çalışan derlemeyi oyun klasörüne darner.exe olarak koyar. Daha yavaş derleme saklanmaya devam eder.
Its Proton "{0}" is no longer on this PC. Install it in Settings > Linux > Manage Proton, or press Update on the profile. ||| Profilin Proton'u "{0}" artık bu bilgisayarda yok. Ayarlar > Linux > Proton'u yönet bölümünden kur veya profilde Güncelle'ye bas.
# NVIDIA switches, the frame rate limit and the driver check
NVIDIA GRAPHICS ||| NVIDIA GRAFİK
Run on the NVIDIA card: on a PC with a second graphics card, the game and the shader preload run on the NVIDIA one. ||| NVIDIA kartta çalıştır: ikinci bir ekran kartı olan bilgisayarda oyun ve shader ön yüklemesi NVIDIA kartta çalışır.
Smooth Motion: the driver adds a frame between every two frames of the game, for a smoother picture. RTX 40 series and newer. ||| Smooth Motion: sürücü, daha akıcı bir görüntü için oyunun her iki karesinin arasına bir kare ekler. RTX 40 serisi ve daha yenileri.
NVIDIA's driver does this itself (NVPRESENT_ENABLE_SMOOTH_MOTION). It can clash with an overlay such as MangoHud: turn one of them off if the picture breaks. ||| Bunu NVIDIA'nın sürücüsü kendisi yapar (NVPRESENT_ENABLE_SMOOTH_MOTION). MangoHud gibi bir katmanla çakışabilir: görüntü bozulursa ikisinden birini kapatın.
The Intel preset is on and shows the game the Intel card only: turn it off to run the game on the NVIDIA card. ||| Intel ön ayarı açık ve oyuna yalnızca Intel kartı gösteriyor: oyunu NVIDIA kartta çalıştırmak için onu kapatın.
This PC has an NVIDIA graphics card and another one: with the first switch on, the game runs on the NVIDIA one. ||| Bu bilgisayarda bir NVIDIA ekran kartı ve bir kart daha var: ilk anahtar açıkken oyun NVIDIA kartta çalışır.
The NVIDIA card is the only graphics card of this PC: the game runs on it already, so the first switch changes nothing. ||| NVIDIA kart bu bilgisayarın tek ekran kartı: oyun zaten onda çalışıyor, bu yüzden ilk anahtar hiçbir şeyi değiştirmez.
Frame rate limit: the game draws at most this many frames a second, which keeps frame times even: ||| Kare hızı sınırı: oyun saniyede en fazla bu kadar kare çizer, bu da kare sürelerini dengeli tutar:
A number from 10 to 1000. A limit a little under what the graphics card reaches gives the steadiest picture. ||| 10 ile 1000 arasında bir sayı. Ekran kartının ulaştığı değerin biraz altındaki bir sınır en dengeli görüntüyü verir.
NVIDIA driver ||| NVIDIA sürücüsü
The driver was updated but its old kernel part is still loaded: the game finds no graphics card until the PC is restarted. ||| Sürücü güncellendi ama eski çekirdek parçası hâlâ yüklü: bilgisayar yeniden başlatılana kadar oyun ekran kartı bulamaz.
{0}, driver {1}. Drivers older than {2} can show frames out of order on Wayland: update the driver. ||| {0}, sürücü {1}. {2} sürümünden eski sürücüler Wayland'de kareleri sırasız gösterebilir: sürücüyü güncelleyin.
{0}, driver {1}. ||| {0}, sürücü {1}.
# NVIDIA and Performance cards, and the programs that hold the graphics memory
Switches for NVIDIA graphics cards. All are off until you turn them on, and each applies at the next start of the game. ||| NVIDIA ekran kartları için anahtarlar. Siz açana kadar hepsi kapalıdır ve her biri oyunun bir sonraki başlatılışında geçerli olur.
Optional ways to a steadier picture, for any graphics card. All are off until you turn them on, and each applies at the next start of the game. ||| Her ekran kartı için, daha dengeli bir görüntü elde etmenin isteğe bağlı yolları. Siz açana kadar hepsi kapalıdır ve her biri oyunun bir sonraki başlatılışında geçerli olur.
Newest DLSS: a runner that uses DLSS gets its newest version in place of the one it came with. A sharper picture; it can cost a little speed on older cards. ||| En yeni DLSS: DLSS kullanan bir runner, birlikte geldiği sürüm yerine en yeni sürümü alır. Daha keskin bir görüntü; eski kartlarda biraz hıza mal olabilir.
Variable refresh off: G-Sync is not used for the game. For X11 desktops: on Wayland the desktop decides. ||| Değişken yenileme kapalı: oyun için G-Sync kullanılmaz. X11 masaüstleri için: Wayland'de masaüstü karar verir.
Performance cores only: on a processor with fast and slow cores, the game runs on the fast ones only, which can stop stutter. ||| Yalnızca performans çekirdekleri: hızlı ve yavaş çekirdekleri olan bir işlemcide oyun yalnızca hızlı olanlarda çalışır, bu da takılmaları önleyebilir.
Low input delay: at most one finished frame waits to be shown, so the game answers sooner. It can cost a little speed. ||| Düşük giriş gecikmesi: gösterilmeyi en fazla bir hazır kare bekler, böylece oyun daha çabuk tepki verir. Biraz hıza mal olabilir.
Wine's Wayland driver: the game draws straight to a Wayland desktop, without XWayland. Experimental; not used inside gamescope. ||| Wine'ın Wayland sürücüsü: oyun, XWayland olmadan doğrudan Wayland masaüstüne çizer. Deneysel; gamescope içinde kullanılmaz.
This processor has fast and slow cores: with Performance cores only on, the game runs on cores {0}. ||| Bu işlemcinin hızlı ve yavaş çekirdekleri var: "Yalnızca performans çekirdekleri" açıkken oyun {0} çekirdeklerinde çalışır.
This processor has one kind of core: Performance cores only changes nothing here. ||| Bu işlemcide tek tür çekirdek var: "Yalnızca performans çekirdekleri" burada hiçbir şeyi değiştirmez.
No NVIDIA graphics card was found on this PC: the switches of this card do nothing here. ||| Bu bilgisayarda NVIDIA ekran kartı bulunamadı: bu karttaki anahtarlar burada hiçbir şey yapmaz.
{0} of {1} GB already in use by other programs. Close programs that use the graphics card (browsers, video, other games) for a smoother game. The most is held by: {2}. ||| {1} GB'ın {0} GB'ı başka programlar tarafından kullanılıyor. Daha akıcı bir oyun için ekran kartını kullanan programları (tarayıcılar, video, diğer oyunlar) kapatın. En çok yer tutanlar: {2}.
# lsfg-vk frame generation
Frame generation (lsfg-vk): shows this many frames for every frame the game draws, on any graphics card. Needs lsfg-vk and Lossless Scaling from Steam: ||| Kare üretimi (lsfg-vk): oyunun çizdiği her kare için bu kadar kare gösterir, her ekran kartında. lsfg-vk ve Steam'den Lossless Scaling gerekir:
2, 3 or 4. With 2, one frame is added between every two of the game. ||| 2, 3 veya 4. 2 ile oyunun her iki karesinin arasına bir kare eklenir.
Lighter frame generation: a faster model with a slightly worse picture, for a graphics card that is already busy. ||| Daha hafif kare üretimi: zaten meşgul olan bir ekran kartı için, biraz daha kötü görüntü veren daha hızlı bir model.
lsfg-vk is installed. It turns vertical sync on for the game, and an overlay such as MangoHud may show the wrong frame rate with it. ||| lsfg-vk kurulu. Oyun için dikey eşitlemeyi açar ve MangoHud gibi bir katman onunla yanlış kare hızı gösterebilir.
lsfg-vk is not installed on this PC, so this switch does nothing yet. Get it from lsfg-vk.dev, and Lossless Scaling from Steam. ||| lsfg-vk bu bilgisayarda kurulu değil, bu yüzden bu anahtar henüz hiçbir şey yapmaz. Onu lsfg-vk.dev adresinden, Lossless Scaling'i Steam'den edinin.
# the lsfg-vk install button
Install lsfg-vk ||| lsfg-vk'yi kur
Remove lsfg-vk ||| lsfg-vk'yi kaldır
Lossless Scaling on Steam ||| Steam'de Lossless Scaling
Downloads the newest lsfg-vk release from builds.lsfg-vk.dev and unpacks it into ~/.local. Nothing needs sudo. ||| En yeni lsfg-vk sürümünü builds.lsfg-vk.dev adresinden indirir ve ~/.local içine açar. sudo gerekmez.
Opens the Steam page of Lossless Scaling, which lsfg-vk takes its frame generation from. ||| lsfg-vk'nin kare üretimini aldığı Lossless Scaling'in Steam sayfasını açar.
Remove the lsfg-vk files the launcher unpacked into ~/.local? ||| Launcher'ın ~/.local içine açtığı lsfg-vk dosyaları kaldırılsın mı?
Download lsfg-vk from builds.lsfg-vk.dev and unpack it into ~/.local? ||| lsfg-vk, builds.lsfg-vk.dev adresinden indirilip ~/.local içine açılsın mı?
Its Vulkan layer is then loaded by every Vulkan program of yours, and stays idle until it is told to work. Nothing needs sudo, and the same button takes it away again. ||| Vulkan katmanını bundan sonra tüm Vulkan programlarınız yükler ve çalışması söylenene kadar boşta kalır. sudo gerekmez ve aynı düğme onu yeniden kaldırır.
Looking for the newest lsfg-vk release... ||| En yeni lsfg-vk sürümü aranıyor...
Could not install lsfg-vk: {0} ||| lsfg-vk kurulamadı: {0}
Could not remove lsfg-vk: {0} ||| lsfg-vk kaldırılamadı: {0}
lsfg-vk is installed, but Lossless Scaling was not found in a Steam library. Frame generation is left out of the start until it is installed from Steam. ||| lsfg-vk kurulu, ancak Lossless Scaling hiçbir Steam kitaplığında bulunamadı. Steam'den kurulana kadar kare üretimi başlatmaya dahil edilmez.
# ---- CNF page, its community fix and game settings (from upstream)
GitHub ||| GitHub
Running... ||| Çalışıyor...
1.5. Get Community Fix ||| 1.5. Community Fix'i al
3. Game settings ||| 3. Oyun ayarları
A community patch/fix for larp.exe, but it is not required. When you update the runner normally, you need to apply this patch again. ||| larp.exe için topluluk yaması/fix'i, ama zorunlu değil. Runner'ı normal şekilde güncellediğinizde bu yamayı tekrar uygulamanız gerekir.
(Patch applied) ||| (Yama uygulandı)
(Not applied, but not required) ||| (Uygulanmadı, ama zorunlu değil)
Install V ||| Install V
Delete Community fix ||| Community fix'i sil
Change game folder ||| Oyun klasörünü değiştir
Pick the game folder. It is also the Game Folder in Settings, and game-dir.txt is rewritten with it. ||| Oyun klasörünü seçin. Bu, Ayarlar'daki Oyun Klasörü'dür ve game-dir.txt bu yolla yeniden yazılır.
Choose the game folder ||| Oyun klasörünü seçin
Choose a fix release (newest first): ||| Bir fix sürümü seçin (en yeniden eskiye):
Choose a CNF release to download: ||| İndirmek için bir CNF sürümü seçin:
Download the normal runner first: 1. Get the runner. ||| Önce normal runner'ı indirin: 1. Get the runner.
Not applied yet. Click Install V. ||| Henüz uygulanmadı. Install V'ye tıklayın.
Puts back the normal larp.exe (larp-original.exe). Works only while the fix is applied. ||| Normal larp.exe'yi geri koyar (larp-original.exe). Yalnızca fix uygulanmışken çalışır.
Pipeline / shared cache for CNF ||| CNF için pipeline / ortak önbellek
Mods for CNF may not work yet. This has not been tested. ||| CNF modları henüz çalışmayabilir. Test edilmedi.
%LOCALAPPDATA%\CNF-Larp\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\CNF-Larp\mods. Eksikse launcher oluşturur. Klasör burada değiştirilemez.
Found automatically: %LOCALAPPDATA%\CNF-Larp\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Otomatik bulunur: %LOCALAPPDATA%\CNF-Larp\data\<TITLE_ID>\saves. Başlık kimliği her bilgisayarda farklıdır, bu yüzden launcher onu sizin için bulur. Klasör burada değiştirilemez.
Not found yet. Start CNF once so its data\TITLE_ID\saves folder is created, then press Refresh. ||| Henüz bulunamadı. data\TITLE_ID\saves klasörü oluşsun diye CNF'i bir kez açın, sonra Refresh'e basın.
Not found yet. Start CNF once, so its data\TITLE_ID folder is made, then open this page again. ||| Henüz bulunamadı. data\TITLE_ID klasörü oluşsun diye CNF'i bir kez açın, sonra bu sayfayı tekrar açın.
Play Series S ||| Series S ile oyna
Play Series X ||| Series X ile oyna
Wait until CNF has finished. ||| CNF bitene kadar bekleyin.
Set the Game Folder in Settings first. game-dir.txt is written with it. ||| Önce Ayarlar'dan Game Folder'ı belirleyin. game-dir.txt bununla yazılır.
Install downloads larp.zip, extracts it and writes game-dir.txt with your Game Folder. Play runs series-s.cmd or series-x.cmd. ||| Install, larp.zip'i indirir, açar ve game-dir.txt'yi Game Folder'ınızla yazar. Play, series-s.cmd veya series-x.cmd'yi çalıştırır.
Downloads the newest larp.zip. ||| En yeni larp.zip'i indirir.
Could not load the CNF releases: {0} ||| CNF sürümleri yüklenemedi: {0}
Could not load the fix releases: {0} ||| Fix sürümleri yüklenemedi: {0}
Could not read the CNF release page: {0} ||| CNF sürüm sayfası okunamadı: {0}
Could not read the fix releases: {0} ||| Fix sürümleri okunamadı: {0}
Failed to delete the CNF cache: {0} ||| CNF önbelleği silinemedi: {0}
Not written: {0} ||| Yazılamadı: {0}
Install failed (is the game still running?): {0} ||| Kurulum başarısız (oyun hâlâ çalışıyor mu?): {0}
Delete failed (is the game still running?): {0} ||| Silme başarısız (oyun hâlâ çalışıyor mu?): {0}
Downloading larp.zip... ||| larp.zip indiriliyor...
No Windows fix was found in the releases. ||| Sürümlerde Windows fix'i bulunamadı.
No releases with a larp.zip were found. ||| larp.zip içeren sürüm bulunamadı.
Pick any release. ||| Herhangi bir sürüm seçin.
CNF Mods Folder ||| CNF mod klasörü
CNF Save folder ||| CNF kayıt klasörü
The options of the game's F10 menu. Each change is written to settings.ini. ||| Oyunun F10 menüsündeki seçenekler. Her değişiklik settings.ini'ye yazılır.
F9 shows the performance panel (frame rate and time, memory); F10 the settings menu: the upscaler (DLSS or FSR) with its mode and sharpening, frame generation (by DLSS or FSR) and Reflex, kept for the next launch. ||| F9 performans panelini (kare hızı ve süre, bellek) gösterir; F10 ayarlar menüsünü: upscaler'ı (DLSS veya FSR) modu ve keskinliğiyle, kare üretimini (DLSS veya FSR ile) ve Reflex'i gösterir; bir sonraki başlatma için saklanır.
Install from a zip file ||| Zip dosyasından yükle
Original CNF ||| Orijinal CNF
original CNF build ||| orijinal CNF derlemesi
Larpcity (Community) ||| Larpcity (Community)
Community CNF-Larp ||| Topluluk CNF-Larp
Check manually added CNF ||| Elle eklenen CNF'yi kontrol et
Move CNF folder ||| CNF klasörünü taşı
Set default folder ||| Varsayılan klasörü ayarla
Pick a CNF-Larp folder you put in place yourself. Updates, the shared cache and the saves then use that folder. ||| Kendiniz yerleştirdiğiniz bir CNF-Larp klasörünü seçin. Güncellemeler, ortak önbellek ve kayıtlar bu klasörü kullanır.
Move the whole CNF-Larp folder to another place. Updates, the shared cache and the saves then use the new place. ||| Tüm CNF-Larp klasörünü başka bir yere taşıyın. Güncellemeler, ortak önbellek ve kayıtlar yeni yeri kullanır.
Use the standard CNF-Larp folder in your AppData again. Files are not moved. ||| AppData içindeki standart CNF-Larp klasörünü yeniden kullan. Dosyalar taşınmaz.
Original CNF save folder ||| Orijinal CNF kayıt klasörü
Larpcity (Community) save folder ||| Topluluk CNF-Larp kayıt klasörü
Original CNF Mods Folder ||| Original CNF mod klasörü
Larpcity (Community) Mods Folder ||| Larpcity (Community) mod klasörü
Could not connect to git.gtahub.st. The site may be blocked on your network or temporarily unavailable. Check your internet connection (or try a different network), then try again. ||| git.gtahub.st'e bağlanılamadı. Site ağınızda engellenmiş olabilir ya da geçici olarak erişilemiyor olabilir. İnternet bağlantınızı kontrol edin (veya başka bir ağı deneyin) ve tekrar deneyin.
This folder does not look like CNF-Larp. Pick the folder that contains bin\larp.exe, series-s.cmd or series-x.cmd. ||| Bu klasör CNF-Larp'a benzemiyor. bin\larp.exe, series-s.cmd veya series-x.cmd içeren klasörü seçin.
CNF is not installed here, so there is nothing to move. ||| CNF burada kurulu değil, taşınacak bir şey yok.
The CNF-Larp folder will be moved to a new place. Moving it can break system settings that point to the old folder, for example shortcuts or links. Continue carefully? ||| CNF-Larp klasörü yeni bir yere taşınacak. Taşıma, eski klasöre işaret eden sistem ayarlarını (örneğin kısayolları veya bağlantıları) bozabilir. Dikkatli şekilde devam edilsin mi?
Pick a place outside the CNF-Larp folder. ||| CNF-Larp klasörünün dışında bir yer seçin.
A folder named CNF-Larp already exists in {0}. Pick another place. ||| {0} içinde zaten CNF-Larp adlı bir klasör var. Başka bir yer seçin.
Preparing the move... ||| Taşıma hazırlanıyor...
Moving CNF-Larp: {0}% ({1} of {2}) ||| CNF-Larp taşınıyor: %{0} ({1} / {2})
Could not move CNF-Larp: {0} ||| CNF-Larp taşınamadı: {0}
CNF-Larp was moved to: {0} ||| CNF-Larp şuraya taşındı: {0}
Choose the CNF-Larp folder ||| CNF-Larp klasörünü seçin
Choose where to move CNF-Larp ||| CNF-Larp'ın taşınacağı yeri seçin
Pick a runner. Its install, Play, game settings and log show under the cards. ||| Bir runner seçin. Kurulumu, Oyna, oyun ayarları ve günlüğü kartların altında görünür.
Downloads the newest release. ||| En yeni sürümü indirir.
Pick a zip of the runner that is on this PC already. ||| Bu bilgisayarda zaten bulunan runner zip dosyasını seçin.
Found automatically: %LOCALAPPDATA%\CNF-Larp-Community\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Otomatik bulunur: %LOCALAPPDATA%\CNF-Larp-Community\data\<TITLE_ID>\saves. Başlık kimliği her bilgisayarda farklıdır, bu yüzden başlatıcı onu sizin için arar. Klasör burada değiştirilemez.
%LOCALAPPDATA%\CNF-Larp-Community\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\CNF-Larp-Community\mods. Eksikse başlatıcı oluşturur. Klasör burada değiştirilemez.
Folder: ||| Klasör:
Install downloads a FULL build from github.com/larpcity/larp, extracts it and writes game-dir.txt with your Game Folder. Play runs series-s.cmd or series-x.cmd. ||| Kur, github.com/larpcity/larp üzerinden bir FULL sürüm indirir, çıkarır ve game-dir.txt dosyasına oyun klasörünüzü yazar. Oyna, series-s.cmd veya series-x.cmd çalıştırır.
Could not connect to github.com. Check your internet connection, then try again. ||| github.com adresine bağlanılamadı. İnternet bağlantınızı kontrol edip tekrar deneyin.
The download of the original CNF cannot be reached. Larpcity (Community) is the same runner, kept up by the community on GitHub. ||| Orijinal CNF indirmesine ulaşılamıyor. Larpcity (Community), topluluğun GitHub'da sürdürdüğü aynı runner'dır.
Install Larpcity (Community) instead? ||| Bunun yerine Larpcity (Community) kurulsun mu?
Installed (manual install). ||| Kuruldu (elle kurulum).
New commits: ||| Yeni commit'ler:
Update available: {0} ||| Güncelleme mevcut: {0}
Tell me when an installed runner has new commits or a new release. Runners with an update get an Update badge in the sidebar either way. ||| Kurulu bir runner'da yeni commit'ler veya yeni bir sürüm olduğunda bana haber ver. Güncellemesi olan runner'lar her durumda kenar çubuğunda Güncelle rozeti alır.
# ---- ported from upstream v2.5.0: Auto Save, Export/Import, MFG Unlocker, Pre-launch tips, Discord RPC
Discord RPC: OFF ||| Discord RPC: KAPALI
Discord RPC: ON ||| Discord RPC: AÇIK
Show Pre-launch Tips: ON ||| Oyun öncesi ipuçlarını göster: AÇIK
Show Pre-launch Tips: OFF ||| Oyun öncesi ipuçlarını göster: KAPALI
Don't show this again ||| Bunu bir daha gösterme
Darner Mods Folder ||| Darner mod klasörü
VIctory Based Runners Mods Folder ||| VIctory tabanlı runner'ların mod klasörü
Not installed for any runner. ||| Hiçbir runner'a kurulu değil.
Auto Save ||| Otomatik kayıt
Re-Save ||| Yeniden kaydet
Darner Save folder ||| Darner kayıt klasörü
VIctory Based Runners Save folder ||| VIctory tabanlı runner'ların kayıt klasörü
Choose at least one runner. ||| En az bir runner seçin.
This backup stays the same from now on, however often you install. To bring your current save back, press Re-Save. ||| Bu yedek bundan sonra değişmez, kaç kez kurarsanız kurun. Mevcut kaydı geri getirmek için Re-Save'e basın.
VIctory Based Runners ||| VIctory tabanlı runner'lar
Installed for: {0} ||| Şunun için kuruldu: {0}
Latest version: {0} ||| Son sürüm: {0}
Up to date ({0}). ||| Güncel ({0}).
Only Install "Update" if you have a full build! ||| "Update" paketini yalnızca tam bir sürümünüz varsa kurun!
Export/Import Save ||| Kaydı dışa/içe aktar
Export Save ||| Kaydı dışa aktar
Import Save ||| Kaydı içe aktar
Choose the runner whose save you want to export. ||| Dışa aktarmak istediğiniz runner'ı seçin.
No installed runner has a saves folder yet. ||| Henüz kayıt klasörü olan kurulu bir runner yok.
Exported {0}. ||| {0} dışa aktarıldı.
Do not select a sub-folder or a parent folder of the saves folder. You must select the saves folder itself. ||| Kayıt klasörünün alt klasörünü ya da üst klasörünü seçmeyin. Doğrudan kayıt klasörünü seçmelisiniz.
Name this save ||| Bu kaydı adlandır
Give the save a name: ||| Kayda bir ad verin:
A save with this name already exists. ||| Bu adla bir kayıt zaten var.
Imported {0}. ||| {0} içe aktarıldı.
Export failed: {0} ||| Dışa aktarma başarısız: {0}
Import failed: {0} ||| İçe aktarma başarısız: {0}
The folder must be named "saves". Choose the saves folder itself. ||| Klasörün adı "saves" olmalı. Kayıt klasörünün kendisini seçin.
The name contains characters that are not allowed in a file name. ||| Ad, dosya adında kullanılamayan karakterler içeriyor.
Choose folder ||| Klasör seç
MFG Unlocker for Nvidia ||| Nvidia için MFG Unlocker
Unlocks Multi Frame Generation for Nvidia cards. It does NOT work on AMD cards! ||| Nvidia kartlar için Multi Frame Generation kilidini açar. AMD kartlarda ÇALIŞMAZ!
Install MFG Unlocker into: ||| MFG Unlocker şuraya kurulsun:
Could not read the MFG Unlocker release page: {0} ||| MFG Unlocker sürüm sayfası okunamadı: {0}
The newest release has no MFGUnlocker zip. ||| En yeni sürümde MFGUnlocker zip dosyası yok.
Could not read the MFG Unlocker releases: {0} ||| MFG Unlocker sürümleri okunamadı: {0}
No MFG Unlocker release with a zip was found. ||| Zip dosyası olan bir MFG Unlocker sürümü bulunamadı.
Choose an MFG Unlocker version to download: ||| İndirmek için bir MFG Unlocker sürümü seçin:
Install an older MFG Unlocker ||| Eski bir MFG Unlocker sürümü kur
Delete winmm.dll from: {0}? Other mods are not touched. ||| winmm.dll şuradan silinsin mi: {0}? Diğer modlara dokunulmaz.
Could not install MFG Unlocker: {0} ||| MFG Unlocker kurulamadı: {0}
(newest) ||| (en yeni)
Which runner's saves do you want to bring back? ||| Hangi runner'ın kayıtlarını geri getirmek istiyorsunuz?
There is no saves.old backup to bring back yet. A backup is made the first time you press Install. ||| Henüz geri getirilecek bir saves.old yedeği yok. Yedek, ilk Install'a bastığınızda oluşturulur.
Choose a save in the list first. ||| Önce listeden bir kayıt seçin.
Loading saves... ||| Kayıtlar yükleniyor...
No saves in the list yet. ||| Listede henüz kayıt yok.
Install save ||| Kayıt kurulumu
Could not delete everything: {0} ||| Her şey silinemedi: {0}
""";
}
