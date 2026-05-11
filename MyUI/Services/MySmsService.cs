using My.Business.Personeller;
using My.Business.SmsAyarlar;
using My.Core;
using My.Entities.Istasyonlar;
using My.Entities.IstasyonTakipler;
using My.Entities.Modeller;
using My.Sms.NetGsm;

namespace MyUI.Services;

public class MySmsService {
    ISmsAyarService ayrService;
    My.Sms.NetGsm.NetGsmSmsManager smsManager;
    SmsAyar settings;
    IPersonelService perService;
    public MySmsService(IConfiguration conf, IPersonelService _personelService, ISmsAyarService _ayrService) {
        //settings = conf.GetSection("SmsSettings").Get<SmsAyar>();
        perService = _personelService;
        ayrService = _ayrService;
        GetAyarlar();
    }

    private async void GetAyarlar() {
        var rs = await ayrService.GetSmsAyarList();
        if (rs.Success) {
            settings = rs.Data.FirstOrDefault();
            if (settings == null) return;
            var set = new My.Sms.SmsSettings(settings.KullaniciKodu, settings.Sifre,
           settings.Baslik, settings.GunderimUrl, settings.RaporUrl);
            smsManager = new NetGsmSmsManager(set);
        }
    }

    public async Task<IDataResult<string>> SendSms(IstasyonTakipHareket mdl, IstasyonTakipHareketLog log, IstasyonAciklama? aciklama = null, string personel = "") {
        if (aciklama == null) {
            return new SuccessDataResult<string>("");//yoksa çık
        }
        if (!aciklama.SmsGonder) {
            return new SuccessDataResult<string>("");//yoksa çık
        }
        var rs = await perService.GetPersonelList($" Where SmsGonder= 1 and Gorevi='{aciklama.Gorevi}'");
        if (!rs.Success) {
            return new ErrorDataResult<string>(rs.Message);
        }
        if (rs.Data.Count <= 0) {
            return new SuccessDataResult<string>("");//yoksa çık
        }
        List<string> telLis = new List<string>();
        foreach (var item in rs.Data) {
            if (!string.IsNullOrEmpty(item.CepTel)) {
                var varmi = telLis.Find(c => c == item.CepTel);
                if (string.IsNullOrEmpty(varmi))
                    telLis.Add(item.CepTel.ToString());
            }
        }
        string msj = aciklama.SmsKodu.ToString().Replace("@IstasyonKodu", mdl.IstasyonKodu).Replace("@Personel", personel);
        var rsSms = smsManager.SmsSend(telLis, msj);
        if (!rsSms.Success) {
            return new ErrorDataResult<string>(rsSms.Message);
        }
        return new SuccessDataResult<string>("Sms Gonderildi");
    }
    public async Task<IDataResult<string>> SendSms(string gorevi, string mesaj) {

        var rs = await perService.GetPersonelList($" Where SmsGonder= 1 and Gorevi='{gorevi}'");
        if (!rs.Success) {
            return new ErrorDataResult<string>(rs.Message);
        }
        if (rs.Data.Count <= 0) {
            return new ErrorDataResult<string>("Sms Gönderilecek Personel bulunamadı.");
        }
        List<string> telLis = new List<string>();
        foreach (var item in rs.Data) {
            if (!string.IsNullOrEmpty(item.CepTel)) {
                var varmi = telLis.Find(c => c == item.CepTel);
                if (string.IsNullOrEmpty(varmi))
                    telLis.Add(item.CepTel.ToString());
            }
        }
        string msj = mesaj;
        var rsSms = smsManager.SmsSend(telLis, msj);
        if (!rsSms.Success) {
            return new ErrorDataResult<string>(rsSms.Message);
        }
        return new SuccessDataResult<string>("Sms Gönderi Listesine Eklendi.");
    }
}


