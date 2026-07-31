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
