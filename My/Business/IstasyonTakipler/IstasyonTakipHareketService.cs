using Dapper;
using Microsoft.Data.SqlClient;
using My.Core;
using My.DataAccess.Data;
using My.Entities.IstasyonTakipler;
using My.Entities.UretimIstasyonlar;
using System.Data;
using System.Security.Cryptography;

namespace My.Business.IstasyonTakipler;
public class IstasyonTakipHareketService : IIstasyonTakipHareketService {
    private readonly MyDbContext _db;

    public IstasyonTakipHareketService(MyDbContext mycontext) {
        _db = mycontext;
    }
    public async Task<IDataResult<IstasyonTakipHareket>> GetIstasyonHareket(Guid id) {
        string sql = IstasyonTakipHareket.GetSelectSqlCodeById(id);
        var rs = await _db.QueryFirstAsync<IstasyonTakipHareket>(sql);
        return rs;
    }
    public async Task<IDataResult<IstasyonTakipHareket>> GetIstasyonHareket(string where) {
        string sql = IstasyonTakipHareket.GetSelectSqlCode(where);
        var rs = await _db.QueryFirstAsync<IstasyonTakipHareket>(sql);
        return rs;
    }

    public async Task<IDataResult<List<IstasyonTakipHareket>>> GetIstasyonHareketList(string sor = "") {
        string sql = IstasyonTakipHareket.GetSelectSqlCode(sor);
        var rs = await _db.QueryAllAsync<IstasyonTakipHareket>(sql);
        return rs;
    }
    public IMyResult SaveHareket(IstasyonTakipHareket mdl) {
        if (mdl.Id == null || mdl.Id == Guid.Empty) {
            mdl.Id = MyGuid.NewGuid();
        }
        using (var con = new SqlConnection(_db.ProConnectionString)) {
            if (con.State != ConnectionState.Open) {
                con.Open();
            }
            using (var transaction = con.BeginTransaction()) {
                var sipSql = IstasyonTakipHareket.GetInsertSqlCode();
                con.Execute(sipSql, mdl, transaction);
                var updUISTSql = UretimIstasyon.GetUpdateIstDurumuSql(mdl.UrIId, mdl.Durumu);
                con.Execute(updUISTSql, null, transaction);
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
    public IMyResult SaveHareket(IstasyonTakipHareket mdl, IstasyonTakipHareketLog log) {
        if (mdl.Id == null || mdl.Id == Guid.Empty) {
            mdl.Id = MyGuid.NewGuid();
        }
        if (mdl.KayitTarihi == null) {
            mdl.KayitTarihi = DateTime.Now;
        }
        if (log.Id == null || log.Id == Guid.Empty) {
            log.Id = MyGuid.NewGuid();
        }
        log.UrId = mdl.UrId;
        log.UrIId = mdl.UrIId;
        log.IstHrId = mdl.Id;

        using (var con = new SqlConnection(_db.ProConnectionString)) {
            if (con.State != ConnectionState.Open) {
                con.Open();
            }
            using (var transaction = con.BeginTransaction()) {
                var mdlSql = IstasyonTakipHareket.GetInsertSqlCode();
                con.Execute(mdlSql, mdl, transaction);
                var logSql = IstasyonTakipHareketLog.GetInsertSqlCode();
                con.Execute(logSql, log, transaction);

                var updUISTSql = UretimIstasyon.GetUpdateIstDurumuSql(mdl.UrIId,mdl.Durumu);
                con.Execute(updUISTSql, null, transaction); 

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
    public IMyResult DeleteHareket(Guid id, Guid UrIId) {

        using (var con = new SqlConnection(_db.ProConnectionString)) {
            if (con.State != ConnectionState.Open) {
                con.Open();
            }
            using (var transaction = con.BeginTransaction()) {
                var sipSql = IstasyonTakipHareket.GetDeleteSqlCodeById(id);
                con.Execute(sipSql, null, transaction);
                var updUISTSql = UretimIstasyon.GetUpdateIstDurumuSql(UrIId,  "");
                con.Execute(updUISTSql, null, transaction);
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
