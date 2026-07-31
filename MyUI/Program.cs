using Blazored.Toast;
using Microsoft.AspNetCore.Authentication.Cookies; 
using Microsoft.EntityFrameworkCore;
using My.Business.DepoStoklar;
using My.Business.Geneller;
using My.Business.Istasyonlar;
using My.Business.IstasyonTakipler;
using My.Business.Managers;
using My.Business.Personeller;
using My.Business.SmsAyarlar;
using My.Business.Stoklar;
using My.Business.UretimKontroller;
using My.Business.UretimStokFisler;
using My.Business.UretimTalepler;
using My.Core;
using My.DataAccess.Data;
using My.Entities.Ayarlar;
using MyUI.Services;


var builder = WebApplication.CreateBuilder(args);
// Add services to the container.
builder.Services.AddRazorPages();
//builder.Services.AddServerSideBlazor();
builder.Services.AddServerSideBlazor().AddHubOptions(options => {
    options.ClientTimeoutInterval = TimeSpan.FromMinutes(10);
    options.EnableDetailedErrors = false;
    options.HandshakeTimeout = TimeSpan.FromSeconds(45);
    options.KeepAliveInterval = TimeSpan.FromSeconds(15);
    // options.MaximumParallelInvocationsPerClient = 2;
    options.MaximumReceiveMessageSize = 1024 * 1024;
    options.StreamBufferCapacity = 10;
}).AddCircuitOptions(options => {
    options.DetailedErrors = true;
});

builder.Services.AddDevExpressBlazor(options => {
    options.BootstrapVersion = DevExpress.Blazor.BootstrapVersion.v5;
    options.SizeMode = DevExpress.Blazor.SizeMode.Medium;
});

builder.Services.AddBlazoredToast();
builder.Services.AddSingleton<MyUI.Services.HelpService>();
var conString = builder.Configuration.GetConnectionString("programconnection");

  

builder.Services.AddDbContext<MyDbContext>(options => {
    options.UseSqlServer(builder.Configuration.GetConnectionString("programconnection"));
}); builder.Services.AddDbContext<MyDbContextMikro>(options => {
    options.UseSqlServer(builder.Configuration.GetConnectionString("mikroconnection"));
});

var siteAyar = builder.Configuration.GetSection("SiteAyar").Get<SiteAyarModel>();


builder.Services.AddCoreService();
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<IPersonelService, PersonelService>();
builder.Services.AddScoped<IGenelService, GenelService>();
builder.Services.AddScoped<IIstasyonService, IstasyonService>();
builder.Services.AddScoped<IIstasyonTakipHareketService, IstasyonTakipHareketService>();
builder.Services.AddScoped<IIstasyonTakipHareketLogService, IstasyonTakipHareketLogService>();
builder.Services.AddScoped<IIstasyonTakipStokHareketService, IstasyonTakipStokHareketService>();
builder.Services.AddScoped<IIstasyonTakipHareketDetayService, IstasyonTakipHareketDetayService>();
builder.Services.AddScoped<IAciklamaDegerService, AciklamaDegerService>();
builder.Services.AddScoped<IIstasyonKontrolService, IstasyonKontrolService>();
builder.Services.AddScoped<ISmsAyarService, SmsAyarService>();

builder.Services.AddScoped<IStokService, StokService>();
builder.Services.AddScoped<IUretimTalepService, UretimTalepService>();
builder.Services.AddScoped<IDepoStokFisService, DepoStokFisService>();
builder.Services.AddScoped<IUretimStokFisService, UretimStokFisService>();
builder.Services.AddScoped<IUretimKontrolService, UretimKontrolService>();

builder.Services.AddScoped<PersonelYetkiManager>();
builder.Services.AddSingleton<SiteAyarManager>(s => new SiteAyarManager(siteAyar));
builder.Services.AddScoped<MySmsService>();
builder.Services.AddScoped<IstasyonTakipManager>();
builder.Services.AddScoped<IstasyonSevkManager>();
builder.Services.AddScoped<UretimIstasyonManager>();
builder.Services.AddScoped<UretimIstasyonTakipManager>();
builder.Services.AddScoped<IstasyonMalKabulManager>();

builder.Services.AddLocalization();

builder.Services.AddHttpContextAccessor();
builder.Services.AddHttpClient();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
.AddCookie(options => {
    options.ExpireTimeSpan = TimeSpan.FromDays(1);
});

builder.WebHost.UseWebRoot("wwwroot");
builder.WebHost.UseStaticWebAssets();

var app = builder.Build();
app.UseRequestLocalization("tr");
// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment()) {
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseDeveloperExceptionPage();
app.UseRequestLocalization("tr");


//app.MapBlazorHub();
//app.MapFallbackToPage("/_Host");
app.UseEndpoints(endpoints => {
    endpoints.MapControllers();
    endpoints.MapBlazorHub(options => {
        options.WebSockets.CloseTimeout = new TimeSpan(1, 1, 1);
        options.LongPolling.PollTimeout = new TimeSpan(1, 0, 0);
    });
    endpoints.MapFallbackToPage("/_Host");
});
app.Run();
