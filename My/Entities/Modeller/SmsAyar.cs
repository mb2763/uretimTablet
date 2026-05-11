using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace My.Entities.Modeller;
public class SmsAyar {
    [Key] public Guid? Id { get; set; }
    public string KullaniciKodu { get; set; }
    public string Sifre { get; set; }
    public string Baslik { get; set; }
    public string GunderimUrl { get; set; }
    public string RaporUrl { get; set; }

    public SmsAyar() {
        GunderimUrl = "https://api.netgsm.com.tr/sms/send/xml";
        RaporUrl = "https://api.netgsm.com.tr/sms/report";
    }
    public SmsAyar Clone() {

        return (SmsAyar)MemberwiseClone();
    }
    public static string GetSelectSqlCode(string sorgu) {
        string sql = @"select * from SmsAyar " + sorgu;
        return sql;
    }

    //public SmsSettings( ) {

    //} 
    //public SmsSettings(string kullaniciKodu, string sifre, string header,
    //    string sendxmlUrl = "https://api.netgsm.com.tr/sms/send/xml", string reportUrl = "https://api.netgsm.com.tr/sms/report") {
    //    KullaniciKodu = kullaniciKodu;
    //    Sifre = sifre;
    //    Header = header;
    //    SendXmlUrl = sendxmlUrl;
    //    ReportUrl = reportUrl;
    //}


}
