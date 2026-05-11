 
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema; 
namespace My.Entities.DepoStoklar;
[Table("UretimStokFis")]
public class UretimStokFisModel
{
    public UretimStokFisModel Clone() { return (UretimStokFisModel)MemberwiseClone(); }
    [Key] public Guid? Id { get; set; }
    public Guid? UrId { get; set; }
    [NotMapped] public string IsEmriNo { get; set; }
    [NotMapped] public string IsEmriKodu { get; set; }
    [NotMapped] public string IstasyonKodu { get; set; }
    [NotMapped] public string IstasyonAdi { get; set; }
    public DateTime? Tarih { get; set; }
    public string Durumu { get; set; }
    public string EvrakNo { get; set; }
    public string BelgeNo { get; set; }
    public string Personel { get; set; }
    public string KayitEden { get; set; }
    public DateTime? KayitTarihi { get; set; }
    public string Degistiren { get; set; }
    public DateTime? DegistirmeTarihi { get; set; } 
    public bool AparatZorunlu { get; set; }
    public Guid? UrOId { get; set; }
    public static string GetSelectSqlCode(string sor = "")
    {
        string sql = @" SELECT UF.*,Ur.IsEmriNo,Ur.SiparisKodu AS IsEmriKodu,UrI.IstasyonKodu,UrI.IstasyonAdi,RcA.AparatZorunlu,Uro.Id AS UrOId
FROM dbo.UretimStokFis UF
LEFT OUTER JOIN UretimEmri UR ON UF.UrId = UR.Id
LEFT OUTER JOIN UretimOperasyon UrO ON UrO.UrId = Ur.Id AND UrO.Sira = 1
left outer join UretimIstasyon UrI on UrI.UrOId = UrO.Id
left outer join ReceteOperasyon RcO on UrO.RcOId = RcO.Id
left outer join ReceteAna RcA on UrO.RcAId = RcA.Id " + sor;
        return sql;
    }
    public static string GetSelectSqlCodeById(Guid id)
    {
        string sql = $@"SELECT UF.*,Ur.IsEmriNo,Ur.SiparisKodu AS IsEmriKodu,UrI.IstasyonKodu,UrI.IstasyonAdi,RcA.AparatZorunlu,Uro.Id AS UrOId
FROM dbo.UretimStokFis UF
LEFT OUTER JOIN UretimEmri UR ON UF.UrId = UR.Id
LEFT OUTER JOIN UretimOperasyon UrO ON UrO.UrId = Ur.Id AND UrO.Sira = 1
left outer join UretimIstasyon UrI on UrI.UrOId = UrO.Id
left outer join ReceteOperasyon RcO on UrO.RcOId = RcO.Id
left outer join ReceteAna RcA on UrO.RcAId = RcA.Id  where  UF.Id='{id}'";
        return sql;
    }
    public static string GetInsertSqlCode()
    {
        string sql = @"  IF EXISTS
  (SELECT * FROM dbo.UretimStokFis  WHERE Id = @Id)
    UPDATE dbo.UretimStokFis SET
      UrId = @UrId,
      Tarih = @Tarih,
      Durumu = @Durumu,
      EvrakNo = @EvrakNo,
      BelgeNo = @BelgeNo,
      Personel = @Personel,
      KayitEden = @KayitEden, 
      KayitTarihi = @KayitTarihi,
      Degistiren = @Degistiren,
      DegistirmeTarihi = @DegistirmeTarihi  
    WHERE Id = @Id
  ELSE
    INSERT INTO dbo.UretimStokFis  (
      Id,
      UrId,
      Tarih,
      Durumu,  
      EvrakNo,  
      BelgeNo,  
      Personel, 
      KayitEden,
      KayitTarihi,
      Degistiren, 
      DegistirmeTarihi  
     )
    VALUES(
      @Id,
      @UrId,
      @Tarih,
      @Durumu,  
      @EvrakNo,  
      @BelgeNo,  
      @Personel, 
      @KayitEden,
      @KayitTarihi,
      @Degistiren,
      @DegistirmeTarihi  
      );";
        return sql;
    }
}