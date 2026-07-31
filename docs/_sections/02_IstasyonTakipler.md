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
