using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using My.Business.Istasyonlar;
using My.Business.Personeller;
using My.Entities.Auth;
using QRCoder;

namespace MyUI.Areas.Identity.Pages.Account;

public class LoginModel : PageModel {

    private readonly IHttpContextAccessor _accessor;
    private readonly IAccountService _accountLogic;
    private readonly IIstasyonService _istasyonService;
    public LoginModel(IHttpContextAccessor accessor, IAccountService accountLogic, IIstasyonService istasyonService) {
        _accessor = accessor;
        _accountLogic = accountLogic;
        _istasyonService = istasyonService;
        GetIstasyonlar();
    }

    [BindProperty]
    public LoginDTo LoginVm { get; set; }
    [BindProperty]
    public List<SelectListItem> Istasyonlar { get; set; }

    public void GetIstasyonlar() {

        var rs = _istasyonService.GetIstasyonKodList();
        if (!rs.Success) {
            throw new Exception(rs.Message);
        }
        Istasyonlar = new List<SelectListItem>();
        foreach (var itm in rs.Data) {
            Istasyonlar.Add(new SelectListItem { Value = itm, Text = itm });
        }
    }

    public string ErrorMessage;
    public async Task<IActionResult> OnGetAsync() {
        bool isauth = _accessor.HttpContext.User.Identity.IsAuthenticated;
        if (isauth) {
            return Redirect("/");
        }
        return Page();
    }

    public async Task<IActionResult> OnPostAsync() {
        //ErrorMessage = await _accountLogic.UserLoginAsyn(LoginVm);
        //  if (!string.IsNullOrEmpty(ErrorMessage))  return Page(); 
        if (!string.IsNullOrEmpty(LoginVm.QrCode)) {
           
        }
        var rs = await _accountLogic.UserLoginAsyn(LoginVm);
        if (!rs.Success) {
            ErrorMessage = rs.Message;
            GetIstasyonlar();
            return Page();
        }
        return Redirect("/");
    }

}
