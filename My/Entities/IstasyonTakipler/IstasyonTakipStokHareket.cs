using My.Core;
using System.ComponentModel.DataAnnotations.Schema;

namespace My.Entities.IstasyonTakipler;

[Table("IstasyonTakipStokHareket")]
public class IstasyonTakipStokHareket {

    public Guid? Id { get; set; }
    public string StokKodu { get; set; }
    public string StokAdi { get; set; }
    public string Birim { get; set; }
    public string Renk { get; set; }
    public string Beden { get; set; }
    public string Parti { get; set; }
    public string Lot { get; set; }
    public double PlanlananMiktar { get; set; }
    public double KullanilanMiktar { get; set; }
    public double FireMiktari { get; set; }
    public double IptalMiktari { get; set; } 
    public string Aciklama { get; set; }
    public Guid? UrId { get; set; }
    public Guid? UrIId { get; set; }
    public Guid? RcAId { get; set; }
    public Guid? RcDId { get; set; }
    public Guid? SipId { get; set; }
    public Guid? SipHId { get; set; }
    public Guid? UrSTId { get; set; }
    public string KayitEden { get; set; }
    public DateTime? KayitTarihi { get; set; }
    public bool Ent { get; set; }
    public string EntCode { get; set; }
    public DateTime? EntDate { get; set; }
    public string EntSeri { get; set; }
    public string EntSira { get; set; }
    public static IstasyonTakipStokHareket Convert(PlanlananStokModel pln, string usercode) {
        IstasyonTakipStokHareket mdl = new IstasyonTakipStokHareket();
        mdl.Id = MyGuid.NewGuid();
        mdl.StokKodu = pln.StokKodu;
        mdl.StokAdi = pln.StokAdi;
        mdl.Birim = pln.Birim;
        mdl.Renk = pln.Renk;
        mdl.Beden = pln.Beden;
        mdl.Parti = pln.Parti;
        mdl.Lot = pln.Lot;
        mdl.PlanlananMiktar = pln.PlanlananMiktar;
        mdl.KullanilanMiktar = pln.KullanilanMiktar;
        mdl.FireMiktari = pln.FireMiktari;
        mdl.IptalMiktari = pln.IptalMiktari;
        mdl.UrId = pln.UrId;
        mdl.UrIId = pln.UrIId;
        mdl.RcAId = pln.RcAId;
        mdl.RcDId = pln.RcDId;
        mdl.SipId = pln.SipId;
        mdl.SipHId = pln.SipHId;
        mdl.UrSTId = pln.UrSTId;
        mdl.KayitEden = usercode;
        mdl.KayitTarihi = DateTime.Now;
        mdl.Aciklama = pln.Aciklama;
        return mdl;
    }


    public static string GetSelectSqlCode(string sorgu) {
        string sql = @" SELECT ISTS.*   FROM IstasyonTakipStokHareket ISTS 
  left outer join UretimIstasyon UrI ON ISTS.UrIId = UrI.Id   
  left outer join UretimOperasyon UrO on UrI.UrOId = UrO.Id
  left outer join Siparis sip  on UrO.SipId = sip.Id
  left outer join SiparisHareket siph  on UrO.SipHId = siph.Id   " + sorgu;
        return sql;
    }
    public static string GetSelectSqlCodeById(Guid id) {
        string sql = @" SELECT ISTS.*   FROM IstasyonTakipStokHareket ISTS 
  left outer join UretimIstasyon UrI ON ISTS.UrIId = UrI.Id  
  left outer join UretimOperasyon UrO on UrI.UrOId = UrO.Id
  left outer join Siparis sip  on UrO.SipId = sip.Id
  left outer join SiparisHareket siph  on UrO.SipHId = siph.Id  where ISTS.Id='" + id + "'";
        return sql;
    }

    public static string GetStokHareketByUrIId(Guid urIId) {
        string sql = @" SELECT ISTS.*   FROM IstasyonTakipStokHareket ISTS 
         left outer join UretimIstasyon UrI ON ISTS.UrIId = UrI.Id  
         left outer join UretimOperasyon UrO on UrI.UrOId = UrO.Id
         left outer join Siparis sip  on UrO.SipId = sip.Id
         left outer join SiparisHareket siph  on UrO.SipHId = siph.Id  where ISTS.UrIId='" + urIId + "'";
        return sql;
    }  public static string GetStokHareketByUrIIdMalKabul(Guid urIId) {
        string sql = @"    SELECT  ISTS.Id, ISTS.StokKodu, ISTS.StokAdi,ISTS.Renk, ISTS.Beden,
         ISTS.Miktar,  USFH.Birimi AS Birim,USFH.PartiNo AS Parti,USFH.LotNo AS Lot,
         ISTS.PlanlananMiktar, SUM(coalesce( USFH.CikisMiktar,0))  AS KullanilanMiktar, ISTS.FireMiktari,   ISTS.Aciklama, 
         ISTS.UrId, ISTS.RcAId, ISTS.RcDId, ISTS.SipId, ISTS.SipHId, ISTS.UrSTId, ISTS.KayitEden, ISTS.KayitTarihi, 
		 ISTS.IptalMiktari, ISTS.UrIId, ISTS.Ent, ISTS.EntCode, ISTS.EntDate, ISTS.EntSeri, ISTS.EntSira 
          /*ISTS.Birim, ISTS.Parti, ISTS.Lot,  ISTS.KullanilanMiktar,*/ 
         FROM IstasyonTakipStokHareket ISTS 
         left outer join UretimIstasyon UrI ON ISTS.UrIId = UrI.Id  
         left outer join UretimOperasyon UrO on UrI.UrOId = UrO.Id
         left outer join Siparis sip  on UrO.SipId = sip.Id
         left outer join SiparisHareket siph  on UrO.SipHId = siph.Id 
         left outer JOIN UretimStokFis USF ON USF.UrId = UrI.UrId 
         left outer JOIN UretimStokFisHareket  USFH ON USFH.FisId = USF.Id AND ISTS.StokKodu= USFH.StokKodu 
         where ISTS.UrIId='" + urIId + @"' 
         group by ISTS.Id, ISTS.StokKodu, ISTS.StokAdi,ISTS.Renk, ISTS.Beden,
         ISTS.Miktar,  USFH.Birimi  ,USFH.PartiNo  ,USFH.LotNo  ,
         ISTS.PlanlananMiktar, ISTS.FireMiktari,   ISTS.Aciklama, 
         ISTS.UrId, ISTS.RcAId, ISTS.RcDId, ISTS.SipId, ISTS.SipHId, ISTS.UrSTId, ISTS.KayitEden, ISTS.KayitTarihi, 
		 ISTS.IptalMiktari, ISTS.UrIId, ISTS.Ent, ISTS.EntCode, ISTS.EntDate, ISTS.EntSeri, ISTS.EntSira ";
        return sql;
    }
    public static string GetStokHareketByUrIIdMalKabul2(Guid urIId) {
        string sql = @"          SELECT  ISTS.Id, ISTS.StokKodu, ISTS.StokAdi,ISTS.Renk, ISTS.Beden,
          ISTS.Miktar,  USFH.Birimi AS Birim,USFH.PartiNo AS Parti,USFH.LotNo AS Lot,
         ISTS.PlanlananMiktar,  USFH.CikisMiktar AS KullanilanMiktar, ISTS.FireMiktari,   ISTS.Aciklama, 
         ISTS.UrId, ISTS.RcAId, ISTS.RcDId, ISTS.SipId, ISTS.SipHId, ISTS.UrSTId, ISTS.KayitEden, ISTS.KayitTarihi, ISTS.IptalMiktari, ISTS.UrIId, ISTS.Ent, ISTS.EntCode, ISTS.EntDate, ISTS.EntSeri, ISTS.EntSira 
          /*ISTS.Birim, ISTS.Parti, ISTS.Lot,  ISTS.KullanilanMiktar,*/ 
         FROM IstasyonTakipStokHareket ISTS 
         left outer join UretimIstasyon UrI ON ISTS.UrIId = UrI.Id  
         left outer join UretimOperasyon UrO on UrI.UrOId = UrO.Id
         left outer join Siparis sip  on UrO.SipId = sip.Id
         left outer join SiparisHareket siph  on UrO.SipHId = siph.Id 
         left outer JOIN UretimStokFis USF ON USF.UrId = UrI.UrId 
         left outer JOIN UretimStokFisHareket  USFH ON USFH.FisId = USF.Id AND ISTS.StokKodu= USFH.StokKodu 
         where ISTS.UrIId='" + urIId + "'";
        return sql;
    }
    public static string GetDeleteSqlCodeById(Guid? id) {
        string sql = $@"Delete FROM IstasyonTakipStokHareket  where Id='{id}'";
        return sql;
    }
    public static string GetInsertSqlCode() {

        string sql = @"  IF EXISTS  (SELECT * FROM dbo.IstasyonTakipStokHareket  WHERE Id = @Id)
    UPDATE dbo.IstasyonTakipStokHareket SET
       StokKodu          =      @StokKodu          ,
       StokAdi           =      @StokAdi           ,
       Birim             =      @Birim             ,
       Renk              =      @Renk              ,
       Beden             =      @Beden             ,
       Parti             =      @Parti             ,
       Lot               =      @Lot               ,
       PlanlananMiktar   =      @PlanlananMiktar   ,
       KullanilanMiktar  =      @KullanilanMiktar  ,
       FireMiktari       =      @FireMiktari       ,
       IptalMiktari       =     @IptalMiktari       ,
       Aciklama          =      @Aciklama          ,
       UrId              =      @UrId              ,
       UrIId             =      @UrIId              ,
       RcAId             =      @RcAId             ,
       RcDId             =      @RcDId             ,
       SipId             =      @SipId             ,
       SipHId            =      @SipHId            , 
       UrSTId            =      @UrSTId            , 
       KayitEden   = @KayitEden   ,
       KayitTarihi = @KayitTarihi
    WHERE Id = @Id
  ELSE
    INSERT INTO dbo.IstasyonTakipStokHareket  ( 
      Id               ,
      StokKodu         ,
      StokAdi          ,
      Birim            ,
      Renk             ,
      Beden            ,
      Parti            ,
      Lot              ,
      PlanlananMiktar  ,
      KullanilanMiktar ,
      FireMiktari      ,
      IptalMiktari      ,
      Aciklama         ,
      UrId             ,
      UrIId             ,
      RcAId            ,
      RcDId            ,
      SipId            ,
      SipHId  ,
      UrSTId  ,
      KayitEden,KayitTarihi          
     )
    VALUES( 
      @Id               ,
      @StokKodu         ,
      @StokAdi          ,
      @Birim            ,
      @Renk             ,
      @Beden            ,
      @Parti            ,
      @Lot              ,
      @PlanlananMiktar  ,
      @KullanilanMiktar ,
      @FireMiktari      ,
      @IptalMiktari      ,
      @Aciklama         ,
      @UrId             ,
      @UrIId             ,
      @RcAId            ,
      @RcDId            ,
      @SipId            ,
      @SipHId ,
      @UrSTId ,
      @KayitEden,@KayitTarihi           
      );";
        return sql;
    }

    public static string GetInsertSqlCodeByPlanlanan() {

        string sql = @"  IF NOT EXISTS  (SELECT * FROM dbo.IstasyonTakipStokHareket  WHERE UrSTId = @UrSTId and UrIId=@UrIId)  
      INSERT INTO dbo.IstasyonTakipStokHareket  ( 
      Id               ,
      StokKodu         ,
      StokAdi          ,
      Birim            ,
      Renk             ,
      Beden            ,
      Parti            ,
      Lot              ,
      PlanlananMiktar  ,
      KullanilanMiktar ,
      FireMiktari      ,
      IptalMiktari      ,
      Aciklama         ,
      UrId             ,
      UrIId             ,
      RcAId            ,
      RcDId            ,
      SipId            ,
      SipHId  ,
      UrSTId  ,
      KayitEden,
      KayitTarihi          
     )
     VALUES( 
      @Id               ,
      @StokKodu         ,
      @StokAdi          ,
      @Birim            ,
      @Renk             ,
      @Beden            ,
      @Parti            ,
      @Lot              ,
      @PlanlananMiktar  ,
      @KullanilanMiktar ,
      @FireMiktari      ,
      @IptalMiktari      ,
      @Aciklama         ,
      @UrId             ,
      @UrIId             ,
      @RcAId            ,
      @RcDId            ,
      @SipId            ,
      @SipHId ,
      @UrSTId ,
      @KayitEden,@KayitTarihi           
      );";
        return sql;
    }
    public static string GetUpdateStokAdiDegisSqlCode() {

        string sql = @"  IF EXISTS  (SELECT * FROM dbo.IstasyonTakipStokHareket  WHERE UrSTId = @UrSTId AND UrIId=@UrIId)
           UPDATE dbo.IstasyonTakipStokHareket SET
           StokKodu          =      @StokKodu          ,
           StokAdi           =      @StokAdi           ,
           Beden             =      @Beden
           WHERE UrSTId = @UrSTId AND UrIId=@UrIId;";
        return sql;
    }

}
