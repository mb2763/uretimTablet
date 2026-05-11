 

namespace My.Entities.IstasyonTakipler;
public class PlanlananStokModel {

     public Guid? UrSTId { get; set; }
    public string StokKodu { get; set; }
    public string StokAdi { get; set; }
    public string Birim { get; set; }
    public string Renk { get; set; }
    public string Beden { get; set; }
    public string Parti { get; set; }
    public string Lot { get; set; } 
    public double Miktar { get; set; }
    public double PlanlananMiktar { get; set; }
    public double KullanilanMiktar { get; set; }
    public double FireMiktari { get; set; }
    public double IptalMiktari { get; set; }
    public double Fiyat { get; set; }
    public double Tutar { get; set; }
    public string Aciklama { get; set; }
    public Guid? UrId { get; set; }
    public Guid? UrIId { get; set; }
    public Guid? RcAId { get; set; }
    public Guid? RcDId { get; set; }
    public Guid? SipId { get; set; }
    public Guid? SipHId { get; set; }
 

 
    public static string GetSelectSqlCodeByUrtIstId(Guid uiId) {
        string sql = $@"  
SELECT   US.Id, US.StokKodu, US.StokAdi, US.Birim, US.Renk, 
US.Miktar AS Orj_Miktar ,coalesce(US.Miktar * (UrI.PlanlananMiktar / siph.Miktar),0)AS   Miktar, 
US.PlanlananMiktar AS Orj_PlanlananMiktar,coalesce(US.PlanlananMiktar * (UrI.PlanlananMiktar / siph.Miktar),0)AS  PlanlananMiktar, 
US.KullanilanMiktar AS Orj_KullanilanMiktar, coalesce(US.KullanilanMiktar * (UrI.PlanlananMiktar / siph.Miktar),0)AS  KullanilanMiktar, 
US.FireMiktari,  US.Fiyat, US.Tutar, US.UrId, UrI.Id as UrIId,US.RcAId, US.RcDId, US.SipId, US.SipHId, US.Beden ,
US.Id as UrSTId,'' as Parti ,'0' as Lot,coalesce(siph.Parti,'') as Parti1 ,coalesce(siph.Lot,0) as Lot1,
coalesce(siph.Miktar ,0) AS SipMiktar,
coalesce(UrI.PlanlananMiktar,0)  AS IstMiktar, 
coalesce(UrI.PlanlananMiktar / siph.Miktar ,0)  AS Carpan ,
(SELECT TOP 1 Aciklama  FROM SiparisHareketDetay shd WHERE shd.SipHId =siph.Id AND shd.StokKodu = US.StokKodu ) AS Aciklama 
 FROM UretimStok US 
 LEFT OUTER JOIN UretimIstasyon UrI ON US.UrId = UrI.UrId AND US.RcAId = UrI.RcAId AND US.SipId = UrI.SipId 
 left outer join UretimOperasyon UrO on UrI.UrOId = UrO.Id
 left outer join Siparis sip  on UrO.SipId = sip.Id
 left outer join SiparisHareket siph  on UrO.SipHId = siph.Id
WHERE UrI.Id='{uiId}' ";
        return sql;
    }
}
