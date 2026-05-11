using Blazored.Toast.Services; 
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using My.Blazor.Compenents;
using My.Business.Managers;
namespace MyUI.Pages.BasePages;

public class BasePage : ComponentBase
    {
    [Inject]
    public virtual IJSRuntime JSRuntime { get; set; }
    [Inject]
    public virtual IToastService Toast { get; set; }
    [Inject]
    public virtual NavigationManager Nav { get; set; }

    [Inject]
    public virtual HttpClient Http { get; set; }
    [Inject]
    public virtual SiteAyarManager AyarManager { get; set; }
    [Inject]
    public virtual PersonelYetkiManager PersonelManager { get; set; }

  
    public bool IsMobile { get; set; } = false;
  
    public bool IsLoaded = true;
    public MyMessageBoxPop? MsgBox { get; set; }
   
    public bool MsgBoxShowCancelButton { get; set; } = false;
    public void MesajHataToast(string mesaj, string baslik = "") {
        Toast.ShowError(mesaj, settings => { settings.Timeout = 5; settings.PauseProgressOnHover = true; });
    }
    public void MesajBilgiToast(string mesaj, string baslik = "") {
         
        Toast.ShowInfo(mesaj, settings => { settings.Timeout = 5; settings.PauseProgressOnHover = true; });
    }
    public async void MesajHata(string mesaj, string baslik = "Hata") {
        if (MsgBox == null) return;
        MsgBoxShowCancelButton = false;
        var rs = await MsgBox.ShowAsync(mesaj, baslik);
    }
    public async void MesajBilgi(string mesaj, string baslik = "Bilgi") {
        if (MsgBox == null) return;
        MsgBoxShowCancelButton = false;
        var rs = await MsgBox.ShowAsync(mesaj, baslik);
    }
    public async Task<bool> MesajSor(string mesaj, string baslik = "Onay") {

        if (MsgBox == null) return false;
        MsgBoxShowCancelButton = true;
        var rs = await MsgBox.ShowAsync(mesaj, baslik);
        return rs;
    }

    public static string[] RowHeights(params string[] rowHeights)
        {
        return rowHeights;
        }

    public static string[] ColumnWidths(params string[] columnWidths)
        {
        return columnWidths;
        }
    public void AnaSayfayaGit()
        {
        Nav.NavigateTo("/", false);

        this.StateHasChanged();
        }

    public async Task<bool> LocalStorageKaydet<T>(string user, string storageKey, T data) {
        try {
            var json = System.Text.Json.JsonSerializer.Serialize(data);
            await JSRuntime.InvokeVoidAsync("localStorage.setItem", storageKey, json);
            return true;
            }
        catch {
            return false;
            }
        }
    public async Task<T> LocalStorageYukle<T>(string user, string storageKey) {
        try {
            var json = await JSRuntime.InvokeAsync<string>("localStorage.getItem", storageKey);
            var dt = System.Text.Json.JsonSerializer.Deserialize<T>(json);
            return dt;
            }
        catch {
            // Mute exceptions
            return default;
            }
        }
    public async Task<bool> LocalStorageSil(string user, string storageKey) {

        try {
            await JSRuntime.InvokeVoidAsync("localStorage.removeItem", storageKey);
            return true;
            }
        catch {
            return false;
            }
        }
    }
