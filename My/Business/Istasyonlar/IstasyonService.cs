using My.Core;
using My.DataAccess.Data;
using My.Entities.Istasyonlar;

namespace My.Business.Istasyonlar;
public class IstasyonService : IIstasyonService {
    private readonly MyDbContext _db;

    public IstasyonService(MyDbContext mycontext) {
        _db = mycontext;
    }
    public async Task<IDataResult<List<Istasyon>>> GetIstasyonList(string sor = "") {
        string sql = Istasyon.GetSelectSqlCode(sor);
        var rs = await _db.QueryAllAsync<Istasyon>(sql);
        return rs;// context ten gelen result ı geri gönder
    }
   public async Task<IDataResult<Istasyon>> GetIstasyonByIstKodu(string istKodu) {
        string sql = Istasyon.GetSelectSqlCode($" where IstasyonKodu='{istKodu}'");
        var rs = await _db.QueryFirstAsync<Istasyon>(sql);
        return rs;// context ten gelen result ı geri gönder
    }
    public    IDataResult<List<string>> GetIstasyonKodList(string sor = "") {
        string sql = Istasyon.GetSelectIstKoduSqlCode(sor);
        var rs =   _db.QueryAllAsync<string>(sql).Result;
        return rs; 
    }
    public async Task<IDataResult<List<IstasyonAciklama>>> GetIstasyonAciklamaList(string sor = "") {
        string sql = IstasyonAciklama.GetSelectSqlCode(sor);
        var rs = await _db.QueryAllAsync<IstasyonAciklama>(sql);
        return rs;// context ten gelen result ı geri gönder
    }





}
