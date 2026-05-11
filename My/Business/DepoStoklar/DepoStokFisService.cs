using My.Core;
using My.DataAccess.Data;
using My.Entities.DepoStoklar;

namespace My.Business.DepoStoklar;
public class DepoStokFisService : IDepoStokFisService
{
    private readonly MyDbContext _db;

    public DepoStokFisService(MyDbContext mycontext)
    {
        _db = mycontext;
    } 
   
    public async Task<IDataResult<DepoStokHareket>> GetDepoStokHareketFirst(string sor  )
    {
        string sql = DepoStokHareket.GetSelectSqlCode(sor);
        var rs = await _db.QueryFirstAsync<DepoStokHareket>(sql);
        return rs;
    }
    public async Task<IDataResult<List<DepoStokHareket>>> GetDepoStokHareketList(string sor = "")
    {
        string sql = DepoStokHareket.GetSelectSqlCode(sor);
        var rs = await _db.QueryAllAsync<DepoStokHareket>(sql);
        return rs;  
    }
    public async Task<IDataResult<List<DepoStokHareket>>> GetDepoStokHareketByFisId(Guid? fisId)
    {
        string sql = DepoStokHareket.GetSelectSqlCodeByFisId(fisId);
        var rs = await _db.QueryAllAsync<DepoStokHareket>(sql);
        return rs;  
    }
   
     
   

}
