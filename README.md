# MetroKafe GTA5 Co-op Test

GTA V için yerel ağ (LAN) co-op'unu tek başına test etmeye yarayan küçük bir araç. IKYG launcher'ının yalnızca co-op kısmını içerir: sunucu kur, sunucu bul, katıl ve oyunu LAN modunda başlat. Hikaye modu, Eğlence modu ve masa yönetimi yoktur.

Ağ protokolü IKYG launcher v1.0 ile aynıdır (protokol 13), bu yüzden IKYG launcher'la açılan sunuculara bağlanabilir, onlar da buna bağlanabilir.

## Programlar

| Dosya | Ne yapar |
|---|---|
| `IKYGCoopTest.exe` | Launcher. Sunucu kurar ya da sunucuya katılır, oyunu LAN modunda açar. |
| `IKYGCoopPanel.exe` | Kontrol paneli. GitHub'daki son sürümü denetler, **Güncelle** ile iki programı birlikte günceller. |

İki dosyayı **aynı klasöre** koy. Güncelleme yalnızca kontrol panelinden yapılır.

## Gerekenler

- Windows 10/11, .NET Framework 4.8
- GTA V Legacy ya da Enhanced
- Oyun klasöründe ScriptHookV ve ScriptHookVDotNet (Legacy için en az 3.6, Enhanced için en az 3.7)
- Birlikte oynayanlar aynı yerel ağda ve aynı sürümde

LAN modunu (`scripts\PoyrazLan.dll`) ayrıca kurmaya gerek yok, launcher oyunu başlatırken kendisi kurar.

## Kullanım

**Sunucu kuran**
1. `IKYGCoopTest.exe`'yi aç, Legacy ya da Enhanced seç. Oyun bulunamazsa **Seç** ile klasörü göster.
2. Serbest LAN ya da Co-op görev seç. İstersen parola yaz.
3. **Sunucu oluştur**, sonra **Kendi sunucunda oyna**.
4. Diğer bilgisayarlar sunucuyu göremiyorsa bir kez **Güvenlik duvarı izni ekle** (UDP 29555, yalnızca yerel ağ).

**Katılan**
1. Listeden sunucuyu seç ya da IP adresini yaz, parola varsa gir.
2. **Katıl ve oyna**.

Tek bilgisayarda denemek için sunucu kurduktan sonra **Test botu ekle** ile en fazla 3 sahte oyuncu bağlanabilir.

Launcher oyunu başlatırken şunları yapar:
- `PoyrazLan.dll` ve `PoyrazLan.ini` dosyalarını oyunun `scripts` klasörüne yazar.
- Oyunu `-nobattleye` ile açar.

`ScriptHookVDotNet.ini` dosyasına dokunmaz. O dosyada `ScriptsLocation` başka bir klasörü gösteriyorsa (örneğin IKYG launcher'ın ya da v1.0.0'ın bıraktığı `scripts_lan`) launcher oyunu başlatmaz ve uyarır. Yanında `.poyraz-yedek` dosyası varsa **ScriptHookVDotNet.ini'yi yedeğinden geri yükle** düğmesi çıkar, yalnızca basınca geri yükler.

Oyun kapanınca `PoyrazLan.dll` ve `PoyrazLan.ini` `scripts` klasöründen silinir. Böylece oyun normal açıldığında mod yüklenmez. Launcher oyun açıkken kapatılırsa bu temizlik, launcher bir sonraki açılışında yapılır.

Mod `scripts` klasörüne şu dosyaları da yazar, bunlar silinmez:

| Dosya | Ne işe yarar |
|---|---|
| `PoyrazLan.log` | Modun kaydı. Her oyun açılışında sıfırlanır. |
| `PoyrazDogus.txt` | Rastgele doğuş (spawn) noktalarından kullanılanların listesi. Her oyunda farklı bir yerde başlaman için tutulur, hepsi kullanılınca baştan başlar. |
| `PoyrazCete.txt` | Ekip defteri: görevlerden kazanılan kasa, madalyalar ve rekorlar. Görev menüsünde gösterilir. |

Not: Mod `scripts` klasöründe olduğu için LAN oyununda o klasördeki diğer SHVDN scriptlerin de yüklenir.

IKYG launcher ile bu araç aynı anda açılamaz, çünkü ikisi de aynı portu kullanır.

## Güncelleme

Kontrol paneli açılınca `cetoxQ/MetroKafeGTA5CoopTest` reposunun son GitHub Release'ine bakar. **Güncelle**'ye basınca:

1. Launcher açıksa kapatılması istenir.
2. İki exe ve `SHA256SUMS.txt` indirilir. Her dosyanın SHA256 özeti denetlenir, tutmazsa hiçbir dosyaya dokunulmaz.
3. Launcher yenisiyle değiştirilir, kontrol paneli kendini değiştirip yeniden açılır. Eski dosyalar `.eski` uzantısıyla kısa süre kalır, sonra silinir.

Program `Program Files` gibi yazma izni olmayan bir klasördeyse paneli yönetici olarak çalıştır.

## Derleme ve yayınlama

```powershell
dotnet build MetroKafeGTA5CoopTest.slnx -c Release
```

Yeni sürüm için `Directory.Build.props` içindeki `<Version>` değerini artır, sonra:

```powershell
.\release.ps1 -Notes "Neler değişti"
```

Betik iki programı derler, `SHA256SUMS.txt` üretir ve `gh` ile `v<sürüm>` etiketli bir GitHub Release oluşturur. Kontrol panelleri bu sürümü bir sonraki denetimde görür.

## Kaynak

`src/IKYGCoopTest/Poyraz.Net`, `GameSetup.cs`, `HookPrompt.cs`, `Settings.cs` ve gömülü `PoyrazLan.dll` IKYG/Poyraz launcher v1.0'dan alınmıştır. Arayüz (`CoopWindow.cs`) ve kontrol paneli bu repo için yazılmıştır.

Hayran yapımıdır, Rockstar Games ile bağlantısı yoktur.
