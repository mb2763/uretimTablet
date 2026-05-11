
using My.Core;
using My.Entities.Auth;

namespace My.Business.Personeller;
public interface IAccountService
    {

    Task<IMyResult> UserLoginAsyn(LoginDTo loginVm);
    }

