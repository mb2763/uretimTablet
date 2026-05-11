using My.Core;
using My.Entities.Stoklar;

namespace My.Business.Stoklar;
public interface IStokService {
    Task<IDataResult<List<MikroStok>>> GetMikroStokList(string sor = "");
    Task<IDataResult<List<MikroStok>>> GetMikroStokByKodu(string stokKodu);
    Task<IDataResult<List<StokIstasyonModel>>> GetStokListIstasyon(string sor = "");
    Task<IDataResult<List<StokIstasyonModel>>> GetStokListIstasyonRecete(string sor = "");
     
}
