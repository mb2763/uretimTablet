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
