using My.Core;
using My.DataAccess.Data;
using My.Entities.Ayarlar;
using My.Entities.Istasyonlar;
using My.Entities.Mesajlarr;

namespace My.Business.Geneller;
public interface IGenelService {
    MyDbContext ProDb { get; set; }
    Task<IDataResult<List<Mesajlar>>> GetMesajList(string sor = "");
    Task<IDataResult<Mesajlar>> GetMesaj(string sor = "");
    Task<IDataResult<Ayar>> GetAyar(string sor = "");
    Task<IDataResult<List<Ayar>>> GetAyarList(string sor = "");
    Task<IDataResult<bool>> MalKabulKullan();
    Task<IDataResult<bool>> IstasyonKodAciklamaKullan();
}
