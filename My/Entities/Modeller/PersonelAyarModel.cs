using My.Entities.Personeller;

namespace My.Entities.Modeller;
public class PersonelAyarModel : Personel {

    public string AdiSoyadi = "";
    public PersonelAyarModel() {
        Id = Guid.Empty;
        Kodu = "";
        Adi = "";
        Soyadi = "";
        Sifre = "";
        Yetkili = false;
        Admin = false;
        IstasyonPersoneli = false;
        IstasyonKodu = "";
    } 
    public void AyarlarYenile() {

    } 
    public PersonelAyarModel Clone() {
        return (PersonelAyarModel)MemberwiseClone();
    }
    public void SetPersonel(Personel personel) {
        Id = personel.Id;
        Kodu = personel.Kodu;
        Adi = personel.Adi;
        Soyadi = personel.Soyadi;
        Sifre = personel.Sifre;
        Yetkili = personel.Yetkili;
        Admin = personel.Admin;
        IstasyonPersoneli = personel.IstasyonPersoneli;
        IstasyonKodu = personel.IstasyonKodu;
        if (Admin) { 
            Yetkili = true;
        }

        AdiSoyadi = Adi + " " + Soyadi;
    }
}

