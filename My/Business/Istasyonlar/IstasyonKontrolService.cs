using Dapper;
using Microsoft.Data.SqlClient;
using My.Core;
using My.DataAccess.Data;
using My.Entities.Istasyonlar;
using System.Data;

namespace My.Business.Istasyonlar;
public class IstasyonKontrolService : IIstasyonKontrolService {
    private readonly MyDbContext _db;

    public IstasyonKontrolService(MyDbContext mycontext) {
        _db = mycontext;
    }
    public async Task<IDataResult<IstasyonKontrol>> GetIstasyonKontrol(Guid id) {
        string sql = IstasyonKontrol.GetSelectSqlCodeById(id);
        var rs = await _db.QueryFirstAsync<IstasyonKontrol>(sql);
        return rs;
    }
    public async Task<IDataResult<IstasyonKontrol>> GetIstasyonKontrol(string where) {
        string sql = IstasyonKontrol.GetSelectSqlCode(where);
        var rs = await _db.QueryFirstAsync<IstasyonKontrol>(sql);
        return rs;
    }

    public async Task<IDataResult<List<IstasyonKontrol>>> GetIstasyonKontrolList(string sor = "") {
        string sql = IstasyonKontrol.GetSelectSqlCode(sor);
        var rs = await _db.QueryAllAsync<IstasyonKontrol>(sql);
        return rs;
    }
    public IMyResult SaveKontrol(IstasyonKontrol mdl) {
        if (mdl.Id == null || mdl.Id == Guid.Empty) {
            mdl.Id = MyGuid.NewGuid();
        }
        using (var con = new SqlConnection(_db.ProConnectionString)) {
            if (con.State != ConnectionState.Open) {
                con.Open();
            }
            using (var transaction = con.BeginTransaction()) {
                var sipSql = IstasyonKontrol.GetInsertSqlCode();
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

    public IMyResult DeleteKontrol(Guid id) {

        using (var con = new SqlConnection(_db.ProConnectionString)) {
            if (con.State != ConnectionState.Open) {
                con.Open();
            }
            using (var transaction = con.BeginTransaction()) {
                var sipSql = IstasyonKontrol.GetDeleteSqlCodeById(id);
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
