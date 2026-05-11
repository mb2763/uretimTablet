using My.Core;
using My.DataAccess.Data;
using My.Entities.DepoStoklar;

namespace My.Business.UretimStokFisler;
public class UretimStokFisService : IUretimStokFisService {
    private readonly MyDbContext _db;

    public UretimStokFisService(MyDbContext mycontext) {
        _db = mycontext;
    }
    public async Task<IDataResult<UretimStokFisModel>> GetFis(Guid id) {
        string sql = UretimStokFisModel.GetSelectSqlCode($" where UF.Id='{id}' ");
        var rs = await _db.QueryFirstAsync<UretimStokFisModel>(sql);
        return rs;
    }
    public async Task<IDataResult<UretimStokFisModel>> GetFisFirst(string sor) {
        string sql = UretimStokFisModel.GetSelectSqlCode(sor);
        var rs = await _db.QueryFirstAsync<UretimStokFisModel>(sql);
        return rs;
    }
    public async Task<IDataResult<List<UretimStokFisModel>>> GetFisList(string sor = "") {
        string sql = UretimStokFisModel.GetSelectSqlCode(sor);
        var rs = await _db.QueryAllAsync<UretimStokFisModel>(sql);
        return rs;
    }

    public async Task<IDataResult<UretimStokFisHareket>> GetStokHareketFirst(string sor) {
        string sql = UretimStokFisHareket.GetSelectSqlCode(sor);
        var rs = await _db.QueryFirstAsync<UretimStokFisHareket>(sql);
        return rs;
    }
    public async Task<IDataResult<List<UretimStokFisHareket>>> GetStokHareketList(string sor = "") {
        string sql = UretimStokFisHareket.GetSelectSqlCode(sor);
        var rs = await _db.QueryAllAsync<UretimStokFisHareket>(sql);
        return rs;
    }
    public async Task<IDataResult<List<UretimStokFisHareket>>> GetStokHareketByFisId(Guid? fisId) {
        string sql = UretimStokFisHareket.GetSelectSqlCodeByFisId(fisId);
        var rs = await _db.QueryAllAsync<UretimStokFisHareket>(sql);
        return rs;
    }

    public async Task<IDataResult<int>> FisOnaySave(Guid? fisId, string durumu, string usercode, bool aparatzorunlu, string aparat, Guid? UrOId) {

        if (aparatzorunlu) {
            string sql1 = $"Update UretimOperasyon set KullanilanAparat ='{aparat}' where Id='{UrOId}'";
            var rs1 = await _db.ExecuteAync(sql1);
            if (!rs1.Success) {
                return new ErrorDataResult<int>();
            }
        }

        string sql = UretimStokFis.GetOnayUpdSqlCode(fisId, durumu, usercode);
        var rs = await _db.ExecuteAync(sql);
        return rs;
    }


}
