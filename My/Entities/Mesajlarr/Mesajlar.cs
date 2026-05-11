using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.InteropServices;

namespace My.Entities.Mesajlarr;
[Table("Mesajlar")]
public class Mesajlar {
    [Key] public Guid? Id { get; set; }
    public string Modul { get; set; }
    public string Kodu { get; set; }
    public string Personel { get; set; }
    public string Mesaj { get; set; }
    public DateTime? Tarihi { get; set; }
    public DateTime? BitisTarihi { get; set; }
    [ComVisible(true)]
    public Mesajlar Clone() {
        return (Mesajlar)MemberwiseClone();
    }

    public static string GetSelectSqlCode(string sorgu) {
        string sql = @"select * from Mesajlar " + sorgu;
        return sql;
    }
}
