using My.Core;
using My.Entities.UretimKontroller;
namespace My.Business.UretimKontroller;
public interface IUretimKontrolService {
    Task<IDataResult<UretimKontrol>> GetUretimKontrol(Guid id);
    Task<IDataResult<List<UretimKontrol>>> GetUretimKontrolList(string sor = "");
    IMyResult SaveUretimKontrol(UretimKontrol mdl);
    string GetEvrakNo(string kodu);
    Task<IDataResult<int>> OlcumKontrolEdildimi(Guid? istHrId);
}
