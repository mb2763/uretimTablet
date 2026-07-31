## Modul: Fisler

Bu modul, saha operatorunun istasyon uretim akisi disinda elle olusturdugu **fis** (Fire Giris Fisi / Sarf Cikis Fisi) kayitlari ile, sistemde olusan tum istasyon hareket detaylarinin (mamul/fire/iptal/bitis girisleri + fisler) listelenmesini saglar. Tum kayitlar tek bir tabloda tutulur: `IstasyonTakipHareketDetay` (kolon `Turu` enum'a gore ayrisir: `MamulGiris`, `FireMamulGiris`, `UretimBitis`, `UretimIptal`, `FireGirisFisi`, `SarfCikisFisi`). Modul 1 ana giris formu (`Pop_FireVeSarfCikisFisi`), 1 yardimci secim popup'i (`Pop_IstasyonTakipHareketSec`) ve 3 listeleme sayfasindan (`FisListPage`, `IstasyonHareketDetayList`, `IstasyonHareketDetayListIstasyon`) olusur. Tum sayfalar `IstasyonTakipManager` uzerinden veriye erisir; fis kaydetme `IstasyonTakipHareketDetay` tablosuna yalin INSERT/UPDATE yapar (miktar/akis motorunu TETIKLEMEZ — `Uretim_MiktarGuncelle`/`Uretim_PlanlananGuncelle` cagrilmaz).

Giris noktalari: NavMenu "Fişler" grubu (`fisler`, `istasyonhareketdetaylar`, `istasyonhareketdetaylar-Istasyon`) ve Index (anasayfa) hizli erisim kartlari + `FireGiris_Click`/`SarfCikis_Click` butonlari (fis olusturma popup'ini acar).

### Fire ve Sarf Cikis Fisi (`Pop_FireVeSarfCikisFisi.razor`)
**Ne ise yarar:** Operatorun secili bir is emri (istasyon hareketi) icin elle **Fire Giris Fisi** veya **Sarf Cikis Fisi** olusturdugu modal form. Fis turu (`FisTuru` parametresi) hangi alanlarin gosterilecegini belirler: FireGirisFisi -> Fire Miktar + Fire Sebebi; SarfCikisFisi -> Miktar.
**Once ne olmali (onkosul):** Index sayfasinda `FireGiris_Click` (fisTuru=FireGirisFisi) veya `SarfCikis_Click` (fisTuru=SarfCikisFisi) ile cagrilir; `PersonelManager.Personel` ve `PersonelManager.Istasyon` dolu olmali. Form acilirken otomatik olarak `Pop_IstasyonTakipHareketSec` popup'ini acar (operator once is emrini/istasyon hareketini secmek zorunda).
**Sonra ne olur:** Onay'a basilinca `IstasyonTakipManager.SaveStokHareketDetay(Model)` cagrilir -> `IstasyonTakipHareketDetay` tablosuna INSERT/UPDATE (transaction'li). Toast "Kayıt Edildi." gosterilir, popup kapanir. Hicbir uretim prosedurunu (Uretim_MiktarGuncelle vb.) tetiklemez; sadece detay tablosuna yazar. Kaydedilen `Turu` = secili fis turu, `Kodu` = fire sebebi, `Personel`/`KayitEden` = oturum personel kodu.
**Butonlar & kisayollar:**
- `Onay` (MyWindow OkButton) — `WindowButtonClick(true)` -> `Kaydet()`: validasyon (`KayitKontrol`) sonrasi fisi kaydeder.
- `Çıkış` (MyWindow CancelButton) — `WindowButtonClick(false)` -> `Iptal()`: Model'i sifirlar, popup kapanir.
- `Stok Kodu` / `Stok Adi` ButtonEdit — `BtnStokSelect_Click()` -> `frmStokSec.ShowForm()` (Pop_StokSelect). Secimde `StokSelectSuccess` -> Model.StokKodu/StokAdi set edilir. (Istasyon secildikten sonra `_ButonGizle=true` olunca bu alanlar readonly TextBox'a doner.)
- `IsEmriNo` ButtonEdit — `BtnIstasyonSelect_Click()` -> `frmIstHrkSec.ShowForm()` (Pop_IstasyonTakipHareketSec).
- `Fire Sebebi` combo (sadece FireGirisFisi) — `fireSebepList` kaynakli; `CmbKod_SelectedChanged` (govdesi bos, deger `@bind-Value="_fireSebep"` ile tutulur).
- Kisayol: yok (form alaninda klavye kisayolu tanimli degil).
**Cagirdigi katmanlar:**
- Manager/Service: `IstasyonTakipManager.SaveStokHareketDetay(IstasyonTakipHareketDetay)` — `IstasyonTakipHareketDetayService.SaveHareket(mdl)` cagirir; `IstasyonTakipHareketDetay.GetInsertSqlCode()` ile transaction icinde INSERT/UPDATE.
- Manager/Service: `IstasyonTakipManager.GetFireSebepList(kodyerineaciklamaKullan)` — `IstasyonService.GetIstasyonAciklamaList("where Modul='IstasyonFireSebep'")` ile fire sebep listesini doldurur.
- Manager/Service: `IGenelService.IstasyonKodAciklamaKullan()` — kod yerine aciklama gosterim ayarini (`kodyerineaciklamaKullan`) doner.
- SQL/Prosedur: `IstasyonTakipHareketDetay` tablosuna INSERT/UPDATE (GetInsertSqlCode). Prosedur tetiklenmez.
- API: yok (TabletV2 DB'ye dogrudan baglanir).
**Istasyon sirasiyla iliskisi:** Secilen is emri/istasyon hareketi (`Pop_IstasyonTakipHareketSec`) yalnizca oturum acan personelin istasyonu (`PersonelManager.Istasyon`) ile filtrelenir (`HR.IstasyonKodu=istKodu`). Fis bu istasyon hareketine (`IstHrId`, `UrId`, `UrIId`) baglanir ancak operasyon sirasini ilerletmez.
**Notlar:** `IstasyonSelectSuccess` ile Model alanlari (IstHrId, UrId, UrIId, IsEmriNo, IsEmriKodu, Parti, Lot, StokKodu, StokAdi) secilen istasyon hareketinden doldurulur. `KayitKontrol()` validasyonu: StokKodu zorunlu; FireGirisFisi'nde FireMiktar>0 ve Fire Sebebi zorunlu; SarfCikisFisi'nde Miktar>0; IsEmriNo zorunlu.

### Istasyon Hareket Sec (`Pop_IstasyonTakipHareketSec.razor`)
**Ne ise yarar:** Fis formuna baglanacak istasyon hareketini (is emri / UretimIstasyon takibi) listeleyip sectiren yardimci popup. IsEmriNo, recete, stok, planlanan/uretim/fire miktarlari gibi kolonlarla grid gosterir.
**Once ne olmali (onkosul):** `Pop_FireVeSarfCikisFisi` icinden `frmIstHrkSec.ShowForm()` ile acilir; `PersonelManager.Istasyon` (istKodu) dolu olmali. Acilista grid bostur, operator `Ara` ile veya IsEmriNo girip Enter/F10 ile veri ceker.
**Sonra ne olur:** Bir satir secilince (cift tiklama, hizli cift-click ya da `Seç` butonu) `SelectDataSuccess.InvokeAsync(selectedModel)` ile secilen `IstasyonTakipHareket` ust forma (Pop_FireVeSarfCikisFisi.IstasyonSelectSuccess) gonderilir, popup kapanir. Veritabaninda degisiklik yapmaz (salt okuma/secim).
**Butonlar & kisayollar:**
- `Ara` (DxButton, success) — `BtnAra_Click()` -> `GetDataList()`: istasyon hareketlerini ceker.
- Arama kutusu (DxTextBox) — `TxtAra_KeyDown`: `Enter` veya `F10` ile `GetDataList(stkod)` (IsEmriNo eslesmesi ile filtreler).
- Grid satir cift tiklama — `Grid_RowDoubleClick` -> `SelectData()`.
- Grid satir tek tiklama — `Grid_RowClick` -> `Row_Click()` (100-700 ms araliginda iki tiklama olursa hizli cift-click sayilip `SelectData()` cagrilir).
- `Seç` (MyWindow OkButton) — `WindowButtonClick(true)` -> `SelectData()`.
- Iptal (MyWindow CancelButton) — `WindowButtonClick(false)` -> `CancelData()`.
- Pager (DxPager) — sayfa gezinme (PageCountAyarla ile hesaplanir, PageSize=50).
**Cagirdigi katmanlar:**
- Manager/Service: `IstasyonTakipManager.GetIstasyonHareketList(where)` — `IstasyonTakipHareketService.GetIstasyonHareketList(where)`; `IstasyonTakipHareket.GetSelectSqlCode()` ile `IstasyonTakipHareket HR` + `UretimIstasyon` + `ReceteOperasyon` + `ReceteAna` JOIN'leyip olcum sinirlari ve IsEmriNo alt sorgusunu doner. Filtre: `HR.IstasyonKodu=istKodu`, IsEmriNo varsa client-side `Where(c => c.IsEmriNo == Sorgu)`.
- SQL/Prosedur: salt SELECT (IstasyonTakipHareket bazli).
- API: yok.
**Istasyon sirasiyla iliskisi:** Liste daima oturum personelinin istasyonuyla (`HR.IstasyonKodu`) sinirlidir; sadece o istasyona ait aktif/takipteki hareketler secilebilir.
**Notlar:** `SelectData()` `aktifModel.Clone()` ile secimi kopyalar. Grid layout localStorage'da `Grid-IstasyonTakipHareketSelect-Data` anahtariyla saklanir. Bazi kolonlar (StokAdi iki kez) sablonda tekrarli tanimli.

### Fis List (`FisListPage.razor`) — rota: `/fisler`
**Ne ise yarar:** Yalnizca **fis** turundeki istasyon hareket detaylarini (`FireGirisFisi`, `SarfCikisFisi`) tarih/metin/tur filtreleriyle listeler. Operatorun olusturdugu fislerin gozden gecirildigi salt-okuma listesi.
**Once ne olmali (onkosul):** Kullanici giris yapmis olmali (`BasePage` auth); NavMenu "Fişler > Fire ve Sarf Fişleri" veya Index "Fire & Sarf Fişleri" karti ile gelinir. Sayfa bos acilir, veri otomatik yuklenmez.
**Sonra ne olur:** `Ara` ile `IstasyonTakipManager.GetStokHareketDetayList(sql+orderby)` cagrilir, grid `Models` ile dolar. Veritabaninda degisiklik yapmaz (salt liste).
**Butonlar & kisayollar:**
- `Ara` (btn-success) — `GetDataList()`: filtreleri WHERE'e cevirip fis listesini ceker. Sabit filtre: `IstHD.Turu IN('FireGirisFisi','SarfCikisFisi')`.
- `Başlangıç` / `Bitiş` (MyDateEdit) — tarih araligi filtresi (`Cast(IstHD.Tarih as Date)` >= / <=).
- `Ara` metin kutusu (MyTextBox, sorguAra) — StokKodu/StokAdi LIKE filtresi.
- `İşlem Türü` combo (fisTuruList: "", FireGirisFisi, SarfCikisFisi) — `CmbKod_SelectedChanged` ile `fisTuru` set edilir, secili ise `IstHD.Turu=...` eklenir.
- Geri ikonu (MyPageHeader ShowBackIcon) — onceki ekrana doner.
- Grid context menu — `GridContextMenuContainer` (kolon ayarlari; layout `Grid-FisListPage-Data` anahtarinda saklanir).
- Kisayol: yok.
**Cagirdigi katmanlar:**
- Manager/Service: `IstasyonTakipManager.GetStokHareketDetayList(where)` — `IstasyonTakipHareketDetayService.GetIstasyonStokHareketDetayList(where)`; `IstasyonTakipHareketDetay.GetSelectSqlCode()` ile `IstasyonTakipHareketDetay IstHD` + `IstasyonTakipHareket IstHr` + `UretimEmri UR` (IsEmriNo/IsEmriKodu) JOIN'li SELECT.
- SQL/Prosedur: salt SELECT. Prosedur cagirmaz.
- API: yok.
**Istasyon sirasiyla iliskisi:** Personel `IstasyonPersoneli` ise liste `Personel='{userCode}'` ile sadece kendi kayitlariyla sinirlanir; istasyon kodu filtresi yoktur.
**Notlar:** Grid satir tiklama handler'lari (`Grid_RowClick`/`Grid_RowDoubleClick`) bos — detaya gecis yapilmaz. Filtreler string interpolasyonla SQL'e eklenir (parametrize degil).

### Istasyon Hareket Detay List (`IstasyonHareketDetayList.razor`) — rota: `/istasyonhareketdetaylar`
**Ne ise yarar:** Uretim akisindan olusan hareket detaylarini (`MamulGiris`, `FireMamulGiris`, `UretimBitis`, `UretimIptal`) listeler. FisListPage'in uretim-hareketleri muadili; fisleri degil, uretim girislerini gosterir. IsEmriNo/IsEmriKodu kolonlari da grid'de yer alir.
**Once ne olmali (onkosul):** Kullanici giris yapmis olmali; NavMenu "Fişler > Hareket Detayları" ile gelinir. Sayfa bos acilir.
**Sonra ne olur:** `Ara` -> `IstasyonTakipManager.GetStokHareketDetayList(sql+orderby)`; grid dolar. DB degisikligi yok.
**Butonlar & kisayollar:**
- `Ara` (btn-success) — `GetDataList()`. Sabit filtre: `IstHD.Turu IN('FireMamulGiris','MamulGiris','UretimBitis','UretimIptal')`.
- `Başlangıç` / `Bitiş` — tarih araligi filtresi.
- `Ara` metin kutusu — StokKodu/StokAdi LIKE.
- `İşlem Türü` combo (fisTuruList: "", MamulGiris, FireMamulGiris, UretimBitis, UretimIptal) — `CmbKod_SelectedChanged`.
- Geri ikonu — onceki ekran.
- Grid context menu — layout `Grid-IstasyonHareketDetayList-Data` anahtarinda saklanir.
- Kisayol: yok.
**Cagirdigi katmanlar:**
- Manager/Service: `IstasyonTakipManager.GetStokHareketDetayList(where)` — ayni servis/SQL (IstasyonTakipHareketDetay + IstasyonTakipHareket + UretimEmri JOIN).
- SQL/Prosedur: salt SELECT.
- API: yok.
**Istasyon sirasiyla iliskisi:** Personel `IstasyonPersoneli` ise `IstHD.Personel='{userCode}'` ile kendi kayitlariyla sinirlanir; istasyon kodu filtresi uygulanmaz (bu yonuyle IstasyonHareketDetayListIstasyon'dan ayrilir).
**Notlar:** FisListPage ile neredeyse ayni yapi; tek fark sabit Turu filtresi (uretim hareketleri), ek IsEmriNo/IsEmriKodu kolonlari ve `istKodu = PersonelManager.Istasyon` degiskeni (sorguda kullanilmaz).

### Istasyon Hareket Detay List (Istasyon) (`IstasyonHareketDetayListIstasyon.razor`) — rota: `/istasyonhareketdetaylar-Istasyon`
**Ne ise yarar:** Bir onceki sayfanin **istasyon bazli** varyanti: uretim hareket detaylarini (`MamulGiris`, `FireMamulGiris`, `UretimBitis`, `UretimIptal`) sadece oturum acan personelin istasyonu icin (`IstHr.IstasyonKodu`) listeler. Sayfa basligi istasyon kodunu gosterir.
**Once ne olmali (onkosul):** Kullanici giris yapmis ve bir istasyona atanmis olmali (`PersonelManager.Istasyon`); NavMenu "Fişler > Hareket Det. (İstasyon)" veya Index "Hareket Detayları" karti (`IstasyonHareketDetyalar_Click`) ile gelinir. Sayfa bos acilir.
**Sonra ne olur:** `Ara` -> `IstasyonTakipManager.GetStokHareketDetayList(sql+orderby)`; grid dolar. DB degisikligi yok.
**Butonlar & kisayollar:**
- `Ara` (btn-success) — `GetDataList()`. Sabit filtre: `IstHD.Turu IN(...)` + `IstHr.IstasyonKodu='{istKodu}'`.
- `Başlangıç` / `Bitiş` — tarih araligi filtresi.
- `Ara` metin kutusu — StokKodu/StokAdi LIKE.
- `İşlem Türü` combo (MamulGiris, FireMamulGiris, UretimBitis, UretimIptal) — `CmbKod_SelectedChanged`.
- Geri ikonu — onceki ekran.
- Grid context menu — layout `Grid-IstasyonHareketDetayListIstasyon-Data` anahtarinda saklanir.
- Kisayol: yok.
**Cagirdigi katmanlar:**
- Manager/Service: `IstasyonTakipManager.GetStokHareketDetayList(where)` — ayni servis/SQL.
- SQL/Prosedur: salt SELECT (IstHr.IstasyonKodu filtreli).
- API: yok.
**Istasyon sirasiyla iliskisi:** Liste daima `IstHr.IstasyonKodu = PersonelManager.Istasyon` ile o istasyona ait hareketlere kilitlidir; personel bazli (kendi kayitlari) filtre BURADA uygulanmaz, istasyonun TUM hareketleri gosterilir.
**Notlar:** IstasyonHareketDetayList'ten tek farki: personel filtresi yerine istasyon kodu filtresi ve `pageHeader = $"İstasyon Hareket detaylar ( {istKodu} )"` dinamik basligi.
