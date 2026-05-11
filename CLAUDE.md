# CLAUDE.md - WebUretim TabletV2 (Saha Uygulamasi)

## Proje Ozeti

Uretim sahasinda calisanlar (istasyon operatorleri, depo gorevliieri) icin tablet/mobil web arayuzu. Blazor Server-Side ile gelistirilmis, istasyon takibi, iş emri başlatma/durdurma, mal kabul ve uretim kontrol modulleriyle UretimV4 sisteminin **saha uzantisidir**. Barkod tarama, QR kod uretimi, kontrol formlari, hareket durdurma sebepleri gibi tablet'e uygun ozellikler icerir.

ASP.NET Core 7.0 Blazor Server + DevExpress Blazor 23.2.3 + Bootstrap 5 ile sunulur. Windows Service olarak da host edilebilir.

## Iliskili Projeler

| Proje | Rol | Iletisim |
|-------|-----|----------|
| **UretimV4** (`D:\Projelerimmm\UretimV4`) | WinForms masaustu ERP (CepPatronERP.exe) | Tabletten farkli; ayni DB'ye bagli |
| **WebUretim ApiFeza V1** (`D:\Projelerimmm\WebUretim ApiFeza V1`) | REST API (MyApi.dll) | Bazi senaryolarda API uzerinden cagrilar yapilabilir |
| **WebUretim TabletV2** *(bu proje)* | Blazor Server Saha UI | Dogrudan DB'ye baglanir (My/DataAccess uzerinden) |

Tum projeler ayni iki veritabanini paylasir:
- **Uretim DB** (`programconnection`): `UretimV3_FEZA`
- **Mikro DB** (`mikroconnection`): `MikroDB_V16_FEZA`

> **Onemli**: TabletV2 uretim/mal kabul kayitlarini API uzerinden DEGIL, **dogrudan EF Core + Dapper ile** yazar. ApiFeza V1 farkli (eski) ihtiyaclar icindir.

## Teknoloji Yigini

- **Framework**: .NET 7.0 (MyUI Web), .NET 6.0 (My Class Library)
- **UI**: Blazor Server-Side + DevExpress.Blazor 23.2.3 (Grid, Accordion, Layout, vb.) + Bootstrap 5
- **Veritabani**: SQL Server 
  - EF Core 6.0.9 (`MyDbContext`, `MyDbContextMikro`) - sema/sorgular
  - Dapper 2.1.28 - performansli raw SQL
- **Auth**: Cookie Authentication (`Microsoft.AspNetCore.Authentication.Cookies 2.1.34`) - 1 gun
- **Barkod**: BlazorBarcodeScanner.ZXing.JS 1.0.4 (kamera ile tarama)
- **QR Kod**: QRCoder 1.4.3 (QR uretimi)
- **Yardimcilar**:
  - Flurl.Http 4.0.2 - dis HTTP cagrilar
  - RestSharp 110.2.0 - REST istemcisi
  - SequentialGuid 4.0.4 - sirali Guid uretimi
  - Newtonsoft.Json 13.0.2 + JsonSchema 3.0.14
  - Blazored.LocalStorage 4.5.0, Blazored.Toast 4.1.0
  - Serilog 2.10.0 + Sinks.File 5.0.0
- **Hosting**: Microsoft.Extensions.Hosting.WindowsServices 7.0.0 (Windows Service)

### Ozel DLL'ler (`Dll/` klasoru)
- `My.Blazor.dll` (.NET 6, DevExpress.Blazor 23.2.3 bagimliligi) - paylasilan Blazor bilesenleri ve layout
- `My.Core.dll` - paylasilan core yardimcilar
- `My.Sms.dll` - SMS gonderim kutuphanesi

## Cozum Yapisi

```
WebUretimTabletV2.sln
├── My/                          # Class Library (.NET 6)
│   ├── Business/
│   │   ├── DepoStoklar/         # IDepoStokFisService
│   │   ├── Geneller/            # IGenelService
│   │   ├── IstasyonTakipler/    # IIstasyonTakipHareketService, *Log, *StokHareket, *Detay
│   │   ├── Istasyonlar/         # IIstasyonService, IIstasyonKontrolService, IAciklamaDegerService
│   │   ├── Managers/            # IstasyonTakipManager, IstasyonSevkManager, UretimIstasyonManager,
│   │   │                        # UretimIstasyonTakipManager, IstasyonMalKabulManager, PersonelYetkiManager, SiteAyarManager
│   │   ├── Personeller/         # IPersonelService, IAccountService (tablet kullanici)
│   │   ├── SmsAyarlar/          # ISmsAyarService
│   │   ├── Stoklar/             # IStokService
│   │   ├── UretimKontroller/    # IUretimKontrolService
│   │   ├── UretimStokFisler/    # IUretimStokFisService
│   │   ├── UretimTalepler/      # IUretimTalepService
│   │   ├── RolTuru.cs           # Rol enum tanimi
│   │   └── (CariHesaplar, Developer, Kullanici klasorleri csproj'da derleme disi)
│   ├── DataAccess/Data/         # MyDbContext, MyDbContextMikro (EF Core DbContext)
│   ├── Entities/                # POCO modeller (Auth, Ayarlar, DepoStoklar, IstasyonTakipler, vb.)
│   └── MyLog/                   # Serilog log dosyalari
└── MyUI/                        # Blazor Server (.NET 7)
    ├── Areas/Identity/Pages/    # ASP.NET Core Identity sayfalari (Account, Shared)
    ├── Compenents/              # Ozel bilesenler (MyCard*, GridMasterDetail, QRCoder, CardColors)
    ├── Helpers/                 # Yardimci siniflar
    ├── Pages/
    │   ├── BarcodeScan/         # Barkod tarama sayfalari
    │   ├── BasePages/           # Tum sayfalarin temel sinifi (auth, toast, vb.)
    │   ├── Fisler/              # Fis sayfalari (Pop_IstasyonTakipHareketSec, vb.)
    │   ├── IsEmirleri/          # IstasyonTakipPage (is emir takip)
    │   ├── IstasyonKontroller/  # IstasyonKontrolListPage
    │   ├── IstasyonMalKabulPages/ # MalKabulListPage, MalKabulIstasyonListPage
    │   ├── IstasyonTakipListler/ # Aktif/Bekleyen/Biten/Durdurulan islemler listeleri
    │   ├── IstasyonTakipler/    # IstasyonAktifIslemPage, BaslatKontrol, OlcumGiris, StokFire, durdurma sebebi
    │   ├── KullaniciPages/      # KullaniciSifreDegisPopupPage (cogu Kullanici sayfasi csproj'da derleme disi)
    │   ├── ServisPages/         # Servis (Windows Service) ayar sayfalari
    │   ├── StokPages/           # Pop_StokSelect
    │   ├── Index.razor, _Host.cshtml, _Layout.cshtml, Reconnect.razor, Error.cshtml
    │   └── (CariPages, MyCompenents, Silinecek klasorleri csproj'da tamamen derleme disi)
    ├── Services/                # MySmsService
    ├── Shared/                  # MainLayout, NavMenu vb.
    ├── App.razor, _Imports.razor, Program.cs
    ├── appsettings.json         # ConnectionStrings (Uretim + Mikro), SiteAyar
    └── wwwroot/                 # CSS, JS, gorseller, DevExpress static dosyalar
```

## Derleme

### ON KOSUL: DevExpress.Blazor 23.2.3 paketi

> ⚠️ **Onemli**: Bu proje DevExpress.Blazor **23.2.3** versiyonuna baglidir, ancak yerel makinede yalnizca DevExpress 24.2 NuGet feed'i kurulu. NuGet `23.2.3` bulunamadigi icin otomatik olarak `24.2.3`'e dusurur (NU1603 uyarisi), ancak 24.2.3 yalnizca `net8.0` icin DLL icerir — `net7.0` projesi DLL ile referans kurmaz ve **149+ derleme hatasi** alir (GridElementType, IGrid, GridCustomizeElementEventArgs, vb. bulunamaz).

#### Cozum Yolu (Onerilen): DevExpress 23.2 yukle
1. DevExpress Universal/DXperience 23.2.x lisansli kurulumunu makineye yukle (varsayilan yer: `C:\Program Files\DevExpress 23.2\Components\System\Components\Packages`)
2. NuGet feed dosyasi otomatik olusur: `C:\Program Files (x86)\NuGet\Config\DevExpress 23.2.config`
3. Derleme yapilirken NuGet `DevExpress.Blazor 23.2.3` paketini bulup `lib/net6.0/` ve `lib/net7.0/` assetlerini kullanir
4. `dotnet restore` ve sonra `dotnet build` calistir

#### Alternatif (Riskli): .NET 8 + DevExpress.Blazor 24.2.3'e yukseltme
- `MyUI.csproj` icinde `<TargetFramework>net7.0</TargetFramework>` → `net8.0`
- `DevExpress.Blazor` paketini 24.2.3'e yukselt
- **Engel**: `Dll/My.Blazor.dll` 23.2.3 spesifik tipler kullaniyor (IGrid, GridCustomizeElementEventArgs, GridElementType, GridPersistentLayout, GridSearchTextParseMode vb.) → bu DLL'in kaynak kodu olmadan tamir edilemez
- Bu cozumun ise yaramasi icin My.Blazor.dll kaynak koduyla yeniden derlenmesi gerek

#### Mevcut Hata Ozeti
```
443 Hata - CS0246: 'GridXxx' türü bulunamadı
   - GridRowClickEventArgs, GridPersistentLayoutEventArgs, GridSearchTextParseMode
   - GridDataColumnCellDisplayTemplateContext, GridFocusedRowChangedEventArgs
   - GridCustomizeElementEventArgs, AccordionItemCancelEventArgs, GridPersistentLayout
```

### Derleme Komutu (DevExpress 23.2 kurulu varsayalim)
```powershell
cd "D:\Projelerimmm\WebUretim TabletV2"
dotnet build WebUretimTabletV2.sln
```

Cikti: `MyUI\bin\Debug\net7.0\MyUI.dll` + `MyUI.exe`.

### My (class lib) tek basina build edilir
```powershell
dotnet build "D:\Projelerimmm\WebUretim TabletV2\My\My.csproj"
```
0 hata, sadece NU1902 (RestSharp 110.2.0 guvenlik aciği uyarisi). 

## Calistirma

### Development
```powershell
cd "D:\Projelerimmm\WebUretim TabletV2\MyUI"
dotnet run
```
Adresler (launchSettings.json):
- HTTPS: `https://localhost:7559`
- HTTP: `http://localhost:5559`
- IIS Express: `http://localhost:50964`, SSL: `44376`

### Production / Windows Service
`Program.cs`'te `app.UseHttpsRedirection()` aktif. Kestrel config (yorum satirinda) `http://*:81` portunu dinler — kullanilmak istenirse `appsettings.json`'da Kestrel bolumunu acin.

```powershell
sc.exe create WebUretimTabletV2 binPath="D:\Projelerimmm\WebUretim TabletV2\MyUI\bin\Release\net7.0\MyUI.exe"
sc.exe start WebUretimTabletV2
```

### Publish
```powershell
dotnet publish WebUretimTabletV2.sln -c Release -o D:\TabletV2_Publish
```

## Konfigurasyon (appsettings.json)

```json
{
  "ConnectionStrings": {
    "programconnection": "Server=192.168.3.201;Database=UretimV3_FEZA;User Id=sa;Password=99;TrustServerCertificate=True;",
    "mikroconnection":   "Server=192.168.3.201;Database=MikroDB_V16_FEZA;User Id=sa;Password=99;TrustServerCertificate=True;"
  },
  "SiteAyar": {
    "SiteAdi": "ERP",
    "VarsayilanDepo": "1",
    "UretimTalepSeri": "TLP"
  },
  "AllowedHosts": "*"
}
```

| Anahtar | Aciklama |
|---------|----------|
| `programconnection` | Uretim DB (UretimV3_FEZA) — UretimV4 + ApiFeza V1 ile ortak |
| `mikroconnection` | Mikro ERP DB (MikroDB_V16_FEZA) — UretimV4 + ApiFeza V1 ile ortak |
| `SiteAyar.SiteAdi` | Site basligi (`ERP`) |
| `SiteAyar.VarsayilanDepo` | Varsayilan depo kodu (`1`) |
| `SiteAyar.UretimTalepSeri` | Uretim talep seri kodu (`TLP`) |

`SiteAyar` bolumu `SiteAyarModel` siniflandirmasiyla yuklenir ve `SiteAyarManager` singleton'una verilir (`Program.cs:53,76`).

## Mimari Akis

### DI Service Kaydi (Program.cs)
1. `MyDbContext` + `MyDbContextMikro` - EF Core DbContext'leri (Scoped) - SQL Server provider
2. **Scoped service'ler** (her HTTP request basina yeni instance):
   - `IAccountService`, `IPersonelService`, `IGenelService`, `IIstasyonService`, `IIstasyonTakipHareketService`, `IIstasyonTakipHareketLogService`, `IIstasyonTakipStokHareketService`, `IIstasyonTakipHareketDetayService`, `IAciklamaDegerService`, `IIstasyonKontrolService`, `ISmsAyarService`, `IStokService`, `IUretimTalepService`, `IDepoStokFisService`, `IUretimStokFisService`, `IUretimKontrolService`
3. **Scoped Manager'lar** (cok service koordine eden):
   - `PersonelYetkiManager`, `MySmsService`, `IstasyonTakipManager`, `IstasyonSevkManager`, `UretimIstasyonManager`, `UretimIstasyonTakipManager`, `IstasyonMalKabulManager`
4. **Singleton**: `SiteAyarManager`(siteAyar) - tum kullaniciya ortak ayarlar
5. `builder.Services.AddCoreService()` - paylasilan extension (My.Blazor.dll icinden) ile temel DI kayitlari

### Blazor Server Konfigurasyonu
- `AddServerSideBlazor` ozellestirmeleri (Program.cs:25-35):
  - `ClientTimeoutInterval = 10 dakika` (mobil kotu baglanti icin)
  - `KeepAliveInterval = 15 saniye`
  - `HandshakeTimeout = 45 saniye`
  - `MaximumReceiveMessageSize = 1 MB`
  - `EnableDetailedErrors = false` (production); `DetailedErrors = true` (circuit)
- `AddDevExpressBlazor`: Bootstrap v5, SizeMode = Medium
- `MapBlazorHub` ozel WebSocket timeout'lar: CloseTimeout 1:01:01, LongPolling PollTimeout 1 saat
- `_Host.cshtml` fallback page

### Authentication
- Cookie Auth, scheme adi `CookieAuthenticationDefaults.AuthenticationScheme`
- Expire: **1 gun**
- Login akisi: `AccountService` (Personel tablosu uzerinden) - kullanici bilgisi cookie'ye yazilir
- `Areas/Identity/Pages/` ASP.NET Core Identity scaffold'u kismen mevcut

### Localization
- `app.UseRequestLocalization("tr")` (iki kez cagrilir - 97 ve 110. satirlarda)
- Satellite resources sadece `tr` (csproj `<SatelliteResourceLanguages>tr</SatelliteResourceLanguages>`)

## Onemli Modul Akislari

### Istasyon Takip Akisi
1. **Operator login** → tablet web arayuzu acilir
2. **IstasyonTakipPage** (`Pages/IsEmirleri/`) - kullaniciya atanan is emirleri (Bekleyen/Aktif/Biten/Durdurulan filtre sekmeleri)
3. **Baslatma** → `IstasyonAktifIslemPage`:
   - `IstasyonHareketBaslatKontrolPopupPage` - on kontrol formu
   - Operator stok onlemleri girer (`IstasyonAktifIslemMamulUretimGirisPopupPage`)
   - Mamul cikar, fire varsa kaydedilir (`IstasyonAktifIslemStokFireGirisPopupPage`)
   - Kontrol degerleri (`Pop_IstasyonAktifIslemOlcumGiris`)
4. **Durdurma** → `IstasyonAktifIslemHareketDurdurmaSebepPopupPage` - sebep secimi (`AciklamaDeger` tablosundan)
5. **Bitirme** → `IstasyonBitenIslemPage` - tamamlanan kayitlar; sonraki istasyona sevk: `IstasyonSevkManager`

### Mal Kabul
- `MalKabulListPage` / `MalKabulIstasyonListPage` - depodan istasyona giris fisi
- `IstasyonMalKabulManager` orkestrasyonu (stok hareket olusturma, lot/parti kaydi)

### Kontrol Akisi
- `IstasyonKontrolListPage` - kontrol bekleyen kayit listesi
- `UretimKontrolService` + `UretimKontroller` entity'leri (UretimV4'teki kontrol raporu ile **farkli sistem**; bu daha basit, mobil-uyumlu form)

### Barkod
- `Pages/BarcodeScan/` boş klasor (csproj'da `Folder Include` ile rezerve edilmis) - ileride doldurulacak
- `BlazorBarcodeScanner.ZXing.JS` ile tarayici-kamera kullanilir

## Kod Konvansiyonlari

### Adlandirma
- **Turkce + Saha terimleri**: Istasyon, Hareket, MalKabul, Mamul, Fire, StokFis, Sevk, Talep, Personel
- **Sayfa kalibi**:
  - `<Modul>Page.razor` - ana sayfa
  - `Pop_<Ad>.razor` - popup/modal
  - `<Ad>PopupPage.razor` - DevExpress Popup component bazli
- **Service**: `I<Ad>Service` + `<Ad>Service`
- **Manager**: `<Modul>Manager`
- **Code-behind**: `XxxPage.razor.cs` (partial class)

### _Imports.razor
Tum sayfalarda otomatik:
- `DevExpress.Blazor`
- `My.Blazor.*` (Controls, Layouts, Compenents)
- `My.Core`
- Tum business service'ler ve entity'ler
- `MyUI.Helpers`, `MyUI.Pages.BasePages`, `MyUI.Compenents`

### Derleme Disi Birakilan
csproj `Compile Remove`:
- `My/Business/CariHesaplar`, `Developer`, `Kullanici` klasorleri
- `My/Entities/Developer/`
- `My/Entities/Auth/Yetki.cs`, `Modeller/CariHesapModel.cs`, `SelectKodModel.cs`, `SelectSeriSiraModel.cs`, `SelectTarihByCariKodModel.cs`, `SelectTarihModel.cs`, `SiteAyarlar.cs`, `Personeller/PersonelPasUpdateModel.cs`, `PersonelYetkiModelOld.cs`
- `MyUI/Pages/CariPages/`, `MyCompenents/`, `Silinecek/`
- `MyUI/Pages/KullaniciPages/AdminPage`, `YoneticiPage`, `KullaniciPageOld`, `KullaniciYetkiDegistirPage` (eski Kullanici sayfalari kapatilmis)

## Iliskili Projelerle Etkilesim

### UretimV4 (CepPatronERP.exe) ile
- **Ayni Uretim DB ve Mikro DB**'yi paylasir
- TabletV2'nin yaptigi tum hareket kayitlari (IstasyonTakipHareket, UretimStokFis, vb.) UretimV4'te de gorunur
- UretimV4 raporlama ve uretim emri olusturma icin; TabletV2 sahada operatorler icin

### WebUretim ApiFeza V1 ile
- TabletV2 normalde API'yi kullanmaz; dogrudan DB'ye baglanir
- `RestSharp` ve `Flurl.Http` paketleri yuklu (`My/My.csproj:45`, `MyUI/MyUI.csproj:37`) ama Program.cs'de HttpClient registered olsa da spesifik bir API client'i yok — `MySmsService` digital SMS provider'a HTTP yapabilir

### My.Blazor.dll Kucuk Yapisi
Bu DLL'nin icinde:
- `My.Blazor.Controls.*` - ozel input/select/grid wrapper'lari
- `My.Blazor.Controls.Base` - base bilesen siniflari
- `My.Blazor.Controls.Grid` - DevExpress DxGrid sarmali
- `My.Blazor.Layouts` - ortak layout'lar (MainLayout vb.)
- `My.Blazor.Compenents` - paylasilan UI parcalari
- `AddCoreService()` extension methodu (DI'a koreServisleri kaydeder)

## Bilinen Sorunlar / Notlar

1. **DevExpress.Blazor 23.2.3 yerel olarak yok** (en kritik problem) - bkz. yukaridaki "Derleme" bolumu
2. **.NET 7 SDK kurulu degil** (yalnizca .NET 8 ve .NET 9). .NET 8 SDK net7.0 hedefine derleyebilir, runtime .NET 7.0.20 mevcut → calisma engellenmez
3. **RestSharp 110.2.0 guvenlik acigi** (NU1902 - GHSA-4rr6-2v9v-wcpc) - guncellenmesi onerilir
4. **EF Core 6.0.9** kullanir ama `Microsoft.Data.SqlClient 5.1.5` (yeni versiyon) - bu kombinasyon stabil; sorun cikarsa SqlClient'i 5.0.x'a indir
5. **Cookie ExpireTimeSpan = 1 gun** - uzun kullanim icin saglik dengeli mi tartismali
6. **app.UseRequestLocalization("tr") iki kez cagriliyor** (Program.cs:97 ve 110) - zararsiz ama gereksiz
7. **Pages/BarcodeScan klasoru bos** - `<Folder Include>` ile rezerve edilmis, ileride doldurulacak
8. **Areas/Identity kismen aktif** - ASP.NET Core Identity scaffold parcasi var ama Program.cs'de Identity DI yok; mevcut Auth `Cookie` schema'sina dayanir

## Hizli Baslangic Kontrol Listesi

- [ ] .NET 8 SDK kurulu (`dotnet --list-sdks`)
- [ ] .NET 7 Runtime kurulu (`dotnet --list-runtimes` - 7.0.x gorunmeli)
- [ ] **DevExpress Universal 23.2.x kurulu** (yoksa build basarisiz)
- [ ] SQL Server 192.168.3.201 erisilebilir
- [ ] `sa` kullanicisinin `UretimV3_FEZA` ve `MikroDB_V16_FEZA` DB'lerine erisim yetkisi var (veya appsettings duzenlenmis)
- [ ] `Dll\` klasorunde 3 DLL mevcut (My.Blazor, My.Core, My.Sms)
- [ ] `dotnet restore WebUretimTabletV2.sln` - paketler yuklendi (DevExpress.Blazor.23.2.3 cozumlendi)
- [ ] `dotnet build WebUretimTabletV2.sln` - 0 hata
- [ ] `dotnet run --project MyUI` calistir
- [ ] `http://localhost:5559/` acilir, Identity/login sayfasina yonlendirir
