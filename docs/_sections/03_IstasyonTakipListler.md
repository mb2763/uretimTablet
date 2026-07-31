## Modul: IstasyonTakipListler

Bu modul, saha istasyon takip islemlerinin **salt-okunur izleme/raporlama (list) ekranlarini** icerir. Dort ayri sayfa, uretim istasyon islemlerini durumlarina gore listeler: Aktif (devam eden), Bekleyen (henuz hicbir istasyon hareketi acilmamis is emirleri), Biten (tamamlanmis) ve Durdurulan. Bu sayfalar gercek operasyon (baslat/durdur/bitir/uretim girisi) yapmaz; sadece DevExpress `DxGrid` ile veriyi gosterir, kolon duzeni localStorage'da saklanir ve geri (back) ikonuyla cikilir. Veri TabletV2'nin DB'ye dogrudan baglanan `IstasyonTakipManager` -> `IstasyonTakipHareketService` katmaniyla cekilir (API kullanmaz). Aktif/Biten/Durdurulan sayfalari ayni `IstasyonTakipHareket` tablosunu `Durumu` alanina gore filtreler; Bekleyen sayfasi ise `UretimIstasyon` + `UretimOperasyon` joinli, henuz takip hareketi olmayan kayitlari hesaplar.

Tum sayfalar `BasePage`'den turer ve girisde `PersonelManager.Personel.IstasyonPersoneli` (veya `Admin`) yetkisini kontrol eder; yetki yoksa `history.back` ile geri atilir. Grid satir tiklamalari (`Grid_RowClick` / `Grid_RowDoubleClick`) bilerek bos birakilmistir; bu sayfalardan detay popup'i veya navigasyon acilmaz. Tum sayfalar ayni grid kolon setini gosterir: Tarih, ReceteAdi, StokAdi, KalanMiktar, PlanlananMiktar, UretimMiktari, FireMiktari, SiparisKodu, ReceteKodu, StokKodu, IstasyonKodu, IstasyonAdi, OperasyonKodu, OperasyonAdi, Parti, Lot, TalepEden.

---

### Aktif Islem List (`IstasyonAktifIslemlerListPage.razor` + `.razor.cs`)
**Ne ise yarar:** Su anda "Aktif" durumda olan (baslatilmis ama bitmemis) tum istasyon takip hareketlerini grid'de listeler. Saha/yonetim izleme ekranidir.
**Once ne olmali (onkosul):** Personelin oturum acmis ve `IstasyonPersoneli` (veya `Admin`) yetkisine sahip olmasi gerekir. Listenin dolu olmasi icin daha once `IstasyonTakipPage` saha akisinda is emirleri baslatilmis (`IstasyonTakipHareket.Durumu='Aktif'` kaydi olusmus) olmalidir.
**Sonra ne olur:** Salt-okunur ekrandir; hicbir tablo/prosedur degistirmez. Tek kalici yan etki grid kolon duzeninin tarayici `localStorage`'una (`Grid-AktifIslemlerListPage-Data` anahtari) yazilmasidir. Geri ikonu ile bir onceki ekrana donulur.
**Butonlar & kisayollar:**
- `Geri ikonu (MyPageHeader ShowBackIcon=true)` — `JSRuntime history.back` ile bir onceki sayfaya doner (ayni zamanda yetki yoksa otomatik tetiklenir).
- `Akordeon basligi (DxAccordionItem header click)` — listeyi acar/kapatir (varsayilan acik).
- `Grid sag-tik baglam menusu (GridContextMenuContainer)` — kolon gizle/goster/duzen islemleri; secimler localStorage'a kaydedilir.
- `Sayfalama (Pager InputBox)` ve `Sayfa boyutu secici (5/10/20/50/100/Tumu)` — grid icinde gezinme.
- `Satir cift-tik / tek-tik` — handler tanimli ama govdesi BOS; herhangi bir islem yapmaz.
**Cagirdigi katmanlar:**
- Manager/Service: `IstasyonTakipManager.GetIstasyonHareketList(" where HR.Durumu='Aktif' ")` — where ile filtreyi servise gecirir.
- Manager/Service: `IstasyonTakipHareketService.GetIstasyonHareketList(sor)` -> `IstasyonTakipHareket.GetSelectSqlCode(sorgu)` — `IstasyonTakipHareket HR` tablosunu `UretimIstasyon`, `ReceteOperasyon`, `ReceteAna` ile join eder; olcum min/max ve `UretimEmri.IsEmriNo` alanlarini ekler; `MyDbContext.QueryAllAsync` (Dapper, ProDb) ile calistirir.
- SQL/Prosedur: dogrudan `SELECT` (stored procedure cagrilmaz).
- API: -
**Istasyon sirasiyla iliskisi:** Listelenen her satir bir `UretimIstasyon`/operasyona (OperasyonKodu, IstasyonKodu) baglidir; ancak bu ekran operasyon-Sira akisini (Uretim_MiktarGuncelle/PlanlananGuncelle/SonrakiIstasyonaGonder) tetiklemez, yalnizca mevcut aktif hareketleri gosterir.
**Notlar:** `OnInitialized` icinde `async void` kullanilmis ve `Task.Delay(100).Wait()` ile bloklama yapilmis (kod kalitesi notu). `IsLoaded` true iken `MyCircleLoading` spinner gosterilir. `[Parameter] Sorgu/ShowPopup/ShowPopupChanged` tanimli ama bu listede kullanilmiyor (kopyala-yapistir iskelet).

---

### Bekleyen Islem List (`IstasyonBekleyenIslemlerListPage.razor` + `.razor.cs`)
**Ne ise yarar:** Henuz herhangi bir istasyon takip hareketi (baslatma) olusturulmamis, ancak uretilecek kalan miktari olan is emri/istasyon satirlarini listeler. Yani "siraya girmis ama henuz islenmemis" bekleyen isler.
**Once ne olmali (onkosul):** Personel yetkisi (`IstasyonPersoneli`/`Admin`). Verinin olusmasi icin `UretimOperasyon.KalanMiktar > 0` olan ve hic `IstasyonTakipHareket` kaydi acilmamis `UretimIstasyon` satirlari bulunmali (uretim emri + recete + istasyon gruplama olusturulmus olmali).
**Sonra ne olur:** Salt-okunur; tablo degistirmez. Sadece kolon duzeni `localStorage` anahtari `Grid-BekleyenIslemlerListPage-Data` altinda saklanir. Geri ikonuyla cikilir.
**Butonlar & kisayollar:**
- `Geri ikonu (MyPageHeader ShowBackIcon=true)` — `history.back`.
- `Akordeon basligi` — listeyi ac/kapat.
- `Grid sag-tik baglam menusu` — kolon duzeni (localStorage).
- `Sayfalama / Sayfa boyutu secici` — grid gezinme.
- `Satir tek/cift-tik` — handler BOS, islem yok.
**Cagirdigi katmanlar:**
- Manager/Service: `IstasyonTakipManager.GetBekleyenler("")` — Manager icinde dogrudan SQL kurar; `_srvGnl.ProDb.QueryAll<IstasyonTakipBekleyenModel>` ile calistirir (servis katmani yerine Manager'da inline sorgu). NOT: sayfa parametre olarak bos string gecirir, `durumu="Bekleyen"` degiskeni bu sorguda KULLANILMAZ.
- SQL/Prosedur: inline `SELECT` — `UretimIstasyon UrI` LEFT JOIN `UretimOperasyon UrO` (UrOId), `Siparis sip` (SipId), `SiparisHareket siph` (SipHId), `IstasyonTakipHareket TH` (UrIId); filtre `WHERE UrO.KalanMiktar > 0 AND TH.Id IS NULL` (yani henuz takip hareketi olmayanlar); `UrI.Id`/operasyon/siparis bazinda GROUP BY ile Planlanan/Uretim/Fire/Iptal toplanir, KalanMiktar = Planlanan-(Uretim+Fire) hesaplanir.
- API: -
**Istasyon sirasiyla iliskisi:** Her satir bir operasyon-istasyon eslesmesidir (ReceteIstasyonGrupOperasyon ile olusturulmus `UretimIstasyon` kayitlari). `TH.Id IS NULL` kosulu, o istasyon/operasyon icin saha akisinin henuz "baslat" adimina gelmedigini gosterir; baslatildiginda satir bu listeden cikip Aktif listesine gecer.
**Notlar:** Bu sayfa farkli bir model kullanir: `List<IstasyonTakipBekleyenModel>` (diger uc sayfa `IstasyonTakipHareket` kullanir). `GetBekleyenler` `async` degildir (senkron `IDataResult` doner) ama `GetDataListPro` icinde `await`siz cagrilir.

---

### Biten Islem List (`IstasyonBitenIslemlerListPage.razor` + `.razor.cs`)
**Ne ise yarar:** Durumu "Bitti" olan, yani saha akisinda bitirilmis istasyon takip hareketlerini listeler. Tamamlanan isin izleme/raporu.
**Once ne olmali (onkosul):** Personel yetkisi (`IstasyonPersoneli`/`Admin`). Listede kayit gorunmesi icin ilgili istasyon hareketinin saha akisinda bitirilip `IstasyonTakipHareket.Durumu='Bitti'` haline gelmis olmasi gerekir (durdur/bitir/sevk adimlari sonrasi).
**Sonra ne olur:** Salt-okunur; tablo degistirmez. Kolon duzeni `localStorage` anahtari `Grid-BitenIslemlerListPage-Data`. Geri ikonuyla cikilir.
**Butonlar & kisayollar:**
- `Geri ikonu (MyPageHeader ShowBackIcon=true)` — `history.back`.
- `Akordeon basligi` — listeyi ac/kapat.
- `Grid sag-tik baglam menusu` — kolon duzeni (localStorage).
- `Sayfalama / Sayfa boyutu secici` — grid gezinme.
- `Satir tek/cift-tik` — handler BOS, islem yok.
**Cagirdigi katmanlar:**
- Manager/Service: `IstasyonTakipManager.GetIstasyonHareketList(" where HR.Durumu='Bitti' ")`.
- Manager/Service: `IstasyonTakipHareketService.GetIstasyonHareketList` -> `IstasyonTakipHareket.GetSelectSqlCode` (Aktif sayfasiyla ayni SELECT, sadece where farkli).
- SQL/Prosedur: dogrudan `SELECT` (procedure yok).
- API: -
**Istasyon sirasiyla iliskisi:** "Bitti", `IstasyonTakipHareket.Durumu` enum degeridir (CTX'te belirtildigi gibi `UretimIstasyon.IstDurumu`'ndan ayridir). Bir hareket bitirilince sonraki istasyona sevk (IstasyonSevkManager) tetiklenebilir; bu liste sadece bitmis kayitlari raporlar, sevk islemini baslatmaz.
**Notlar:** Aktif sayfasinin neredeyse birebir kopyasidir; tek farklar `durumu="Bitti"`, `pageHeader="Biten İşlem List"`, `GridKayitAdi="Grid-BitenIslemlerListPage-Data"` ve route `/bitenislemlist`.

---

### Durdurulan Islem List (`IstasyonDurdurulanIslemlerListPage.razor` + `.razor.cs`)
**Ne ise yarar:** Durumu "Durduruldu" olan istasyon takip hareketlerini listeler. Bir sebep ile duraklatilmis isleri izlemek/raporlamak icin kullanilir.
**Once ne olmali (onkosul):** Personel yetkisi (`IstasyonPersoneli`/`Admin`). Listede kayit cikmasi icin saha akisinda bir hareketin "durdur" (sebep secilerek) adimiyla `IstasyonTakipHareket.Durumu='Durduruldu'` yapilmis olmasi gerekir.
**Sonra ne olur:** Salt-okunur; tablo degistirmez. Kolon duzeni `localStorage` anahtari `Grid-DurdurulanIslemlerListPage-Data`. Geri ikonuyla cikilir.
**Butonlar & kisayollar:**
- `Geri ikonu (MyPageHeader ShowBackIcon=true)` — `history.back`.
- `Akordeon basligi` — listeyi ac/kapat.
- `Grid sag-tik baglam menusu` — kolon duzeni (localStorage).
- `Sayfalama / Sayfa boyutu secici` — grid gezinme.
- `Satir tek/cift-tik` — handler BOS, islem yok.
**Cagirdigi katmanlar:**
- Manager/Service: `IstasyonTakipManager.GetIstasyonHareketList(" where HR.Durumu='Durduruldu' ")`.
- Manager/Service: `IstasyonTakipHareketService.GetIstasyonHareketList` -> `IstasyonTakipHareket.GetSelectSqlCode`.
- SQL/Prosedur: dogrudan `SELECT` (procedure yok).
- API: -
**Istasyon sirasiyla iliskisi:** Durdurma, `IstasyonTakipHareket.Durumu` degeridir; durdurma sebepleri `IstasyonTakipManager.GetDurdurmaKoduList()` (Modul='IstasyonDurdurmaKodu') ile baska ekranda secilir. Bu liste durdurma islemini yapmaz, yalnizca durdurulmus kayitlari gosterir.
**Notlar:** Aktif/Biten sayfalarinin birebir kopyasidir; tek farklar `durumu="Durduruldu"`, `pageHeader="Durdurulan İşlem List"`, `GridKayitAdi` ve route `/durdurulanislemlist`.

---

**Modul geneli teknik notlar:**
- Dort sayfa da ayni iskeletten uretilmis (DxAccordion + DxGrid + GridContextMenuContainer + MyPageBody/MyPageHeader). Tek anlamli farklar: route, `pageHeader`, `durumu`/cagrilan metot ve `GridKayitAdi` (localStorage anahtari).
- Routelar yalnizca `@page` ile tanimli; proje icindeki hicbir `.razor` NavMenu bu routelara link vermiyor (dogrudan URL veya harici/ust menu ile erisiliyor).
- `IstasyonTakipHareket.GetSelectSqlCode` SQL string'i `where` parametresini string-concat ile ekler (SQL injection acisindan dikkat; degerler sabit kod oldugundan pratikte risk dusuk).
- Veri ProDb (UretimV3_FEZA / `MyDbContext.ProConnectionString`) uzerinden Dapper ile cekilir; Mikro DB kullanilmaz.
