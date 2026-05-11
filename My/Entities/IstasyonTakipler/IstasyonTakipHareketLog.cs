

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace My.Entities.IstasyonTakipler;

[Table("IstasyonTakipHareketLog")]

public class IstasyonTakipHareketLog {
    [Key] public Guid? Id { get; set; }
    public Guid? IstHrId { get; set; }
    public Guid UrId { get; set; }
    public Guid? UrIId { get; set; }
    public DateTime? Tarih { get; set; }
    public string Turu { get; set; }
    public string Kodu { get; set; }
    public string Aciklama { get; set; }
    public string KayitEden { get; set; }
    public DateTime? KayitTarihi { get; set; }
    public static string GetSelectSqlCode(string sorgu) {
        string sql = @" select * from IstasyonTakipHareketLog " + sorgu;
        return sql;
    }
    public static string GetSelectSqlCodeById(Guid id) {
        string sql = @"select * from IstasyonTakipHareketLog where Id='" + id + "'";
        return sql;
    }
    public static string GetDeleteSqlCodeById(Guid? id) {
        string sql = $@"Delete FROM IstasyonTakipHareketLog  where Id='{id}'";
        return sql;
    }
    public static string GetInsertSqlCode() {

        string sql = @"  IF EXISTS  (SELECT * FROM dbo.IstasyonTakipHareketLog  WHERE Id = @Id)
    UPDATE dbo.IstasyonTakipHareketLog SET
      IstHrId =@IstHrId ,
      UrId =@UrId , 
      UrIId =@UrIId , 
      Tarih =@Tarih ,
      Turu =@Turu ,
      Kodu =@Kodu ,
      Aciklama =@Aciklama , 
      KayitEden =@KayitEden ,
      KayitTarihi =@KayitTarihi 
    WHERE Id = @Id
  ELSE
    INSERT INTO dbo.IstasyonTakipHareketLog  ( 
      Id ,
      IstHrId ,
      UrId , 
      UrIId , 
      Tarih ,
      Turu ,
      Kodu ,
      Aciklama ,
      KayitEden,
      KayitTarihi
     )
    VALUES( 
       @Id ,
       @IstHrId ,
       @UrId , 
       @UrIId , 
       @Tarih , 
       @Turu ,
       @Kodu ,
       @Aciklama ,
       @KayitEden,
       @KayitTarihi  
      );";
        return sql;
    }

}
