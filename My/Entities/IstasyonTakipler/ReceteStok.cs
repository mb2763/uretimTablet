using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;

namespace My.Entities.IstasyonTakipler;
public class ReceteStok {
    [Key] public Guid? Id { get; set; }
    public string StokKodu { get; set; }
    public string StokAdi { get; set; }
    public string Renk { get; set; }
    public string Beden { get; set; }
    public string Ebat { get; set; }
    public string Gram { get; set; }
    public string Olcu { get; set; }
    public double Miktar { get; set; }
    public Guid? RcAId { get; set; }
    public Guid? RcDId { get; set; }

    [ComVisible(true)]
    public ReceteStok Clone() {
        return (ReceteStok)MemberwiseClone();
    }

    public static string GetSelectSqlCode(string sorgu) {
        string sql = $@"  SELECT * FROM ReceteStok RS LEFT OUTER JOIN ReceteAna RA ON RS.RcAId = RA.Id {sorgu} ";
        return sql;
    }

    public static string GetSelectSqlCodeByReceteKodu(string ReceteKodu) {
        string sql = $@"  SELECT * FROM ReceteStok RS 
        LEFT OUTER JOIN ReceteAna RA ON RS.RcAId = RA.Id  WHERE RA.ReceteKodu  ='{ReceteKodu}' ";
        return sql;
    }
    public static string GetSelectSqlCodeByReceteKoduBedenli(string ReceteKodu) {
        string sql = $@"  SELECT RS.Id, RS.StokKodu, RS.StokAdi, RS.RcAId, RS.RcDId, RS.Ebat, RS.Gram, RS.Olcu,Rs.Renk,RS.Beden,coalesce(RS.Miktar,0 ) AS Miktar 
          FROM  ReceteStok RS  LEFT OUTER JOIN ReceteAna RA ON RS.RcAId = RA.Id  WHERE RA.ReceteKodu  ='{ReceteKodu}'  
          UNION ALL
          SELECT RS.Id, RS.StokKodu, RS.StokAdi, RS.RcAId, RS.RcDId, RS.Ebat, RS.Gram, RS.Olcu,'' AS Renk, RSRB.Kodu AS Beden ,coalesce(RSRB.Miktar,0) AS Miktar FROM ReceteStokRenkBeden RSRB
          LEFT OUTER JOIN ReceteStok RS ON RSRB.RcSTId=RS.Id 
          LEFT OUTER JOIN ReceteAna RA ON RSRB.RcAId = RA.Id  WHERE RSRB.Turu ='Beden' and RA.ReceteKodu  ='{ReceteKodu}'  ";
        return sql;
    }


}
