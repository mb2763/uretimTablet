using DevExpress.Blazor;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using My.Blazor.Compenents;
using My.Entities.IstasyonTakipler;

namespace MyUI.Pages.IstasyonTakipler;

public partial class Pop_IstasyonAktifIslemStokFireList {

    public bool AcilisBitti { get; set; }

    public async Task ShowForm(Guid? id) {
        AcilisBitti = false;
        Id = id;
        GetDataList();
        ShowPopup = true; 
        await Task.Delay(300);
        AcilisBitti = true;
        this.StateHasChanged();
    }
    async void GetDataList() {
        var rs = await mng.GetStokHareketDetayList($" where  IstHD.IstHrId ='{Id}' and IstHD.Turu ='{IstasyonTakipHareketDetayTuru.FireStokGiris.ToString()}' ");
        if (!rs.Success) {
            MesajHata(rs.Message);
            return;
        }
        Models = rs.Data;
        StateHasChanged();
    }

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


    private IGrid? myGrid { get; set; }

    private void Grid_RowDoubleClick(GridRowClickEventArgs e) {

    }
    private void Grid_RowClick(GridRowClickEventArgs e) {

    }
    /**/


    private GridContextMenuContainer? ContextMenuContainer { get; set; }
    private async Task Grid_LayoutAutoLoading(GridPersistentLayoutEventArgs e) {
        e.Layout = await LoadLayoutFromLocalStorageAsync(GridKayitAdi);
    }
    private async Task Grid_LayoutAutoSaving(GridPersistentLayoutEventArgs e) {
        await SaveLayoutToLocalStorageAsync(e.Layout, GridKayitAdi);
    }
    private void Grid_CustomizeElement(GridCustomizeElementEventArgs e) {
        if (GridContextMenuHelper.IsContextMenuElement(e.ElementType)) {
            if (ContextMenuContainer != null)
                e.Attributes["oncontextmenu"] = EventCallback.Factory.Create<MouseEventArgs>(
                this,
                async mArgs => await ContextMenuContainer.Grid_ContextMenu(e, mArgs)
            );
        }
    }


    private async Task<GridPersistentLayout?> LoadLayoutFromLocalStorageAsync(string GridKayitAdi) {
        try {
            var json = await JSRuntime.InvokeAsync<string>("localStorage.getItem", GridKayitAdi);
            return System.Text.Json.JsonSerializer.Deserialize<GridPersistentLayout>(json);
        }
        catch {
            // Mute exceptions
            return null;
        }
    }
    private async Task SaveLayoutToLocalStorageAsync(GridPersistentLayout layout, string GridKayitAdi) {
        try {
            var json = System.Text.Json.JsonSerializer.Serialize(layout);
            await JSRuntime.InvokeVoidAsync("localStorage.setItem", GridKayitAdi, json);
        }
        catch {
            // Mute exceptions
        }
    }
}
