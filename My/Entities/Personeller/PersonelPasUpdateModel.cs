
namespace My.Entities.Personeller;
public class PersonelPasUpdateModel
    {
    public Guid PerGuid { get; set; }
    public string PerKodu { get; set; }
    public string PerAdi { get; set; }
    public string PerSoyadi { get; set; }
    public string PerPas { get; set; }

    public static string GetSelectSqlCode()
        {

        string sql = @"SELECT * FROM Personel  WITH (NOLOCK) ";
        return sql;
        }
    public static string GetSelectSqlCodeByPerKodu(string perKodu)
        {

        string sql = @"SELECT * FROM Personel  WITH (NOLOCK) where PerKodu ='" + perKodu + "'";
        return sql;
        }
    public static string GetUpdateSql()
        {
        string sql = @"   UPDATE Personel SET   PerPas = @PerPas   WHERE PerGuid = @PerGuid ";
        return sql;
        }

    public static string Sifrele64(string yazi1, string yazihash)
        {
        try
            {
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
