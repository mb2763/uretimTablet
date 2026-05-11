
using My.Core;
using My.DataAccess.Data;
using My.Entities.Ayarlar;
using My.Entities.Mesajlarr;

namespace My.Business.Geneller;
public class GenelService : IGenelService {
    public MyDbContext ProDb { get; set; }
    public GenelService(MyDbContext mycontext) {
        ProDb = mycontext;

    }

    public async Task<IDataResult<List<Mesajlar>>> GetMesajList(string sor = "") {
        string sql = Mesajlar.GetSelectSqlCode(sor);
        var rs = await ProDb.QueryAllAsync<Mesajlar>(sql);
        return rs;// context ten gelen result ı geri gönder
    }
    public async Task<IDataResult<Mesajlar>> GetMesaj(string sor = "") {
        string sql = Mesajlar.GetSelectSqlCode(sor);
        var rs = await ProDb.QueryFirstAsync<Mesajlar>(sql);
        return rs;// context ten gelen result ı geri gönder
    }
    public async Task<IDataResult<Ayar>> GetAyar(string sor = "") {
        string sql = Ayar.GetSelectSqlCode(sor);
        var rs = await ProDb.QueryFirstAsync<Ayar>(sql);
        return rs;// context ten gelen result ı geri gönder
    }
    public async Task<IDataResult<List<Ayar>>> GetAyarList(string sor = "") {
        string sql = Ayar.GetSelectSqlCode(sor);
        var rs = await ProDb.QueryAllAsync<Ayar>(sql);
        return rs;// context ten gelen result ı geri gönder
    }

    public async Task<IDataResult<bool>> MalKabulKullan()
    {
        string wher = " where Modul='IstasyonUretim' and Grup='Istasyon' and Kodu='MalKabulKullan' "  ;
        string sql = Ayar.GetSelectSqlCode(wher);
        var rs = await ProDb.QueryFirstAsync<Ayar>(sql);
        if (!rs.Success)
        {
            return new ErrorDataResult<bool>(rs.Message);
        }
        if (rs.Data!=null && rs.Data.Deger=="1")
        {
            return new SuccessDataResult<bool>(true);
        } 
        return new SuccessDataResult<bool>(false);
    }
   public async Task<IDataResult<bool>> IstasyonKodAciklamaKullan()
    {
        string wher = " where Modul='IstasyonUretim' and Grup='Istasyon' and Kodu='HatadaKodYerineAciklamaKullan' "  ;
        string sql = Ayar.GetSelectSqlCode(wher);
        var rs = await ProDb.QueryFirstAsync<Ayar>(sql);
        if (!rs.Success)
        {
            return new ErrorDataResult<bool>(rs.Message);
        }
        if (rs.Data!=null && rs.Data.Deger=="1")
        {
            return new SuccessDataResult<bool>(true);
        } 
        return new SuccessDataResult<bool>(false);
    }
}
