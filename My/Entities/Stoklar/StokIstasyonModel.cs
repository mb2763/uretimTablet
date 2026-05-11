namespace My.Entities.Stoklar;
public class StokIstasyonModel {
    public StokIstasyonModel Clone() {
        return (StokIstasyonModel)MemberwiseClone();
    }
    public Guid? Id { get; set; }
    public string StokKodu { get; set; }
    public string StokAdi { get; set; }
    public string Birim { get; set; }
    public double Miktar { get; set; }
    public string IstasyonKodu { get; set; }
    public string IstasyonAdi { get; set; }
    public StokIstasyonModel() {
        Id = Guid.Empty;
        StokKodu = "";
        StokAdi = "";
        Birim = "";
        Miktar = 0;
        IstasyonKodu = "";
        IstasyonAdi = "";
    }
}
