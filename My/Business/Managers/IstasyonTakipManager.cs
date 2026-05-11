using My.Business.Geneller;
using My.Business.Istasyonlar;
using My.Business.IstasyonTakipler;
using My.Core;
using My.Entities.Istasyonlar;
using My.Entities.IstasyonTakipler;

namespace My.Business.Managers;
public class IstasyonTakipManager {
    IGenelService _srvGnl;
    IIstasyonTakipHareketService _srvIstT;
    IIstasyonTakipHareketLogService _srvIstTLog;
    IIstasyonTakipHareketDetayService _srvIstStokHrDetay;
    IIstasyonService _srvIst;
    public IstasyonTakipManager(IGenelService srvGnl, IIstasyonTakipHareketService srvIstT, IIstasyonTakipHareketLogService srvIstTLog, IIstasyonService srvIst, IIstasyonTakipHareketDetayService srvIstStokHrDetay) {
        _srvGnl = srvGnl;
        _srvIstT = srvIstT;
        _srvIstTLog = srvIstTLog;
        _srvIst = srvIst;
        _srvIstStokHrDetay = srvIstStokHrDetay;
    }
    public async Task<IDataResult<List<IstasyonTakipHareket>>> GetIstasyonHareketList(string where = "") {
        var dt = await _srvIstT.GetIstasyonHareketList(where);
        return dt;
    }
    public async Task<IDataResult<IstasyonTakipHareket>> GetIstasyonHareket(Guid id) {
        var dt = await _srvIstT.GetIstasyonHareket(id);
        return dt;
    }
    public async Task<IDataResult<IstasyonTakipHareket>> GetIstasyonHareket(string where) {
        var dt = await _srvIstT.GetIstasyonHareket(where);
        return dt;
    }
    public IMyResult SaveHareket(IstasyonTakipHareket mdl, IstasyonTakipHareketLog log ) {
        var dt = _srvIstT.SaveHareket(mdl, log); 
        return dt;
    }
    public IMyResult SaveHareketLog(IstasyonTakipHareketLog log) {
        var dt = _srvIstTLog.SaveLog(log);
        return dt;
    }

    public IMyResult  MalKabulKontrol(Guid urId  ,string Durumu= "KontrolEdildi")
    {
        var sql = $@"  SELECT  count(*) From UretimStokFis where UrId ='{urId}' and Durumu='{Durumu}' ; ";
        var dt = _srvGnl.ProDb.QueryFirst<int>(sql, null);
        if (!dt.Success) {
            return new ErrorResult(dt.Message);
        }
        if (dt.Data <= 0)
        {
            return  new ErrorResult("Mal Kabulu Yapılmamış lütfen Mal kabulunu yapınız.");
        }
        return   new  SuccessResult();
    }


    /*   */

    public async Task<IDataResult<List<IstasyonTakipStokHareket>>> GetStokHareketList(string where) {
        var sql = IstasyonTakipStokHareket.GetSelectSqlCode(where);
        var rs = _srvGnl.ProDb.QueryAll<IstasyonTakipStokHareket>(sql, null);
        if (!rs.Success) {
            return new ErrorDataResult<List<IstasyonTakipStokHareket>>(rs.Message);
        }
        return rs;
    }
    public async Task<IDataResult<IstasyonTakipStokHareket>> GetStokHareketById(Guid id) {
        var sql = IstasyonTakipStokHareket.GetSelectSqlCodeById(id); ;

        var rs = _srvGnl.ProDb.QueryFirst<IstasyonTakipStokHareket>(sql, null);
        if (!rs.Success) {
            return new ErrorDataResult<IstasyonTakipStokHareket>(rs.Message);
        }
        return rs;
    }
    public async Task<IDataResult<List<IstasyonTakipStokHareket>>> GetStokHareketByUrIId(Guid urIId, bool malKabulKullan) {
        var sql = IstasyonTakipStokHareket.GetStokHareketByUrIId(urIId);
        if (malKabulKullan)
        {
            sql= IstasyonTakipStokHareket.GetStokHareketByUrIIdMalKabul(urIId); 
        } 
        var rs = _srvGnl.ProDb.QueryAll<IstasyonTakipStokHareket>(sql, null);
        if (!rs.Success) {
            return new ErrorDataResult<List<IstasyonTakipStokHareket>>(rs.Message);
        }
        return rs;
    }
    public async Task<IDataResult<List<IstasyonTakipStokHareket>>> GetStokHareketYoksaOlustur(List<PlanlananStokModel> lis, Guid urIId, string userCode, bool malKabulKullan) {
        var sqlUp = IstasyonTakipStokHareket.GetInsertSqlCodeByPlanlanan();
        List<IstasyonTakipStokHareket> upLis = new List<IstasyonTakipStokHareket>(); 
        foreach (var itm in lis) {
            upLis.Add(IstasyonTakipStokHareket.Convert(itm, userCode));
        }
        var rsUp = _srvGnl.ProDb.Execute(sqlUp, upLis);
        if (!rsUp.Success) {
            return new ErrorDataResult<List<IstasyonTakipStokHareket>>(rsUp.Message);
        } 
        return await GetStokHareketByUrIId(urIId, malKabulKullan);
    }
    public async Task<IMyResult> SetKullanilanStokDegistir(IstasyonTakipStokHareket mdl) {
        var sqlUp = IstasyonTakipStokHareket.GetUpdateStokAdiDegisSqlCode();

        // var sqlSel = IstasyonTakipStokHareketStokDegistirModel.GetSelectSqlCode( mdl.UrIId,mdl.UrSTId);
        // var rsSel = _srvGnl.ProDb.QueryAll<IstasyonTakipStokHareketStokDegistirModel>(sqlSel);
        // if (!rsSel.Success) {   return new ErrorResult(rsSel.Message); }
        // if (rsSel.Data==null || rsSel.Data.Count<=0) { return new ErrorResult("Data Bulunamadı."); }
        // bool miktarDegisti = false;
        // bool bedenli = false;
        // IstasyonTakipStokHareketStokDegistirModel? degisMdl=null;
        //  foreach (var itm in rsSel.Data) {
        //     if (itm.StokKodu==mdl.StokKodu ) {/* StokKodu aynı olanı bul */
        //         if (itm.Bdn_Beden == mdl.Beden ) {/* Bedeni aynı olanı bul */
        //             degisMdl = itm.Clone();  bedenli = true;  break; }   }   }
        //  if (degisMdl==null) {  foreach (var itm in rsSel.Data) {
        //         if (itm.StokKodu == mdl.StokKodu) { /* StokKodu aynı olanı bul */   if (itm.Beden == mdl.Beden) {  /* Bedeni aynı olanı bul */  degisMdl = itm.Clone();   break;  }  } } }
        //  if (degisMdl!=null) {
        //     if (bedenli) { if (degisMdl.Bdn_Miktar>0) {    }  } else { if (degisMdl.Rct_Miktar > 0) {   }   }  } 
        // if (miktarDegisti) {   sqlUp = IstasyonTakipStokHareketStokDegistirModel.GetUpdateStokAdiDegisSqlCode(); }


        var rsUp = _srvGnl.ProDb.Execute(sqlUp, mdl);
        if (!rsUp.Success) {
            return new ErrorResult(rsUp.Message);
        }
        return new SuccessResult();
    }
    public async Task<IDataResult<List<PlanlananStokModel>>> GetStokPlanlanByUrtIstId(Guid uiId) {
        var sql = PlanlananStokModel.GetSelectSqlCodeByUrtIstId(uiId);

        var rs = _srvGnl.ProDb.QueryAll<PlanlananStokModel>(sql, null);
        if (!rs.Success) {
            return new ErrorDataResult<List<PlanlananStokModel>>(rs.Message);
        }
        return rs;
    }
    public async Task<IDataResult<List<ReceteStok>>> GetReceteStoklar(string receteKodu) {
        var sql = ReceteStok.GetSelectSqlCodeByReceteKoduBedenli(receteKodu);
        var rs = _srvGnl.ProDb.QueryAll<ReceteStok>(sql, null);
        if (!rs.Success) {
            return new ErrorDataResult<List<ReceteStok>>(rs.Message);
        }
        return rs;
    }
    public  IDataResult<string>  GetPersonelByAktifModel(IstasyonTakipHareket mdl) {
        var sql = $" SELECT TOP 1 KayitEden FROM IstasyonTakipHareketLog   WHERE IstHrId='{mdl.Id}'  AND Turu='Başlat' ORDER BY Tarih DESC ";
        var rs = _srvGnl.ProDb.QueryFirst<string>(sql, null);
        if (!rs.Success) {
            return new ErrorDataResult<string>(rs.Message);
        }
        return rs;
    }

    public IDataResult<List<IstasyonTakipBekleyenModel>> GetBekleyenler(string whereAnd = "") {
        var sql = $@"  SELECT UrI.Id AS UrIId,UrI.UrId ,sip.SiparisKodu, sip.Tarih,  UrO.ReceteKodu,UrO.ReceteAdi,siph.StokKodu,siph.StokAdi, 
  sum(coalesce(UrI.PlanlananMiktar,0)) -( sum(coalesce(UrI.UretimMiktari,0)) + sum(coalesce(UrI.FireMiktari,0))) AS KalanMiktar ,
  UrI.IstasyonKodu,UrI.IstasyonAdi,UrO.OperasyonKodu,UrO.OperasyonAdi, 
  sum(coalesce(UrI.PlanlananMiktar,0))as PlanlananMiktar,sum(coalesce(UrI.UretimMiktari,0)) as UretimMiktari,  sum(coalesce(UrI.FireMiktari,0))as FireMiktari  ,
  sum(coalesce(UrI.IptalMiktari,0))as IptalMiktari  ,
  sip.TeslimTarihi , UrI.Fason,UrI.FasonCariKodu,UrI.FasonCariUnvani,siph.Parti,siph.Lot, UrI.KayitEden AS TalepEden,siph.Aciklama  
  from UretimIstasyon UrI 
  left outer join UretimOperasyon UrO on UrI.UrOId = UrO.Id
  left outer join Siparis sip  on UrO.SipId = sip.Id
  left outer join SiparisHareket siph  on UrO.SipHId = siph.Id
  left outer join IstasyonTakipHareket TH  on TH.UrIId = UrI.Id
  where UrO.KalanMiktar > 0 AND Th.Id IS null  {whereAnd}
  group by  UrI.Id,UrI.UrId,UrI.IstasyonKodu ,UrI.IstasyonAdi , UrI.Fason, UrI.FasonCariKodu,
  UrI.FasonCariUnvani,UrO.OperasyonKodu,UrO.OperasyonAdi,UrO.ReceteKodu,UrO.ReceteAdi,
  sip.SiparisKodu,sip.Tarih,sip.TeslimTarihi, UrO.KalanMiktar,siph.StokKodu,siph.StokAdi,siph.Parti,siph.Lot , UrI.KayitEden ,siph.Aciklama; ";
        var dt = _srvGnl.ProDb.QueryAll<IstasyonTakipBekleyenModel>(sql, null);
        return dt;
    }

    public IDataResult<List<IstasyonTakipBekleyenModel>> GetBekleyenByIstKodu(string Istasyon) {
        var sql = $@"  SELECT UrI.Id AS UrIId,UrI.UrId, sip.SiparisKodu, sip.Tarih,  UrO.ReceteKodu,UrO.ReceteAdi,siph.StokKodu,siph.StokAdi, 
  sum(coalesce(UrI.PlanlananMiktar,0)) -( sum(coalesce(UrI.UretimMiktari,0)) + sum(coalesce(UrI.FireMiktari,0))) AS KalanMiktar ,
  UrI.IstasyonKodu,UrI.IstasyonAdi,UrO.OperasyonKodu,UrO.OperasyonAdi, 
  sum(coalesce(UrI.PlanlananMiktar,0))as PlanlananMiktar,sum(coalesce(UrI.UretimMiktari,0))as UretimMiktari,  sum(coalesce(UrI.FireMiktari,0))as FireMiktari  ,
  sum(coalesce(UrI.IptalMiktari,0))as IptalMiktari  ,
  sip.TeslimTarihi , UrI.Fason,UrI.FasonCariKodu,UrI.FasonCariUnvani,siph.Parti,siph.Lot, UrI.KayitEden AS TalepEden,siph.Aciklama  
  from UretimIstasyon UrI 
  left outer join UretimOperasyon UrO on UrI.UrOId = UrO.Id
  left outer join Siparis sip  on UrO.SipId = sip.Id
  left outer join SiparisHareket siph  on UrO.SipHId = siph.Id
  left outer join IstasyonTakipHareket TH  on TH.UrIId = UrI.Id
  where UrO.KalanMiktar > 0 AND Th.Id IS null and UrI.IstasyonKodu = '{Istasyon}'
  group by  UrI.Id,UrI.UrId,UrI.IstasyonKodu ,UrI.IstasyonAdi , UrI.Fason, UrI.FasonCariKodu,
  UrI.FasonCariUnvani,UrO.OperasyonKodu,UrO.OperasyonAdi,UrO.ReceteKodu,UrO.ReceteAdi,
  sip.SiparisKodu,sip.Tarih,sip.TeslimTarihi, UrO.KalanMiktar,siph.StokKodu,siph.StokAdi,siph.Parti,siph.Lot , UrI.KayitEden,siph.Aciklama; ";
        var dt = _srvGnl.ProDb.QueryAll<IstasyonTakipBekleyenModel>(sql, null);
        return dt;
    }
    /* */
    public async Task<IDataResult<List<IstasyonTakipHareketDetay>>> GetStokHareketDetayList(string where) {
        var rs = await _srvIstStokHrDetay.GetIstasyonStokHareketDetayList(where);
        return rs;
    }

    public async Task<IDataResult<IstasyonTakipHareketDetay>> GetStokHareketDetayById(Guid id) {
        var rs = await _srvIstStokHrDetay.GetIstasyonStokHareketDetay(id);
        return rs;
    }
    public IMyResult SaveStokHareketDetayUretimGiris(IstasyonTakipHareketDetay mdl) {
        var rs = _srvIstStokHrDetay.SaveStokHareketDetayUretimGiris(mdl);
        return rs;
    }
    public IMyResult SaveStokHareketDetay(IstasyonTakipHareketDetay mdl) {

        var dt = _srvIstStokHrDetay.SaveHareket(mdl);

        return dt;
    }
    public IMyResult SaveStokHareketDetay(List<IstasyonTakipHareketDetay> mdls) {
        var dt = _srvIstStokHrDetay.SaveHareket(mdls);
        return dt;
    }

    /* */
    public async Task<IDataResult<List<IstasyonAciklama>>> GetDurdurmaKoduList() {
        var rs = await _srvIst.GetIstasyonAciklamaList(@" where Modul='IstasyonDurdurmaKodu' Order By Kodu");
        return rs;
    }
    public async Task<IDataResult<List<string>>> GetBaslatmaHataList(bool aciklamaKullan) {
        var rs = await _srvIst.GetIstasyonAciklamaList(@" where Modul='IstasyonBaslatmaHata' Order By Kodu");
        if (!rs.Success) {
            return new ErrorDataResult<List<string>>(rs.Message);
        }
        List<string> list = new List<string>();
        list.Add("");
        foreach (var itm in rs.Data) {
            if (aciklamaKullan) {
                list.Add(itm.Deger);
            }
            else {
                list.Add(itm.Kodu);
            } 
        }
        return new SuccessDataResult<List<string>>(list);
    }
 
    public async Task<IDataResult<List<string>>> GetFireSebepList(bool kodyerineaciklamaKullan) {
        var rs = await _srvIst.GetIstasyonAciklamaList(@" where Modul='IstasyonFireSebep' Order By Kodu");
        if (!rs.Success) {
            return new ErrorDataResult<List<string>>(rs.Message);
        }
        List<string> list = new List<string>();
        list.Add("");

        foreach (var item in rs.Data) {
            if (kodyerineaciklamaKullan) {
                list.Add(item.Deger);
            }
            else {
                list.Add(item.Kodu);
            }

        } 
        return new SuccessDataResult<List<string>>(list);
    }
    public IDataResult<int> GetAktifIsEmriAdet(string Istasyon) {
        var sql = $@"  SELECT count(*) AS Adet   
            from IstasyonTakipHareket  where  Durumu='Aktif' and IstasyonKodu = '{Istasyon}'  ";
        var dt = _srvGnl.ProDb.QueryFirst<int>(sql, null);
        return dt;
    }
    public IDataResult<int> GetDurdurulanIsEmriAdet(string Istasyon) {
        var sql = $@"  SELECT count(*) AS Adet   
            from IstasyonTakipHareket  where  Durumu='Durduruldu' and IstasyonKodu = '{Istasyon}'  ";
        var dt = _srvGnl.ProDb.QueryFirst<int>(sql, null);
        return dt;
    }
    public IDataResult<int> GetBekleyenIsEmriAdet(string Istasyon) {
        var sql = $@"  SELECT count(UrI.Id) AS Adet   
            from UretimIstasyon UrI 
            left outer join UretimOperasyon UrO on UrI.UrOId = UrO.Id
            left outer join Siparis Sip  on UrO.SipId = sip.Id
            left outer join SiparisHareket Siph  on UrO.SipHId = siph.Id
            left outer join IstasyonTakipHareket TH  on TH.UrIId = UrI.Id
            where UrO.KalanMiktar > 0 AND Th.Id IS null and UrI.IstasyonKodu = '{Istasyon}'  ";
        var dt = _srvGnl.ProDb.QueryFirst<int>(sql, null);
        return dt;
    }

}
