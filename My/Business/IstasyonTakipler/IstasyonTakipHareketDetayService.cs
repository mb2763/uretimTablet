using Dapper;
using Microsoft.Data.SqlClient;
using My.Core;
using My.DataAccess.Data;
using My.Entities.IstasyonTakipler;
using My.Entities.UretimIstasyonlar;
using System.Data;

namespace My.Business.IstasyonTakipler;
public class IstasyonTakipHareketDetayService : IIstasyonTakipHareketDetayService {
    private readonly MyDbContext _db;

    public IstasyonTakipHareketDetayService(MyDbContext mycontext) {
        _db = mycontext;
    }
    public async Task<IDataResult<IstasyonTakipHareketDetay>> GetIstasyonStokHareketDetay(Guid id) {
        string sql = IstasyonTakipHareketDetay.GetSelectSqlCodeById(id);
        var rs = await _db.QueryFirstAsync<IstasyonTakipHareketDetay>(sql);
        return rs;
    }
    public async Task<IDataResult<IstasyonTakipHareketDetay>> GetIstasyonStokHareketDetay(string where) {
        string sql = IstasyonTakipHareketDetay.GetSelectSqlCode(where);
        var rs = await _db.QueryFirstAsync<IstasyonTakipHareketDetay>(sql);
        return rs;
    }

    public async Task<IDataResult<List<IstasyonTakipHareketDetay>>> GetIstasyonStokHareketDetayList(string sor = "") {
        string sql = IstasyonTakipHareketDetay.GetSelectSqlCode(sor);
        var rs = await _db.QueryAllAsync<IstasyonTakipHareketDetay>(sql);
        return rs;
    }
    public IMyResult SaveHareket(IstasyonTakipHareketDetay mdl) {
        if (mdl.Id == null || mdl.Id == Guid.Empty) {
            mdl.Id = MyGuid.NewGuid();
        }
        using (var con = new SqlConnection(_db.ProConnectionString)) {
            if (con.State != ConnectionState.Open) {
                con.Open();
            }
            using (var transaction = con.BeginTransaction()) {
                var sipSql = IstasyonTakipHareketDetay.GetInsertSqlCode();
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

    public IMyResult SaveStokHareketDetayUretimGiris(IstasyonTakipHareketDetay mdl) {
        if (mdl.Id == null || mdl.Id == Guid.Empty) {
            mdl.Id = MyGuid.NewGuid();
        }
        var con = new SqlConnection(_db.ProConnectionString);
        if (con.State != ConnectionState.Open) {
            con.Open();
        }
        var rsurtIst = _db.QueryFirst<UretimIstasyon>(UretimIstasyon.GetSelectSqlCodeById(mdl.UrIId));
        if (!rsurtIst.Success) return rsurtIst;
        IDbConnection _conn = new SqlConnection(_db.ProConnectionString);
        if (_conn.State != ConnectionState.Open) {
            _conn.Open();
        }
        IDbTransaction trs = _conn.BeginTransaction();
        try {
            var sipSql = IstasyonTakipHareketDetay.GetInsertSqlCode();
            _conn.Execute(sipSql, mdl, trs);
            var urtIst = rsurtIst.Data;
            UretimIstasyonHareket _mdl = new UretimIstasyonHareket();
            _mdl.Id = mdl.Id;
            _mdl.UretimMiktari = mdl.Miktar;
            _mdl.FireMiktari = mdl.FireMiktar;
            _mdl.IptalMiktari = mdl.IptalMiktar;
            _mdl.Tarih = mdl.Tarih;
            _mdl.PersonelKodu = mdl.Personel;
            _mdl.PersonelAdi = mdl.Personel;
            if (urtIst!=null) {
                _mdl.UrId = urtIst?.UrId;
                _mdl.UrOId = urtIst?.UrOId;
                _mdl.UrOHId = urtIst?.UrOHId;
                _mdl.UrOHDId = urtIst?.UrOHDId;
                _mdl.UrIId = urtIst?.Id;
                _mdl.RcAId = urtIst?.RcAId;
                _mdl.RcOId = urtIst?.RcOId;
                _mdl.SipId = urtIst?.SipId;
            } 
            _mdl.KayitEden = mdl.KayitEden;
            _mdl.KayitTarihi = mdl.KayitTarihi;
            _mdl.Degistiren = mdl.KayitEden;
            _mdl.DegistirmeTarihi = mdl.KayitTarihi;
            _conn.Execute(UretimIstasyonHareket.GetInsertSqlCode(), _mdl, trs);
            trs.Commit();

            var sql0 = IstasyonTakipHareket.GetMiktarFireUpdateSqlCode(mdl.IstHrId); ;
            _conn.Execute(sql0);

            var sql01 = IstasyonTakipHareket.GetIptalUpdateSqlCodeByUrIId(mdl.UrIId); ;
            _conn.Execute(sql01);

            if (urtIst != null) {
                var sql1 = "exec[Uretim_MiktarGuncelle] '" + urtIst.UrId + "';";
                _conn.Execute(sql1);
                var sql2 = "exec[Uretim_PlanlananGuncelle] '" + urtIst.UrId + "';";
                _conn.Execute(sql2);
            } 
            return new SuccessResult();
        }
        catch (SqlException e) {

            trs.Dispose();
            return new ErrorResult(e.Message);
        }
        catch (Exception e) {

            trs.Dispose();
            return new ErrorResult(e.Message);
        } 
        return new SuccessResult(); 

    }



    public IMyResult SaveHareket(List<IstasyonTakipHareketDetay> mdls) {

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
                var mdlSql = IstasyonTakipHareketDetay.GetInsertSqlCode();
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
                var sipSql = IstasyonTakipHareketDetay.GetDeleteSqlCodeById(id);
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
