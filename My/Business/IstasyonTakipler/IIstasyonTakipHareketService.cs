using My.Core;
using My.Entities.IstasyonTakipler;

namespace My.Business.IstasyonTakipler;
public interface IIstasyonTakipHareketService {
    Task<IDataResult<IstasyonTakipHareket>> GetIstasyonHareket(Guid id);
    Task<IDataResult<IstasyonTakipHareket>> GetIstasyonHareket(string where);
    Task<IDataResult<List<IstasyonTakipHareket>>> GetIstasyonHareketList(string sor = ""); 
    IMyResult SaveHareket(IstasyonTakipHareket mdl);
    IMyResult SaveHareket(IstasyonTakipHareket mdl , IstasyonTakipHareketLog log);
    IMyResult DeleteHareket(Guid id,  Guid UrIId);
}
