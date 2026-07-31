# WebUretim TabletV2 — Kapsamli Sayfa/Islem Analizi

ASP.NET Core 7 Blazor Server saha tableti. Operatorler: istasyon takip baslat/durdur/bitir, mal kabul, kontrol, barkod. DB'ye dogrudan baglanir (UretimV3_FEZA + MikroDB_V16_FEZA24).

> Bu dokuman otomatik analizle uretilmistir. Her sayfa/islem icin: ne yapar, oncesinde ne olmali (onkosul), sonrasinda ne olur, butonlar & kisayollar, cagirdigi manager/servis/SQL/endpoint, istasyon sirasiyla iliskisi.

## Icindekiler
- Modul: IsEmirleri
- Modul: IstasyonTakipler
- Modul: IstasyonTakipListler
- Modul: IstasyonMalKabulPages
- Modul: IstasyonKontroller
- Modul: Fisler
- Modul: Diger (Servis/Stok/Kullanici/Barkod/Index)
- Modul: Compenents (Yeniden Kullanilabilir Bilesenler)
- Ozet Tablo
- Modul: Shared (Layout, Navigasyon, Login Kabugu)

---

## Modul: IsEmirleri

IsEmirleri klasoru, TabletV2 saha tabletinde aktif/durdurulan/bekleyen is emirlerinin istasyon bazinda izlendigi ve baska bir istasyona sevk edildigi ekranlari icerir. Uc ana sayfa vardir: `IstasyonTakipPage` (canli istasyon kart panosu + aktif is emrinin stoklari), `IstasyonSevkListPage` (aktif/durdurulan is emrinin baska istasyona sevki) ve `IstasyonBekleyenSevkListPage` (henuz takip hareketi baslamamis, bekleyen UretimIstasyon kayitlarinin istasyon kodunun degistirilmesi=sevk). Iki popup (`IstasyonSevkEklePopupPage`, `IstasyonBekleyenSevkEklePopupPage`) sevk hedef istasyonunu ve aciklamayi alir; bir alt bilesen (`IstasyonTakipCompenent`) tek bir istasyonun aktif/durdurulan/bekleyen is emirlerini kart olarak gosterir. Tum sayfalar DB'ye dogrudan baglanir (API kullanmaz); orkestrasyon `IstasyonTakipManager` ve `IstasyonSevkManager` uzerinden yapilir. Yetki kontrolu `PersonelManager.Personel.IstasyonPersoneli` (admin tum yetkili) iledir. Bu modulde uretim girisi/miktar motoru (Uretim_MiktarGuncelle vb.) cagrilmaz; sadece is emri durumu okunur ve istasyon atamasi/sevki yapilir.

### IstasyonTakipPage (`IstasyonTakipPage.razor` / `IstasyonTakipPage.razor.cs`)
**Ne ise yarar:** Route `/istasyontakip`. Bitmemis (Durumu <> 'Bitti') tum istasyon takip hareketlerini istasyon kodu bazinda gruplayip her istasyon icin bir kart (`IstasyonTakipCompenent`) listeler. Ikinci akordeon panelde, secilen aktif is emrinin kullanilan stok hareketleri grid olarak gosterilir.
**Once ne olmali (onkosul):** Personel giris yapmis ve `PersonelManager.Personel` dolu olmali; kullanici Istasyon Personeli (veya admin) olmali. Istasyon kartlarinin dolmasi icin UretimIstasyon/IstasyonTakipHareket ve bekleyen UretimIstasyon kayitlari DB'de olmali. NavMenu'de "İstasyon Takip" linkinden gelinir.
**Sonra ne olur:** Bu sayfa salt-okunurdur; veri yazmaz, tablo/prosedur degistirmez. "Stok" butonuna basilinca alttaki grid `IstasyonTakipStokHareket` listesiyle dolar, ekran disina cikilmaz. (Sevk/uretim girisi ayri ekranlardan yapilir.)
**Butonlar & kisayollar:**
- `Geri (ShowBackIcon)` — MyPageHeader geri ikonu; `history.back` ile onceki sayfaya doner.
- `Stok (oi-media-play)` — IstasyonTakipCompenent kartindaki aktif stok satirinda; `BtnBaslat_Click` -> `StokGosterEvent` -> sayfada `GetStokHareketList(AktifModel)` cagirir, alttaki stok gridini doldurur, stok paneli basligini `IstasyonKodu - Stoklar` yapar.
- `Akordeon basliklari` — "İstasyon List" ve "Stoklar" panellerini ac/kapa (HeaderClick).
- `Sag tik (context menu)` — `GridContextMenuContainer` ile grid kolon menusu; layout localStorage'a kaydedilir (`Grid-IstasyonTakipIslemListPage-Data`).
- `?Refresh=true` query — geldiginde `OnParametersSetAsync` ile `GetDataList()` tekrar calisir (liste yenilenir).
**Cagirdigi katmanlar:**
- Manager/Service: `IstasyonTakipManager.GetIstasyonHareketList(" where HR.Durumu <> 'Bitti' ")` — bitmemis tum takip hareketlerini ceker (IstasyonTakipHareketService.GetIstasyonHareketList -> IstasyonTakipHareket.GetSelectSqlCode).
- Manager/Service: `IstasyonTakipManager.GetBekleyenler()` — takip hareketi olmayan (Th.Id IS null) ve UrO.KalanMiktar>0 bekleyen UretimIstasyon kayitlarini istasyon bazli toplar.
- Manager/Service: `IstasyonTakipManager.GetStokHareketByUrIId(mdl.UrIId, false)` — aktif is emrinin (UrIId) kullanilan stok hareketlerini getirir (IstasyonTakipStokHareket.GetStokHareketByUrIId).
- Manager/Service: `IstasyonTakipManager.GetPersonelByAktifModel(AktifModel)` (IstasyonTakipCompenent icinde) — IstasyonTakipHareketLog'tan o is emrini "Başlat" yapan son KayitEden personelini bulur.
- SQL/Prosedur: Dogrudan T-SQL SELECT'ler (GetBekleyenler icinde UretimIstasyon+UretimOperasyon+Siparis+SiparisHareket JOIN'li sorgu). Stored procedure cagrisi yok.
- API: -
**Istasyon sirasiyla iliskisi:** Is emirleri `IstasyonKodu` alanina gore gruplanir; her kart bir istasyonu temsil eder. Operasyon sira/akis motoru burada tetiklenmez, yalnizca o anki istasyon durumlari (Aktif/Durduruldu/Bekleyen) okunur.
**Notlar:** `IstasyonTakipCompenent` aktif modeli `Durumu == "Aktif"`, durdurulanlari `Durumu == "Durduruldu"`, bekleyenleri BekleyenModels'tan filtreler. Sayfa kod-behind'inda `TxtAra_KeyDown`, `BtnAra_Click`, `Grid_RowClick`, `Grid_RowDoubleClick` tanimli ama govdeleri bos/kullanilmiyor. `Refresh` parametresi hem `[SupplyParameterFromQuery]` hem ayri bir `Sorgu`/`ShowPopup` parametre seti kod-behind'da var ama bu sayfada popup acilmiyor.

### IstasyonTakipCompenent (`IstasyonTakipCompenent.razor`)
**Ne ise yarar:** Tek bir istasyona ait kart bilesenidir (sayfa degil). Ust bilgide istasyon kodu + aktif is emrini baslatan personel; govdede uc bolum: Aktif Stok (yesil), Durdurulan (kirmizi), Bekleyenler (mavi). IstasyonTakipPage her istasyon icin bir adet render eder.
**Once ne olmali (onkosul):** Parent (`IstasyonTakipPage`) `Models` (IstasyonTakipHareket listesi), `BekleyenModels` (IstasyonTakipBekleyenModel listesi), `Manager` ve event callback'leri parametre olarak gecmeli. `IstasyonKodu` parametresi set edilmeli.
**Sonra ne olur:** Veri yazmaz. "Stok" butonu, parent'in `StokGosterEvent`'ini aktif is emri (`AktifModel`) ile tetikler; parent stok gridini doldurur.
**Butonlar & kisayollar:**
- `Stok (oi-media-play)` — `BtnBaslat_Click()` -> `StokGosterEvent.InvokeAsync(AktifModel)` (yalnizca AktifModel varsa).
**Cagirdigi katmanlar:**
- Manager/Service: `Manager.GetPersonelByAktifModel(AktifModel)` — aktif is emrini Başlat yapan personel kodunu doner (ust bilgideki "Prs." alani).
- SQL/Prosedur: - (yukaridaki Manager metodu uzerinden).
- API: -
**Istasyon sirasiyla iliskisi:** Sadece kendisine atanan `IstasyonKodu` icin Models/BekleyenModels'i filtreler.
**Notlar:** Filtreleme `OnAfterRender(firstRender)` icinde yapilir. `Colors`/`CardColors` parametresiyle kart rengi degistirilebilir (varsayilan primary).

### IstasyonSevkListPage (`IstasyonSevkListPage.razor` / `IstasyonSevkListPage.razor.cs`)
**Ne ise yarar:** Route `/istasyonsevk`. Durumu 'Durduruldu' veya 'Aktif' olan istasyon takip hareketlerini grid'de listeler; her satirdaki "Sevk" butonuyla o is emrini baska bir istasyona sevk eder (yeni bir IstasyonTakipHareket "Durduruldu" kaydi + UretimIstasyon'un istasyon kodunu degistirme + log).
**Once ne olmali (onkosul):** Personel giris yapmis, Istasyon Personeli/admin yetkisi olmali. Sevk edilecek is emrinin aktif/durdurulmus bir IstasyonTakipHareket kaydi olmali. NavMenu'de "Sevk" linkinden gelinir.
**Sonra ne olur:** "Sevk" -> popup -> kaydet sonrasi `IstasyonSevkManager.IstasyonSevkKaydet` ile **tek transaction** icinde: (1) yeni IstasyonTakipHareket (Durumu='Durduruldu', hedef IstasyonKodu/IstasyonAdi) INSERT, (2) ilgili `UretimIstasyon` satirinin `IstasyonKodu`/`IstasyonAdi` UPDATE, (3) `IstasyonTakipHareketLog` (Turu='Sevk') INSERT. Ardindan liste `GetDataList()` ile yenilenir; ayni ekranda kalinir.
**Butonlar & kisayollar:**
- `Geri (ShowBackIcon)` — `history.back`.
- `Sevk (oi-media-play, grid satir)` — `BtnBaslat_Click((Guid)context.Value)` -> `ShowIslemBaslat=true` ile `IstasyonSevkEklePopupPage` acilir.
- `Sevk (popup Ok butonu)` — popup OkButton; `BtnBaslat_Invoke(istkod, aciklama)` calistirir (sevki kaydeder).
- `İptal (popup Cancel)` — popup'i kapatir, sevk yapilmaz.
- `Sag tik (context menu)` — grid kolon menusu; layout `Grid-IstasyonSevkPage-Data` localStorage anahtariyla saklanir.
- `?Refresh=true` — `OnParametersSetAsync` ile listeyi yeniler.
**Cagirdigi katmanlar:**
- Manager/Service: `IstasyonTakipManager.GetIstasyonHareketList(" where HR.Durumu='Durduruldu' or HR.Durumu='Aktif' ")` — sevk edilebilir is emirleri listesi.
- Manager/Service: `IstasyonSevkManager.IstasyonSevkKaydet(aktifMdl.Id, istkod, aciklama, log)` — hedef istasyonu `GetIstasyonByIstKodu` ile bulur, mevcut IstasyonTakipHareket'i `GetIstasyonHareket(" where HR.Id='{id}'")` ile ceker, Durumu='Durduruldu' yapar; INSERT(IstasyonTakipHareket) + UPDATE(UretimIstasyon istasyon kodu) + INSERT(log) islemlerini `_srvGnl.ProDb.ExecuteTransactionAync` ile tek transaction'da yazar.
- Manager/Service: `IstasyonSevkManager.GetIstasyonKoduList()` (popup uzerinden) — secilebilir istasyon kodu listesi (`IIstasyonService.GetIstasyonList`).
- SQL/Prosedur: `update UretimIstasyon set IstasyonKodu=@IstasyonKodu, IstasyonAdi=@IstasyonAdi where Id=@Id`; `IstasyonTakipHareket.GetInsertSqlCode()`; `IstasyonTakipHareketLog.GetInsertSqlCode()`. Stored procedure yok.
- API: -
**Istasyon sirasiyla iliskisi:** Sevk, is emrinin atandigi `UretimIstasyon.IstasyonKodu`'nu hedef istasyona degistirir; boylece is emri akiste baska istasyona "tasinir". IstasyonGruplamaKullan tabanli otomatik sonraki-istasyon akisindan farkli olarak burada hedef istasyon kullanici tarafindan elle secilir. Log.Kodu `KaynakIstasyon>HedefIstasyon` formatindadir.
**Notlar:** Sevk edilen yeni hareketin Durumu='Durduruldu' olarak yazilir (aktif is yeni istasyonda durdurulmus olarak baslar). Log.IstHrId = mevcut hareketin Id'sidir. Kod-behind'daki arama/RowClick handler'lari bos.

### IstasyonSevkEklePopupPage (`IstasyonSevkEklePopupPage.razor`)
**Ne ise yarar:** IstasyonSevkListPage'in actigi sevk popup'i. Gelen is emrinin (IstasyonTakipHareket) istasyon kodu/recete kodu/planlanan miktarini salt-okunur gosterir; kullanicidan **hedef Sevk Istasyonu** (combo) ve **Aciklama** alir.
**Once ne olmali (onkosul):** Parent `GelenModel` (IstasyonTakipHareket) ve `BaslatEvent` (Action<istkod, aciklama>) gecmeli; `ShowPopup=true` olmali.
**Sonra ne olur:** "Sevk" (Ok) -> `KayitKontrol` (istasyon secili mi) -> `BaslatEvent.Invoke(_istasyon, _aciklama)` ile parent'in `BtnBaslat_Invoke`'unu cagirir, popup kapanir. "İptal" -> kaydetmeden kapanir.
**Butonlar & kisayollar:**
- `Sevk (OkButton)` — `WindowButtonClick(true)` -> `Kaydet()` -> `BaslatEvent.Invoke(...)`.
- `İptal (CancelButton)` — `WindowButtonClick(false)` -> `ShowPopup=false`.
- `Sevk Istasyon (combo)` — hedef istasyon secimi (`_istasyon`).
- `Açıklama (textbox)` — sevk aciklamasi (`_aciklama`).
**Cagirdigi katmanlar:**
- Manager/Service: `IstasyonSevkManager.GetIstasyonKoduList()` — combo icin istasyon kodu listesi (`KodlistBagla`).
- SQL/Prosedur: - (kayit islemini parent'in BtnBaslat_Invoke + IstasyonSevkManager.IstasyonSevkKaydet yapar).
- API: -
**Istasyon sirasiyla iliskisi:** Hedef istasyon secimi, sevkin gidecegi istasyonu belirler.
**Notlar:** Istasyon secilmezse "istasyon seçiniz.." hatasi verir, kayit yapilmaz.

### IstasyonBekleyenSevkListPage (`IstasyonBekleyenSevkListPage.razor` / `IstasyonBekleyenSevkListPage.razor.cs`)
**Ne ise yarar:** Route `/istasyonbekleyensevk`. Henuz istasyon takip hareketi baslamamis (Th.Id IS null) ve KalanMiktar>0 olan bekleyen UretimIstasyon kayitlarini listeler; "Sevk" butonuyla bekleyen is emrini baska istasyona atar (UretimIstasyon istasyon kodunu degistirir + log yazar).
**Once ne olmali (onkosul):** Personel giris yapmis, Istasyon Personeli/admin yetkisi olmali. Bekleyen UretimIstasyon kaydi (uretim operasyonu olusturulmus, kalan miktar>0, takip baslamamis) olmali. NavMenu'de "Bekleyen Sevk" linkinden gelinir.
**Sonra ne olur:** "Sevk" -> popup -> kaydet sonrasi `IstasyonSevkManager.IstasyonBekleyenSevkKaydet` ile **tek transaction**: (1) `UretimIstasyon` satirinin `IstasyonKodu`/`IstasyonAdi` hedef istasyona UPDATE, (2) `IstasyonTakipHareketLog` (Turu='Sevk', IstHrId=Guid.Empty) INSERT. Liste `GetDataList()` ile yenilenir; ayni ekranda kalinir.
**Butonlar & kisayollar:**
- `Geri (ShowBackIcon)` — `history.back`.
- `Sevk (oi-media-play, grid satir)` — `BtnBaslat_Click((Guid)context.Value)` -> `ShowIslemBaslat=true` ile `IstasyonBekleyenSevkEklePopupPage` acilir.
- `Sevk (popup Ok)` — `BtnBaslat_Invoke(istkod, aciklama)`.
- `İptal (popup Cancel)` — popup'i kapatir.
- `Sag tik (context menu)` — grid kolon menusu; layout `Grid-IstasyonBekleyenSevkPage-Data` localStorage anahtariyla saklanir.
- `?Refresh=true` — listeyi yeniler.
**Cagirdigi katmanlar:**
- Manager/Service: `IstasyonTakipManager.GetBekleyenler("")` — bekleyen UretimIstasyon kayitlarini (UretimIstasyon+UretimOperasyon+Siparis+SiparisHareket JOIN, Th.Id IS null, UrO.KalanMiktar>0) istasyon bazli toplar; sonuc `IstasyonTakipBekleyenModel` listesi.
- Manager/Service: `IstasyonSevkManager.IstasyonBekleyenSevkKaydet(aktifMdl.UrIId, istkod, aciklama, log)` — hedef istasyonu `GetIstasyonByIstKodu` ile bulur; UPDATE(UretimIstasyon istasyon kodu/adi, where Id=UrIId) + INSERT(log) islemlerini `ExecuteTransactionAync` ile yazar.
- Manager/Service: `IstasyonSevkManager.GetIstasyonKoduList()` (popup uzerinden).
- SQL/Prosedur: `update UretimIstasyon set IstasyonKodu=@IstasyonKodu, IstasyonAdi=@IstasyonAdi where Id=@Id`; `IstasyonTakipHareketLog.GetInsertSqlCode()`. Stored procedure yok.
- API: -
**Istasyon sirasiyla iliskisi:** Bekleyen (henuz baslamamis) is emrinin atandigi istasyonu, takip baslamadan once degistirir. IstasyonSevkListPage'ten farki: burada yeni IstasyonTakipHareket olusturulmaz (is henuz baslamamistir), sadece UretimIstasyon'un istasyon atamasi degisir.
**Notlar:** Log.IstHrId = Guid.Empty (henuz hareket yok). Log.Kodu `KaynakIstasyon>HedefIstasyon`. Kod-behind'daki GetDataListPro yorum satirlarinda istasyon/tarih filtreleri vardir ama aktif degildir (`GetBekleyenler("")` filtresiz cagrilir).

### IstasyonBekleyenSevkEklePopupPage (`IstasyonBekleyenSevkEklePopupPage.razor`)
**Ne ise yarar:** IstasyonBekleyenSevkListPage'in actigi sevk popup'i. Gelen bekleyen is emrinin (IstasyonTakipBekleyenModel) istasyon/recete/planlanan miktar bilgisini salt-okunur gosterir; hedef Sevk Istasyonu (combo) ve Aciklama alir. IstasyonSevkEklePopupPage ile ayni yapida, tek farki `GelenModel` tipinin `IstasyonTakipBekleyenModel` olmasidir.
**Once ne olmali (onkosul):** Parent `GelenModel` (IstasyonTakipBekleyenModel) ve `BaslatEvent` (Action<istkod, aciklama>) gecmeli; `ShowPopup=true` olmali.
**Sonra ne olur:** "Sevk" -> `KayitKontrol` -> `BaslatEvent.Invoke(_istasyon, _aciklama)` -> parent `BtnBaslat_Invoke` -> `IstasyonBekleyenSevkKaydet`. "İptal" -> kapanir.
**Butonlar & kisayollar:**
- `Sevk (OkButton)` — `WindowButtonClick(true)` -> `Kaydet()` -> `BaslatEvent.Invoke(...)`.
- `İptal (CancelButton)` — `ShowPopup=false`.
- `Sevk Istasyon (combo)` / `Açıklama (textbox)` — hedef istasyon + aciklama girisi.
**Cagirdigi katmanlar:**
- Manager/Service: `IstasyonSevkManager.GetIstasyonKoduList()` — combo doldurma.
- SQL/Prosedur: - (kayit parent + IstasyonBekleyenSevkKaydet).
- API: -
**Istasyon sirasiyla iliskisi:** Hedef istasyon secimi bekleyen is emrinin yeni istasyonunu belirler.
**Notlar:** Istasyon bos ise "istasyon seçiniz.." hatasi.
## Modul: IstasyonTakipler

Saha operatorlerinin tablet uzerinden istasyon bazli uretim takibini yaptigi modul. Operator kendi istasyonu icin bekleyen is emirlerini gorur, bir isi "Baslat"ir (Aktif duruma alir), aktif iste mamul/uretim adedi, fire ve olcum girisleri yapar, gerektiginde isi "Durdur"ur (sebep + opsiyonel SMS) veya "Bitir"ir. Tum miktar/akis motoru OPERASYON-Sira bazlidir: uretim girisi `SaveStokHareketDetayUretimGiris` -> `IstasyonTakipHareketDetay` + `UretimIstasyonHareket` insert -> `IstasyonTakipHareket` miktar/fire/iptal/kalan guncelle -> `exec Uretim_MiktarGuncelle` (miktarlari yukari toplar) -> `exec Uretim_PlanlananGuncelle` (operasyon Sira N -> N+1 planlanani; sonunda `Uretim_SonrakiIstasyonaGonder` cagrilir). Tum sayfalar DB'ye DOGRUDAN baglanir (API kullanmaz), `IstasyonTakipManager` + alttaki service'ler uzerinden. Istasyon kodu ve personel `PersonelManager.Istasyon` / `PersonelManager.Personel`'den gelir; yetki `PersonelManager.Personel.IstasyonPersoneli` (admin her zaman gecer) ile kontrol edilir. Durum degerleri enum `IstasyonTakipHareketDurumuTuru`: Aktif / Durduruldu / Bitti.

### Bekleyen Islem List (`IstasyonBekleyenIslemPage.razor` + `.razor.cs`)
**Ne ise yarar:** Route `/bekleyenislemler`. Operatorun istasyonu icin henuz takip kaydi acilmamis (UretimIstasyon var ama IstasyonTakipHareket yok) ve kalan miktari olan is emirlerini listeler. Her satirda "Baslat" ile is Aktif duruma alinir.
**Once ne olmali (onkosul):** UretimV4/planlama tarafinda uretim emri + operasyon + istasyon (UretimIstasyon) olusmus, `UretimOperasyon.KalanMiktar > 0` ve bu UretimIstasyon icin IstasyonTakipHareket kaydi henuz YOK olmali. Personel giris yapmis, istasyonu secili ve IstasyonPersoneli yetkisi olmali (yoksa `history.back`).
**Sonra ne olur:** "Baslat" -> ilgili istasyonda baska Aktif is yoksa `SaveHareket` cagrilir: `IstasyonTakipHareket` (Durumu=Aktif) insert + `IstasyonTakipHareketLog` (Turu=Baslat) insert + `UretimIstasyon.IstDurumu`=Aktif update (tek transaction). Sonra `/aktifislemler` sayfasina gidilir. MalKabulKullan ayari acikken once `MalKabulKontrol` (UretimStokFis Durumu=KontrolEdildi) gecmeli.
**Butonlar & kisayollar:**
- `Baslat` (grid satiri, oi-media-play) — `BtnBaslat_Click(byContext)`: secili satirin GetIstasyonHareket sorgusu; kayit zaten varsa dogrudan Aktif yapar, yoksa `IstasyonHareketBaslatKontrolPopupPage` acar.
- `Ana Sayfa` — `GitAnaSayfa()` -> `/`
- `Aktif İşlem` — `GitAktifIslemSayfa()` -> `/aktifislemler`
- `Durdurulan İşlem` — `GitDurdurulanIslemSayfa()` -> `/durdurulanislemler`
- `Full Ekran` / `Norm.Ekran` — JS `openFullscreen()` / `closeFullscreen()`
- Grid: sayfalama (5/10/20/50/100), kolon layout localStorage'a kaydedilir (`Grid-BekleyeneIslemListPage-Data`), sag tik context menu.
**Cagirdigi katmanlar:**
- Manager/Service: `IstasyonTakipManager.GetBekleyenByIstKodu(istKodu)` — istasyona ait bekleyenleri getirir (UretimIstasyon+UretimOperasyon+Siparis+SiparisHareket join, KalanMiktar hesabi, IstasyonTakipHareket.Id IS NULL filtresi).
- Manager/Service: `IstasyonTakipManager.GetIstasyonHareket(where)` / `GetIstasyonHareketList(where)` — takip hareketi tekil/liste.
- Manager/Service: `IstasyonTakipManager.MalKabulKontrol(urId)` — UretimStokFis Durumu='KontrolEdildi' kontrolu (MalKabulKullan ayari acikken).
- Manager/Service: `IstasyonTakipManager.SaveHareket(dt, log)` -> `IstasyonTakipHareketService.SaveHareket(mdl, log)` — IstasyonTakipHareket + Log insert + UretimIstasyon.IstDurumu update (transaction).
- Service: `IGenelService.MalKabulKullan()` — MalKabulKullan ayari (bool).
- SQL/Prosedur: `GetUpdateIstDurumuSql` (UretimIstasyon.IstDurumu set), -
**Istasyon sirasiyla iliskisi:** Liste yalnizca operatorun `PersonelManager.Istasyon` kodu icin filtrelenir. Bekleyenler operasyon Sira'sina gore planlama tarafindan uretilir; bu sayfa sadece o istasyona dusen (siradaki) operasyonlari gosterir.
**Notlar:** `OnInitialized` icinde `OnParametersSetAsync` query string `Refresh=true` ile yeniden yukleme yapar. `BtnBaslat_Click__1111111` ve eski metotlar kullanilmiyor (olu kod). Baslatma popup'i `BtnBaslat_Invoke(log)` ile geri doner; bu metot once istasyonda baska Aktif is var mi diye bakar, varsa hata verir.

### Üretim Başlat (Popup) (`IstasyonHareketBaslatKontrolPopupPage.razor`)
**Ne ise yarar:** Bekleyen listede "Baslat"a basildiginda (kayit yoksa) acilan modal. Operatorden opsiyonel "Baslatma Sorunu" (kod/aciklama) ve serbest aciklama alir, isi baslatir.
**Once ne olmali (onkosul):** Bekleyen listede bir satir secili olmali (`aktifMdl`). Popup `ShowIslemBaslat=true` ile acilir.
**Sonra ne olur:** "Baslat" -> `BaslatEvent.InvokeAsync(mdl)` ile parent'taki `BtnBaslat_Invoke(log)` cagrilir: istasyonda Aktif is yoksa `IstasyonTakipHareket.GetHareket(aktifMdl,"Aktif")` ile yeni hareket olusturulup `SaveHareket(dt, log)` (Turu=Baslat) ile kaydedilir, ardindan `/aktifislemler`'e gidilir.
**Butonlar & kisayollar:**
- `Başlat` (MyWindow Ok) — `WindowButtonClick(true)` -> `Kaydet()` -> `BaslatEvent`.
- `Çıkış` (MyWindow Cancel) — popup kapatir.
- `Başlatma Sorunu` combobox + `Açıklama` textbox.
**Cagirdigi katmanlar:**
- Manager/Service: `IstasyonTakipManager.GetBaslatmaHataList(kodyerineaciklamaKullan)` — IstasyonAciklama Modul='IstasyonBaslatmaHata' liste (kod veya deger).
- Service: `IGenelService.IstasyonKodAciklamaKullan()` — kod yerine aciklama gosterilsin mi (bool).
**Istasyon sirasiyla iliskisi:** -
**Notlar:** Aktif kayit zaten varsa bu popup hic acilmaz; dogrudan Aktif'e cevrilir (Bekleyen sayfasindaki `BtnBaslat_Click` mantigi).

### Aktif İşlem (`IstasyonAktifIslemPage.razor` + `.razor.cs`)
**Ne ise yarar:** Route `/aktifislemler`. Operatorun istasyonundaki TEK aktif isi yonetir: uretim adedi girisi, fire mamul girisi, uretim bitirme, olcum girisi, kullanilan/alternatif stok yonetimi ve stok fire girisi. QR kod uretir (operator+istasyon+recete+miktar+hareket Id), 60 sn'de bir yeniler.
**Once ne olmali (onkosul):** Istasyonda Durumu='Aktif' bir IstasyonTakipHareket olmali (Bekleyen'den Baslat ile gelinir). Aktif is yoksa "Aktif islem Bulunamadi" bilgisi verip `/` ana sayfaya doner. IstasyonPersoneli yetkisi gerekli.
**Sonra ne olur:**
- Durdur -> `IstasyonTakipHareket.Durumu=Durduruldu` update + Log(Turu=Durdur) + `UretimIstasyon.IstDurumu`=Durduruldu, opsiyonel SMS, sonra `/` ana sayfaya.
- Uretim Ad.Gir / Fir.Mamul Gir / Bitir -> `IstasyonAktifIslemMamulUretimGirisPopupPage` acilir; onaylaninca `SaveStokHareketDetayUretimGiris`: `IstasyonTakipHareketDetay` + `UretimIstasyonHareket` insert -> IstasyonTakipHareket miktar/fire/iptal/kalan guncelle (`GetMiktarFireUpdateSqlCode`, `GetIptalUpdateSqlCodeByUrIId`) -> `exec Uretim_MiktarGuncelle` -> `exec Uretim_PlanlananGuncelle` (sonraki istasyona sevk dahil). UretimBitis ise ayrica Durumu=Bitti + Log(Turu=Bitis) yazilip `/` ana sayfaya.
- Olçüm -> `Pop_IstasyonAktifIslemOlcumGiris` ile `UretimKontrol` kaydi.
**Butonlar & kisayollar:**
- `Durdur` — `BtnDurdur_Click()` -> `IstasyonAktifIslemHareketDurdurmaSebepPopupPage`.
- `Uretim Ad.Gir` — `BtnMamulGiris_Click()` (FisTuru=MamulGiris).
- `Fir.Mamul Gir` — `BtnFireGiris_Click()` (FisTuru=FireMamulGiris); yalnizca `MamulFiresiKullanma` kapali iken gosterilir.
- `Bitir` — `BtnUretimBitir_Click()` (FisTuru=UretimBitis).
- `Olçüm` — `BtnOlcumGiris_Click()`; yalnizca `Model.OlcumZorunlu` iken gosterilir.
- `Fire Hareketleri` (Kullanilan Stoklar accordion basligi) — `BtnFireStokList_Click()` -> `Pop_IstasyonAktifIslemStokFireList.ShowForm(Model.Id)`.
- `F.Giris` (Kullanilan stok grid satiri) — `BtnFireStokGiris_Click(stokHr)` -> `IstasyonAktifIslemStokFireGirisPopupPage`.
- `Sec` (Alternatif stok grid / detay) — `BtnStok_Sec(...)` / `BtnStok_SecDetay(...)` -> `Stok_Degistir` (kullanilan stogu degistirir; uretim baslamissa engellenir).
- `Ana Sayfa`/`Durdurulan İşlem`/`Bekleyen İşlem` — `GitAnaSayfa()`/`GitDurdurulanIslemSayfa()`/`GitBekleyenIslemSayfa()`.
- `Full Ekran`/`Norm.Ekran` — JS openFullscreen/closeFullscreen. QR kod img.
**Cagirdigi katmanlar:**
- Manager/Service: `IstasyonTakipManager.GetIstasyonHareketList("where HR.Durumu='Aktif' and HR.IstasyonKodu=...")` — aktif isi getirir (ilkini Model alir).
- Manager/Service: `IstasyonTakipManager.GetStokPlanlanByUrtIstId(UrIId)` — planlanan/alternatif stoklar.
- Manager/Service: `IstasyonTakipManager.GetStokHareketYoksaOlustur(plnList, UrIId, userCode, malKabulKullan)` — kullanilan stok hareketlerini yoksa olusturup getirir.
- Manager/Service: `IstasyonTakipManager.GetReceteStoklar(receteKodu)` — recete stoklari (alternatif detay).
- Manager/Service: `IstasyonTakipManager.SetKullanilanStokDegistir(mdl)` — kullanilan stogu alternatifle degistirir.
- Manager/Service: `IstasyonTakipManager.SaveHareket(dt, log)` — Durdur/Bitir durum gecisi.
- Manager/Service: `IstasyonTakipManager.SaveStokHareketDetayUretimGiris(detay)` -> `IstasyonTakipHareketDetayService.SaveStokHareketDetayUretimGiris` — asil uretim motoru tetikleyici.
- Service: `IAciklamaDegerService.GetAciklamaDegerListUrIId(UrIId)` — aciklama listesi (tab).
- Service: `IGenelService.GetAyarList("where Modul='IstasyonUretim' and Grup='Istasyon'")` — UrunBilgiGoster/AciklamaGoster/MiktarGoster/PartiLotGoster/MalKabulKullan/MamulFiresiKullanma/OlcumDegeri1-5 ayarlari.
- Service: `MySmsService.SendSms(dt, log, aciklama, userCode)` — durdurmada ilgili goreve NetGSM SMS.
- SQL/Prosedur: `exec Uretim_MiktarGuncelle '<UrId>'` — miktarlari UretimIstasyonHareket->UretimIstasyon->UrOHD->UrOH->UrO yukari toplar (uretim girisinde).
- SQL/Prosedur: `exec Uretim_PlanlananGuncelle '<UrId>'` — operasyon Sira N uretimini N+1 planlanina tasir; sonunda `Uretim_SonrakiIstasyonaGonder` cagrilir.
- SQL/Prosedur: `GetMiktarFireUpdateSqlCode` / `GetIptalUpdateSqlCodeByUrIId` — IstasyonTakipHareket(Detay) toplamlarini ozetler.
**Istasyon sirasiyla iliskisi:** Bu sayfada UretimBitis sonrasi `Uretim_PlanlananGuncelle` uzerinden uretim bir SONRAKI operasyon/istasyona aktarilir (ReceteAna.IstasyonGruplamaKullan=1 ise `Uretim_SonrakiIstasyonaGonder` ile siradaki istasyonda yeni UretimIstasyon olusur). Yani bu ekran istasyon zincirinde "uretip sonrakine devret" adimidir.
**Notlar:** Sayfa tek aktif is varsayar (`rs.Data.FirstOrDefault()`). 3 grid (kullanilan stok / alternatif / mal kabul stok) ayri localStorage layout key'leri kullanir. QR kod `QuerCodeManager.GetQuerCode` (QRCoder) ile uretilir, `timer` ile 60 sn'de bir yenilenir. `firelistclickmi` bayragi accordion basligindaki butona basinca accordion'un kapanmasini engeller.

### Durdurma Sebebi (Popup) (`IstasyonAktifIslemHareketDurdurmaSebepPopupPage.razor`)
**Ne ise yarar:** Aktif iste "Durdur"a basildiginda acilan modal. Durdurma sebebi (kod/aciklama combobox) + serbest aciklama alir.
**Once ne olmali (onkosul):** Aktif sayfada bir Model (aktif hareket) olmali; `ShowDurdurmaIslemBaslat=true`.
**Sonra ne olur:** "Durdur" -> `BaslatEvent?.Invoke(mdl, aciklama)` ile parent `BtnDurdur_Invoke(log, aciklama)` cagrilir: Durumu=Durduruldu update + Log(Turu=Durdur) + UretimIstasyon.IstDurumu update, secili aciklamada SmsGonder isaretliyse `MySmsService.SendSms` ile ilgili goreve SMS, sonra `/` ana sayfaya.
**Butonlar & kisayollar:**
- `Durdur` (MyWindow Ok) — `Kaydet()`.
- `Çıkış` — kapatir.
- `Durdurma Sebebi` combobox (AllowUserInput, Contains filtre) + `Açıklama`.
**Cagirdigi katmanlar:**
- Manager/Service: `IstasyonTakipManager.GetDurdurmaKoduList()` — IstasyonAciklama Modul='IstasyonDurdurmaKodu' (kod+deger+SmsGonder+Gorevi+SmsKodu).
- Service: `IGenelService.IstasyonKodAciklamaKullan()` — kod/aciklama gosterimi.
**Istasyon sirasiyla iliskisi:** -
**Notlar:** Secilen kod/degerden tam `IstasyonAciklama` bulunup `Clone()` edilerek parent'a verilir (SMS karari icin SmsGonder/Gorevi/SmsKodu gerekli).

### Mamul / Üretim Giriş (Popup) (`IstasyonAktifIslemMamulUretimGirisPopupPage.razor`)
**Ne ise yarar:** Aktif iste uretim adedi (MamulGiris), fire mamul (FireMamulGiris) veya uretim bitirme (UretimBitis) girisini alan modal. FisTuru'ne gore alanlar degisir (Uretim Miktari / Iptal Miktari / Fire Miktari + Fire Sebebi).
**Once ne olmali (onkosul):** Aktif Model olmali; `BtnMamulGiris_Click`/`BtnFireGiris_Click`/`BtnUretimBitir_Click` ile uygun `MamulFisTuru` set edilip `ShowMamulGiris=true`.
**Sonra ne olur:** "Onay" -> dogrulamalardan (miktar>0, bitiste kalan/iptal kontrolu, MalKabulKullan'da toplam<=kalan, olcum zorunluysa olcum girilmis mi) gectikten sonra `BaslatEvent.InvokeAsync(detay)` -> parent `BtnMamulGiris_Invoke(detay)` -> `SaveStokHareketDetayUretimGiris` (Detay+UretimIstasyonHareket insert, IstasyonTakipHareket ozet update, `exec Uretim_MiktarGuncelle` + `exec Uretim_PlanlananGuncelle`). UretimBitis ise ayrica Durumu=Bitti + Log(Turu=Bitis), `/` ana sayfaya.
**Butonlar & kisayollar:**
- `Onay` (MyWindow Ok) — `Kaydet()`.
- `Çıkış` — kapatir.
- Alanlar: `Uretim Miktarı`, `İptal Miktarı` (UretimBitis), `Fire Miktar`+`Fire Sebebi` (FireMamulGiris), `Açıklama`.
**Cagirdigi katmanlar:**
- Manager/Service: `IstasyonTakipManager.GetFireSebepList(kodyerineaciklamaKullan)` — IstasyonAciklama Modul='IstasyonFireSebep'.
- Service: `IGenelService.MalKabulKullan()` — toplam<=kalan kontrolu icin.
- Service: `IGenelService.IstasyonKodAciklamaKullan()` — kod/aciklama gosterimi.
- Service: `IUretimKontrolService.OlcumKontrolEdildimi(TakipHareket.Id)` — olcum zorunluysa olcum girilmis mi kontrolu.
**Istasyon sirasiyla iliskisi:** UretimBitis bu istasyonun isini bitirir ve `Uretim_PlanlananGuncelle` ile sonraki operasyona/istasyona miktari tasir.
**Notlar:** Bitiste "Kalan miktar varken bitirilemez (kalani iptale yaz)" kurali; MalKabulKullan kapali + UretimBitis'te uretim+iptal kalandan fazlaysa onay sorulur. Iptal kalandan fazlaysa kayit engellenir.

### Stok Fire Giriş (Popup) (`IstasyonAktifIslemStokFireGirisPopupPage.razor`)
**Ne ise yarar:** Aktif iste kullanilan bir hammadde/stok satiri icin fire girisini alan modal (FisTuru=FireStokGiris). Fire miktar, birim (readonly), fire sebebi, opsiyonel parti/lot, aciklama.
**Once ne olmali (onkosul):** Aktif Model + secili `IstasyonTakipStokHareket` (kullanilan stok grid'inde "F.Giris"); `ShowStokFireGiris=true`.
**Sonra ne olur:** "Onay" -> `BaslatEvent.InvokeAsync(detay)` -> parent `BtnStokFireGiris_Invoke(detay)` -> `IstasyonTakipManager.SaveStokHareketDetay(detay)` -> `IstasyonTakipHareketDetayService.SaveHareket` (sadece `IstasyonTakipHareketDetay` insert; Turu=FireStokGiris). Uretim/planlanan prosedurleri tetiklenMEZ (sadece stok fire kaydidir).
**Butonlar & kisayollar:**
- `Onay` (MyWindow Ok) — `Kaydet()`.
- `Çıkış` — kapatir.
- Alanlar: `Fire Miktar`(N3), `Birim`(readonly), `Fire Sebebi`, `Parti`/`Lot` (PartiLotGoster), `Açıklama`.
**Cagirdigi katmanlar:**
- Manager/Service: `IstasyonTakipManager.GetFireSebepList(kodyerineaciklamaKullan)` — IstasyonAciklama Modul='IstasyonFireSebep'.
- Manager/Service: `IstasyonTakipManager.SaveStokHareketDetay(detay)` (parent uzerinden) — detay insert.
- Service: `IGenelService.IstasyonKodAciklamaKullan()`.
**Istasyon sirasiyla iliskisi:** -
**Notlar:** Parent'tan `Parti`/`Lot` (secili stok satirinin focus degerleri) on-doldurulur. Mamul fire (FireMamulGiris) ile karistirilmamali; bu, harcanan stok firesidir.

### Ölçüm Giriş (Popup) (`Pop_IstasyonAktifIslemOlcumGiris.razor`)
**Ne ise yarar:** Aktif iste 5'e kadar olcum degeri (her biri icin min-max aralik gosterimi) ve aciklama alan modal. Olcum zorunlu islerde uretim bitisinden once doldurulmasi gereken kalite kaydidir.
**Once ne olmali (onkosul):** Aktif Model olmali; `ShowOlcumGiris=true` (Olçüm butonu, `Model.OlcumZorunlu` iken gorunur). Min/Max degerler ReceteOperasyon'dan Model'e gelir.
**Sonra ne olur:** "Onay" -> `AktarRowa()` ile `UretimKontrol` doldurulur; her olcum min-max araliginda mi kontrol edilir (`KayitKontrol`). Araliktaysa `IUretimKontrolService.SaveUretimKontrol(mdl)` (HataliGiris=false). Aralik disindaysa hatali kayit `HataliGiris=true` ile yine `SaveUretimKontrol` ile loglanir ve kullaniciya uyari verilir (gecerli kayit yapilmaz).
**Butonlar & kisayollar:**
- `Onay` (MyWindow Ok) — `Kaydet()`.
- `Çıkış` — kapatir.
- Alanlar: `Ölçüm Değeri 1..5` (+yaninda salt-okunur aralik), `Açıklama`.
**Cagirdigi katmanlar:**
- Service: `IUretimKontrolService.SaveUretimKontrol(mdl)` — UretimKontrol kaydi (gecerli veya HataliGiris).
**Istasyon sirasiyla iliskisi:** -
**Notlar:** Olcum aralik kontrolu Mamul Giris popup'inda da `OlcumKontrolEdildimi` ile tekrar dogrulanir (zorunluysa giris yoksa bitis engellenir). Olcum degeri adlari `IstasyonUretim/Istasyon` ayarlarindan (OlcumDegeri1-5) gelir.

### Stok Fireler List (Popup) (`Pop_IstasyonAktifIslemStokFireList.razor` + `.razor.cs`)
**Ne ise yarar:** Aktif is icin daha once girilmis tum stok fire hareketlerini (Turu=FireStokGiris) salt-okunur listeler. Aktif sayfadaki "Fire Hareketleri" butonu ile acilir.
**Once ne olmali (onkosul):** Aktif Model.Id; `ShowForm(Model.Id)` cagrisi ile acilir.
**Sonra ne olur:** Sadece listeleme; "Çıkış" ile kapanir, kayit/degisiklik yok (kaydet butonu gizli).
**Butonlar & kisayollar:**
- `Çıkış` (MyWindow Cancel) — kapatir (Ok butonu gizli).
- Grid kolonlari: Tarih, Turu, StokKodu, StokAdi, FireMiktar, Aciklama. Layout key `Grid-AktifIslemStokFireListPage-Data`.
**Cagirdigi katmanlar:**
- Manager/Service: `IstasyonTakipManager.GetStokHareketDetayList("where IstHD.IstHrId='<Id>' and IstHD.Turu='FireStokGiris'")` -> `IstasyonTakipHareketDetayService.GetIstasyonStokHareketDetayList`.
**Istasyon sirasiyla iliskisi:** -
**Notlar:** `ShowForm` public metodu ile parent'tan `@ref` uzerinden acilir (bind-ShowPopup yerine).

### Durdurulan İşlem List (`IstasyonDurdurulanIslemPage.razor` + `.razor.cs`)
**Ne ise yarar:** Route `/durdurulanislemler`. Operatorun istasyonunda Durumu='Durduruldu' isleri listeler; "Baslat" ile tekrar Aktif yapilabilir.
**Once ne olmali (onkosul):** Aktif iste "Durdur" yapilmis olmali. IstasyonPersoneli yetkisi.
**Sonra ne olur:** "Baslat" -> istasyonda Aktif is yoksa Durumu=Aktif update + Log(Turu=Baslat) + UretimIstasyon.IstDurumu update (`SaveHareket`), sonra `/aktifislemler`. Aktif is varsa hata.
**Butonlar & kisayollar:**
- `Baslat` (grid satiri) — `BtnBaslat_Click((Guid)context.Value)` (UrIId).
- `Ana Sayfa`/`Aktif İşlem`/`Bekleyen İşlem` — gezinme.
- `Full Ekran`/`Norm.Ekran` — JS.
- Grid layout key `Grid-DurdurulanIslemListPage-Data`.
**Cagirdigi katmanlar:**
- Manager/Service: `IstasyonTakipManager.GetIstasyonHareketList("where HR.Durumu='Durduruldu' and HR.IstasyonKodu=...")` — durdurulan liste.
- Manager/Service: `IstasyonTakipManager.GetIstasyonHareketList("where HR.Durumu='Aktif' ...")` — baslatmadan once aktif is kontrolu.
- Manager/Service: `IstasyonTakipManager.GetIstasyonHareket(where)` + `SaveHareket(dt, log)` — Aktif'e cevirme.
**Istasyon sirasiyla iliskisi:** Yalnizca operatorun istasyonu icin filtreli.
**Notlar:** Baslat yalnizca o istasyonda baska Aktif is yoksa calisir (tek aktif is kurali).

### Biten İşlem List (`IstasyonBitenIslemPage.razor` + `.razor.cs`)
**Ne ise yarar:** Route `/bitenislemler`. Operatorun istasyonunda Durumu='Bitti' isleri salt-okunur listeler (gecmis/tamamlanan uretimler).
**Once ne olmali (onkosul):** Aktif iste UretimBitis yapilmis olmali (Durumu=Bitti). IstasyonPersoneli yetkisi.
**Sonra ne olur:** Sadece listeleme. Bu sayfada "Baslat" butonu yorum satirinda (devre disi); yeniden baslatma yoktur.
**Butonlar & kisayollar:**
- `Ana Sayfa`/`Aktif İşlem`/`Bekleyen İşlem` — gezinme (NavigateTo forceLoad=true).
- Grid layout key `Grid-BitenIslemListPage-Data`.
**Cagirdigi katmanlar:**
- Manager/Service: `IstasyonTakipManager.GetIstasyonHareketList("where HR.Durumu='Bitti' and HR.IstasyonKodu=...")` — biten liste.
**Istasyon sirasiyla iliskisi:** Yalnizca operatorun istasyonu icin filtreli.
**Notlar:** `BtnBaslat_Click_____` metodu olu kod (cagrilmiyor; grid'deki baslat kolonu comment'li). Index/ana sayfadaki sayaclar `IstasyonTakipManager.GetAktifIsEmriAdet/GetDurdurulanIsEmriAdet/GetBekleyenIsEmriAdet` ile beslenir (bu klasor disinda).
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
## Modul: IstasyonMalKabulPages

Bu modul, uretim is emrinin ilk operasyonu (Sira=1) icin istasyona dusen "Mal Kabul" fislerini (UretimStokFis) gormeyi, fis icindeki kullanilan/girilecek stok hareketlerini (UretimStokFisHareket) barkod/elle okutarak tek tek kontrol etmeyi ("OK" isaretlemeyi) ve tum satirlar kontrol edildikten sonra fisi "KontrolEdildi" durumuna gecirip onaylamayi saglar. Saha operatoru tablette calisir; modul DB'ye DOGRUDAN baglanir (API kullanmaz). Akis: IstasyonMalKabulManager -> IUretimStokFisService -> MyDbContext (Dapper) -> UretimStokFis / UretimStokFisHareket / UretimOperasyon tablolari. Tum sayfalar BasePage'den turer; yetki kontrolu `PersonelManager.Personel.IstasyonPersoneli` (veya Admin) uzerinden yapilir, yetki yoksa `history.back` ile geri donulur.

Onemli baglam: Fis listesi sorgusu, UretimStokFis -> UretimEmri -> UretimOperasyon (Sira=1) -> UretimIstasyon -> ReceteAna zincirinden istasyon kodu ve `AparatZorunlu` bilgisini cikarir. Istasyon sirasiyla iliskisi: Mal Kabul yalnizca operasyon Sira=1 (ilk istasyon) icin tanimlidir; bu modul akistaki "ham/yari mamul stok girisinin istasyona kabulu" adimini temsil eder, sonraki istasyona sevk bu modulde yapilmaz.

Iki adet liste sayfasi vardir: `MalKabulIstasyonListPage` (giris noktasi, login olmus istasyona gore filtreli) ve `MalKabulListPage` (tum istasyonlari arayabilen genel/idari liste). Ikisi de ayni Manager/Service/SQL'i kullanir, ana fark filtre kapsamidir.

---

### MalKabulIstasyonListPage (`MalKabulIstasyonListPage.razor` + `.razor.cs`)
**Ne ise yarar:** Login olmus personelin bagli oldugu istasyona (`PersonelManager.Istasyon`) dusen Mal Kabul fislerini listeler. Modulun ana giris noktasidir (Index dashboard "Mal Kabul" karti ve dolayli olarak NavMenu buradan baslar). Tarih/metin/"Bekleyenler" filtreli arama, satir detayi gosterimi ve fis kontrol popup'i ile fis secimi yapar.
**Once ne olmali (onkosul):** Personel login olmali ve `PersonelManager.Personel.IstasyonPersoneli` (veya `Admin`) yetkisi olmali; aksi halde `GoBack()` ile geri donulur. Ayrica ilgili istasyon icin UretimStokFis kayitlari (genelde IstasyonTakip akisinda mamul/stok girisi sonucu) olusmus olmali.
**Sonra ne olur:** Bu ekran veriyi sadece okur (yazma yok). Bir fis secildiginde (Detay sutunundaki "Kabul" devre disi yorum satiri, ya da "Kontrol" popup'i ile bulunan fis) `Nav.NavigateTo("malkabulfis?FisId=...")` ile `MalKabulFisPage`'e gecilir. Onay/kayit asil orada yapilir.
**Butonlar & kisayollar:**
- `Ara` (yesil buton) — `GetDataList()` cagirir; tarih (sorguTrh1/sorguTrh2), metin (sorguAra) ve bekleyenler filtresiyle fis listesini yeniler.
- `Bekleyenler / Tumu` (MyCheckBox) — `Bekleyen_ChcChanged(bool)`; isaretliyse sorguya `coalesce(UF.Durumu,'')='Beklemede'` ekler.
- `Kontrol` (Accordion basligindaki yesil DxButton) — `BtnKontrol_Click()`; `MalKabulKontrolFisPopupPage`'i acar (ShowPopup=true), accordion'un kapanmasini engeller (`acordclickmi`).
- `Detay` (grid satir butonu) — `BtnDetayGoster_Click(fis)`; `GetDetayList(fis.Id)` ile alt grid'e (detayList) fisin stok hareketlerini doldurur.
- `Kabul` (grid satir butonu, kodda yorumlu/pasif) — `BtnMalKabul_Click(fis)`; `malkabulfis?FisId=...`'e gider (aktif yol popup secimi uzerinden).
- Geri ikonu (MyPageHeader ShowBackIcon) — onceki sayfaya doner.
- Grid sag tik (context menu), grid duzeni localStorage'a otomatik kayit/yukleme (GridKayitAdi = "Grid-IstasyonMalKabul2ListPage-Data").
**Cagirdigi katmanlar:**
- Manager/Service: `IstasyonMalKabulManager.GetFisList(sql)` -> `UretimStokFisService.GetFisList()` — verilen WHERE/ORDER BY ile fis listesini doner. Sorgu istasyonu sabitler: `where 1=1 and UrI.IstasyonKodu='{istKodu}'`.
- Manager/Service: `IstasyonMalKabulManager.GetStokHareketByFisId(fisId)` -> `UretimStokFisService.GetStokHareketByFisId()` — secili fisin detay satirlarini doner.
- SQL: `UretimStokFisModel.GetSelectSqlCode(sor)` — UretimStokFis(UF) + UretimEmri(UR) + UretimOperasyon(UrO, Sira=1) + UretimIstasyon(UrI) + ReceteOperasyon + ReceteAna(RcA) JOIN'i; `Ur.IsEmriNo`, `Ur.SiparisKodu AS IsEmriKodu`, `UrI.IstasyonKodu/IstasyonAdi`, `RcA.AparatZorunlu`, `UrO.Id AS UrOId` alanlarini cikarir.
- SQL: `UretimStokFisHareket.GetSelectSqlCodeByFisId(fisId)` — `SELECT *,'' as Kontrol FROM UretimStokFisHareket WITH(NOLOCK) where FisId='{fisId}'`.
- Bilesen: `MalKabulKontrolFisPopupPage` (SelectDataSuccess -> `FisSelectSuccess(fis)` -> `BtnMalKabul_Click(fis)`).
- API: -
**Istasyon sirasiyla iliskisi:** SQL `UrO.Sira = 1` filtresi nedeniyle yalnizca is emrinin ILK operasyonunun istasyonuna ait fisler listelenir; mal kabul akistaki ilk istasyon adimidir.
**Notlar:** `pageHeader` = `"MalKabul ( Ist. : {istKodu} )"`. Query param `Refresh=true` ile gelinince `OnParametersSetAsync` listeyi yeniler. SQL string interpolasyonu dogrudan kullanildigi icin SQL injection riski tasir (kullanici girdisi sorguAra/Sorgu sanitize edilmiyor). `GetDataList` icinde `Task.Delay(100).Wait()` bloklayici cagri var.

---

### MalKabulListPage (`MalKabulListPage.razor` + `.razor.cs`)
**Ne ise yarar:** Istasyon kisitlamasi olmadan TUM istasyonlardaki Mal Kabul fislerini arayan/gozleyen genel (idari) liste sayfasidir. NavMenu'deki "Mal Kabul Listesi" linkinin (`href="malkabullist"`) hedefidir. Detay grid'inde stok hareketlerini StokKodu+PartiNo+LotNo bazinda gruplayip toplayarak gosterir.
**Once ne olmali (onkosul):** Personel login + `IstasyonPersoneli`/`Admin` yetkisi. UretimStokFis kayitlari mevcut olmali.
**Sonra ne olur:** Salt okuma sayfasi; bu sayfada onay/kayit veya baska ekrana yonlendirme YOKTUR (sadece liste + detay gosterimi). Acildiginda tam ekran moduna gecer (`openFullscreen`).
**Butonlar & kisayollar:**
- `Ara` (yesil buton) — `GetDataList()`; metin filtresi istasyon kodu/adi ve is emri/siparis koduna gore arar (`UrI.IstasyonKodu/IstasyonAdi/Ur.SiparisKodu/Ur.IsEmriNo LIKE`).
- `Bekleyenler / Tumu` (MyCheckBox) — `Bekleyen_ChcChanged(bool)`; `Durumu='Beklemede'` filtresi ekler.
- `Detay` (grid satir butonu) — `BtnDetayGoster_Click(fis)` -> `GetDetayList(fis.Id)` -> `ComputeDetayListDisplay()` ile gruplanmis (StokKodu/PartiNo/LotNo, miktar toplami) detay listesini gosterir.
- Geri ikonu (MyPageHeader) — onceki sayfaya doner.
- Grid sag tik (context menu), grid duzeni localStorage (GridKayitAdi = "Grid-IstasyonMalKabulListPage-Data").
**Cagirdigi katmanlar:**
- Manager/Service: `IstasyonMalKabulManager.GetFisList(sql)` -> `UretimStokFisService.GetFisList()` — bu sayfada istasyon kisiti olmadan (`where 1=1` + opsiyonel LIKE/tarih/durum filtreleri) cagrilir.
- Manager/Service: `IstasyonMalKabulManager.GetStokHareketByFisId(fisId)` -> `UretimStokFisService.GetStokHareketByFisId()` — detay satirlari.
- SQL: `UretimStokFisModel.GetSelectSqlCode(sor)` — ayni JOIN zinciri (UF+UR+UrO(Sira=1)+UrI+ReceteAna).
- SQL: `UretimStokFisHareket.GetSelectSqlCodeByFisId(fisId)`.
- API: -
**Istasyon sirasiyla iliskisi:** Underlying sorgu yine `UrO.Sira = 1` icerdiginden listelenen fisler ilk operasyon istasyonuna aittir; fakat sayfa istasyon kodunu sabitlemez (tum istasyonlar gorunur).
**Notlar:** `MalKabulIstasyonListPage` ile neredeyse aynidir; fark: (1) istasyon WHERE kisiti yok, (2) "Kontrol" fis-secim popup'i ve `malkabulfis`'e yonlendirme yok (idari gozlem ekrani), (3) detay grid'inde gruplama/toplama (`ComputeDetayListDisplay`) uygulanir. Ayni SQL-injection ve `Task.Delay().Wait()` desenleri burada da var.

---

### MalKabulFisPage (`MalKabulFisPage.razor` + `.razor.cs`)
**Ne ise yarar:** Tek bir Mal Kabul fisinin (FisId query param) detayini gosterir; fis basligini (is emri, istasyon, evrak vb. salt okunur) ve stok hareketlerini listeler. Operator her stok satirini barkod/elle okutarak "Stok Kontrol" popup'i uzerinden "OK" isaretler; tum satirlar OK olunca fisi onaylar. Modulun asil islem (yazma) ekranidir.
**Once ne olmali (onkosul):** Gecerli bir `FisId` query parametresi ile gelinmeli (genelde `MalKabulIstasyonListPage`'in `BtnMalKabul_Click`/popup secimi). Personel login + `IstasyonPersoneli`/`Admin` yetkisi. Fisin stok hareketleri (UretimStokFisHareket) mevcut olmali.
**Sonra ne olur:** "Onayla ve Kaydet" basariliysa:
- Eger `AparatZorunlu` ise once `UPDATE UretimOperasyon SET KullanilanAparat='{aparat}' WHERE Id='{UrOId}'` calisir.
- Sonra `UPDATE UretimStokFis SET Durumu='KontrolEdildi', Degistiren='{usercode}', DegistirmeTarihi=GETDATE() WHERE Id='{fisId}'` ile fis "KontrolEdildi" durumuna gecer.
- "Fis Onaylandi" toast'i gosterilir ve `Nav.NavigateTo("/")` ile ana sayfaya (Index) donulur. Boylece fis bekleyenler listesinden duser (Durumu artik 'Beklemede' degil).
**Butonlar & kisayollar:**
- `Stok Kontrol` (2. accordion basligindaki yesil DxButton) — `BtnKontrol_Click()`; `MalKabulKontrolStokPopupPage`'i acar (mevcut `hareketler` listesini gecirir), accordion kapanmasini engeller.
- `Onayla ve Kaydet` (3. accordion icindeki yesil DxButton) — `BtnOnay_Click()`; aparat zorunluysa aparat dolu mu, tum hareketler `Kontrol=="OK"` mi kontrol eder; uygunsa `mng.FisOnaySave(...)` cagirir.
- `Kul.Aparat` (MyTextBox, yalnizca `AparatZorunlu` true ise gorunur) — onayda zorunlu, bos ise "Lutfen Kullanilan Aparati giriniz." uyarisi.
- Geri ikonu (MyPageHeader) — onceki sayfaya doner.
- Grid sag tik (context menu), grid duzeni localStorage (GridKayitAdi = "Grid-IstasyonMalKabulFisPage-Data").
**Cagirdigi katmanlar:**
- Manager/Service: `IstasyonMalKabulManager.GetFis(Guid)` -> `UretimStokFisService.GetFis()` — fis basligini ve `AparatZorunlu`/`UrOId` bilgisini ceker (`UretimStokFisModel.GetSelectSqlCode(" where UF.Id='{id}' ")`).
- Manager/Service: `IstasyonMalKabulManager.GetStokHareketByFisId(fisId)` -> `UretimStokFisService.GetStokHareketByFisId()` — fisin tum stok hareketlerini ceker; `ComputeHareketlerDisplay()` ile StokKodu/PartiNo/LotNo gruplayip miktarlari toplar ve grup tamamen OK ise satira "OK" yansitir.
- Manager/Service: `IstasyonMalKabulManager.FisOnaySave(fisId, "KontrolEdildi", userCode, aparatZorunlu, aparat, UrOId)` -> `UretimStokFisService.FisOnaySave()` — aparat update + fis durum update calistirir.
- SQL: `UretimStokFis.GetOnayUpdSqlCode(id, durumu, usercode)` — `UPDATE UretimStokFis SET Durumu='{durumu}', Degistiren='{usercode}', DegistirmeTarihi=GETDATE() WHERE Id='{id}'`.
- SQL (inline): `UPDATE UretimOperasyon SET KullanilanAparat='{aparat}' WHERE Id='{UrOId}'` — yalnizca AparatZorunlu iken.
- Bilesen: `MalKabulKontrolStokPopupPage` (SelectDataSuccess -> `StokSelectSuccess(hrk)`, SelectDataListSuccess -> `StokSelectListSuccess(hrkler)`; eslesen hareketleri `Kontrol="OK"` yapar).
- API: -
**Istasyon sirasiyla iliskisi:** Fis, is emrinin Sira=1 operasyonuna/istasyonuna baglidir; `AparatZorunlu` ve aparat guncellemesi de bu ilk operasyonun (UrOId) `UretimOperasyon` kaydina yazilir. Onay sonrasi sevk/sonraki istasyon islemi bu sayfada YAPILMAZ; sadece fisin kontrolu tamamlanir.
**Notlar:** Kontrol durumu (`Kontrol`) NotMapped'tir; sadece bellekte tutulur, satir bazinda DB'ye yazilmaz; DB'ye yansiyan tek sey fisin tepe durumudur ("KontrolEdildi"). Onay tum hareketlerin OK olmasini sart kosar. SQL string interpolasyonu (aparat, usercode, fisId) sanitize edilmeden kullanilir (injection riski).

---

### MalKabulKontrolFisPopupPage (`MalKabulKontrolFisPopupPage.razor` + `.razor.cs`)
**Ne ise yarar:** `MalKabulIstasyonListPage` uzerinde "Kontrol" butonuyla acilan kucuk popup; operatorun is emri numarasini (barkod/elle) okutup ilgili istasyona ait ilk eslesen Mal Kabul fisini bulmasini ve dogrudan o fisin kontrol ekranina (`MalKabulFisPage`) gecmesini saglar.
**Once ne olmali (onkosul):** `MalKabulIstasyonListPage` acik olmali, `ShowPopup=true` ile cagirilmali. Personel login + istasyon bilgisi (`PersonelManager.Istasyon`) mevcut olmali.
**Sonra ne olur:** Aranan is emrine ait fis bulunursa `SelectDataBtn`/`SelectData` ile secili fis parent'a (`SelectDataSuccess` EventCallback) doner; parent `FisSelectSuccess` -> `BtnMalKabul_Click` ile `malkabulfis?FisId=...`'e yonlenir. Popup kapanir. Fis bulunamazsa "Istasyona Ait Kayit Bulunamadi." mesaji gosterilir. Bu popup'ta DB'ye yazma yoktur (sadece okuma).
**Butonlar & kisayollar:**
- `Kontrol` (yesil DxButton, buyutec ikonu) — `BtnAra_Click()` -> `GetDataList()`; is emri no ile fis arar.
- Arama kutusu `Enter` veya `F10` — `TxtAra_KeyDown`; ayni aramayi tetikler (tipik barkod okuyucu Enter/F10 gonderir).
- Pencere Onay/Iptal butonlari (MyWindow) — `WindowButtonClick(bool)` -> Onay: `SelectData()`, Iptal: `CancelData()` (Onay butonu `ShowOkButton=false` ile gizli; surec arama uzerinden yurur).
**Cagirdigi katmanlar:**
- Manager/Service: `IstasyonMalKabulManager.GetFisFirst(sql)` -> `UretimStokFisService.GetFisFirst()` — `QueryFirstAsync` ile ilk eslesen fisi doner. Sorgu: `where Ur.IsEmriNo='{Sorgu}' and UrI.IstasyonKodu='{istKodu}'`.
- SQL: `UretimStokFisModel.GetSelectSqlCode(sor)` — ayni JOIN zinciri (UF+UR+UrO(Sira=1)+UrI+ReceteAna).
- API: -
**Istasyon sirasiyla iliskisi:** Arama login istasyonuna (`UrI.IstasyonKodu='{istKodu}'`) ve ilk operasyona (Sira=1) gore kisitlanir; yani okutulan is emri ancak bu istasyonun mal kabulu kapsaminda ise bulunur.
**Notlar:** Onay butonu pasif; secim arama sonucunda (`SelectDataBtn`) otomatik tetiklenir. `TxtAra_KeyDown` icinde `Task.Delay(50).Wait()` bloklayici cagri var. Sorgu degeri SQL'e dogrudan gomulur (injection riski).

---

### MalKabulKontrolStokPopupPage (`MalKabulKontrolStokPopupPage.razor` + `.razor.cs`)
**Ne ise yarar:** `MalKabulFisPage` icinden "Stok Kontrol" ile acilan popup; operatorun fisteki stok satirlarini barkod (veya `StokKodu:PartiNo:Miktar:BarGui` formatinda elle) okutarak eslestirip "OK" olarak isaretlemesini saglar. Tek satir veya ayni grup (BarGui / StokKodu+PartiNo / StokKodu) toplamiyla miktar eslesmesini destekler, sayac tutar.
**Once ne olmali (onkosul):** `MalKabulFisPage` acik olmali; popup `Hareketler` parametresine fisin stok hareket listesi gecmis olmali; `ShowPopup=true`.
**Sonra ne olur:** DB'ye yazma yoktur; eslesen hareket(ler)in bellekteki `Kontrol` alani "OK" yapilir ve `SelectDataSuccess` (tek) / `SelectDataListSuccess` (coklu) EventCallback'leri ile parent'a (`MalKabulFisPage`) bildirilir. Parent `StokSelectSuccess`/`StokSelectListSuccess` ile ilgili hareketleri OK isaretler, `ComputeHareketlerDisplay()` ile grid'i tazeler. Asil DB guncellemesi (fis "KontrolEdildi") `MalKabulFisPage`'deki "Onayla ve Kaydet" ile yapilir.
**Butonlar & kisayollar:**
- `Kontrol` (yesil DxButton, buyutec ikonu) — `BtnAra_Click()` -> `GetDataList()`; okutulan degeri parse edip eslesen satir(lar)i OK yapar.
- Arama kutusu `Enter` veya `F10` — `TxtAra_KeyDown`; ayni eslestirmeyi tetikler (barkod okuyucu icin).
- Pencere `Onay` butonu (MyWindow OkButtonText="Onay") — `WindowButtonClick(true)` -> `SelectData()`; biriken `Models` varsa `SelectDataListSuccess`, tek model varsa `SelectDataSuccess` ile parent'a gonderir, popup'i kapatir.
- Pencere `Iptal` — `WindowButtonClick(false)` -> `CancelData()`; secimi temizler, popup kapanir.
**Cagirdigi katmanlar:**
- Manager/Service: - (DB cagrisi yapmaz; tum eslestirme parent'tan gelen `Hareketler` listesi uzerinde bellekte yapilir).
- SQL/Prosedur: -
- API: -
**Istasyon sirasiyla iliskisi:** - (Sadece o fisin/istasyonun hareketleri uzerinde calisir; istasyon sirasi mantigi icermez.)
**Notlar:** Okutma formati `:` ile bolunur: `[0]=StokKodu, [1]=PartiNo, [2]=Miktar, [3]=BarGui`. Eslestirme sirasi: once BarGui, sonra StokKodu+PartiNo, sonra StokKodu; her birinde once tek-satir+miktar tam eslesmesi, bulunamazsa grup toplaminin miktara esitligi (tolerans 0.001) denenir. `sonokunan1` etiketinde "OK = {sayac} : {son okunan}" gosterilir. Eslesme yoksa "Urun Bulunamadi" toast'i. `GetDataList` icinde `Task.Delay(100).Wait()` bloklayici cagri var.
## Modul: IstasyonKontroller

IstasyonKontroller modulu, istasyonlarda yapilan kontrol (kalite/sayim) kayitlarinin tabletten girilmesini ve listelenmesini saglayan iki sayfadan olusur. Modul, ana uretim akis motorundan (Uretim_MiktarGuncelle / Uretim_PlanlananGuncelle / Uretim_SonrakiIstasyonaGonder) BAGIMSIZ calisir: kendi `IstasyonKontrol` tablosuna duz INSERT/UPDATE yapar, herhangi bir uretim/istasyon prosedurunu cagirmaz ve UretimIstasyonHareket/UretimIstasyon miktarlarini etkilemez. Tum veri erisimi yerel `programconnection` (UretimV3_FEZA) uzerinden Dapper ile yapilir. Veri girisi temel olarak QR/barkod okuyup `personel;istasyonkodu;tarih;recetekodu;receteadi;miktar` formatindaki stringi alanlara parse ederek ilerler. Servis arayuzunde `GetIstasyonKontrol`, `DeleteKontrol` gibi metotlar tanimli olsa da modul sayfalarinda sadece `GetIstasyonKontrolList` (listeleme) ve `SaveKontrol` (kaydetme) kullanilir; silme/duzenleme akisi UI'da bagli degildir.

### Istasyon Kontrol Listesi (`IstasyonKontrolListPage.razor` + `IstasyonKontrolListPage.razor.cs`)
**Ne ise yarar:** Daha once girilmis istasyon kontrol kayitlarini tarih araligi ve serbest metin filtresiyle DxGrid uzerinde listeler. Salt goruntuleme amaclidir; kayit ekleme/silme yapmaz.
**Once ne olmali (onkosul):** Kullanici giris yapmis olmali (PersonelManager.Personel dolu). Listede veri gorunmesi icin daha once `IstasyonKontrolEklePage` uzerinden kontrol kaydi girilmis olmalidir.
**Sonra ne olur:** Hicbir tablo degismez (yalnizca okuma). "Ara" butonu `IstasyonKontrol` tablosundan filtreli kayitlari cekip grid'i yeniler. Sayfada gezinme/sonraki ekran yonlendirmesi yoktur.
**Butonlar & kisayollar:**
- `Ara` (yesil buton, `onclick="@GetDataList"`) — `sorguTrh1`/`sorguTrh2` (Baslangic/Bitis tarihi) ve `sorguAra` (serbest metin) ile WHERE cumlesi kurar, `service.GetIstasyonKontrolList(...)` cagirir, `modelList`'i doldurup `StateHasChanged()` ile grid'i yeniler.
- `Baslangic` / `Bitis` (`MyDateEdit`, `@bind-Value=sorguTrh1/sorguTrh2`) — `Cast(Tarih as Date)` araligi filtresi (varsayilan: bugun-bugun).
- `Ara` metin kutusu (`MyTextBox @bind-Value=sorguAra`) — `IstasyonKodu`/`ReceteKodu`/`ReceteAdi` alanlarinda `LIKE %...%` aramasi.
- Grid kolon yerlesim menusu / GridContextMenuContainer (sag tik) — kolon ayarlarini `localStorage` anahtari `Grid-IstasyonKontrolList-Data` ile saklar/yukler (`Grid_LayoutAutoLoading` / `Grid_LayoutAutoSaving`).
- `Enter` (code-behind `TxtAra_KeyDown`) — `GetDataList2(Sorgu)` cagirir (kullanilan ana ekrandaki MyTextBox'a bagli degil; code-behind'de tanimli, .razor markup'ta hooklanmamis).
- `Grid_RowClick` / `Grid_RowDoubleClick` — code-behind'de bos (govdesiz); satira tiklayinca aksiyon yok.
- `Grid_FocusedRowChanged` — odaklanan satiri `aktifModel` (IstasyonKontrol) olarak tutar (sonradan kullanilmiyor).
**Cagirdigi katmanlar:**
- Manager/Service: `IIstasyonKontrolService.GetIstasyonKontrolList(string sor)` -> `IstasyonKontrolService.GetIstasyonKontrolList()` — `IstasyonKontrol.GetSelectSqlCode(sor)` ile `select * from IstasyonKontrol <sorgu>` uretir, `MyDbContext.QueryAllAsync<IstasyonKontrol>()` (Dapper) ile programconnection'dan listeyi ceker, `SuccessDataResult<List<IstasyonKontrol>>` doner.
- SQL/Prosedur: `IstasyonKontrol.GetSelectSqlCode()` (statik string builder; saklı yordam degil). Sayfa kodu `where 1=1 + LIKE/Cast(Tarih as Date) + ORDER BY Tarih Desc` ekler. Stored procedure cagrilmaz.
- API: - (TabletV2 DB'ye dogrudan baglanir, API kullanmaz)
**Istasyon sirasiyla iliskisi:** - (Operasyon Sira / istasyon akis motoru ile baglantisi yok; sadece IstasyonKodu metin alani filtre/gosterim olarak kullanilir.)
**Notlar:** `OnInitializedAsync` icinde `sorguTrh1=sorguTrh2=DateTime.Now` ve `userCode=PersonelManager.Personel.Kodu` set edilir, `IsLoaded=false` yapilir. SQL string interpolasyonu ile kuruldugundan SQL injection acigi mevcut (sorguAra dogrudan sorguya gomulur). Servisin `GetIstasyonKontrol`, `SaveKontrol`, `DeleteKontrol` metotlari bu sayfada cagrilmaz. Iki route'a sahiptir: `/istasyonkontrol` ve `/istasyonkontrollistpage`.

### Istasyon Kontrol Ekle (`IstasyonKontrolEklePage.razor`)
**Ne ise yarar:** Bir QR/barkod okutarak istasyon kontrol kaydi olusturur. Okunan barkod `personel;istasyonkodu;tarih;recetekodu;receteadi;miktar` formatinda parse edilir, karta (MyCardIstasyonKontrolAdd) salt-okunur gosterilir ve "Kaydet" ile `IstasyonKontrol` tablosuna yazilir.
**Once ne olmali (onkosul):** Kullanici giris yapmis olmali. Elde, bu 6 alanli `;` ayrac formatinda kodlanmis bir barkod/QR bulunmali (genelde uretim istasyonu/recete etiketi). Barkod okunana kadar "Kaydet" butonu gizlidir (`kaydetGizle=true`).
**Sonra ne olur:** "Kaydet" `IstasyonKontrol` tablosuna yeni satir (veya ayni Id varsa UPDATE) yazar; islem transaction icinde commit edilir. Basari sonrasi tum alanlar (barcode, istasyonkodu, tarih, recetekodu, receteadi, miktar, personel) temizlenir ve "Kaydet" butonu tekrar gizlenir (`kaydetGizle=true`) — ayni ekranda kalinir, baska ekrana yonlendirme yok. Yeni kayit `IstasyonKontrolListPage` filtresine girer.
**Butonlar & kisayollar:**
- `Barkod Oku` (mavi buton, `@onclick="@ShowBarcode"`) — `ShowBarcodeReader=true` yapip `MyBarcodeScanner` popup'unu acar (ZXing kamera tarayici, otomatik baslar).
- `Kaydet` (kirmizi buton, `@onclick="@KontrolKaydet"`, sadece `!kaydetGizle` iken gorunur) — alanlardan `IstasyonKontrol` nesnesi kurar (`Id=MyGuid.NewGuid()`, `Miktar` sadece rakamsa Convert.ToDouble yoksa 0, `KayitEden=personel`, `KayitTarihi=DateTime.Now`, `Tarih`=parse edilebilen tarih) ve `service.SaveKontrol(kon)` cagirir; hata olursa `MesajHata`, basarida alanlari temizler.
- `ShowBackIcon` (MyPageHeader geri ikonu) — onceki sayfaya geri donus.
- Barkod popup `SelectDataSuccess` -> `BarcodeSuccess(_barcode)` — `barcode`'u set eder, tarayiciyi kapatir, `BarkodCevir(barcode)` ile alanlari parse eder, `kaydetGizle=false` yaparak Kaydet butonunu acar.
- Masaustu/mobil ayrimi: `IsMobile` (DxLayoutBreakpoint XSmall) butonlarin yerlesimini degistirir; islev aynidir.
**Cagirdigi katmanlar:**
- Manager/Service: `IIstasyonKontrolService.SaveKontrol(IstasyonKontrol mdl)` -> `IstasyonKontrolService.SaveKontrol()` — Id bos ise `MyGuid.NewGuid()` atar, yeni `SqlConnection(programconnection)` + transaction acar, `IstasyonKontrol.GetInsertSqlCode()` (Id varsa UPDATE / yoksa INSERT, upsert) ile Dapper `con.Execute` calistirir, commit/rollback yapar, `SuccessResult`/`ErrorResult` doner. (Senkron metot — async degil.)
- Bilesen: `MyCardIstasyonKontrolAdd` — Personel/IstasyonKodu/Tarih/ReceteKodu/ReceteAdi/Miktar/Barcode parametrelerini salt-okunur `MyTextBilgi` alanlarinda yesil kart (bg-success) olarak gosterir.
- Bilesen: `MyBarcodeScanner` (`BarcodeScan/MyBarcodeScanner.razor`) — BlazorBarcodeScanner.ZXing kamerasi; barkod okununca `SelectDataSuccess` event'ini tetikler.
- SQL/Prosedur: `IstasyonKontrol.GetInsertSqlCode()` — `IF EXISTS ... UPDATE ... ELSE INSERT` seklinde upsert SQL (saklı yordam degil, parametreli Dapper sorgusu @Id,@IstasyonKodu,@Tarih,@ReceteKodu,@ReceteAdi,@Miktar,@KayitEden,@KayitTarihi,@Aciklama). Stored procedure cagrilmaz.
- API: - (DB'ye dogrudan baglanir)
- (Kullanilmayan) `IStokService stokService` inject edilmis ve `BarkodCevir` icinde `GetStokModelByBarkodu` cagirisi yorum satirina alinmis; aktif degil.
**Istasyon sirasiyla iliskisi:** - (Uretim akis motoru/operasyon sirasi tetiklenmez. IstasyonKodu yalnizca barkoddan parse edilip kaydedilen metin alanidir; UretimIstasyon/IstasyonTakipHareket tablolarina dokunmaz.)
**Notlar:** `BarkodCevir` barkodu `;` ile boler ve sirayla personel, istasyonkodu, tarih, recetekodu, receteadi, miktar alanlarina atar; 6 alandan az gelirse index hatasi olusabilir (try/catch yok). `Miktar` parse'i `miktar.All(char.IsDigit)` ile yapildigindan ondalik/negatif degerler 0 olarak kaydedilir. Route: `/istasyonkontrolekle`.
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
## Modul: Diger (Servis/Stok/Kullanici/Barkod/Index)

Bu modul, TabletV2 saha uygulamasinin uretim akisi disindaki destekleyici/cekirdek ekranlarini kapsar: ana panel (Index, `/` route'u), Blazor baglanti kopmasi/hata ekrani (Reconnect), planlamaci ve bakimci cagirma (SMS) popuplari (ServisPages), Mikro stok secim popup'i (StokPages), kullanici sifre degistirme popup'i (KullaniciPages) ve kamera ile barkod okuma bileseni (BarcodeScan). Bu sayfalarin cogu kendi basina bir is akisi degil; baska ekranlarin cagirdigi yeniden kullanilabilir popup/bilesenlerdir. Ana panel (Index) ise giris sonrasi acilan, istasyon bazli is emri sayaclarini gosteren ve diger ekranlara yonlendiren merkezi gostergedir. Bu sayfalarin hicbiri uretim miktar/akis motorunu (Uretim_MiktarGuncelle / Uretim_PlanlananGuncelle / Uretim_SonrakiIstasyonaGonder) cagirmaz; yalnizca sayac okur, SMS gonderir veya kullanici/stok verisi secer.

---

### Ana Sayfa / Dashboard (`Pages/Index.razor`)
**Ne ise yarar:** Giris yapildiktan sonra acilan ana panel (route `/`). Oturum acan personeli ve secili istasyonu karsilama bantinda gosterir; istasyon icin aktif/durdurulan/bekleyen is emri sayaclarini canli karto olarak listeler; fire/sarf/mal kabul fisi, planlamaci/bakimci cagirma ve fis/hareket listelerine hizli erisim verir; kullanici QR kodu uretir ve tam ekran kontrolu saglar.
**Once ne olmali (onkosul):** Kullanici giris yapmis olmali (`PersonelManager.Personel` dolu). Istasyon bazli "Is Fisleri" ve "Is Emirleri" bolumleri yalnizca `PersonelManager.Istasyon` bos degilse render edilir. "Mal Kabul Fisi" karti yalnizca `srvGnl.MalKabulKullan()` true donerse gosterilir.
**Sonra ne olur:** Kart tiklamasina gore baska ekrana yonlendirir (NavigateTo) veya popup acar: Fire/Sarf -> `Pop_FireVeSarfCikisFisi` popup'i (kaydedince IstasyonTakipHareketDetay olusur); Aktif/Durdurulan/Bekleyen -> ilgili istasyon islem listesi; Mal Kabul -> `istasyonmalkabullist`. Veritabaninda dogrudan degisiklik yapmaz; yalnizca sayac okur ve diger akislari tetikler.
**Butonlar & kisayollar:**
- `Fire Giris Fisi` (kart) — `FireGiris_Click`: `IstasyonTakipHareketDetayTuru.FireGirisFisi` ile `Pop_FireVeSarfCikisFisi.ShowForm()` acar.
- `Sarf Cikis Fisi` (kart) — `SarfCikis_Click`: `SarfCikisFisi` turu ile ayni popup'i acar.
- `Mal Kabul Fisi` (kart, kosullu) — `MalKabulGit_Click`: `istasyonmalkabullist` sayfasina gider.
- `Aktif Is Emri` (sayac karti) — `AktifEmir_Click`: `aktifislemler` sayfasina gider.
- `Durdurulan` (sayac karti) — `DurdurulanEmir_Click`: `durdurulanislemler` sayfasina gider.
- `Bekleyen` (sayac karti) — `BekleyenEmir_Click`: `bekleyenislemler` sayfasina gider.
- `Fire & Sarf Fisleri` (kart) — `Fisler_Click`: `fisler` sayfasina gider.
- `Hareket Detaylari` (kart) — `IstasyonHareketDetyalar_Click`: `istasyonhareketdetaylar-Istasyon` sayfasina gider.
- `Planlamaci Cagir` (kart, kosullu) — `PlanlamaciCagir_Click`: `PlanlamaciCagirPopupPage` acar.
- `Bakimci Cagir` (kart, kosullu) — `BakimciCagir_Click`: `BakimciCagirPopupPage` acar.
- `Tam Ekran` / `Normal` (buton) — JS `openFullscreen()` / `closeFullscreen()` cagirir.
- (Otomatik) — `OnAfterRenderAsync` ilk render'da JS `openFullscreen` calistirir; 5 dk (300000 ms) timer ile sayaclari yeniler; 60 sn (60000 ms) timer ile QR kodu yeniden uretir.
**Cagirdigi katmanlar:**
- Manager/Service: `IstasyonTakipManager.GetAktifIsEmriAdet(istasyon)` — IstasyonTakipHareket'te Durumu='Aktif' kayit sayisi.
- Manager/Service: `IstasyonTakipManager.GetDurdurulanIsEmriAdet(istasyon)` — Durumu='Durduruldu' kayit sayisi.
- Manager/Service: `IstasyonTakipManager.GetBekleyenIsEmriAdet(istasyon)` — UretimIstasyon/UretimOperasyon JOIN ile KalanMiktar>0 ve henuz IstasyonTakipHareket'i olmayan (Th.Id IS NULL) bekleyen is sayisi.
- Manager/Service: `IGenelService.MalKabulKullan()` — Ayar tablosundan IstasyonUretim/Istasyon/MalKabulKullan='1' kontrolu.
- Manager/Service: `IGenelService.GetMesaj(" where Modul='Genel' and Kodu='Acil'")` — Acil duyuru/kayan yazi mesajini ceker.
- Manager/Service: `QuerCodeManager.GetQuerCode(QRCodeText)` — `userCode;istasyon;tarih` icerigini QR PNG (base64) olarak uretir (QRCoder).
- SQL/Prosedur: dogrudan SELECT count(*) sorgulari (IstasyonTakipHareket, UretimIstasyon, UretimOperasyon, Siparis, SiparisHareket); prosedur cagrilmaz.
- API: -
**Istasyon sirasiyla iliskisi:** Sayaclar `PersonelManager.Istasyon` istasyonuna gore filtrelenir. Bekleyen sayisi, operasyon-sira motorunun o istasyona henuz islenmemis (IstasyonTakipHareket'i olusmamis) bekleyen UretimIstasyon kayitlarini gosterir.
**Notlar:** Bellek baskisini azaltmak icin `GC.Collect()`/`GC.SuppressFinalize` cagrilari ve QR uretiminde manuel Dispose'lar var. Acil mesaj banti CSS marquee ile kayan yazi olarak gosterilir. Kullanilmayan `BtnUretimTalepEkle_Click` / `BtnUretimRapor_Click` / `BtnIstasyon_Click` metotlari (eski talep ekranlarina yonlendiren) dosyada kalmis ama UI'da baglı degil.

---

### Reconnect / Blazor Hata Ekrani (`Pages/Reconnect.razor`)
**Ne ise yarar:** Blazor Server SignalR baglantisi koptugunda gosterilecek yeniden baglanma modali (`components-reconnect-modal`) ile genel hata UI'sinin (`blazor-error-ui`) HTML/CSS taslagini barindiran ornek sayfa (route `/ExampleE`). Baglanti kopunca "Trying to reconnect / Reconnection Failed / Rejected" durumlarini ve Reconnect/Reload butonlarini tanimlar.
**Once ne olmali (onkosul):** Ozel bir onkosul yok; `/ExampleE` adresinden acilan bagimsiz bir ornek/test sayfasidir. Asil reconnect markup'i normalde `_Host`/layout icinde kullanilir.
**Sonra ne olur:** Veritabani islemi yoktur. "Reconnect" butonu JS `window.Blazor.reconnect()`, "Reload"/error butonu `location.reload()` cagirir; sayfa yeniden yuklenir.
**Butonlar & kisayollar:**
- `Reconnect` — JS `window.Blazor.reconnect()`: SignalR baglantisini yeniden kurmayi dener.
- `Reload` (Rejected durumu) — JS `location.reload()`: sayfayi yeniden yukler.
- `Reload` (blazor-error-ui) — JS `location.reload()`: hata sonrasi yenileme.
- `Error` (btn-danger) — `@onclick` ile `throw new Exception()`: hata UI'sini test etmek icin bilerek exception firlatir.
**Cagirdigi katmanlar:**
- Manager/Service: - (yok; saf UI/JS)
- SQL/Prosedur: -
- API: -
**Istasyon sirasiyla iliskisi:** -
**Notlar:** Pratikte bu dosya bir demo/sablondur; gercek reconnect davranisi Blazor altyapisinin standart CSS sinif sozlesmesi (`components-reconnect-*`) uzerinden calisir.

---

### Planlamaci Cagir Popup (`Pages/ServisPages/PlanlamaciCagirPopupPage.razor`)
**Ne ise yarar:** Operatorun, secili istasyona gelmesi icin planlama ekibine SMS bildirimi gondermesini saglayan popup. Aciklama metni otomatik "(istasyon) istasyona gelmenizi rica ederiz. (kullanici):PLANLAMA" olarak doldurulur, kullanici metni duzenleyebilir.
**Once ne olmali (onkosul):** Kullanici giris yapmis ve bir istasyona atanmis olmali (`PersonelManager.Istasyon` dolu) — popup Index'te yalnizca istasyon varsa gosterilir. `ShowPopup=true` ile cagrilir (Index `PlanlamaciCagir_Click`).
**Sonra ne olur:** "Cagir" ile `MySmsService.SendSms("PLANLAMA", aciklama)` cagrilir; Gorevi='PLANLAMA' ve SmsGonder=1 olan personellerin cep tellerine NetGSM uzerinden SMS gonderi listesine eklenir. Veritabani tablosu degismez (SMS saglayicisina iletilir). Basariliysa "Sms Gonderi Listesine Eklendi." toast'i gosterilir ve popup kapanir.
**Butonlar & kisayollar:**
- `Cagir` (Ok butonu) — `WindowButtonClick(true)` -> `Kaydet()`: SMS gonderir.
- `Cikis` (Cancel butonu) — `WindowButtonClick(false)`: popup'i kapatir (`ShowPopup=false`).
**Cagirdigi katmanlar:**
- Manager/Service: `MySmsService.SendSms(string gorevi, string mesaj)` — gorevi='PLANLAMA' personelleri bulur, NetGSM ile SMS gonderir.
- Manager/Service: `IPersonelService.GetPersonelList(" Where SmsGonder=1 and Gorevi='PLANLAMA'")` — alici personel/cep tel listesi (MySmsService icinden).
- SQL/Prosedur: Personel SELECT (Gorevi/SmsGonder filtreli); prosedur yok.
- API: NetGSM SMS gonderim servisi (`NetGsmSmsManager.SmsSend`, My.Sms.NetGsm).
**Istasyon sirasiyla iliskisi:** -
**Notlar:** `KayitKontrol()` su an her zaman true doner (zorunlu alan yok). Gonderim sirasinda buton gizlenir (`kaydetButonuGoster=false`) ve sonra geri acilir.

---

### Bakimci Cagir Popup (`Pages/ServisPages/BakimciCagirPopupPage.razor`)
**Ne ise yarar:** Operatorun, secili istasyona gelmesi icin bakim ekibine SMS bildirimi gondermesini saglayan popup. Planlamaci popup'inin bakim varyanti; aciklama "(istasyon) istasyona gelmenizi rica ederiz. (kullanici)  :BAKIM" olarak otomatik doldurulur.
**Once ne olmali (onkosul):** Kullanici giris yapmis ve istasyona atanmis olmali (`PersonelManager.Istasyon` dolu). `ShowPopup=true` ile cagrilir (Index `BakimciCagir_Click`).
**Sonra ne olur:** "Cagir" ile `MySmsService.SendSms("BAKIM", aciklama)` cagrilir; Gorevi='BAKIM' ve SmsGonder=1 personellere NetGSM ile SMS gonderilir. Basariliysa toast gosterilir, `KapatInvoke?.Invoke(true)` ile cagirana bildirilir ve popup kapanir. Veritabani tablosu degismez.
**Butonlar & kisayollar:**
- `Cagir` (Ok butonu) — `WindowButtonClick(true)` -> `Kaydet()`: SMS gonderir.
- `Cikis` (Cancel butonu) — `WindowButtonClick(false)`: popup'i kapatir.
**Cagirdigi katmanlar:**
- Manager/Service: `MySmsService.SendSms("BAKIM", mesaj)` — gorevi='BAKIM' personellerine SMS.
- Manager/Service: `IPersonelService.GetPersonelList(" Where SmsGonder=1 and Gorevi='BAKIM'")` — alici listesi.
- SQL/Prosedur: Personel SELECT; prosedur yok.
- API: NetGSM SMS gonderim servisi (`NetGsmSmsManager.SmsSend`).
**Istasyon sirasiyla iliskisi:** -
**Notlar:** Pencere basligi koddan kaynakli "Planlamaci Cagir" yazar (PageHeader degeri kopyalanmis), islev BAKIM gorevine gonderimdir. Planlamaci popup'tan farki `KapatInvoke` callback'ini cagirmasidir.

---

### Stok Sec Popup (`Pages/StokPages/Pop_StokSelect.razor` + `.razor.cs`)
**Ne ise yarar:** Mikro ERP STOKLAR tablosundan stok aramak/secmek icin kullanilan yeniden kullanilabilir popup. Kod/isim ile aranabilir grid sunar; secilen `MikroStok` parent ekrana callback ile doner. Fire/Sarf cikis fisi ve istasyon kontrol ekleme gibi ekranlarda stok secimi icin acilir.
**Once ne olmali (onkosul):** Parent ekran `ShowForm()` cagirmali (veya `ShowPopup=true`) ve `SelectDataSuccess` callback'ini baglamali. Mikro DB baglantisi (MyDbContextMikro) erisilebilir olmali. Acilista liste bos gelir; arama yapilana kadar veri yuklenmez.
**Sonra ne olur:** Bir satir secilip onaylaninca `SelectDataSuccess.InvokeAsync(MikroStok)` ile parent'a stok bilgisi doner ve popup kapanir; sorgu/liste temizlenir. Veritabaninda degisiklik yapmaz (salt okuma/secim).
**Butonlar & kisayollar:**
- `Ara` (buton) — `BtnAra_Click` -> `GetDataList()`: girilen sorguya gore stok listesini ceker.
- `Enter` / `F10` (arama kutusunda) — `TxtAra_KeyDown`: aramayi tetikler.
- Satir cift tiklama — `Grid_RowDoubleClick` -> `SelectData()`: odakli stogu secer.
- Hizli cift tik (100-700 ms) — `Row_Click` -> `SelectData()`: dokunmatik icin cift dokunus secimi.
- `Sec` (Ok butonu) — `WindowButtonClick(true)` -> `SelectData()`: odakli stogu secer.
- `Iptal` (Cancel butonu) — `WindowButtonClick(false)` -> `CancelData()`: listeyi temizler, kapatir.
- Sayfalama — `DxPager` (PageSize=50) ile sayfa gezinme.
**Cagirdigi katmanlar:**
- Manager/Service: `IStokService.GetMikroStokList(where + orderby)` — STOKLAR'dan sto_kod/sto_isim, grup, doviz, birim, fiyat (fn_StokSatisFiyati), model kodu vb. ile stok listesini ceker.
- SQL/Prosedur: STOKLAR uzerinde dinamik LIKE filtreli SELECT; Mikro fonksiyonlari `fn_DovizIsmi`, `fn_StokFiyatDovizCinsi`, `fn_StokSatisFiyati` kullanilir. `Sorgu.MikroSorguParcala()` ile bas/orta/son parcalanmis arama (sto_kod LIKE / sto_isim LIKE) uretilir.
- API: -
**Istasyon sirasiyla iliskisi:** -
**Notlar:** Grid duzeni localStorage'a `Grid-StokSelect-Data` anahtariyla kaydedilir/yuklenir; sag tik context menu destegi var. Stok gorseli `wwwroot/images/stok/{StokKodu}.webp` yolundan, yoksa `Empty.jpg`. SQL string interpolasyonla kuruldugu icin LIKE girdileri parametrize degildir.

---

### Kullanici Sifre Degistir Popup (`Pages/KullaniciPages/KullaniciSifreDegisPopupPage.razor`)
**Ne ise yarar:** Oturum acmis personelin kendi sifresini degistirmesi icin popup. Kod/ad/soyad salt okunur gosterilir; eski sifre dogrulanir, yeni sifre iki kez girilip kaydedilir. NavMenu'deki "Sifre Degistir" butonundan acilir.
**Once ne olmali (onkosul):** Kullanici giris yapmis olmali (`PersonelManager.Personel.Kodu` ile kendi kaydi cekilir). `ShowPopup=true` ile (NavMenu `ShowKullanici`) acilir.
**Sonra ne olur:** "Kaydet" ile eski sifre MD5 hash ("mikroconnect" tuzu) ile dogrulanir, yeni sifreler eslesirse `Personel.Sifre` yeni hash'le guncellenir ve `IPersonelService.SavePassword(Model)` ile Personel tablosunda UPDATE yapilir (transaction'li). Basarili olunca bilgi mesaji gosterilir ve kaydet butonu gizlenir.
**Butonlar & kisayollar:**
- `Kaydet` (Ok butonu) — `WindowButtonClick(true)` -> `KullaniciSifreGuncelle()`: dogrulamalari yapip sifreyi gunceller.
- `Iptal` (Cancel butonu) — `WindowButtonClick(false)`: popup'i kapatir.
**Cagirdigi katmanlar:**
- Manager/Service: `IPersonelService.GetPersonel(perKodu)` — kendi personel kaydini ceker (mevcut sifre dogrulamasi icin).
- Manager/Service: `IPersonelService.SavePassword(Personel)` — Personel tablosunda `UPDATE Personel SET Sifre=@Sifre WHERE Id=@Id` (Dapper, transaction + commit/rollback).
- Entity: `Personel.Sifrele64(sifre, "mikroconnect")` — MD5 tabanli sifre hashleme/dogrulama.
- SQL/Prosedur: Personel SELECT + UPDATE; prosedur yok.
- API: -
**Istasyon sirasiyla iliskisi:** -
**Notlar:** Dogrulamalar: yeni sifre bos olamaz, eski sifre hash'i kayitla eslesmeli, yeni sifre ile tekrari ayni olmali. Sifre MD5+sabit tuz ("mikroconnect") ile saklanir.

---

### Barkod Okuyucu Bilesen (`Pages/BarcodeScan/MyBarcodeScanner.razor`)
**Ne ise yarar:** Cihaz kamerasiyla barkod/QR okuyan yeniden kullanilabilir popup bilesen (BlazorBarcodeScanner.ZXing.JS). Okunan metni `SelectDataSuccess` callback'i ile cagiran ekrana iletir. Istasyon kontrol ekleme gibi recete/stok barkodu okutulan ekranlarda kullanilir.
**Once ne olmali (onkosul):** Parent ekran bileseni yerlestirip `SelectDataSuccess` callback'ini baglamali ve `ShowPopup=true` yapmali (or. `IstasyonKontrolEklePage` -> `BarcodeSuccess`). Tarayicida kamera izni gerekir; popup acilinca kamera otomatik baslar (`StartCameraAutomatically=true`).
**Sonra ne olur:** Barkod algilaninca `LocalReceivedBarcodeText` tetiklenir, bos degilse `SelectData()` ile `SelectDataSuccess.InvokeAsync(barkodMetni)` cagrilir ve popup kapanir. Veritabani islemi yoktur; sonuc parent ekranda islenir (orn. recete/stok arama).
**Butonlar & kisayollar:**
- (Otomatik okuma) — `OnBarcodeReceived="LocalReceivedBarcodeText"`: kamera barkod gorunce otomatik yakalar.
- `Onay` (Ok butonu) — `WindowButtonClick(true)` -> `SelectData()`: son okunan metni iletir.
- `Iptal/Kapat` (Cancel butonu) — `WindowButtonClick(false)`: `CancelClick.InvokeAsync()` cagirir ve popup'i kapatir.
- Kamera secimi — `ShowVideoDeviceList=true`: birden fazla kamerada cihaz secimi.
**Cagirdigi katmanlar:**
- Manager/Service: - (servis cagirmaz; sonucu callback ile parent'a verir)
- SQL/Prosedur: -
- API: -
- Kutuphane: `BlazorBarcodeScanner.ZXing.JS.BarcodeReader` (ZXing) — kamera akisini okur.
**Istasyon sirasiyla iliskisi:** -
**Notlar:** Video 350x350; Start/Reset/Torch butonlari gizli. Hatalar try/catch ile yutulur. Bilesen yalnizca veri toplar; okunan degerin anlamlandirilmasi (kontrol/stok eslestirme) cagiran ekranin sorumlulugundadir.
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
## Modul: Shared (Layout, Navigasyon, Login Kabugu)

Bu modul, WebUretim TabletV2 saha tableti uygulamasinin gorsel kabugunu olusturur: tum sayfalarin icine yerlestigi `MainLayout`, ust bar (`Header`), sol menu (`NavMenu`), kullanici-bilgi/yonlendirme yardimcilari (`LoginDisplay`, `LoginRedirect`), desteklenmeyen tarayici ekrani (`BrowserNotSupported`) ve cookie tabanli kimlik dogrulama akisinin Razor Pages tarafi (`Areas/Identity/.../Login`, `Logout`). Uygulama `App.razor` icinde `CascadingAuthenticationState` + `Router` ile sarmalanir; tum sayfalarin varsayilan layout'u `MainLayout`'tur. Layout, DevExpress `DxGridLayout` ile header/sidebar/content seklinde uc bolgeye ayrilir ve `1200px` altinda mobil (tek kolon) moda gecer. Icerik bolgesi `AuthorizeView` ile korunur: oturum yoksa `LoginRedirect` devreye girip kullaniciyi `/login` sayfasina atar. Kimlik dogrulama, Mikro/Personel tablosundaki sifre ile (`Sifrele64`, tuz `mikroconnect`) eslestirme yapan `AccountService` uzerinden cookie auth ile saglanir; cikis `/logout` ile cookie'yi silip ana sayfaya doner.

---

### MainLayout (`MyUI/Shared/MainLayout.razor`)
**Ne ise yarar:** Tum sayfalarin sarildigi ana yerlesim kabugu. DevExpress `DxGridLayout` ile header (ust), sidebar (sol/`NavMenu`) ve content (`@Body`) bolgelerini diziyor; responsive davranisi ve menunun acik/kapali durumunu yonetiyor.
**Once ne olmali (onkosul):** `App.razor` icinde `DefaultLayout="@typeof(MainLayout)"` olarak baglanir; uygulama icindeki her route bu layout'a duser. `CascadingAuthenticationState` ust seviyede saglanmis olmalidir (icerideki `AuthorizeView` icin gerekli).
**Sonra ne olur:** Sayfa render olur. Icerik alani `AuthorizeView` ile korunur: yetkili kullanici icin `@Body` (asil sayfa) gosterilir, yetkisiz kullanici icin `LoginRedirect` cizilir (bu da `/login`'e yonlendirir).
**Butonlar & kisayollar / menu ogeleri:**
- `DxLayoutBreakpoint MaxWidth=1200` — ekran 1200px altina dustugunde `IsMobileLayout=true` olur, layout tek kolona (header/sidebar/content alt alta) gecer.
- Sidebar genisletme durumu (`IsSidebarExpanded`) `Header` ve `NavMenu` ile `@bind-ToggleOn` uzerinden iki yonlu baglidir; Header'daki menu butonu veya bir nav linkine tiklama bu durumu degistirir.
- `BlazoredToasts` — sayfa genelinde toast bildirimleri (TopCenter, 5 sn) burada tanimli.
**Cagirdigi katmanlar:**
- Manager/Service: dogrudan yok (yalnizca `NavigationManager` inject eder).
- API: -
**Istasyon sirasiyla iliskisi:** Dogrudan istasyon akisi yoktur; sadece icerik bolgesinin auth ile korunmasini ve menunun mobil/masaustu davranisini saglar.
**Notlar:** `OnInitialized` icinde once sidebar acilir, 50ms gecikme sonrasi kapatilir (acilis animasyonu/render davranisi). `LocationChanged` aboneligi ile mobilde sayfa degisince sidebar otomatik kapanir; `Dispose`'da abonelik kaldirilir. `OnInitialized` `async void` olarak yazilmis (dikkat: olusabilecek hatalar yutulabilir).

---

### Header (`MyUI/Shared/Header.razor`)
**Ne ise yarar:** Sabit ust bar. Sol tarafta menuyu ac/kapa butonu, ortada site adi (marka), sagda oturum acan personelin adi-soyadi gosterilir.
**Once ne olmali (onkosul):** `MainLayout` tarafindan header bolgesine yerlestirilir ve `@bind-ToggleOn` ile sidebar durumuna baglanir. Oturum acik olmali ki `PersonelManager.Personel` dolu gelsin.
**Sonra ne olur:** Menu butonuna basilinca `ToggleOnChanged` event'i tetiklenir, `MainLayout` sidebar'i acar/kapatir.
**Butonlar & kisayollar / menu ogeleri:**
- `.header-toggle` (menu/hamburger ikonu) — sidebar'i ac/kapat (`OnToggleClick` -> `Toggle`).
- `.header-brand` — `AyarManager.SiteAyari.SiteAdi` (tiklanabilir degil, sadece marka metni).
- `.header-user` — oturum acan personelin `AdiSoyadi` (bilgi gosterimi).
**Cagirdigi katmanlar:**
- Manager/Service: `SiteAyarManager` (site adi), `PersonelYetkiManager` (personel adi), `IToastService` (inject edilmis; bu dosyada dogrudan kullanilmiyor).
- API: -
**Istasyon sirasiyla iliskisi:** Yok; yalnizca gorsel ust bar.
**Notlar:** `OnInitializedAsync` icinde `_personel = PersonelManager.Personel` ile cached personel modeli alinir.

---

### NavMenu (`MyUI/Shared/NavMenu.razor`)
**Ne ise yarar:** Sol kenar menu (sidebar navigasyonu). Role/yetkiye ve istasyon atamasina gore acilip kapanan gruplar halinde tum sayfa linklerini, kullanici bilgisini, sifre degistirme ve cikis butonlarini barindirir.
**Once ne olmali (onkosul):** `MainLayout` sidebar bolgesine yerlestirilir; `StateCssClass` (expand/collapse) ve `@bind-ToggleOn` parametreleri MainLayout'tan gelir. `PersonelYetkiManager.Personel` dolu olmali (yetki kontrolleri buna gore yapilir). `srvGnl.MalKabulKullan()` cagrisi Mal Kabul grubunun gosterilip gosterilmeyecegini belirler.
**Sonra ne olur:** Kullanici bir gruba tiklayinca grup acilir/kapanir (akordeon); bir alt linke tiklayinca ilgili route'a gidilir ve (mobilde) sidebar kapanir. "Sifre Degistir"e basinca `KullaniciSifreDegisPopupPage` popup'i acilir; "Cikis Yap" `/logout`'a gider.
**Butonlar & kisayollar / menu ogeleri (TUM linkler, route'lariyla):**

Ust link (her kullanici):
- `Ana Sayfa` — `./` (yani `/` -> `Index.razor`)

Bolum "Yonetim" (yalnizca `persAyari.Yetkili || persAyari.Admin` ise gosterilir):
- Grup **Takip** (akordeon):
  - `Istasyon Takip` — `istasyontakip` -> `IstasyonTakipPage.razor` (`/istasyontakip`)
  - `Kontrol Listesi` — `istasyonkontrol` -> `IstasyonKontrolListPage.razor` (`/istasyonkontrol`)
  - `Kontrol Ekle` — `istasyonkontrolekle` -> `IstasyonKontrolEklePage.razor` (`/istasyonkontrolekle`)
  - `Sevk` — `istasyonsevk` -> `IstasyonSevkListPage.razor` (`/istasyonsevk`)
  - `Bekleyen Sevk` — `istasyonbekleyensevk` -> `IstasyonBekleyenSevkListPage.razor` (`/istasyonbekleyensevk`)
- Grup **Operasyon** (akordeon):
  - `Aktif Islemler` — `aktifislemList` -> `IstasyonAktifIslemlerListPage.razor` (route `/aktifislemlist`)
  - `Durdurulan Islemler` — `durdurulanislemList` -> `IstasyonDurdurulanIslemlerListPage.razor` (route `/durdurulanislemlist`)
  - `Bekleyen Islemler` — `bekleyenislemList` -> `IstasyonBekleyenIslemlerListPage.razor` (route `/bekleyenislemlist`)
  - `Biten Islemler` — `bitenislemList` -> `IstasyonBitenIslemlerListPage.razor` (route `/bitenislemlist`)
- Grup **Mal Kabul** (yalnizca `MalKabulKullan == true` ise gosterilir):
  - `Mal Kabul Listesi` — `malkabullist` -> `MalKabulListPage.razor` (`/malkabullist`)

Bolum "Islemler" (her kullanici):
- Grup **Hareketler** (akordeon):
  - `Fire ve Sarf Fisleri` — `fisler` -> `FisListPage.razor` (`/fisler`)
  - `Hareket Detaylari` — `istasyonhareketdetaylar` -> `IstasyonHareketDetayList.razor` (`/istasyonhareketdetaylar`)
  - `Hareket Det. (Istasyon)` — `istasyonhareketdetaylar-Istasyon` -> `IstasyonHareketDetayListIstasyon.razor` (`/istasyonhareketdetaylar-Istasyon`)
- Grup **Istasyon** (yalnizca giris sirasinda istasyon secilmisse, yani `PersonelManager.Istasyon` bos degilse gosterilir):
  - `Aktif Islemler` — `aktifislemler` -> `IstasyonAktifIslemPage.razor` (`/aktifislemler`)
  - `Durdurulan Islemler` — `durdurulanislemler` -> `IstasyonDurdurulanIslemPage.razor` (`/durdurulanislemler`)
  - `Bekleyen Islemler` — `bekleyenislemler` -> `IstasyonBekleyenIslemPage.razor` (`/bekleyenislemler`)
  - `Biten Islemler` — `bitenislemler` -> `IstasyonBitenIslemPage.razor` (`/bitenislemler`)

Alt bolum (her kullanici):
- `.sidebar-user-info` — oturum acan personelin `AdiSoyadi` (bilgi gosterimi, link degil)
- `Sifre Degistir` butonu — popup acar (`ShowKullanici` -> `KullaniciSifreDegisPopupPage`)
- `Cikis Yap` — `logout` -> `Logout.cshtml` (`/logout`)

**Cagirdigi katmanlar:**
- Manager/Service: `SiteAyarManager` (inject), `PersonelYetkiManager` (yetki/personel/istasyon bilgisi), `IGenelService.MalKabulKullan()` (Mal Kabul grubu gorunurlugu).
- API: -
**Istasyon sirasiyla iliskisi:** "Istasyon" grubu yalnizca login'de bir istasyon secen kullanicilara cikar; bu grup, secilen istasyona ait aktif/durdurulan/bekleyen/biten is emirleri sayfalarina dogrudan erisim verir (saha tableti is akisinin cekirdegi). "Yonetim > Operasyon/Takip" gruplari ise yetkili/admin kullanicinin tum istasyonlari izleme/yonetme sayfalaridir.
**Notlar:** Menu link route hedefleri ile asil sayfa route'lari arasinda buyuk/kucuk harf farki vardir ("Operasyon" grubu: `aktifislemList` vs `/aktifislemlist`). Blazor route eslestirmesi buyuk/kucuk harfe duyarsiz oldugu icin pratikte calisir. Akordeon durumu `openGroups` HashSet'inde tutulur; sayfa yenilenince sifirlanir. `acilisbitti` bayragi, popup bilesenini (`KullaniciSifreDegisPopupPage`) ilk render sonrasi (`OnAfterRenderAsync`) DOM'a eklemek icin kullanilir. `MalKabulKullanBagla` `async void`tur.

---

### Header user / LoginDisplay (`MyUI/Shared/LoginDisplay.razor`)
**Ne ise yarar:** Eskiden oturum acan kullanici bilgisini gosteren bilesen. Su anda islevsel govdesi bostur; kullanici bilgisi `Header.razor`'a tasinmistir. Dosya geriye donuk uyumluluk icin tutulmaktadir (dosya icindeki yorum bunu acikca belirtir).
**Once ne olmali (onkosul):** -
**Sonra ne olur:** -
**Butonlar & kisayollar / menu ogeleri:** Yok.
**Cagirdigi katmanlar:**
- Manager/Service: `PersonelYetkiManager` (inject edilmis ama kullanilmiyor).
- API: -
**Istasyon sirasiyla iliskisi:** Yok.
**Notlar:** Olu/atil bilesen; gercek kullanici gosterimi `Header.razor` ve `NavMenu.razor` icindedir.

---

### LoginRedirect (`MyUI/Shared/LoginRedirect.razor`)
**Ne ise yarar:** Yetkisiz (oturumsuz) kullaniciyi giris sayfasina yonlendiren kucuk yardimci bilesen.
**Once ne olmali (onkosul):** `MainLayout` icindeki `AuthorizeView`'in `NotAuthorized` dalinda render edilir; yani kullanici authenticated degilse devreye girer.
**Sonra ne olur:** `OnInitialized` aninda `Nav.NavigateTo("login", true)` ile (forceLoad=true, tam sayfa yenileme) `/login` sayfasina yonlendirir; bu da Razor Pages tarafindaki `Login.cshtml`'i acar.
**Butonlar & kisayollar / menu ogeleri:** Yok (otomatik yonlendirme).
**Cagirdigi katmanlar:**
- Manager/Service: yok (`NavigationManager`).
- API: -
**Istasyon sirasiyla iliskisi:** Dolayli; oturum yoksa kullaniciyi istasyon secimini de iceren login formuna gonderir.
**Notlar:** `forceLoad: true` kullanilir cunku Blazor SignAir devresinden Razor Pages'e (cookie auth) gecis icin tam sayfa istegi gerekir.

---

### BrowserNotSupported (`MyUI/Shared/BrowserNotSupported.razor`)
**Ne ise yarar:** Desteklenmeyen tarayici (IE / eski Edge Legacy) uyari ekrani. Tam ekran ortali, uzgun ikon + aciklama metni gosterir.
**Once ne olmali (onkosul):** Tarayicinin desteklenmedigi durumda gosterilmek uzere tasarlanmistir (statik icerik).
**Sonra ne olur:** Kullaniciya farkli bir tarayici kullanmasi soylenir; DevExpress desteklenen tarayicilar dokumantasyonuna link verir.
**Butonlar & kisayollar / menu ogeleri:**
- DevExpress "Supported Browsers" dokuman linki (`href`, yeni sekmede acilir).
**Cagirdigi katmanlar:**
- Manager/Service: yok.
- API: -
**Istasyon sirasiyla iliskisi:** Yok.
**Notlar:** Tamamen statik HTML; `images/sad.svg` gorselini kullanir. Metin .NET 5.0 donemine ait (proje 7.0 olsa da metin guncellenmemis).

---

### Login (Razor Page) (`MyUI/Areas/Identity/Pages/Account/Login.cshtml` + `.cshtml.cs`)
**Ne ise yarar:** Sisteme giris ekrani (Blazor disinda, klasik Razor Page POST formu). Istasyon secimi + kullanici adi + sifre alir, dogrularsa cookie auth oturumu acar.
**Once ne olmali (onkosul):** Kullanici oturumsuz olmali. `OnGetAsync` zaten authenticated kullaniciyi `/`'a yonlendirir. Sayfa olusurken `GetIstasyonlar()` ile `IIstasyonService.GetIstasyonKodList()` cagirilip istasyon dropdown'u doldurulur.
**Sonra ne olur:** Form POST edilince `OnPostAsync` -> `IAccountService.UserLoginAsyn(LoginVm)` calisir. Basariliysa `Redirect("/")` ile ana sayfaya doner (artik authenticated). Basarisizsa `ErrorMessage` doldurulur, istasyon listesi tekrar yuklenir ve sayfa hatayla yeniden gosterilir.
**Butonlar & kisayollar / menu ogeleri:**
- `select #selIstasyon` (`LoginVm.Istasyon`) — istasyon secimi (zorunlu degil, bos secenek var)
- `input #txtKullanici` (`LoginVm.UserName`) — kullanici adi (personel kodu)
- `input #txtSifre` (`LoginVm.Password`) — sifre
- `button[type=submit] .btn-login` "Giris Yap" — formu POST eder
**Cagirdigi katmanlar:**
- Manager/Service: `IIstasyonService.GetIstasyonKodList()` (istasyon listesi), `IAccountService.UserLoginAsyn(LoginDTo)` (kimlik dogrulama + cookie sign-in).
- API: -
**Istasyon sirasiyla iliskisi:** Login akisinin merkezinde: kullanici burada calisacagi **istasyonu secer**. Secilen istasyon `LoginDTo.Istasyon` -> `ClaimTypes.UserData` claim'ine yazilir; sonrasinda `PersonelYetkiManager.Istasyon` bu claim'den okunur ve NavMenu'deki "Istasyon" grubu ile Index'teki istasyon-bazli kartlar/sayaclar bu degere gore acilir.
**Notlar:** `LoginDTo` alanlari: `UserName`, `Password`, `Istasyon`, `QrCode`. `OnPostAsync` icinde `QrCode` icin bos bir `if` bloku var (QR ile giris kodlanmamis/atil). `AccountService.UserLoginAsyn`: personeli koduna gore bulur, `Personel.Sifrele64(sifre, "mikroconnect")` ile sifreyi hashleyip DB'deki `Sifre` ile karsilastirir; rol `Admin`/`Yetkili` bayraklarina gore (`RolTuru.Admin/Yonetici/User`) belirlenir; `ClaimTypes.Name`(kod), `Surname`(ad soyad), `Role`, `UserData`(istasyon) claim'leri ile cookie auth (`CookieAuthenticationDefaults.AuthenticationScheme`) ile `SignInAsync` yapilir. Layout `_Layout.cshtml` koyu temali ozel giris ekranidir; site adi `SiteAyarManager`'dan gelir, alt bilgi "Feza Muhendislik".

---

### Logout (Razor Page) (`MyUI/Areas/Identity/Pages/Account/Logout.cshtml` + `.cshtml.cs`)
**Ne ise yarar:** Oturumu kapatir (cookie auth sign-out) ve ana sayfaya doner.
**Once ne olmali (onkosul):** Kullanici linke (`/logout`) gider (NavMenu'deki "Cikis Yap" veya dogrudan URL). Oturum acik olmasi gerekmez ama mantikli akis acikken cikis yapmaktir.
**Sonra ne olur:** `OnGetAsync` -> `HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme)` cookie'yi siler, ardindan `Redirect("~/")` ile ana sayfaya doner. Oturum kalmadigi icin `MainLayout` -> `AuthorizeView` -> `LoginRedirect` devreye girip `/login`'e gonderir.
**Butonlar & kisayollar / menu ogeleri:** Yok (GET ile calisir, sayfa govdesi bostur).
**Cagirdigi katmanlar:**
- Manager/Service: yok (dogrudan `IHttpContextAccessor` + ASP.NET cookie auth).
- API: -
**Istasyon sirasiyla iliskisi:** Cikisla birlikte istasyon claim'i de (cookie ile) silinir; tekrar girerken istasyon yeniden secilir.
**Notlar:** `.cshtml` icindeki POST tabanli ornek kod yorum satirina alinmis; aktif olan GET tabanli `OnGetAsync`tir. NavMenu'deki cikis bir `<a href="logout">` oldugu icin GET istegi yapar — bu yontemle uyumludur.

---

### Identity ortak dosyalari (`_Layout.cshtml`, `_ViewStart.cshtml`, `_ViewImports.cshtml`)
**Ne ise yarar:** Identity (Login/Logout) Razor Pages icin ortak yerlesim ve yapilandirma.
- `Shared/_Layout.cshtml`: Login ekraninin koyu temali, gradient arka planli, cam efektli (glassmorphism) kabugu; marka basligi (`SiteAyarManager.SiteAyari.SiteAdi`), "Uretim Takip Sistemi" alt yazisi, `@RenderBody()` ile form, alt bilgi "Feza Muhendislik © yil". Tum CSS inline gomulu.
- `_ViewStart.cshtml`: Bu alandaki sayfalarin layout'unu `/Areas/Identity/Pages/Shared/_Layout.cshtml` olarak ayarlar.
- `_ViewImports.cshtml`: `MyUI.Areas.Identity.Pages.Account` namespace'ini ve ASP.NET MVC TagHelper'larini (`asp-for`, `asp-items` vb.) ekler.
**Cagirdigi katmanlar:** Manager/Service: `SiteAyarManager` (yalnizca `_Layout` icinde site adi). API: -
**Notlar:** `_Layout` yalnizca Identity (login/logout) sayfalarina ozeldir; uygulamanin geri kalani `MainLayout.razor` kullanir.

---

### Uygulama kabugu notu (`MyUI/App.razor`)
Shared modulunun anlasilmasi icin: `App.razor`, tum uygulamayi `CascadingAuthenticationState` ile sarar ve `Router`'i kurar. Bulunan route'lar varsayilan olarak `MainLayout` ile cizilir (`DefaultLayout="@typeof(MainLayout)"`); bulunamayan route icin yine `MainLayout` icinde "Boyle Bir Sayfa Bulunamadi" gosterilir. `CascadingAuthenticationState`, `MainLayout` icindeki `AuthorizeView`'in ve dolayisiyla `LoginRedirect` korumasinin calismasini saglar.
