using Dapper;
using Microsoft.Data.SqlClient;
using My.Core;
using My.DataAccess.Data;
using My.Entities.IstasyonTakipler; 
using System.Data; 
namespace My.Business.IstasyonTakipler;
public class IstasyonTakipHareketLogService : IIstasyonTakipHareketLogService {
    private readonly MyDbContext _db; 
    public IstasyonTakipHareketLogService(MyDbContext mycontext) {
        _db = mycontext;
    }
    public async Task<IDataResult<IstasyonTakipHareketLog>> GetIstasyonHareketLog(Guid id) {
        string sql = IstasyonTakipHareketLog.GetSelectSqlCodeById(id);
        var rs = await _db.QueryFirstAsync<IstasyonTakipHareketLog>(sql);
        return rs; 
    }
    public async Task<IDataResult<IstasyonTakipHareketLog>> GetIstasyonHareketLog(string where) {
        string sql = IstasyonTakipHareketLog.GetSelectSqlCode(where);
        var rs = await _db.QueryFirstAsync<IstasyonTakipHareketLog>(sql);
        return rs; 
    } 
    public async Task<IDataResult<List<IstasyonTakipHareketLog>>> GetIstasyonHareketLogList(string sor = "") {
        string sql = IstasyonTakipHareketLog.GetSelectSqlCode(sor);
        var rs = await _db.QueryAllAsync<IstasyonTakipHareketLog>(sql);
        return rs; 
    } 
    public IMyResult SaveLog(IstasyonTakipHareketLog mdl ) {
        if (mdl.Id == null || mdl.Id == Guid.Empty) {
            mdl.Id = MyGuid.NewGuid();
        }
       
        using (var con = new SqlConnection(_db.ProConnectionString)) {
            if (con.State != ConnectionState.Open) {
                con.Open();
            }
            using (var transaction = con.BeginTransaction()) { 
                var sipSql = IstasyonTakipHareketLog.GetInsertSqlCode();
                con.Execute(sipSql, mdl, transaction); 
                try {
                    transaction.Commit();
                    return new SuccessResult();
                }
                catch (Exception ex) {
                    transaction.Rollback();
                    return new ErrorResult(ex.Message);
                }

            }
        }
    }
    public IMyResult DeleteLog(Guid id) {
       
        using (var con = new SqlConnection(_db.ProConnectionString)) {
            if (con.State != ConnectionState.Open) {
                con.Open();
            }
            using (var transaction = con.BeginTransaction()) { 
                var sipSql = IstasyonTakipHareketLog.GetDeleteSqlCodeById(id);
                con.Execute(sipSql, null, transaction);
                 
                try {
                    transaction.Commit();
                    return new SuccessResult();
                }
                catch (Exception ex) {
                    transaction.Rollback();
                    return new ErrorResult(ex.Message);
                }

            }
        }
    }
}
