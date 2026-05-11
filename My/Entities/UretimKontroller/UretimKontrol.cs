using My.Core;
using My.Entities.IstasyonTakipler;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.InteropServices;

namespace My.Entities.UretimKontroller;
[Table("UretimKontrol")]
public class UretimKontrol
{
    public UretimKontrol()
    {
        Id = MyGuid.NewGuid();
    }
    [Key] public Guid? Id { get; set; }
    public Guid? UrId { get; set; }
    public Guid? UrIId { get; set; }
    public Guid? IstHrId { get; set; }
    public string Turu { get; set; }
    public DateTime? Tarih { get; set; }
    public string IstasyonKodu { get; set; }
    public string IstasyonAdi { get; set; }
    public string StokKodu { get; set; }
    public string StokAdi { get; set; }
    public double OlcumDegeri { get; set; }
    public double OlcumDegeri2 { get; set; }
    public double OlcumDegeri3 { get; set; }
    public double OlcumDegeri4 { get; set; }
    public double OlcumDegeri5 { get; set; }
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
    public bool HataliGiris { get; set; }
    public string Aciklama { get; set; }
    public string KayitEden { get; set; }
    public DateTime? KayitTarihi { get; set; }
    public string Degistiren { get; set; }
    public DateTime? DegistirmeTarihi { get; set; }



    public void SetHareket(IstasyonTakipHareket hrk)
    {
        UrId = hrk.UrId;
        UrIId = hrk.UrIId;
        IstHrId = hrk.Id;
        IstasyonKodu = hrk.IstasyonKodu;
        IstasyonAdi = hrk.IstasyonAdi;
        StokKodu = hrk.StokKodu;
        StokAdi = hrk.StokAdi;
        OlcumDegeriMin = hrk.OlcumDegeriMin;
        OlcumDegeriMax = hrk.OlcumDegeriMax;
        OlcumDegeriMin2 = hrk.OlcumDegeriMin2;
        OlcumDegeriMax2 = hrk.OlcumDegeriMax2;
        OlcumDegeriMin3 = hrk.OlcumDegeriMin3;
        OlcumDegeriMax3 = hrk.OlcumDegeriMax3;
        OlcumDegeriMin4 = hrk.OlcumDegeriMin4;
        OlcumDegeriMax4 = hrk.OlcumDegeriMax4;
        OlcumDegeriMin5 = hrk.OlcumDegeriMin5;
        OlcumDegeriMax5 = hrk.OlcumDegeriMax5;
    }

    [ComVisible(true)]
    public UretimKontrol Clone()
    {
        return (UretimKontrol)MemberwiseClone();
    }
    public static string GetSelectSqlCode(string sor = "")
    {
        string sql = @"SELECT * FROM UretimKontrol  WITH (NOLOCK) " + sor;
        return sql;
    }
    public static string GetSelectSqlCodeById(Guid? id)
    {
        string sql = $@"SELECT * FROM UretimKontrol  WITH (NOLOCK) where Id='{id}'";
        return sql;
    }
    public static string GetDeleteSqlCodeById(Guid? id)
    {
        string sql = $@"Delete FROM UretimKontrol  where Id='{id}'";
        return sql;
    }
    public static string GetInsertSqlCode()
    {
        string sql = @"  IF EXISTS
  (SELECT * FROM dbo.UretimKontrol  WHERE  Id = @Id)
    UPDATE dbo.UretimKontrol SET
      Turu = @Turu,
      Tarih = @Tarih,
      IstasyonKodu = @IstasyonKodu,
      IstasyonAdi = @IstasyonAdi,
      StokKodu = @StokKodu,
      StokAdi = @StokAdi,
      OlcumDegeri = @OlcumDegeri, 
      OlcumDegeri2 = @OlcumDegeri2, 
      OlcumDegeri3 = @OlcumDegeri3, 
      OlcumDegeriMin = @OlcumDegeriMin, 
      OlcumDegeriMax = @OlcumDegeriMax, 
      OlcumDegeriMin2 = @OlcumDegeriMin2, 
      OlcumDegeriMax2 = @OlcumDegeriMax2, 
      OlcumDegeriMin3 = @OlcumDegeriMin3, 
      OlcumDegeriMax3 = @OlcumDegeriMax3,  
      OlcumDegeriMin4 = @OlcumDegeriMin4, 
      OlcumDegeriMax4 = @OlcumDegeriMax4,  
      OlcumDegeriMin5 = @OlcumDegeriMin5, 
      OlcumDegeriMax5 = @OlcumDegeriMax5, 
      HataliGiris = @HataliGiris, 
      Aciklama = @Aciklama,
      KayitEden = @KayitEden,
      KayitTarihi = @KayitTarihi,
      Degistiren = @Degistiren,
      DegistirmeTarihi = @DegistirmeTarihi,
      UrId = @UrId,
      UrIId = @UrIId, 
      IstHrId = @IstHrId   
    WHERE Id = @Id
  ELSE
    INSERT INTO dbo.UretimKontrol  ( 
      Id,
      Turu,
      Tarih,
      IstasyonKodu,  
      IstasyonAdi,
      StokKodu,
      StokAdi, 
      OlcumDegeri,
      OlcumDegeri2,
      OlcumDegeri3,
      OlcumDegeriMin,
      OlcumDegeriMax,
      OlcumDegeriMin2,
      OlcumDegeriMax2,
      OlcumDegeriMin3,
      OlcumDegeriMax3,
      OlcumDegeriMin4,
      OlcumDegeriMax4,
      OlcumDegeriMin5,
      OlcumDegeriMax5,
      
      HataliGiris, 
      Aciklama,
      KayitEden,
      KayitTarihi,
      Degistiren,
      DegistirmeTarihi,
      UrId,
      UrIId,
      IstHrId  
      )
    VALUES( 
      @Id,
      @Turu,
      @Tarih,
      @IstasyonKodu,  
      @IstasyonAdi,
      @StokKodu,
      @StokAdi, 
      @OlcumDegeri,
      @OlcumDegeri2,
      @OlcumDegeri3,
      @OlcumDegeriMin,
      @OlcumDegeriMax,
      @OlcumDegeriMin2,
      @OlcumDegeriMax2,
      @OlcumDegeriMin3,
      @OlcumDegeriMax3,
      @OlcumDegeriMin4,
      @OlcumDegeriMax4,
      @OlcumDegeriMin5,
      @OlcumDegeriMax5,
      @HataliGiris, 
      @Aciklama,
      @KayitEden,
      @KayitTarihi,
      @Degistiren,
      @DegistirmeTarihi,
      @UrId,
      @UrIId,
      @IstHrId 
      );";
        return sql;
    }



}
