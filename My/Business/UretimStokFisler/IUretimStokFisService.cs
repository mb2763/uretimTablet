using My.Core;
using My.Entities.DepoStoklar;
 

namespace My.Business.UretimStokFisler;
public interface IUretimStokFisService {
    Task<IDataResult<UretimStokFisModel>> GetFis(Guid id);
    Task<IDataResult<UretimStokFisModel>> GetFisFirst(string sor);
    Task<IDataResult<List<UretimStokFisModel>>> GetFisList(string sor = "");
    Task<IDataResult<List<UretimStokFisHareket>>> GetStokHareketList(string sor = "");
    Task<IDataResult<UretimStokFisHareket>> GetStokHareketFirst(string sor);
    Task<IDataResult<List<UretimStokFisHareket>>> GetStokHareketByFisId(Guid? fisId);
    Task<IDataResult<int>> FisOnaySave(Guid? fisId, string durumu, string usercode, bool aparatzorunlu, string aparat, Guid? UrOId);
}
