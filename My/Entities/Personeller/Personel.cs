using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace My.Entities.Personeller;
[Table("Personel")]
public class Personel {
    [Key] public Guid? Id { get; set; }
    public string Kodu { get; set; }
    public string Adi { get; set; }
    public string Soyadi { get; set; }
    public string Grup { get; set; }
    public string Gorevi { get; set; }
    public bool Yetkili { get; set; }
    public bool Admin { get; set; }
    public string Sifre { get; set; } 
    public bool IstasyonPersoneli { get; set; }
    public string IstasyonKodu { get; set; }
    public string CepTel { get; set; }
    public bool SmsGonder { get; set; }
    public Personel() {

        }
    public Personel(bool temizle) {
        Id = Guid.Empty;
        Kodu = "";
        Adi = "";
        Soyadi = "";
        Sifre = "";
        Yetkili = false;
        Admin = false;
        IstasyonPersoneli = false;
        IstasyonKodu = "";
        CepTel = "";
        SmsGonder = false;
        }
    public static string GetSelectSqlCode() {
        string sql = @"SELECT * FROM Personel  WITH (NOLOCK) ";
        return sql;
        }
    public static string GetSelectSqlCodeNotAdmin(string orderby = " ORDER BY Kodu") {

        string sql = @"SELECT * FROM Personel  WITH (NOLOCK) where (Kodu <> 'Admin' AND Kodu <>'ADMIN' AND Kodu <> 'ADMİN') " + orderby;
        return sql;
        }
    public static string GetSelectSqlCodeByKodu(string kodu) {

        string sql = @"SELECT * FROM Personel WITH (NOLOCK) where Kodu ='" + kodu + "'";
        return sql;
        } 
    public static string GetPassUpdateSql() {
        string sql = @"   UPDATE Personel SET   Sifre = @Sifre   WHERE Id = @Id ";
        return sql;
        }
   

    public static string Sifrele64(string yazi1, string yazihash= "mikroconnect") {
        try {
            string yazi = yazi1 + yazihash;
            System.Security.Cryptography.MD5CryptoServiceProvider MD5şifreleyici = new System.Security.Cryptography.MD5CryptoServiceProvider();
            byte[] baytlar = System.Text.ASCIIEncoding.Default.GetBytes(yazi);
            byte[] hash = MD5şifreleyici.ComputeHash(baytlar);
            double kapasite = (hash.Length * 2 + (hash.Length / (double)8));
            System.Text.StringBuilder sb = new System.Text.StringBuilder((int)kapasite);
            int I;
            var loopTo = hash.Length - 1;
            for (I = 0; I <= loopTo; I++)
                sb.Append(BitConverter.ToString(hash, I, 1));
            return sb.ToString().TrimEnd(new char[] { ' ' });
            }
        catch //(Exception ex)
            {
            return "";
            }
        }
    }
