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
