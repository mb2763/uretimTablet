using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using My.Core;
using My.DataAccess.Data;
using My.Entities.Auth;
using My.Entities.Personeller;

namespace My.Business.Personeller;

public class AccountService : IAccountService
    {
    private readonly IPersonelService _personelService;
    private readonly MyDbContext _myDb;
    private readonly IHttpContextAccessor _accessor;
    private readonly IConfiguration _configuration;
    string masterKey = "";
    public AccountService(MyDbContext mycontext, IPersonelService personelService, IHttpContextAccessor accessor, IConfiguration configuration)
        {
        _myDb = mycontext;
        _accessor = accessor;
        _configuration = configuration;
        var conf = _configuration["MasterKey"];
        masterKey = conf;
        _personelService = personelService;
        }

    public async Task<IMyResult> UserLoginAsyn(LoginDTo ent)
        {
        string tuz = "mikroconnect";
        var rs = await _personelService.GetPersonel(ent.UserName);
        if (!rs.Success) return new ErrorDataResult<string>(rs.Message, rs.Code);

        Personel pers = rs.Data;
        if (pers == null)
            {
            return new ErrorResult("Kullanıcı Adı veya Şifre Hatalı", 400);
            }
        var pas = Personel.Sifrele64(ent.Password, tuz);
        if (pas != pers.Sifre)
            {
            return new ErrorResult("Kullanıcı Adı veya Şifre Hatalı", 400);
            }

        var rolu = "User";

        var claims = new List<Claim>();
        var role = RolTuru.Yok;
        if (pers.Admin)
            {
            role = RolTuru.Admin;
            }
        else if (pers.Yetkili )
            {
            role = RolTuru.Yonetici;
            }
        else
            {
            role = RolTuru.User;
            } 
        claims.Add(new Claim(ClaimTypes.Name, $"{pers.Kodu} "));
        claims.Add(new Claim(ClaimTypes.Surname, $"{pers.Adi + " " + pers.Soyadi} "));
        claims.Add(new Claim(ClaimTypes.Role, $"{role.ToString()} "));
        claims.Add(new Claim(ClaimTypes.UserData, $"{ent.Istasyon?.ToString()} "));

        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

        var authProperties = new Microsoft.AspNetCore.Authentication.AuthenticationProperties { };

        await _accessor.HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity), authProperties);

        return new SuccessResult(string.Empty);
        }

    #region Functions

    private string PasswordHash(string password)
        {
        byte[] salt = new byte[16];
        new RNGCryptoServiceProvider().GetBytes(salt);

        var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 1000);
        byte[] hash = pbkdf2.GetBytes(20);

        byte[] hashBytes = new byte[36];
        Array.Copy(salt, 0, hashBytes, 0, 16);
        Array.Copy(hash, 0, hashBytes, 16, 20);

        return Convert.ToBase64String(hashBytes);
        }
    private bool ValidatePasswordHash(string password, string dbPassword)
        {
        byte[] dbPasswordHashBytes = Convert.FromBase64String(dbPassword);

        byte[] salt = new byte[16];
        Array.Copy(dbPasswordHashBytes, 0, salt, 0, 16);

        var userPasswordBytes = new Rfc2898DeriveBytes(password, salt, 1000);
        byte[] userPasswordHash = userPasswordBytes.GetBytes(20);

        for (int i = 0; i < 20; i++)
            {
            if (dbPasswordHashBytes[i + 16] != userPasswordHash[i])
                {
                return false;
                }
            }
        return true;
        }
    #endregion

    }
