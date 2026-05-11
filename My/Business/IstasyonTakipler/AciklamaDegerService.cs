using My.Core;
using My.DataAccess.Data;
using My.Entities.IstasyonTakipler;

namespace My.Business.IstasyonTakipler;
public class AciklamaDegerService : IAciklamaDegerService {
    private readonly MyDbContext _db;

    public AciklamaDegerService(MyDbContext mycontext) {
        _db = mycontext;
    }
    public async Task<IDataResult<AciklamaDeger>> GetAciklamaDeger(Guid id) {
        string sql = AciklamaDeger.GetSelectSqlCodeById(id);
        var rs = await _db.QueryFirstAsync<AciklamaDeger>(sql);
        return rs;
    }

    public async Task<IDataResult<List<AciklamaDeger>>> GetAciklamaDegerList(string sor = "") {
        string sql = AciklamaDeger.GetSelectSqlCode(sor);
        var rs = await _db.QueryAllAsync<AciklamaDeger>(sql);
        return rs;
    }
     public async Task<IDataResult<List<AciklamaDeger>>> GetAciklamaDegerListUrIId(Guid urIId) {
        string sql = AciklamaDeger.GetSelectSqlCodeUrIId(urIId);
        var rs = await _db.QueryAllAsync<AciklamaDeger>(sql);
        return rs;
    }
    public async Task<IDataResult<List<AciklamaDeger>>> GetAciklamaDegerListEntId(Guid entId) {
        string sql = AciklamaDeger.GetSelectSqlCodeEntId(entId);
        var rs = await _db.QueryAllAsync<AciklamaDeger>(sql);
        return rs;
    }
}
