using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace MyUI.Pages.IstasyonMalKabulPages;

public partial class MalKabulKontrolStokPopupPage {
    /**/

    [Parameter]
    public string Sorgu { get; set; } = "";
    [Parameter]
    public EventCallback<bool> ShowPopupChanged { get; set; }

    [Parameter]
    public bool ShowPopup {
        get => _ShowPopup;
        set {
            if (_ShowPopup == value) return;
            _ShowPopup = value;
            ShowPopupChanged.InvokeAsync(value);
        }
    }
    private bool _ShowPopup;




    private void WindowButtonClick(bool OkOrCancel) {
        if (OkOrCancel) {
            SelectData();
        }
        else {
            CancelData();
        }
    }
    private async void TxtAra_KeyDown(KeyboardEventArgs e) {
        if (e.Key == "Enter" || e.Key == "F10") {
            await GetDataList();
        }
    }

    private async void BtnAra_Click() {
        await GetDataList();
    }










}
