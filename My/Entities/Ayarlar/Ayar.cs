using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace My.Entities.Ayarlar;
[Table("Ayar")]
public class Ayar {
    [Key] public Guid? Id { get; set; }
    public string Modul { get; set; }
    public string Grup { get; set; }
    public string Kodu { get; set; }
    public string Aciklama { get; set; }
    public string Deger { get; set; }
    public static string GetSelectSqlCode(string sorgu) {
        string sql = @"select * from Ayar " + sorgu;
        return sql;
    }
    public Ayar Clone() {
        return (Ayar)MemberwiseClone();
    }
}
