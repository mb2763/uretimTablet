using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace My.Entities.IstasyonTakipler;
public  class IstasyonTakipStokHareketStokDegistirModel {
    public Guid? UrSTId { get; set; }
    public Guid? UrIId { get; set; }
    public string StokKodu { get; set; }
    public string StokAdi { get; set; }
    public string Birim { get; set; } 
    public string Beden { get; set; } 
    public double IstMiktar { get; set; }
    public string Bdn_Beden { get; set; }
    public double Bdn_Miktar { get; set; }
    public double Rct_Miktar { get; set; }
    public double ReceteFireYuzde { get; set; }
    public double FireCarpan { get; set; }

    public static string GetSelectSqlCode(Guid? UrIId,Guid? UrSTId) {

        string sql = $@"   
Select  ISH.UrIId,ISH.UrSTId, US.StokKodu , US.StokAdi , US.Birim   ,US.Beden,  
coalesce(UrI.PlanlananMiktar,0) AS IstMiktar ,  
coalesce(STK.Beden ,'') AS Bdn_Beden, 
coalesce(STk.Miktar,0)  AS Bdn_Miktar, coalesce(RcD.Miktar,0) AS Rct_Miktar ,coalesce(RcD.FireYuzde,0) AS ReceteFireYuzde,
IIF(coalesce(RcD.FireYuzde,0)>0, 1 + (coalesce(RcD.FireYuzde,0)/100),1) AS FireCarpan 
 FROM IstasyonTakipStokHareket ISH 
 LEFT OUTER JOIN UretimStok US   ON ISH.UrSTId = US.Id  
 LEFT OUTER JOIN UretimIstasyon UrI ON ISH.UrIId = UrI.Id 
 LEFT OUTER JOIN ReceteDetay RcD  ON RcD.Id = US.RcDId 
 lefT OUTER JOIN (
 SELECT  RSRB.Miktar,RSRB.StokKodu,RSRB.RcDId,RSRB.Kodu AS Beden  FROM ReceteStokRenkBeden RSRB WHERE RSRB.Turu='Beden'  ) STK 
    ON STK.RcDId =US.RcDId AND STK.StokKodu=US.StokKodu   
 WHERE ISH.UrIId='{UrIId}' AND ISH.UrSTId='{UrSTId}' ";
 //  WHERE ISH.UrIId='3c14569b-0a22-11ee-9a4f-e4aaea428528' AND ISH.UrSTId='251c6c88-0a22-11ee-9a4f-e4aaea428528'  ";
        return sql;
    }

    public static string GetUpdateStokAdiDegisSqlCode() {

        string sql = @"  IF EXISTS  (SELECT * FROM dbo.IstasyonTakipStokHareket  WHERE UrSTId = @UrSTId AND UrIId=@UrIId)
           UPDATE dbo.IstasyonTakipStokHareket SET
           StokKodu          =      @StokKodu          ,
           StokAdi           =      @StokAdi           ,
           Beden             =      @Beden             ,
           PlanlananMiktar   =      @PlanlananMiktar   ,
           KullanilanMiktar  =      @KullanilanMiktar  
           WHERE UrSTId = @UrSTId AND UrIId=@UrIId;";
        return sql;
    }
    public  IstasyonTakipStokHareketStokDegistirModel Clone() {
        return  (IstasyonTakipStokHareketStokDegistirModel)MemberwiseClone();
    }

}
