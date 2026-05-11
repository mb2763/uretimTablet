using DevExpress.Blazor;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using My.Blazor.Compenents;
using MyUI.Helpers;

namespace MyUI.Pages.StokPages;

public partial class Pop_StokSelect {


    public bool AcilisBitti { get; set; }

    public async Task ShowForm( ) {
        AcilisBitti = false; 
        ShowPopup = true;
        await Task.Delay(300); 
        AcilisBitti = true;
        this.StateHasChanged();
    }
    private async Task GetDataList(string sorgu2 = "") {
        if (!string.IsNullOrEmpty(sorgu2)) {
            Sorgu = sorgu2;
        }
        string sql = $" where  1 =  1 ";

        var prc = Sorgu.MikroSorguParcala();
        if (prc.Parcalandi == false) {
            if (!string.IsNullOrEmpty(Sorgu)) {
                sql = sql + " and (S.sto_kod like ('%" + Sorgu + "%' ) or S.sto_isim like ('%" + Sorgu + "%' ))";
            }
        } else {
            if (!prc.bas.IsNullOrEmpty()) {
                sql = sql + " and (S.sto_kod like ('" + prc.bas + "%' ) or S.sto_isim like ('" + prc.bas + "%' ))";
            }
            if (!prc.son.IsNullOrEmpty()) {
                sql = sql + " and (S.sto_kod like ('%" + prc.son + "' ) or S.sto_isim like ('%" + prc.son + "' ))";

            }
            foreach (var x in prc.orta) {
                if (!string.IsNullOrEmpty(x)) {
                    sql = sql + " and (S.sto_kod like ('%" + x + "%' ) or S.sto_isim like ('%" + x + "%' ))";
                }
            }
        }
        string orderby = " ORDER BY S.sto_isim ";
        var rs = await service.GetMikroStokList(sql + orderby);
        if (!rs.Success) {
            MesajHata(rs.Message);
            return;
        }
        data = rs.Data;

        PageHeader = "Stok Seç (Kayit Sayisi : " + data.Count + " )";
        PageCountAyarla();
        this.StateHasChanged();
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
            if (_ShowPopup == value)
                return;
            _ShowPopup = value;
            ShowPopupChanged.InvokeAsync(value);
        }
    }
    private bool _ShowPopup;


    private IGrid? myGrid { get; set; }
    private int PageSize { get; set; } = 50;
    private int ActivePageIndex { get; set; } = -1;
    private int PageCount { get; set; } = 0;

    private void Grid_RowDoubleClick(GridRowClickEventArgs e)
        {
        //mesaj = $"The row double clicked {e.VisibleIndex} . value is '{e.Grid.GetRowValue(e.VisibleIndex, "CariKodu")}'. ";
        SelectData();
        }
    private void Grid_RowClick(GridRowClickEventArgs e)
        {
        Row_Click();
        }
    private void WindowButtonClick(bool OkOrCancel)
        {
        if (OkOrCancel)
            {
            SelectData();
            }
        else
            {
            CancelData();
            }
        }
    private async void TxtAra_KeyDown(KeyboardEventArgs e)
        {
        if (e.Key == "Enter" || e.Key == "F10")
            {
            string stkod = Sorgu;
            await GetDataList(stkod);
            }
        }

    private async void BtnAra_Click()
        {
        await GetDataList();
        }
    DateTime? sonClick = null;
    TimeSpan? msec; double? fark = 0;
    private void Row_Click()
        {
        if (sonClick != null)
            {
            msec = DateTime.Now - sonClick;
            fark = msec?.TotalMilliseconds; sonClick = DateTime.Now;
            if (fark > 100 && fark < 700)
                {
                SelectData(); ;
                }
            }
        else { sonClick = DateTime.Now; }
        }
    /**/



    private GridContextMenuContainer ContextMenuContainer { get; set; }

    private async Task Grid_LayoutAutoLoading(GridPersistentLayoutEventArgs e)
        {
        e.Layout = await LoadLayoutFromLocalStorageAsync();
        }
    private async Task Grid_LayoutAutoSaving(GridPersistentLayoutEventArgs e)
        {
        await SaveLayoutToLocalStorageAsync(e.Layout);
        }
    private async Task<GridPersistentLayout> LoadLayoutFromLocalStorageAsync()
        {
        try
            {
            var json = await JSRuntime.InvokeAsync<string>("localStorage.getItem", GridKayitAdi);
            return System.Text.Json.JsonSerializer.Deserialize<GridPersistentLayout>(json);
            }
        catch
            {
            // Mute exceptions
            return null;
            }
        }
    private async Task SaveLayoutToLocalStorageAsync(GridPersistentLayout layout)
        {
        try
            {
            var json = System.Text.Json.JsonSerializer.Serialize(layout);
            await JSRuntime.InvokeVoidAsync("localStorage.setItem", GridKayitAdi, json);
            }
        catch
            {
            // Mute exceptions
            }
        }

    private async Task RemoveLayoutFromLocalStorageAsync()
        {
        try
            {
            await JSRuntime.InvokeVoidAsync("localStorage.removeItem", GridKayitAdi);
            }
        catch
            {
            // Mute exceptions
            }
        }
    private async Task ReloadPageButton_ClickAsync()
        {
        await JSRuntime.InvokeVoidAsync("location.reload");
        }
    private async Task ResetLayoutButton_ClickAsync()
        {
        await RemoveLayoutFromLocalStorageAsync();
        await JSRuntime.InvokeVoidAsync("location.reload");
        }


    private void Grid_CustomizeElement(GridCustomizeElementEventArgs e)
        {
        if (GridContextMenuHelper.IsContextMenuElement(e.ElementType))
            {
            e.Attributes["oncontextmenu"] = EventCallback.Factory.Create<MouseEventArgs>(
                this,  async mArgs => await ContextMenuContainer.Grid_ContextMenu(e, mArgs)   ); 
            }
        if (e.ElementType == GridElementType.DataRow && e.VisibleIndex % 2 == 1)
            {
            e.CssClass = "alt-item";
            }
         
        }
    private IEnumerable<GridSearchTextParseMode> SearchTextParseModes { get; } = Enum.GetValues<GridSearchTextParseMode>();
    private GridSearchTextParseMode CurrentSearchTextParseMode { get; set; } = GridSearchTextParseMode.GroupWordsByAnd;
    }
