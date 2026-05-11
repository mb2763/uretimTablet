using My.Business.Geneller;
using My.Core;
using My.Entities.UretimIstasyonlar;

namespace My.Business.Managers;
public class UretimIstasyonTakipManager {
    IGenelService _srvGnl;
    public UretimIstasyonTakipManager(IGenelService srvGnl) {
        _srvGnl = srvGnl;
    }

    public IDataResult<List<UretimIstasyonTakipModel>> GetTakipList(string whereAnd="") {
        var sql = $@" select   UrI.IstasyonKodu,UrI.IstasyonAdi,UrO.OperasyonKodu,UrO.OperasyonAdi, UrO.ReceteKodu,UrO.ReceteAdi,
                    UrI.Fason,UrI.FasonCariKodu,UrI.FasonCariUnvani,
                    sum(coalesce(UrI.PlanlananMiktar,0))as PlanlananMiktar,sum(coalesce(UrI.UretimMiktari,0))as UretimMiktari,  sum(coalesce(UrI.FireMiktari,0))as FireMiktari , 
                    sum(coalesce(UrI.IptalMiktari,0))as IptalMiktari   
                    from UretimIstasyon UrI left outer join UretimOperasyon UrO on UrI.UrOId = UrO.Id
                    where UrO.KalanMiktar > 0  {whereAnd}
                    group by UrI.IstasyonKodu ,UrI.IstasyonAdi , UrI.Fason, UrI.FasonCariKodu,UrI.FasonCariUnvani,UrO.OperasyonKodu,UrO.OperasyonAdi,UrO.ReceteKodu,UrO.ReceteAdi;";
        var dt = _srvGnl.ProDb.QueryAll<UretimIstasyonTakipModel>(sql, null);
        if (dt.Success) {
            foreach (var itm in dt.Data) {
                itm.KalanMiktar = itm.PlanlananMiktar - (itm.UretimMiktari + itm.FireMiktari+itm.IptalMiktari);
            }
        } 
        return dt;
    }  
    public IDataResult<List<UretimIstasyonTakipModelFull>> GetTakipListFull(string whereAnd="") {
        var sql = $@" SELECT UrI.Id AS UrIId, sip.SiparisKodu, sip.Tarih,  UrO.ReceteKodu,UrO.ReceteAdi,siph.StokKodu,siph.StokAdi, 
   sum(coalesce(UrI.PlanlananMiktar,0)) -( sum(coalesce(UrI.UretimMiktari,0)) + sum(coalesce(UrI.FireMiktari,0))) AS KalanMiktar ,
  UrI.IstasyonKodu,UrI.IstasyonAdi,UrO.OperasyonKodu,UrO.OperasyonAdi, 
  sum(coalesce(UrI.PlanlananMiktar,0))as PlanlananMiktar,sum(coalesce(UrI.UretimMiktari,0))as UretimMiktari,  sum(coalesce(UrI.FireMiktari,0))as FireMiktari  , 
  sum(coalesce(UrI.IptalMiktari,0))as IptalMiktari  ,
  sip.TeslimTarihi , UrI.Fason,UrI.FasonCariKodu,UrI.FasonCariUnvani,siph.Parti,siph.Lot
  from UretimIstasyon UrI 
  left outer join UretimOperasyon UrO on UrI.UrOId = UrO.Id
  left outer join Siparis sip  on UrO.SipId = sip.Id
  left outer join SiparisHareket siph  on UrO.SipHId = siph.Id
  where UrO.KalanMiktar > 0  {whereAnd}
  group by  UrI.Id,UrI.IstasyonKodu ,UrI.IstasyonAdi , UrI.Fason, UrI.FasonCariKodu,
  UrI.FasonCariUnvani,UrO.OperasyonKodu,UrO.OperasyonAdi,UrO.ReceteKodu,UrO.ReceteAdi,
  sip.SiparisKodu,sip.Tarih,sip.TeslimTarihi, UrO.KalanMiktar,siph.StokKodu,siph.StokAdi,siph.Parti,siph.Lot; ";
        var dt = _srvGnl.ProDb.QueryAll<UretimIstasyonTakipModelFull>(sql, null);
        //if (dt.Success) { foreach (var itm in dt.Data) {    itm.KalanMiktar = itm.PlanlananMiktar - (itm.UretimMiktari + itm.FireMiktari);  } } 
        return dt;
    }

    public IDataResult<List<UretimIstasyonTakipDetayModel>> GetTakipDetayList(string istasyonKodu, int fason) {
        var sql =
            $@"select    UrI.IstasyonKodu,UrI.IstasyonAdi,UrO.OperasyonKodu,UrO.OperasyonAdi,UrO.ReceteAdi,UrI.Fason, 
   UrI.FasonCariKodu,UrI.FasonCariUnvani,
   coalesce(UrI.PlanlananMiktar,0) as PlanlananMiktar, coalesce(UrI.UretimMiktari,0) as UretimMiktari,   coalesce(UrI.FireMiktari,0) as FireMiktari  , 
   coalesce(UrI.IptalMiktari,0) as IptalMiktari  
   ,UrI.BaslangicTarihi
  from UretimIstasyon UrI
  left outer join UretimOperasyon UrO on UrI.UrOId= UrO.Id
  where UrO.KalanMiktar > 0 and UrI.IstasyonKodu ='{istasyonKodu}' and Coalesce(UrI.Fason,0) = {fason}";
        return _srvGnl.ProDb.QueryAll<UretimIstasyonTakipDetayModel>(sql, null);
    }
}
