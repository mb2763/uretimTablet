using My.Entities.Ayarlar;

namespace My.Business.Managers;
public class SiteAyarManager {
    public SiteAyarModel SiteAyari { get; set; }
    public SiteAyarManager(SiteAyarModel siteAyari) {
        SiteAyari = siteAyari;
    }



}

