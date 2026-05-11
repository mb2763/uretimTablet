using My.Core;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace My.Entities.IstasyonTakipler;

[Table("IstasyonTakipHareket")]
public class IstasyonTakipHareket
{
    [Key] public Guid? Id { get; set; }
    public Guid UrId { get; set; }
    public Guid UrIId { get; set; }
    public string Durumu { get; set; }
    public string IstasyonKodu { get; set; }
    public string IstasyonAdi { get; set; }
    public DateTime? Tarih { get; set; }
    public DateTime? TeslimTarihi { get; set; }
    public string SiparisKodu { get; set; }
    public string ReceteKodu { get; set; }
    public string ReceteAdi { get; set; }
    public string StokKodu { get; set; }
    public string StokAdi { get; set; }
    public double KalanMiktar { get; set; }
    public double PlanlananMiktar { get; set; }
    public double UretimMiktari { get; set; }
    public double FireMiktari { get; set; }
    public double IptalMiktari { get; set; }
    public string OperasyonKodu { get; set; }
    public string OperasyonAdi { get; set; }
    public bool Fason { get; set; }
    public string FasonCariKodu { get; set; }
    public string FasonCariUnvani { get; set; }
    public string Parti { get; set; }
    public string Lot { get; set; }
    public string TalepEden { get; set; }
    public string KayitEden { get; set; }
    public DateTime? KayitTarihi { get; set; }
    public string Aciklama { get; set; }
    public double OlcumDegeri { get; set; }
    public double OlcumDegeri2 { get; set; }
    public double OlcumDegeri3 { get; set; }
    public bool OlcumZorunlu { get; set; }
    public double OlcumDegeriMin { get; set; }
    public double OlcumDegeriMax { get; set; }
    public double OlcumDegeriMin2 { get; set; }
    public double OlcumDegeriMax2 { get; set; }
    public double OlcumDegeriMin3 { get; set; }
    public double OlcumDegeriMax3 { get; set; }
    public double OlcumDegeriMin4 { get; set; }
    public double OlcumDegeriMax4 { get; set; }
    public double OlcumDegeriMin5 { get; set; }
    public double OlcumDegeriMax5 { get; set; }

    public string IsEmriNo { get; set; }

    public IstasyonTakipHareket Clone()
    {
        return (IstasyonTakipHareket)MemberwiseClone();
    }
    public static IstasyonTakipHareket GetHareket(IstasyonTakipBekleyenModel bek, string durumu)
    {

        var hr = new IstasyonTakipHareket()
        {
            Id = MyGuid.NewGuid(),
            UrId = bek.UrId,
            UrIId = bek.UrIId,
            Durumu = durumu,
            IstasyonAdi = bek.IstasyonAdi,
            IstasyonKodu = bek.IstasyonKodu,
            Tarih = bek.Tarih,
            TeslimTarihi = bek.TeslimTarihi,
            SiparisKodu = bek.SiparisKodu,
            ReceteAdi = bek.ReceteAdi,
            ReceteKodu = bek.ReceteKodu,
            StokAdi = bek.StokAdi,
            StokKodu = bek.StokKodu,
            PlanlananMiktar = bek.PlanlananMiktar,
            UretimMiktari = bek.UretimMiktari,
            FireMiktari = bek.FireMiktari,
            IptalMiktari = bek.IptalMiktari,
            KalanMiktar = bek.KalanMiktar,
            OperasyonAdi = bek.OperasyonAdi,
            OperasyonKodu = bek.OperasyonKodu,
            Fason = bek.Fason,
            FasonCariKodu = bek.FasonCariKodu,
            FasonCariUnvani = bek.FasonCariUnvani,
            Parti = bek.Parti,
            Lot = bek.Lot,
            TalepEden = bek.TalepEden,
            Aciklama = bek.Aciklama,
            OlcumDegeri = 0
        };
        return hr;
    }
    public static string GetSelectSqlCode(string sorgu)
    {
        string sql = @"  
select 
HR.*,coalesce(RcA.OlcumZorunlu,0) AS OlcumZorunlu,
coalesce(RcO.OlcumDegeriMin,0) AS OlcumDegeriMin,
coalesce(RcO.OlcumDegeriMax,0) AS OlcumDegeriMax,
coalesce(RcO.OlcumDegeriMin2,0) AS OlcumDegeriMin2,
coalesce(RcO.OlcumDegeriMax2,0) AS OlcumDegeriMax2,
coalesce(RcO.OlcumDegeriMin3,0) AS OlcumDegeriMin3,
coalesce(RcO.OlcumDegeriMax3,0) AS OlcumDegeriMax3,
coalesce(RcO.OlcumDegeriMin4,0) AS OlcumDegeriMin4,
coalesce(RcO.OlcumDegeriMax4,0) AS OlcumDegeriMax4,
coalesce(RcO.OlcumDegeriMin5,0) AS OlcumDegeriMin5,
coalesce(RcO.OlcumDegeriMax5,0) AS OlcumDegeriMax5,
(Select coalesce(IsEmriNo,'') From UretimEmri where Id = HR.UrId) as IsEmriNo
from IstasyonTakipHareket HR 
LEFT OUTER JOIN UretimIstasyon UI ON HR.UrIId = UI.Id
left outer join ReceteOperasyon RcO on UI.RcOId = RcO.Id
left outer join ReceteAna RcA on UI.RcAId = RcA.Id
" + sorgu + @"";
        return sql;
    }
    public static string GetSelectSqlCodeById(Guid id)
    {
        
        string sql = @" string sql = @""  
select 
HR.*,coalesce(RcA.OlcumZorunlu,0) AS OlcumZorunlu,
coalesce(RcO.OlcumDegeriMin,0) AS OlcumDegeriMin,
coalesce(RcO.OlcumDegeriMax,0) AS OlcumDegeriMax, 
coalesce(RcO.OlcumDegeriMin2,0) AS OlcumDegeriMin2,
coalesce(RcO.OlcumDegeriMax2,0) AS OlcumDegeriMax2,
coalesce(RcO.OlcumDegeriMin3,0) AS OlcumDegeriMin3,
coalesce(RcO.OlcumDegeriMax3,0) AS OlcumDegeriMax3,
coalesce(RcO.OlcumDegeriMin4,0) AS OlcumDegeriMin4,
coalesce(RcO.OlcumDegeriMax4,0) AS OlcumDegeriMax4,
coalesce(RcO.OlcumDegeriMin5,0) AS OlcumDegeriMin5,
coalesce(RcO.OlcumDegeriMax5,0) AS OlcumDegeriMax5
from IstasyonTakipHareket HR  
LEFT OUTER JOIN UretimIstasyon UI ON HR.UrIId = UI.Id
left outer join ReceteOperasyon RcO on UI.RcOId = RcO.Id
left outer join ReceteAna RcA on UI.RcAId = RcA.Id 
where HR.Id='" + id + @"'  ;";
        return sql;
    }
    public static string GetDeleteSqlCodeById(Guid? id)
    {
        string sql = $@"Delete FROM IstasyonTakipHareket  where Id='{id}'";
        return sql;
    }
    public static string GetInsertSqlCode()
    {

        string sql = @"  IF EXISTS  (SELECT * FROM dbo.IstasyonTakipHareket  WHERE Id = @Id)
    UPDATE dbo.IstasyonTakipHareket SET
      UrId =@UrId ,
      UrIId =@UrIId ,
      IstasyonKodu =@IstasyonKodu ,
      IstasyonAdi =@IstasyonAdi ,
      Durumu =@Durumu , 
      Tarih =@Tarih ,
      TeslimTarihi =@TeslimTarihi ,
      SiparisKodu =@SiparisKodu ,
      ReceteKodu =@ReceteKodu ,
      ReceteAdi =@ReceteAdi ,
      StokKodu =@StokKodu ,
      StokAdi =@StokAdi ,
      KalanMiktar =@KalanMiktar ,
      PlanlananMiktar =@PlanlananMiktar ,
      UretimMiktari =@UretimMiktari ,
      FireMiktari =@FireMiktari ,
      IptalMiktari =@IptalMiktari ,
      OperasyonKodu =@OperasyonKodu ,
      OperasyonAdi =@OperasyonAdi ,
      Fason =@Fason ,
      FasonCariKodu =@FasonCariKodu ,
      FasonCariUnvani =@FasonCariUnvani ,
      Parti =@Parti ,
      Lot =@Lot ,
      TalepEden =@TalepEden ,
      KayitEden =@KayitEden ,
      KayitTarihi =@KayitTarihi ,
      Aciklama =@Aciklama,
      OlcumDegeri=@OlcumDegeri
    WHERE Id = @Id
  ELSE
    INSERT INTO dbo.IstasyonTakipHareket  ( 
      Id ,
      UrId ,
      UrIId ,
      IstasyonKodu ,
      IstasyonAdi ,
      Durumu , 
      Tarih ,
      TeslimTarihi ,
      SiparisKodu ,
      ReceteKodu ,
      ReceteAdi ,
      StokKodu ,
      StokAdi ,
      KalanMiktar ,
      PlanlananMiktar ,
      UretimMiktari ,
      FireMiktari ,
      IptalMiktari ,
      OperasyonKodu ,
      OperasyonAdi ,
      Fason ,
      FasonCariKodu ,
      FasonCariUnvani ,
      Parti ,
      Lot,TalepEden,KayitEden,KayitTarihi,Aciklama,OlcumDegeri
     )
    VALUES( 
       @Id ,
       @UrId ,
       @UrIId ,
       @IstasyonKodu ,
       @IstasyonAdi ,
       @Durumu , 
       @Tarih ,
       @TeslimTarihi ,
       @SiparisKodu ,
       @ReceteKodu ,
       @ReceteAdi ,
       @StokKodu ,
       @StokAdi ,
       @KalanMiktar ,
       @PlanlananMiktar ,
       @UretimMiktari ,
       @FireMiktari ,
       @IptalMiktari ,
       @OperasyonKodu ,
       @OperasyonAdi ,
       @Fason ,
       @FasonCariKodu ,
       @FasonCariUnvani ,
       @Parti ,
       @Lot,@TalepEden,@KayitEden,@KayitTarihi  ,@Aciklama,@OlcumDegeri
      );";
        return sql;
    }
    public static string GetMiktarFireUpdateSqlCode(Guid? istHrId)
    {
        //  MamulGiris, FireMamulGiris, UretimBitis,
        string sql = $@" 
DECLARE @urtMiktar FLOAT; 
DECLARE @fireMiktar FLOAT;
DECLARE @iptalMiktar FLOAT;
DECLARE @istHrId UNIQUEIDENTIFIER;
SET @istHrId='{istHrId}';
SELECT @urtMiktar=COALESCE(sum(COALESCE(Miktar,0)),0)   ,@fireMiktar=COALESCE(sum(COALESCE(FireMiktar,0)),0) ,@iptalMiktar=COALESCE(sum(COALESCE(IptalMiktar,0)),0)   FROM IstasyonTakipHareketDetay
 WHERE IstHrId =@istHrId and (Turu='MamulGiris' or Turu='FireMamulGiris' or Turu ='UretimBitis' or Turu ='UretimIptal' ) ;
UPDATE IstasyonTakipHareket SET UretimMiktari= COALESCE(  @urtMiktar,0),FireMiktari= COALESCE(@fireMiktar,0),IptalMiktari= COALESCE(@iptalMiktar,0) WHERE Id=@istHrId;
UPDATE IstasyonTakipHareket SET KalanMiktar =  COALESCE(PlanlananMiktar,0) -  (COALESCE(UretimMiktari,0) + COALESCE(IptalMiktari,0)+ COALESCE(FireMiktari,0) )    WHERE Id=@istHrId; ";
        return sql;
    }

    public static string GetIptalUpdateSqlCodeByUrIId(Guid? urIId)
    {
        //  MamulGiris, FireMamulGiris, UretimBitis,
        string sql = $@" 
DECLARE @iptalMiktar FLOAT; 
DECLARE @plnMiktar FLOAT;   
DECLARE @urIId UNIQUEIDENTIFIER; 
SET @urIId='{urIId}';  
SELECT @plnMiktar= COALESCE(sum(COALESCE(PlanlananMiktar,0)),0) , @iptalMiktar=COALESCE(sum(COALESCE(IptalMiktari,0)),0)   FROM IstasyonTakipHareket  WHERE UrIId =@urIId   ;
IF (@iptalMiktar>0 AND @plnMiktar > 0)  
BEGIN  
	UPDATE IstasyonTakipStokHareket SET IptalMiktari = (PlanlananMiktar / @plnMiktar) * @iptalMiktar    WHERE UrIId =@urIId and PlanlananMiktar > 0 ;
END

";
        return sql;
    }

}
