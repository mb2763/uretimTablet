using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace My.Entities.IstasyonTakipler;


 

[Table("IstasyonTakipHareketDetay")]
public class IstasyonTakipHareketDetay {
    public Guid? Id { get; set; }
    public Guid? IstHrId { get; set; }
    public Guid? UrId { get; set; }
    public Guid? UrIId { get; set; }
    public DateTime? Tarih { get; set; }
    public string Turu { get; set; }
    public string StokKodu { get; set; }
    public string StokAdi { get; set; }
    public string Birim { get; set; }
    public string Renk { get; set; }
    public string Beden { get; set; }
    public string Parti { get; set; }
    public string Lot { get; set; }
    public double Miktar { get; set; }
    public double FireMiktar { get; set; }
    public double IptalMiktar { get; set; }
    public string Kodu { get; set; }
    public string Aciklama { get; set; }
    public string Personel { get; set; }
    public string KayitEden { get; set; }
    public DateTime? KayitTarihi { get; set; }

    public bool Ent { get; set; }
    public string EntCode { get; set; }
    public DateTime? EntDate { get; set; }
    public string EntSeri { get; set; }
    public string EntSira { get; set; } 
    public double OlcumDegeri { get; set; }
    public string IsEmriKodu { get; set; }
    public string IsEmriNo { get; set; }

    public void SetHareket(IstasyonTakipHareket mdl, IstasyonTakipHareketDetayTuru turu) {
        IstHrId = mdl.Id; 
        UrId = mdl.UrId;
        UrIId = mdl.UrIId; 
        Tarih = DateTime.Now;
        Turu = turu.ToString();
        StokKodu = mdl.StokKodu;
        StokAdi = mdl.StokAdi;
        //Birim = "";
        //Renk = "";
        //Beden =  "";
        Parti = mdl.Parti;
        Lot = mdl.Lot;


    }
    public void SetHareket(IstasyonTakipHareket mdl, IstasyonTakipStokHareket mdl2, IstasyonTakipHareketDetayTuru turu) {
        
        IstHrId = mdl.Id;
        UrId = mdl.UrId;
        UrIId = mdl.UrIId;
        Tarih = DateTime.Now;
        Turu = turu.ToString();
    
        KayitTarihi = DateTime.Now;
        if (mdl2!=null) {
            StokKodu = mdl2.StokKodu;
            StokAdi = mdl2.StokAdi;
            Birim = mdl2.Birim;
            Renk = mdl2.Renk;
            Beden = mdl2.Beden;
            Parti = mdl2.Parti;
            Lot = mdl2.Lot;
            KayitEden = mdl2.KayitEden;
        }

    }

    public static string GetSelectSqlCode(string sorgu) {
        string sql = @" select IstHD.*,IstHr.IstasyonKodu,IstHr.IstasyonAdi ,UR.IsEmriNo, UR.SiparisKodu AS IsEmriKodu  from IstasyonTakipHareketDetay    IstHD   WITH (NOLOCK) 
LEFT OUTER JOIN IstasyonTakipHareket IstHr  WITH (NOLOCK)  ON IstHD.IstHrId = IstHr.Id 
LEFT OUTER JOIN UretimEmri UR  WITH (NOLOCK)  ON IstHr.UrId = UR.Id " + sorgu;
        return sql;
    }
    public static string GetSelectSqlCodeById(Guid id) {
        string sql = @"select IstHD.*,IstHr.IstasyonKodu,IstHr.IstasyonAdi ,UR.IsEmriNo, UR.SiparisKodu AS IsEmriKodu  from IstasyonTakipHareketDetay  IstHD   WITH (NOLOCK) 
LEFT OUTER JOIN IstasyonTakipHareket IstHr  WITH (NOLOCK)  ON IstHD.IstHrId = IstHr.Id 
LEFT OUTER JOIN UretimEmri UR  WITH (NOLOCK)  ON IstHr.UrId = UR.Id where IstHD.Id='" + id + "'";
        return sql;
    }
    public static string GetDeleteSqlCodeById(Guid? id) {
        string sql = $@"Delete FROM IstasyonTakipHareketDetay  where Id='{id}'";
        return sql;
    }
    public static string GetInsertSqlCode() {

        string sql = @"  IF EXISTS  (SELECT * FROM dbo.IstasyonTakipHareketDetay  WHERE Id = @Id)
    UPDATE dbo.IstasyonTakipHareketDetay SET
       IstHrId           =      @IstHrId           ,
       UrId              =      @UrId              , 
       UrIId             =      @UrIId             , 
       Tarih             =      @Tarih             ,
       Turu              =      @Turu              ,
       StokKodu          =      @StokKodu          ,
       StokAdi           =      @StokAdi           ,
       Birim             =      @Birim             ,
       Renk              =      @Renk              ,
       Beden             =      @Beden             ,
       Parti             =      @Parti             ,
       Lot               =      @Lot               ,
       Miktar            =      @Miktar            ,
       FireMiktar        =      @FireMiktar        ,
       IptalMiktar        =      @IptalMiktar        ,
       Kodu              =      @Kodu              , 
       Aciklama          =      @Aciklama          , 
       Personel          =      @Personel          , 
       KayitEden         =      @KayitEden         ,
       KayitTarihi       =      @KayitTarihi       ,
       OlcumDegeri       =      @OlcumDegeri 
    WHERE Id = @Id
  ELSE
    INSERT INTO dbo.IstasyonTakipHareketDetay  ( 
      Id               ,
      IstHrId          ,
      UrId            , 
      UrIId            , 
      Tarih            ,
      Turu             ,
      StokKodu         ,
      StokAdi          ,
      Birim            ,
      Renk             ,
      Beden            ,
      Parti            ,
      Lot              ,
      Miktar           ,
      FireMiktar       ,
      IptalMiktar       ,
      Kodu             ,
      Aciklama         ,
      Personel         ,
      KayitEden        ,
      KayitTarihi       ,
      OlcumDegeri
     )
    VALUES( 
       @Id               ,
       @IstHrId          ,
       @UrId            , 
       @UrIId            , 
       @Tarih            , 
       @Turu             ,
       @StokKodu         ,
       @StokAdi          ,
       @Birim            ,
       @Renk             ,
       @Beden            ,
       @Parti            ,
       @Lot              ,
       @Miktar           , 
       @FireMiktar       , 
       @IptalMiktar       , 
       @Kodu             ,
       @Aciklama         ,
       @Personel         ,
       @KayitEden        ,
       @KayitTarihi      ,
       @OlcumDegeri
       );";
        return sql;
    }




}
