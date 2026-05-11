using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.InteropServices;

namespace My.Entities.IstasyonTakipler;

[Table("AciklamaDeger")]
public class AciklamaDeger {
    [Key] public Guid? Id { get; set; }
    public string Modul { get; set; } // ReceteAciklama
    public string Kodu { get; set; }
    public int Sira { get; set; }
    public string Deger1 { get; set; }
    public string Deger2 { get; set; }
    public string Deger3 { get; set; }
    public string EntKodu { get; set; }
    public Guid? EntId { get; set; } // ReceteId


    public static string GetSelectSqlCode(string sorgu) {
        string sql = @" select * from AciklamaDeger " + sorgu;
        return sql;
    }
    public static string GetSelectSqlCodeById(Guid id) {
        string sql = @"select * from AciklamaDeger where Id='" + id + "'";
        return sql;
    }
    public static string GetSelectSqlCodeEntId(Guid id) {
        string sql = @"select * from AciklamaDeger where EntId='" + id + "'";
        return sql;
    }
    public static string GetSelectSqlCodeUrIId(Guid urIId) {
        string sql = @"SELECT AC.*   FROM AciklamaDeger   AC 
 LEFT OUTER JOIN UretimIstasyon UrI ON  AC.EntId = UrI.RcAId   
WHERE UrI.Id=   '" + urIId + "'";
        return sql;
    }
    public static string GetDeleteSqlCodeById(Guid? id) {
        string sql = $@"Delete FROM AciklamaDeger  where Id='{id}'";
        return sql;
    }



    [ComVisible(true)]
    public AciklamaDeger Clone() {
        return (AciklamaDeger)MemberwiseClone();
    }
}

