
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.InteropServices; 
namespace My.Entities.UretimTalepler;
[Table("UretimTalepHareket")]
public class UretimTalepHareket {
    [Key]
    public Guid UrtTlpHrId { get; set; }
    public Guid UrtTlpId { get; set; }
    public DateTime? Tarih { get; set; }
    public string EvrakNo { get; set; }
    public string IstasyonKodu { get; set; }
    public string IstasyonAdi { get; set; }
    public string Kullanici { get; set; }
    public string StokKodu { get; set; }
    public string StokAdi { get; set; }
    public double Miktar { get; set; }
    public string Birimi { get; set; }
    public string Aciklama { get; set; }
    public string Parti { get; set; }
    public int Lot { get; set; }
    public string KayitEden { get; set; }
    public DateTime? KayitTarihi { get; set; }
    public short Ent { get; set; }
    public Guid? EntId { get; set; }
    public string EntKodu { get; set; }
    public string EntKodu2 { get; set; }
    public DateTime? EntTarih { get; set; }

    [ComVisible(true)]
    public UretimTalepHareket Clone() {
        return (UretimTalepHareket)MemberwiseClone();
    }
    public static string GetSelectSqlCode(string sor = "") {
        string sql = @"SELECT * FROM UretimTalepHareket  WITH (NOLOCK) " + sor;
        return sql;
    }
    public static string GetSelectSqlCodeById(Guid urtTlpHrId) {
        string sql = $@"SELECT * FROM UretimTalepHareket  WITH (NOLOCK) where UrtTlpHrId='{urtTlpHrId}'";
        return sql;
    }
    public static string GetSelectSqlCodeByTalepId(Guid urtTlpId) {
        string sql = $@"SELECT * FROM UretimTalepHareket  WITH (NOLOCK) where UrtTlpId='{urtTlpId}'";
        return sql;
    }
    public static string GetInsertSqlCode() {
        string sql = @"  IF EXISTS
  (SELECT * FROM dbo.UretimTalepHareket WHERE UrtTlpHrId = @UrtTlpHrId)
    UPDATE dbo.UretimTalepHareket SET
      UrtTlpId = @UrtTlpId,
      Tarih = @Tarih,
      EvrakNo = @EvrakNo,
      IstasyonKodu = @IstasyonKodu,
      IstasyonAdi = @IstasyonAdi, 
      Kullanici = @Kullanici, 
      StokKodu = @StokKodu,
      StokAdi = @StokAdi,
      Miktar = @Miktar,
      Birimi = @Birimi,
      Aciklama = @Aciklama,
      Parti = @Parti  , 
      Lot = @Lot  , 
      KayitEden = @KayitEden,
      KayitTarihi = @KayitTarihi,
      Ent = @Ent,
      EntId = @EntId  , 
      EntKodu = @EntKodu  , 
      EntKodu2 = @EntKodu2  , 
      EntTarih = @EntTarih  
    WHERE UrtTlpHrId = @UrtTlpHrId
  ELSE
    INSERT INTO dbo.UretimTalepHareket (
      UrtTlpHrId,
      UrtTlpId,
      Tarih,
      EvrakNo,  
      IstasyonKodu,
      IstasyonAdi, 
      Kullanici,
      StokKodu,
      StokAdi,
      Miktar,
      Birimi,
      Aciklama, 
      Parti, 
      Lot, 
      KayitEden,
      KayitTarihi,
      Ent,
      EntId,
      EntKodu,
      EntKodu2,
      EntTarih )      
    VALUES(
      @UrtTlpHrId,
      @UrtTlpId,
      @Tarih,
      @EvrakNo,  
      @IstasyonKodu,
      @IstasyonAdi, 
      @Kullanici,
      @StokKodu,
      @StokAdi,
      @Miktar,
      @Birimi,
      @Aciklama, 
      @Parti, 
      @Lot, 
      @KayitEden,
      @KayitTarihi,
      @Ent,
      @EntId,
      @EntKodu,
      @EntKodu2,
      @EntTarih  
      );";
        return sql;
    }



}
