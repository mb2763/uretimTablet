using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;

namespace My.Entities.UretimTalepler;
public class UretimTalep {
    [Key] public Guid UrtTlpId { get; set; }
    public DateTime? Tarih { get; set; }
    public string EvrakNo { get; set; }
    public string IstasyonKodu { get; set; }
    public string IstasyonAdi { get; set; }
    public string Kullanici { get; set; }
    public string Aciklama { get; set; }
    public string KayitEden { get; set; }
    public DateTime? KayitTarihi { get; set; }
    public short Ent { get; set; }
    public Guid? EntId { get; set; }
    public string EntKodu { get; set; }
    public string EntKodu2 { get; set; }
    public DateTime? EntTarih { get; set; }

    [ComVisible(true)]
    public UretimTalep Clone() {
        return (UretimTalep)MemberwiseClone();
    }
    public static string GetSelectSqlCode(string sor="") {
        string sql = @"SELECT * FROM UretimTalep  WITH (NOLOCK) " + sor;
        return sql;
    }
    public static string GetSelectSqlCodeById(Guid urtTlpId) {
        string sql = $@"SELECT * FROM UretimTalep  WITH (NOLOCK) where UrtTlpId='{urtTlpId}'";
        return sql;
    }
    public static string GetInsertSqlCode() {
        string sql = @"  IF EXISTS
  (SELECT * FROM dbo.UretimTalep  WHERE UrtTlpId = @UrtTlpId)
    UPDATE dbo.UretimTalep SET
      Tarih = @Tarih,
      EvrakNo = @EvrakNo,
      IstasyonKodu = @IstasyonKodu,
      IstasyonAdi = @IstasyonAdi, 
      Kullanici = @Kullanici,
      Aciklama = @Aciklama,
      KayitEden = @KayitEden,
      KayitTarihi = @KayitTarihi,
      Ent = @Ent,
      EntId = @EntId  , 
      EntKodu = @EntKodu  , 
      EntKodu2 = @EntKodu2  , 
      EntTarih = @EntTarih  
    WHERE UrtTlpId = @UrtTlpId
  ELSE
    INSERT INTO dbo.UretimTalep  (
      UrtTlpId,
      Tarih,
      EvrakNo,  
      IstasyonKodu,
      IstasyonAdi, 
      Kullanici,
      Aciklama, 
      KayitEden,
      KayitTarihi,
      Ent,
      EntId,
      EntKodu,
      EntKodu2,
      EntTarih  
     )
    VALUES(
      @UrtTlpId,
      @Tarih,
      @EvrakNo,  
      @IstasyonKodu,
      @IstasyonAdi, 
      @Kullanici,
      @Aciklama, 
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
