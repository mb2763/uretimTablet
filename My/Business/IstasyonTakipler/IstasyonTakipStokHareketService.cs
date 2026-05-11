using Dapper;
using Microsoft.Data.SqlClient;
using My.Core;
using My.DataAccess.Data;
using My.Entities.IstasyonTakipler;
using System.Data;

namespace My.Business.IstasyonTakipler;
public class IstasyonTakipStokHareketService : IIstasyonTakipStokHareketService {
    private readonly MyDbContext _db;

    public IstasyonTakipStokHareketService(MyDbContext mycontext) {
        _db = mycontext;
    }
    public async Task<IDataResult<IstasyonTakipStokHareket>> GetIstasyonStokHareket(Guid id) {
        string sql = IstasyonTakipStokHareket.GetSelectSqlCodeById(id);
        var rs = await _db.QueryFirstAsync<IstasyonTakipStokHareket>(sql);
        return rs;
    }
    public async Task<IDataResult<IstasyonTakipStokHareket>> GetIstasyonStokHareket(string where) {
        string sql = IstasyonTakipStokHareket.GetSelectSqlCode(where);
        var rs = await _db.QueryFirstAsync<IstasyonTakipStokHareket>(sql);
        return rs;
    }

    public async Task<IDataResult<List<IstasyonTakipStokHareket>>> GetIstasyonStokHareketList(string sor = "") {
        string sql = IstasyonTakipStokHareket.GetSelectSqlCode(sor);
        var rs = await _db.QueryAllAsync<IstasyonTakipStokHareket>(sql);
        return rs;
    }
    public IMyResult SaveHareket(IstasyonTakipStokHareket mdl) {
        if (mdl.Id == null || mdl.Id == Guid.Empty) {
            mdl.Id = MyGuid.NewGuid();
        }
        using (var con = new SqlConnection(_db.ProConnectionString)) {
            if (con.State != ConnectionState.Open) {
                con.Open();
            }
            using (var transaction = con.BeginTransaction()) {
                var sipSql = IstasyonTakipStokHareket.GetInsertSqlCode();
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
    public IMyResult SaveHareket(List<IstasyonTakipStokHareket> mdls) { 
        foreach (var itm in mdls) {
            if (itm.Id == null || itm.Id == Guid.Empty) {
                itm.Id = MyGuid.NewGuid();
            }
            if (itm.KayitTarihi == null) {
                itm.KayitTarihi = DateTime.Now;
            }
        } 
        using (var con = new SqlConnection(_db.ProConnectionString)) {
            if (con.State != ConnectionState.Open) {
                con.Open();
            }
            using (var transaction = con.BeginTransaction()) {
                var mdlSql = IstasyonTakipStokHareket.GetInsertSqlCode();
                con.Execute(mdlSql, mdls, transaction);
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
    public IMyResult DeleteHareket(Guid id) {

        using (var con = new SqlConnection(_db.ProConnectionString)) {
            if (con.State != ConnectionState.Open) {
                con.Open();
            }
            using (var transaction = con.BeginTransaction()) {
                var sipSql = IstasyonTakipStokHareket.GetDeleteSqlCodeById(id);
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
