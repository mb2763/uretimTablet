using My.Core;
using My.Entities.Istasyonlar;

namespace My.Business.Istasyonlar;
public interface IIstasyonService {
    Task<IDataResult<List<Istasyon>>> GetIstasyonList(string sor = "");
    Task<IDataResult<Istasyon>> GetIstasyonByIstKodu(string istKodu);
    Task<IDataResult<List<IstasyonAciklama>>> GetIstasyonAciklamaList(string sor = "");
    IDataResult<List<string>> GetIstasyonKodList(string sor = "");
}
