using My.Core;
using My.Entities.UretimTalepler; 
namespace My.Business.UretimTalepler;
public interface IUretimTalepService {

    Task<IDataResult<UretimTalep>> GetTalep(Guid id);
    Task<IDataResult<List<UretimTalep>>> GetTalepList(string sor = ""); 
    IMyResult SaveTalep(UretimTalep mdl,List<UretimTalepHareket> mdls);

    Task<IDataResult<List<UretimTalepHareket>>> GetTalepHareketLByTlpId(Guid urtTlpId);
    Task<IDataResult<List<UretimTalepHareket>>> GetTalepHareketList(string sor = "");
    public string GetEvrakNo(string kodu);
}
