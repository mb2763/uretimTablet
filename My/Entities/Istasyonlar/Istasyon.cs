using My.Core;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace My.Entities.Istasyonlar;
[Table("IstasyonKarti")]
public class Istasyon
{
    [Key] public Guid? Id { get; set; } 
    public string IstasyonKodu { get; set; }
    public string IstasyonAdi { get; set; }
    public string Operasyon { get; set; }
    public string OperasyonAdi { get; set; }
    public bool KaliteKontrol { get; set; }
    public bool Fason { get; set; }
    public string FasonCariKodu { get; set; }
    public string FasonCariAdi { get; set; }
    public Istasyon()
    {
        Id = MyGuid.NewGuid();
    }

    public static string GetSelectSqlCode(string sorgu)
    {
        string sql = @"select * from IstasyonKarti" + sorgu;
        return sql;
    }
     public static string GetSelectIstKoduSqlCode(string sorgu)
    {
        string sql = @"select IstasyonKodu from IstasyonKarti " + sorgu + " ORDER BY IstasyonKodu ";
        return sql;
    }
    public static string GetSelectSqlCodeById(Guid id)
    {
        string sql = @"select * from IstasyonKarti where Id='" + id + "'";
        return sql;
    }
  

}
