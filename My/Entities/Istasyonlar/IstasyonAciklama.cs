using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.InteropServices;

namespace My.Entities.Istasyonlar;

[Table("IstasyonAciklama")]
public class IstasyonAciklama {
    [Key] public Guid? Id { get; set; }
    public string Modul { get; set; }
    public string Kodu { get; set; }
    public string Deger { get; set; }
    public bool SmsGonder { get; set; }
    public string SmsKodu { get; set; }
    public string Gorevi { get; set; }

    [ComVisible(true)]
    public IstasyonAciklama Clone() {
        return (IstasyonAciklama)MemberwiseClone();
    }
    public static string GetSelectSqlCode(string sorgu) {
        string sql = @"select * from IstasyonAciklama" + sorgu;
        return sql;
    }
}
public enum IstasyonAciklamaModulTuru {
    IstasyonBaslatmaHata,
    IstasyonDurdurmaKodu,
    IstasyonFireSebep
}