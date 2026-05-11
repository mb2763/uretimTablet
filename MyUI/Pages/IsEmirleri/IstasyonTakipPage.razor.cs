using DevExpress.Blazor;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using My.Blazor.Compenents;

namespace MyUI.Pages.IsEmirleri;

public partial class   IstasyonTakipPage {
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
    private async void TxtAra_KeyDown(KeyboardEventArgs e) {
        if (e.Key == "Enter") {
            string stkod = Sorgu;
            await GetDataList(stkod);
        }
    }

    private async void BtnAra_Click() {
        await GetDataList();
    }

    private void Grid_RowDoubleClick(GridRowClickEventArgs e) {

    }
    private void Grid_RowClick(GridRowClickEventArgs e) {

    }
    DateTime? sonClick = null;
    TimeSpan? msec; double? fark = 0;
    private void Row_Click() {
        if (sonClick != null) {
            msec = DateTime.Now - sonClick;
            fark = msec?.TotalMilliseconds; sonClick = DateTime.Now;
            if (fark > 100 && fark < 700) {

            }
        }
        else { sonClick = DateTime.Now; }
    }


    /* Grid 1*/

    private IGrid? myGrid { get; set; }
    private GridContextMenuContainer? ContextMenuContainer { get; set; }
    private async Task Grid_LayoutAutoLoading(GridPersistentLayoutEventArgs e) {
        e.Layout = await LoadLayoutFromLocalStorageAsync(GridKayitAdi1);
    }
    private async Task Grid_LayoutAutoSaving(GridPersistentLayoutEventArgs e) {
        await SaveLayoutToLocalStorageAsync(e.Layout, GridKayitAdi1);
    }
    private async Task Grid_ResetLayoutButton_ClickAsync() {
        await RemoveLayoutFromLocalStorageAsync(GridKayitAdi1);
        await JSRuntime.InvokeVoidAsync("location.reload");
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


    /* Grid 1 Sonu*/
     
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
    private async Task RemoveLayoutFromLocalStorageAsync(string GridKayitAdi) {
        try {
            await JSRuntime.InvokeVoidAsync("localStorage.removeItem", GridKayitAdi);
        }
        catch {
            // Mute exceptions
        }
    }
    private async Task ReloadPageButton_ClickAsync() {
        await JSRuntime.InvokeVoidAsync("location.reload");
    }

    private IEnumerable<GridSearchTextParseMode> SearchTextParseModes { get; } = Enum.GetValues<GridSearchTextParseMode>();
    private GridSearchTextParseMode CurrentSearchTextParseMode { get; set; } = GridSearchTextParseMode.GroupWordsByAnd;
}
