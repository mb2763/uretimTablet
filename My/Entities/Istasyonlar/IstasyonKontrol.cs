using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace My.Entities.Istasyonlar;

[Table("IstasyonKontrol")]
public class IstasyonKontrol {

    [Key] public Guid? Id { get; set; }
    public string IstasyonKodu { get; set; }
    public DateTime? Tarih { get; set; }
    public string ReceteKodu { get; set; }
    public string ReceteAdi { get; set; }
    public double Miktar { get; set; }
    public string KayitEden { get; set; }
    public DateTime? KayitTarihi { get; set; }
    public string Aciklama { get; set; }

    public static string GetSelectSqlCode(string sorgu) {
        string sql = @" select * from IstasyonKontrol " + sorgu;
        return sql;
    }
    public static string GetSelectSqlCodeById(Guid id) {
        string sql = @"select * from IstasyonKontrol where Id='" + id + "'";
        return sql;
    }
    public static string GetDeleteSqlCodeById(Guid? id) {
        string sql = $@"Delete FROM IstasyonKontrol  where Id='{id}'";
        return sql;
    }
    public static string GetInsertSqlCode() {

        string sql = @"  IF EXISTS  (SELECT * FROM dbo.IstasyonKontrol  WHERE Id = @Id)
    UPDATE dbo.IstasyonKontrol SET 
      IstasyonKodu =@IstasyonKodu , 
      Tarih =@Tarih , 
      ReceteKodu =@ReceteKodu ,
      ReceteAdi =@ReceteAdi , 
      Miktar =@Miktar , 
      KayitEden =@KayitEden ,
      KayitTarihi =@KayitTarihi ,
      Aciklama =@Aciklama 
    WHERE Id = @Id
  ELSE
    INSERT INTO dbo.IstasyonKontrol  ( 
      Id , 
      IstasyonKodu ,  
      Tarih , 
      ReceteKodu ,
      ReceteAdi , 
      Miktar , 
      KayitEden,KayitTarihi,Aciklama
     )
    VALUES( 
       @Id , 
       @IstasyonKodu ,  
       @Tarih , 
       @ReceteKodu ,
       @ReceteAdi , 
       @Miktar ,  
       @KayitEden,@KayitTarihi  ,@Aciklama
      );";
        return sql;
    }

}
