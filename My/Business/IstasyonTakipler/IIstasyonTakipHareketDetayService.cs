using My.Core;
using My.Entities.IstasyonTakipler;

namespace My.Business.IstasyonTakipler;
public interface IIstasyonTakipHareketDetayService {
    Task<IDataResult<IstasyonTakipHareketDetay>> GetIstasyonStokHareketDetay(Guid id);
    Task<IDataResult<IstasyonTakipHareketDetay>> GetIstasyonStokHareketDetay(string where);
    Task<IDataResult<List<IstasyonTakipHareketDetay>>> GetIstasyonStokHareketDetayList(string sor = "");

    IMyResult SaveHareket(IstasyonTakipHareketDetay mdl);
    IMyResult SaveHareket(List<IstasyonTakipHareketDetay> mdls);
    IMyResult SaveStokHareketDetayUretimGiris(IstasyonTakipHareketDetay mdl);
    IMyResult DeleteHareket(Guid id);

}
