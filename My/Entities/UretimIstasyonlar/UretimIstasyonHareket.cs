using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.InteropServices;

namespace My.Entities.UretimIstasyonlar;
[Table("UretimIstasyonHareket")]
public class UretimIstasyonHareket {

    [Key] public Guid? Id { get; set; }
    // [Ignore] 
    public string ReceteKodu { get; set; }
    // [Ignore] 
    public string ReceteAdi { get; set; }
    // [Ignore] 
    public string OperasyonKodu { get; set; }
    // [Ignore]  
    public string OperasyonAdi { get; set; }

    public DateTime? Tarih { get; set; }
    public double UretimMiktari { get; set; }
    public double FireMiktari { get; set; }
    public double IptalMiktari { get; set; }

    // [Ignore]  
    public bool Fason { get; set; }
    // [Ignore]   
    public string FasonCariKodu { get; set; }
    // [Ignore]  
    public string FasonCariUnvani { get; set; }

    public string PersonelKodu { get; set; }
    public string PersonelAdi { get; set; }

    public string KayitEden { get; set; }
    public DateTime? KayitTarihi { get; set; }
    public string Degistiren { get; set; }
    public DateTime? DegistirmeTarihi { get; set; }
    public Guid? UrId { get; set; }
    public Guid? UrOId { get; set; }
    public Guid? UrOHId { get; set; }
    public Guid? UrOHDId { get; set; }
    public Guid? UrIId { get; set; }
    public Guid? RcAId { get; set; }
    public Guid? RcOId { get; set; }
    public Guid? SipId { get; set; }

    [ComVisible(true)]
    public UretimIstasyonHareket Clone() {
        return (UretimIstasyonHareket)MemberwiseClone();
    } 
    public static string GetSelectSqlCode(string sor = "") {
        string sql = @"SELECT * FROM UretimIstasyonHareket  WITH (NOLOCK) " + sor;
        return sql;
    }
    public static string GetSelectSqlCodeById(Guid id) {
        string sql = $@"SELECT * FROM UretimIstasyonHareket  WITH (NOLOCK) where Id='{id}'";
        return sql;
    }
    public static string GetDeleteSqlCodeById(Guid? id) {
        string sql = $@"Delete FROM UretimIstasyonHareket  where Id='{id}'";
        return sql;
    }
    public static string GetInsertSqlCode() {
 

    string sql = @"  IF EXISTS
  (SELECT * FROM dbo.UretimIstasyonHareket  WHERE  Id = @Id)
    UPDATE dbo.UretimIstasyonHareket SET
      Tarih = @Tarih,
      UretimMiktari = @UretimMiktari,
      FireMiktari = @FireMiktari,
      IptalMiktari = @IptalMiktari,
      PersonelKodu = @PersonelKodu, 
      PersonelAdi = @PersonelAdi, 
      KayitEden = @KayitEden,
      KayitTarihi = @KayitTarihi,
      Degistiren = @Degistiren,
      DegistirmeTarihi = @DegistirmeTarihi,
      UrId = @UrId,
      UrOId = @UrOId  , 
      UrOHId = @UrOHId  , 
      UrOHDId = @UrOHDId  , 
      UrIId = @UrIId  , 
      RcAId = @RcAId  , 
      RcOId = @RcOId  , 
      SipId = @SipId  
    WHERE Id = @Id
  ELSE
    INSERT INTO dbo.UretimIstasyonHareket  ( 
     Id,
     Tarih,
      UretimMiktari,  
      FireMiktari,
      IptalMiktari,
      PersonelKodu, 
      PersonelAdi, 
      KayitEden,
      KayitTarihi,
      Degistiren,
      DegistirmeTarihi,
      UrId,
      UrOId,
      UrOHId,
      UrOHDId,
      UrIId,
      RcAId,
      RcOId,
      SipId  
     )
    VALUES( 
      @Id,
      @Tarih,
      @UretimMiktari,  
      @FireMiktari,
      @IptalMiktari,
      @PersonelKodu, 
      @PersonelAdi, 
      @KayitEden,
      @KayitTarihi,
      @Degistiren,
      @DegistirmeTarihi,
      @UrId,
      @UrOId,
      @UrOHId,
      @UrOHDId,
      @UrIId,
      @RcAId,
      @RcOId,
      @SipId  
      );";
        return sql;
    }

}
