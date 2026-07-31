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
