## Modul: Compenents (Yeniden Kullanilabilir Bilesenler)

`MyUI/Compenents/` klasoru, saha tableti sayfalarinda tekrar kullanilan kucuk gorsel bilesenleri ve yardimci siniflari barindirir. Bilesenler iki gruba ayrilir: (1) Istasyon takip akisinda gercekten kullanilan veri kartlari (`MyCardAktifIslem`, `MyCardAktifIslemMiktar`, `MyCardAciklamaList`, `MyCardIstasyonKontrolAdd`, `GridMasterDetail`) ve (2) sablon/ornek niteligindeki, hicbir sayfada cagrilmayan dashboard kartlari (`MyCardDash`, `MyCardDashLight`, `MyCardDashLight2`, `MyCardFullOrnek`). Ayrica `MyCardAktifStokSec` tanimli ama hicbir sayfada kullanilmiyor. Kartlarin tamami statik Bootstrap CSS bloklari icerir (her dosyada `bg-*`/`text-*` siniflari tekrar tanimlanir) ve renk secimi icin ortak `CardColors` enum'unu kullanir. Veri gosterimi cogunlukla harici `My.Blazor.Controls` kutuphanesindeki `MyTextBilgi` kontrolu ile yapilir; bilesenlerin kendisi Manager/Service cagirmaz, hazir doldurulmus Model/parametre alir (orkestrasyon sayfa tarafindadir). `QRCoder.cs` ve `CardColors.cs` ise bilesen degil, yardimci kod dosyalaridir.

> **Ortak desen (tum kartlar):** Hepsinde `[Parameter] CardColors Colors` ozelligi vardir; set edildiginde `_colorName` alanina enum adi (`primary`, `success`, `info` vb.) yazilir ve karta `bg-@_colorName` Bootstrap arkaplan sinifi uygulanir. Bilesenlerin hicbiri kendi icinde veri tabani/servis cagirmaz; tum veri sayfadan `Model`/parametre olarak gelir.

---

### MyCardAktifIslem (`MyCardAktifIslem.razor`)
**Ne ise yarar:** Aktif islemdeki is emri/recete/stok ust bilgilerini salt-okunur kart olarak gosterir (Istasyon Kodu/Adi, Siparis/Recete Kodu, Stok Kodu/Adi, Recete Adi, Aciklama).
**Once ne olmali (onkosul):** `Model` (tip: `IstasyonTakipHareket`) sayfada doldurulmus olmali. Istege bagli `Colors` (varsayilan `primary`).
**Sonra ne olur:** Sadece goruntuleme; callback/event yok.
**Butonlar & kisayollar:** - (buton yok)
**Cagirdigi katmanlar:**
- Manager/Service: - (yok; veri `Model` ile hazir gelir)
- Kullanilan kontrol: `MyTextBilgi` (harici `My.Blazor.Controls`) — caption + salt-okunur deger gosterir
- SQL/Prosedur: - / API: -
**Istasyon sirasiyla iliskisi:** "Baslat" sonrasi aktif islem ekraninda, calisilan urunun/recetenin kim oldugunu operatore gosterir (mamul uretim asamasi konteksti).
**Notlar:** `IstasyonAktifIslemPage.razor` icinde "Urun Bilgi" sekmesinde kullanilir (`Colors="CardColors.info"`).

---

### MyCardAktifIslemMiktar (`MyCardAktifIslemMiktar.razor`)
**Ne ise yarar:** Aktif islemin miktar ozetini gosterir: Kalan Miktar, Planlanan Miktar, Uretilen Miktar, Fire Miktari.
**Once ne olmali (onkosul):** `Model` (`IstasyonTakipHareket`) — `KalanMiktar`, `PlanlananMiktar`, `UretimMiktari`, `FireMiktari` alanlari dolu olmali. Varsayilan `Colors` = `success`.
**Sonra ne olur:** Sadece goruntuleme; callback yok. Sayfa uretim/fire girisi yaptikca `Model`'i guncelleyip yeniden render eder.
**Butonlar & kisayollar:** - (buton yok)
**Cagirdigi katmanlar:**
- Manager/Service: - (yok)
- Kullanilan kontrol: `MyTextBilgi` (ReadOnly)
- SQL/Prosedur: - / API: -
**Istasyon sirasiyla iliskisi:** Aktif islem suresince (baslat -> uretim/stok/fire -> bitir) miktar takibini canli ozetler; operator daha ne kadar uretecegini buradan gorur.
**Notlar:** `IstasyonAktifIslemPage.razor` icinde aktif islem akordeon basliginin hemen altinda kullanilir (`Colors="CardColors.success"`).

---

### MyCardAciklamaList (`MyCardAciklamaList.razor`)
**Ne ise yarar:** Anahtar-deger seklindeki aciklama/ozellik listesini kart icinde "Kod : Deger" satirlari halinde gosterir (DevExpress `DxStackLayout` ile hizalanmis).
**Once ne olmali (onkosul):** `Models` (tip: `List<AciklamaDeger>`) doldurulmus olmali (her ogenin `Kodu` ve `Deger1` alanlari kullanilir). `Models` null ise kart hic render edilmez. Varsayilan `Colors` = `primary`.
**Sonra ne olur:** Sadece goruntuleme; callback yok.
**Butonlar & kisayollar:** - (buton yok)
**Cagirdigi katmanlar:**
- Manager/Service: - (yok; liste sayfada `aciklamaList` olarak hazirlanir)
- Kullanilan kontrol: `DxStackLayout` / `DxFormLayout` (DevExpress)
- SQL/Prosedur: - / API: -
**Istasyon sirasiyla iliskisi:** Aktif islemde urune ait serbest aciklama/ozellik bilgilerini operatore sunar; uretim oncesi/sirasinda bilgilendirme amaclidir.
**Notlar:** `IstasyonAktifIslemPage.razor` icinde "Aciklamalar" sekmesinde kullanilir (`Models="@aciklamaList"`, `Colors="CardColors.info"`).

---

### MyCardIstasyonKontrolAdd (`MyCardIstasyonKontrolAdd.razor`)
**Ne ise yarar:** Istasyon kontrol kaydi olusturma ekraninin ust ozet kartidir; QR/barkod ile gelen istasyon ve recete bilgilerini salt-okunur gosterir (Istasyon Kodu, Personel, Recete Kodu/Adi, Miktar, Tarih, Barkod metni).
**Once ne olmali (onkosul):** `string` tipinde parametreler set edilmeli: `Personel`, `IstasyonKodu`, `Tarih`, `ReceteKodu`, `ReceteAdi`, `Miktar`, `Barcode`. Varsayilan `Colors` = `success`.
**Sonra ne olur:** Sadece goruntuleme. `OnParametersSetAsync` icinde `StateHasChanged()` cagirir; parametre degisince kendini yeniler.
**Butonlar & kisayollar:** - (buton yok)
**Cagirdigi katmanlar:**
- Manager/Service: - (yok; parametreler sayfada cozulur)
- Kullanilan kontrol: `MyTextBilgi` (ReadOnly)
- SQL/Prosedur: - / API: -
**Istasyon sirasiyla iliskisi:** Kontrol/olcum adimina ait baslik bilgisi; operator QR okuttuktan sonra hangi istasyon/recete icin kontrol giriyorsa onu teyit eder.
**Notlar:** `IstasyonKontrolEklePage.razor` icinde kullanilir (`Personel="@personel" IstasyonKodu="@istasyonkodu" Tarih="@tarih" ReceteKodu="@recetekodu" ReceteAdi="@receteadi" Miktar="@miktar" Barcode="@barcode"`).

---

### GridMasterDetail (`GridMasterDetail.razor`)
**Ne ise yarar:** Alternatif (recete) stok secimi icin master-detail grid'in detay satiridir. Bir planlanan stok satirinin altinda secilebilecek alternatif/alt stoklari (`ReceteStok`) DevExpress `DxGrid` ile listeler ve her satirda "Sec" butonu sunar.
**Once ne olmali (onkosul):**
- `PlanModel` (`PlanlananStokModel`) — hangi recete detay satiri (`RcDId`, `UrIId`, `UrSTId`) icin oldugu
- `StokListModel` (`List<ReceteStok>`) — tum recete stoklari (bilesen `RcDId`'ye gore filtreler -> `StokListSecilen`)
- `StokSecEvent` (`Action<Guid?, Guid?, ReceteStok>`) — secim callback'i set edilmeli
- `StokListSecilen` bos ise grid hic render edilmez.
**Sonra ne olur:** "Sec" butonuna basilinca `StokSecEvent.Invoke(PlanModel.UrIId, PlanModel.UrSTId, secilenReceteStok)` cagrilir; sayfa bu callback'te stok degisimini yurutur.
**Butonlar & kisayollar:**
- `Sec` — secili `ReceteStok`'u sayfaya geri bildirir (stok degistirme akisini tetikler)
**Cagirdigi katmanlar:**
- Manager/Service: - (bilesen icinde yok). Callback hedefi sayfadaki `BtnStok_SecDetay(Guid? urIId, Guid? urSTId, ReceteStok stk)` -> orada `Stok_Degistir(...)` calistirilir; uretim baslamissa ("UretimMiktari > 0") degistirme engellenir.
- Kullanilan kontrol: `DxGrid` (DevExpress)
- SQL/Prosedur: - (degisim sayfa/Manager katmaninda) / API: -
**Istasyon sirasiyla iliskisi:** Aktif islem oncesi/sirasinda, planlanan stok yerine alternatif stok secimi yapilan adimda kullanilir; uretim baslamadan once gecerlidir.
**Notlar:** `IstasyonAktifIslemPage.razor` "Alternatif Stoklar" grid'inin `DetailRowTemplate`'inde kullanilir (`PlanModel="dt" StokListModel="stl" StokSecEvent="@BtnStok_SecDetay"`). Tek CSS'siz, gercekten interaktif bilesendir.

---

### MyCardAktifStokSec (`MyCardAktifStokSec.razor`)
**Ne ise yarar:** Planlanan stok + secilen alternatif stoklari tablo/satir olarak gosterme amacli bir kart. Aktif kod, `PlanModel`'in stok bilgilerini ve `StokListSecilen` icindeki alt stoklari `<table>` icinde listeler; ana liste gorunumu `@* ... *@` ile yorum satirina alinmistir.
**Once ne olmali (onkosul):** `PlanModel` (`PlanlananStokModel`), `StokListModel` (`List<ReceteStok>`) doldurulmali; `OnInitialized`'da `StokListModel`'i `PlanModel.RcDId`'ye gore filtreleyip `StokListSecilen`'i ve `AltStokVar` bayragini hesaplar. `StokListSecilen` bos olursa `StokListModel.Where(...)` cagirisi `StokListModel` null oldugunda hata verebilir.
**Sonra ne olur:** Sadece goruntuleme; callback yok.
**Butonlar & kisayollar:** - (buton yok; "Sec" islevi yorumlu/yok)
**Cagirdigi katmanlar:**
- Manager/Service: - (yok)
- Kullanilan kontrol: ham HTML tablosu + `oi-zoom-in/zoom-out` ikonu (alt stok var/yok gostergesi)
- SQL/Prosedur: - / API: -
**Istasyon sirasiyla iliskisi:** Alternatif stok secimi adimina yonelik tasarlanmis; ancak islevsel secim akisi `GridMasterDetail`'e tasinmis durumdadir.
**Notlar:** **Hicbir sayfada kullanilmiyor** (referans bulunamadi). Buyuk olcude `GridMasterDetail`'in onceki/alternatif tablo tabanli surumu gibi gorunen, kullanim disi bir bilesendir.

---

### MyCardDash (`MyCardDash.razor`)
**Ne ise yarar:** Dashboard tipi tiklanabilir ozet karti; bir ikon, baslik (`Text`), buyuk miktar (`Miktar`) ve iki adet alt bilgi satiri (`FooterText`/`FooterMiktar`, `FooterText2`/`FooterMiktar2`) gosterir.
**Once ne olmali (onkosul):** `Text`, `Miktar`, `Icon` (varsayilan `oi oi-cog`), istege bagli footer alanlari ve `Click` (`Action`). Varsayilan `Colors` = `primary`.
**Sonra ne olur:** Kart govdesine tiklayinca `Click` Action'i calistirilir (`@onclick="@Click"`).
**Butonlar & kisayollar:**
- Kart govdesi tikla — `Click` callback'ini tetikler
**Cagirdigi katmanlar:**
- Manager/Service: - (yok)
- Kullanilan kontrol: ham HTML + OpenIconic (`feather`/`oi-*`) ikon
- SQL/Prosedur: - / API: -
**Istasyon sirasiyla iliskisi:** Dogrudan istasyon akisina bagli degil; menu/dashboard sayisal ozet karti olarak tasarlanmistir.
**Notlar:** **Hicbir sayfada kullanilmiyor** (sablon/ornek bilesen).

---

### MyCardDashLight (`MyCardDashLight.razor`)
**Ne ise yarar:** Sade, ortalanmis, tiklanabilir baslik karti; `Size` (1-7) ile baslik buyuklugu (h1..h7) secilen tek satirlik ikon+metin gosterir.
**Once ne olmali (onkosul):** `Text` (string), `Icon` (varsayilan `oi oi-document`), `Size` (varsayilan 2), `Click` (`Action`). Varsayilan `Colors` = `primary`.
**Sonra ne olur:** Kart govdesine tiklayinca `Click` calistirilir.
**Butonlar & kisayollar:**
- Kart govdesi tikla — `Click` callback'ini tetikler
**Cagirdigi katmanlar:**
- Manager/Service: - (yok)
- Kullanilan kontrol: ham HTML + OpenIconic ikon
- SQL/Prosedur: - / API: -
**Istasyon sirasiyla iliskisi:** Dogrudan iliski yok; menu/navigasyon butonu gorunumu icin tasarlanmis.
**Notlar:** **Hicbir sayfada kullanilmiyor** (sablon/ornek bilesen). `MyCardDashLight2` ile neredeyse ayni; fark `Text` tipinde.

---

### MyCardDashLight2 (`MyCardDashLight2.razor`)
**Ne ise yarar:** `MyCardDashLight`'in `Text` parametresinin `string` yerine `RenderFragment` (icerik sablonu) aldigi surumu; `Size` (1-7) ile baslik buyuklugu secilebilen tiklanabilir kart.
**Once ne olmali (onkosul):** `Text` (`RenderFragment?` — ic icerik), `Icon` (varsayilan `oi oi-document`), `Size` (varsayilan 2), `Click` (`Action`). Varsayilan `Colors` = `primary`.
**Sonra ne olur:** Kart govdesine tiklayinca `Click` calistirilir.
**Butonlar & kisayollar:**
- Kart govdesi tikla — `Click` callback'ini tetikler
**Cagirdigi katmanlar:**
- Manager/Service: - (yok)
- Kullanilan kontrol: ham HTML + OpenIconic ikon; cocuk icerik `RenderFragment` ile
- SQL/Prosedur: - / API: -
**Istasyon sirasiyla iliskisi:** Dogrudan iliski yok; ozel icerikli menu/dashboard butonu icin tasarlanmis.
**Notlar:** **Hicbir sayfada kullanilmiyor** (sablon/ornek bilesen).

---

### MyCardFullOrnek (`MyCardFullOrnek.razor`)
**Ne ise yarar:** Bootstrap kart yapisinin (card-header / card-body / card-title / card-text) referans/ornek goruntusu; sabit "Header" ve "primary card title" metinleri icerir.
**Once ne olmali (onkosul):** Parametre yok; `@code` blogu bostur. Tamamen statik.
**Sonra ne olur:** Sadece statik goruntu; etkilesim yok.
**Butonlar & kisayollar:** - (yok)
**Cagirdigi katmanlar:**
- Manager/Service: - / SQL: - / API: -
**Istasyon sirasiyla iliskisi:** Yok.
**Notlar:** **Hicbir sayfada kullanilmiyor.** Yeni kart tasarlarken kopyalanacak CSS/HTML iskeleti islevi goren ornek dosyadir.

---

### CardColors (`CardColors.cs`) — yardimci enum
**Ne ise yarar:** Tum `MyCard*` bilesenlerinin `Colors` parametresinde kullandigi renk numaralandirmasi. Deger adi dogrudan Bootstrap `bg-*` sinifina cevrilir.
**Degerler:** `primary, secondary, success, info, warning, danger, light, dark, black, white` (namespace: `MyUI.Compenents`).
**Notlar:** Bilesen degil, paylasilan tip. `_Imports.razor`'da `@using MyUI.Compenents` ile her sayfada erisilebilir (`Colors="CardColors.success"` kullanimi).

---

### QRCoder (`QRCoder.cs`) — yardimci sinif (QR uretimi)
**Ne ise yarar:** Acik kaynak QRCoder kutuphanesinin `System.Drawing.Bitmap` tabanli `QRCode` sinifi ve `QRCodeHelper`. Verilen QR matrisinden (`QRCodeData`) bitmap uretir; renk/ikon/quiet-zone secenekleri sunar (`GetGraphic(...)`).
**Onkosul:** `QRCodeData` (uygulamada `QRCodeGenerator.CreateQrCode(...)` ile uretilir). Windows + `System.Drawing` gerektirir.
**Cagirdigi/iliskisi:**
- Kullanici: `MyUI/Pages/IstasyonTakipler/QerCodeManager.cs` -> `QuerCodeManager.GetQuerCode(text)` bu sinifi cagirir; QR'i PNG'ye yazip `data:image/png;base64,...` string'i dondurur.
- Sayfalar: `Index.razor` ve `IstasyonAktifIslemPage.razor` icindeki `GenerateQRCode()` -> `QuerCodeManager.GetQuerCode(...)` ile operator/istasyon QR'ini olusturur (format: `userCode;istasyon;tarih; ; ; ; ;`).
**Notlar:** Gorsel bilesen degildir; `namespace QRCoder`. `MyTextBilgi` gibi sahne bilesenleriyle karistirilmamalidir.

---

## Ozet Tablo

| Bilesen | Tip | Kullanildigi yer | Etkilesim |
|---|---|---|---|
| MyCardAktifIslem | Veri karti | IstasyonAktifIslemPage (Urun Bilgi sekmesi) | Salt-okunur |
| MyCardAktifIslemMiktar | Veri karti | IstasyonAktifIslemPage (miktar ozeti) | Salt-okunur |
| MyCardAciklamaList | Veri karti | IstasyonAktifIslemPage (Aciklamalar sekmesi) | Salt-okunur |
| MyCardIstasyonKontrolAdd | Veri karti | IstasyonKontrolEklePage (ust ozet) | Salt-okunur |
| GridMasterDetail | Interaktif grid | IstasyonAktifIslemPage (alternatif stok detay satiri) | `StokSecEvent` callback |
| MyCardAktifStokSec | Veri karti | **Kullanilmiyor** | - |
| MyCardDash | Dashboard karti | **Kullanilmiyor** | `Click` |
| MyCardDashLight | Dashboard karti | **Kullanilmiyor** | `Click` |
| MyCardDashLight2 | Dashboard karti | **Kullanilmiyor** | `Click` |
| MyCardFullOrnek | Statik ornek | **Kullanilmiyor** | - |
| CardColors | Enum (yardimci) | Tum MyCard* bilesenleri | - |
| QRCoder | Yardimci sinif | QerCodeManager -> Index, IstasyonAktifIslemPage | - |
