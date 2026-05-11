using My.Entities.Istasyonlar;

namespace My.Entities.UretimTalepler;
public class UretimTalepGetModel {
    public string EvrakSeri { get; set; }  // apide iki tane cari kodu var birisi MB.cariVNo diye  ikincisi direk carikod 
    public int EvrakSira { get; set; }
    public string StokKodu { get; set; }
    public string StokAdi { get; set; }
    public double Miktar { get; set; }
    public DateTime? Tarih { get; set; }
    public string Aciklama { get; set; }
    public string IstKodu { get; set; }
    public string IstAdi { get; set; }



    public void SetAciklamaToIstasyon(List<Istasyon> ists) {

        foreach (var i in ists) {
            if (i.IstasyonKodu.Trim() == Aciklama.Trim()) {
                IstKodu = i.IstasyonKodu.Trim();
                IstAdi = i.IstasyonAdi.Trim();
                break;
                }
            }
        }

    }
