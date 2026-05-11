using My.Business.Geneller;
using My.Business.Istasyonlar;
using My.Business.IstasyonTakipler;
using My.Core;
using My.DataAccess.Data;
using My.Entities.IstasyonTakipler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace My.Business.Managers;
public class IstasyonSevkManager {
    IGenelService _srvGnl;
    IIstasyonTakipHareketService _srvIstT;
    IIstasyonTakipHareketLogService _srvIstTLog;
    IIstasyonTakipHareketDetayService _srvIstStokHrDetay;
    IIstasyonService _srvIst;

    public IstasyonSevkManager(IGenelService srvGnl, IIstasyonTakipHareketService srvIstT, IIstasyonTakipHareketLogService srvIstTLog, IIstasyonService srvIst, IIstasyonTakipHareketDetayService srvIstStokHrDetay) {
        _srvGnl = srvGnl;
        _srvIstT = srvIstT;
        _srvIstTLog = srvIstTLog;
        _srvIst = srvIst;
        _srvIstStokHrDetay = srvIstStokHrDetay;
    }

    public async Task<IDataResult<List<string>>> GetIstasyonKoduList() {
        var rs = await _srvIst.GetIstasyonList(@"  Order By IstasyonKodu");
        if (!rs.Success) {
            return new ErrorDataResult<List<string>>(rs.Message);
        }
        List<string> list = new List<string>();
        list.Add("");
        foreach (var itm in rs.Data) {
            list.Add(itm.IstasyonKodu);
        }
        return new SuccessDataResult<List<string>>(list);
    }

    public async Task<IMyResult> IstasyonBekleyenSevkKaydet(Guid UrIId, string istkod, string aciklama, IstasyonTakipHareketLog log) {
        var rsist = await _srvIst.GetIstasyonByIstKodu(istkod);
        if (!rsist.Success) {
            return rsist;
        }
        if (rsist.Data == null) return new ErrorResult("Istasyon  bulunamadı.");
        var ist = rsist.Data;
        string sqlUpd = $" update UretimIstasyon set IstasyonKodu=@IstasyonKodu, IstasyonAdi=@IstasyonAdi where Id=@Id ;";
        string logSql = IstasyonTakipHareketLog.GetInsertSqlCode();
        List<ExecuteTransactionModel> lis = new List<ExecuteTransactionModel>();
        lis.Add(new ExecuteTransactionModel(sqlUpd, new { IstasyonKodu = ist.IstasyonKodu, IstasyonAdi = ist.IstasyonAdi, Id = UrIId }));
        lis.Add(new ExecuteTransactionModel(logSql, log));
        var rs = await _srvGnl.ProDb.ExecuteTransactionAync(lis);
        return rs;

    }




    public async Task<IMyResult> IstasyonSevkKaydet(Guid? id, string istkod, string aciklama, IstasyonTakipHareketLog log) {
        var rsist = await _srvIst.GetIstasyonByIstKodu(istkod);
        if (!rsist.Success) {
            return rsist;
        }
        if (rsist.Data == null) return new ErrorResult("Istasyon bulunamadı.");
        var ist = rsist.Data;

        var rsistHr = await _srvIstT.GetIstasyonHareket($" where HR.Id='{id}'");
        if (!rsistHr.Success) {
            return rsistHr;
        }
        if (rsistHr.Data == null) return new ErrorResult("Istasyon Hareket bulunamadı.");
        var hr = rsistHr.Data;
        hr.IstasyonKodu = ist.IstasyonKodu;
        hr.IstasyonAdi = ist.IstasyonAdi;
        hr.Durumu = "Durduruldu";

        string sqlIstTHr = IstasyonTakipHareket.GetInsertSqlCode();
        string sqlUIst = $" update UretimIstasyon set IstasyonKodu=@IstasyonKodu, IstasyonAdi=@IstasyonAdi where Id=@Id ;";
        string logSql = IstasyonTakipHareketLog.GetInsertSqlCode();
        List<ExecuteTransactionModel> lis = new List<ExecuteTransactionModel>();
        lis.Add(new ExecuteTransactionModel(sqlIstTHr, hr));
        lis.Add(new ExecuteTransactionModel(sqlUIst, new { IstasyonKodu = ist.IstasyonKodu, IstasyonAdi = ist.IstasyonAdi, Id = hr.UrIId }));
        lis.Add(new ExecuteTransactionModel(logSql, log));
        var rs = await _srvGnl.ProDb.ExecuteTransactionAync(lis);
        return rs;
    }
}
