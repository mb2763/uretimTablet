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
