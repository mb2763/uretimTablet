using Microsoft.AspNetCore.Components;
using My.Entities.IstasyonTakipler;

namespace MyUI.Pages.Fisler {
    public partial class Pop_FireVeSarfCikisFisi {
        public bool AcilisBitti { get; set; }

        public async Task ShowForm(IstasyonTakipHareketDetayTuru fisTuru ) {
            AcilisBitti = false;
            FisTuru = fisTuru;
            ShowPopup = true;
            Model = new IstasyonTakipHareketDetay();
            Model.Turu = _FisTuru.ToString();
            _fireSebep = "";
            _aciklama = "";
            pageHeader = FisTuru.ToString();
            userCode = PersonelManager.Personel.Kodu; 
            await Task.Delay(100);  
            this.StateHasChanged(); 
            await Task.Delay(300);
            await frmIstHrkSec.ShowForm(); 
            _ButonGizle = false;
            this.StateHasChanged();
            AcilisBitti = true;

        }


        [Parameter]
        public EventCallback<bool> ShowPopupChanged { get; set; }
        private bool _ShowPopup;
        private bool _ButonGizle = false;
        [Parameter]
        public bool ShowPopup {
            get => _ShowPopup;
            set {
                if (_ShowPopup == value)
                    return;
                _ShowPopup = value;
                ShowPopupChanged.InvokeAsync(value); 
            }
        }
        [Parameter]
        public EventCallback<IstasyonTakipHareketDetayTuru> FisTuruChanged { get; set; }

        [Parameter]
        public IstasyonTakipHareketDetayTuru FisTuru {
            get => _FisTuru;
            set {
                if (_FisTuru == value)
                    return;
                _FisTuru = value;
                FisTuruChanged.InvokeAsync(value);
            }
        }
        public IstasyonTakipHareketDetayTuru _FisTuru { get; set; }

    }
}
