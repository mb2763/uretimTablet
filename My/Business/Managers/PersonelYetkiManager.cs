using Microsoft.AspNetCore.Http;
using My.Business.Personeller;
using My.Core;
using My.Entities.Modeller;
using System.Security.Claims;

namespace My.Business.Managers;
public class PersonelYetkiManager {
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IPersonelService _personelService;
    public PersonelYetkiManager(IHttpContextAccessor httpContextAccessor, IPersonelService personelService) {
        _httpContextAccessor = httpContextAccessor;
        _personelService = personelService;
        GetRol();
        if (!string.IsNullOrEmpty(KullaniciAdi)) {
            if (Personel == null || string.IsNullOrEmpty(Personel.Kodu)) {
                Task.Run(async () => {
                    var rs = await AyarlarYenile();
                    if (!rs.Success) {
                        throw new Exception(rs.Message);
                    }
                }).Wait();
            }
        }
        else {
            Personel = new PersonelAyarModel();
        }
    }

    public string? KullaniciAdi { get; set; } = "";
    public string? AdSoyad { get; set; } = "";
    public string Istasyon { get; set; } = "";
    public RolTuru Rolu { get; set; } = RolTuru.User;
    public bool Admin { get; set; } = false;
    public bool Yonetici { get; set; } = false;

    public PersonelAyarModel Personel { get; set; }
    public void GetRol() {
        var usr = _httpContextAccessor.HttpContext;
        if (usr != null) {
            var _usrname = usr?.User?.Identity?.Name?.ToString().Trim();
            if (_usrname != null) KullaniciAdi = _usrname;
            var _role = _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.Role)?.Value;
            if (_role != null) Rolu = Enum.Parse<RolTuru>(_role);
            var _adSoyad = _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.Surname)?.Value;
            if (_adSoyad != null) AdSoyad = _adSoyad;

            var _istasyon = _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.UserData)?.Value;
            if (_istasyon != null) Istasyon = _istasyon;

            if (Rolu == RolTuru.yok) { // küçük harf hatası
                Rolu = RolTuru.Yok;
            }
            else if (Rolu == RolTuru.user) {
                Rolu = RolTuru.User;
            }
            else if (Rolu == RolTuru.yonetici) {
                Rolu = RolTuru.Yonetici;
            }
            else if (Rolu == RolTuru.admin) {
                Rolu = RolTuru.Admin;
            }


            if (Rolu == RolTuru.Admin) {
                Admin = true;
                Yonetici = true;
            }
            else if (Rolu == RolTuru.Yonetici) {
                Yonetici = true;
            }

        }
        else {
            Personel = new PersonelAyarModel();

        }
    }
    public ClaimsPrincipal GetClaims() {
        var x = _httpContextAccessor.HttpContext;
        return x.User;
    }
    public async Task<IMyResult> AyarlarYenile() {
        GetRol();
        var rsPer = await GetPersonelMy();
        if (!rsPer.Success) {
            return new ErrorResult(rsPer.Message);
        }

        Personel.AyarlarYenile();
        return new SuccessResult();
    }
    private async Task<IMyResult> GetPersonelMy() {

        if (Personel == null) {
            Personel = new PersonelAyarModel();
        }
        var rs = await _personelService.GetPersonel(KullaniciAdi);
        if (rs.Success && rs.Data != null) {
            Personel.SetPersonel(rs.Data);
            return new SuccessResult();
        }
        return new ErrorResult(rs.Message);
    }

    public async Task<IDataResult<PersonelAyarModel>> GetPersonelYetkiModel(string perKodu) {
        var Person = new PersonelAyarModel();
        var rsPer = await _personelService.GetPersonel(perKodu);
        if (!rsPer.Success) {
            return new ErrorDataResult<PersonelAyarModel>(rsPer.Message);
        }
        if (rsPer.Data == null) {
            return new ErrorDataResult<PersonelAyarModel>("Personel Bulunamadı");
        }
        Person.SetPersonel(rsPer.Data);

        Person.AyarlarYenile();
        return new SuccessDataResult<PersonelAyarModel>(Person);
    }
}
