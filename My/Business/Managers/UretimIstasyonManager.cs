using My.Business.Geneller;
using My.Core;
using My.Entities.UretimIstasyonlar;

namespace My.Business.Managers;
public class UretimIstasyonManager {
    IGenelService _srvGnl;
    public UretimIstasyonManager(IGenelService srvGnl) {
        _srvGnl = srvGnl;
    }
    public IDataResult<UretimIstasyon> GetUretimIstasyon(Guid id) {
        var sql = UretimIstasyon.GetSelectSqlCodeById(id);
        var rsI = _srvGnl.ProDb.QueryFirst<UretimIstasyon>(sql);
        if (!rsI.Success) return new ErrorDataResult<UretimIstasyon>(rsI.Message);
        return new SuccessDataResult<UretimIstasyon>(rsI.Data );
    }
    public IDataResult<UretimIstasyonHareket> GetUretimIstasyonHareket(Guid id) {
        var sql = UretimIstasyonHareket.GetSelectSqlCodeById(id);
        var rsIH = _srvGnl.ProDb.QueryFirst<UretimIstasyonHareket>(sql);
        if (!rsIH.Success) return new ErrorDataResult<UretimIstasyonHareket>(rsIH.Message); 
        return new SuccessDataResult<UretimIstasyonHareket>(rsIH.Data );
    } 

    public IMyResult UretimIstasyonHareketKaydet(UretimIstasyonHareket mdl) {

        var sqlIns = UretimIstasyonHareket.GetInsertSqlCode();
        var rs = _srvGnl.ProDb.Execute(sqlIns, mdl);
        if (rs.Success) {
            var sql1 = "exec[Uretim_MiktarGuncelle] '" + mdl.UrId + "';";
            var rsGun1 = _srvGnl.ProDb.Execute(sql1, null);
            if (!rsGun1.Success) {
                return new ErrorResult(rsGun1.Message);
            }
            var sql2 = "exec[Uretim_PlanlananGuncelle] '" + mdl.UrId + "';";
            var rsGun2 = _srvGnl.ProDb.Execute(sql2, null);
            if (!rsGun2.Success) {

                return new ErrorResult(rsGun2.Message);
            }
            return new SuccessResult();
        }
        else {
            return new ErrorResult(rs.Message);
        } 
    }

    public IMyResult UretimIstasyonHareketSil(UretimIstasyonHareket mdl) {
        var sqlDel = UretimIstasyonHareket.GetDeleteSqlCodeById(mdl.Id);
        var rs = _srvGnl.ProDb.Execute(sqlDel, mdl);
        if (rs.Success) {
            var sql = "exec[Uretim_MiktarGuncelle] '" + mdl.UrId + "';";
            var rsGun1 = _srvGnl.ProDb.Execute(sql, null);
            if (!rsGun1.Success) {

                return new ErrorResult(rsGun1.Message);
            }
            var sql2 = "exec[Uretim_PlanlananGuncelle] '" + mdl.UrId + "';";
            var rsGun2 = _srvGnl.ProDb.Execute(sql2, null);
            if (!rsGun2.Success) {

                return new ErrorResult(rsGun2.Message);
            }
            return new SuccessResult();
        }
        else {
            return new ErrorResult(rs.Message);
        } 
    }
}
