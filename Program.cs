var builder = WebApplication.CreateBuilder(args);

// 1. ADIM: MVC ve Dil Servislerini Ekliyoruz
builder.Services.AddControllersWithViews()
    .AddViewLocalization(); // View'larda çeviri yapabilmek için gerekli

builder.Services.AddLocalization(options => options.ResourcesPath = "Resources"); // Çeviri dosyaları "Resources" klasöründe olacak

var app = builder.Build();

// Hata ayıklama modu ayarları (Standart)
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

// 2. ADIM: Hangi Dilleri Destekliyoruz?
var supportedCultures = new[] { "en-US", "tr-TR" }; // İngilizce ve Türkçe
var localizationOptions = new RequestLocalizationOptions()
    .SetDefaultCulture("en-US") // Varsayılan dil İngilizce olsun (Voodoo global olduğu için)
    .AddSupportedCultures(supportedCultures)
    .AddSupportedUICultures(supportedCultures);

// Dil ayarını aktif et (Routing'den önce gelmeli!)
app.UseRequestLocalization(localizationOptions);

app.UseRouting();

app.UseAuthorization();

// 3. ADIM: Rotalar (Linkler)
// Senin daha önce eklediğin "studyo" rotasını koruyoruz
app.MapControllerRoute(
    name: "studio_route",
    pattern: "studyo",
    defaults: new { controller = "Studio", action = "Index" }
);

// Standart rota
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();