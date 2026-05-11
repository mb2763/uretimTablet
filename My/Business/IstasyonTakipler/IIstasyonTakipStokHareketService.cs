using My.Core;
using My.Entities.IstasyonTakipler;

namespace My.Business.IstasyonTakipler;
public interface IIstasyonTakipStokHareketService {
    Task<IDataResult<IstasyonTakipStokHareket>> GetIstasyonStokHareket(Guid id);
    Task<IDataResult<IstasyonTakipStokHareket>> GetIstasyonStokHareket(string where);
    Task<IDataResult<List<IstasyonTakipStokHareket>>> GetIstasyonStokHareketList(string sor = "");

    IMyResult SaveHareket(IstasyonTakipStokHareket mdl);
    IMyResult SaveHareket(List<IstasyonTakipStokHareket> mdls);
    IMyResult DeleteHareket(Guid id);


}
