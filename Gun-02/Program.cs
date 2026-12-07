using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VetTakip.Data;


Console.WriteLine("Klinik uygulaması başlatılıyor.");
// HTML number alanları ve jQuery ondalık sayıyı noktayla gönderir.
var culture=(System.Globalization.CultureInfo)new System.Globalization.CultureInfo("tr-TR").Clone();
culture.NumberFormat=(System.Globalization.NumberFormatInfo)System.Globalization.CultureInfo.InvariantCulture.NumberFormat.Clone();
System.Globalization.CultureInfo.DefaultThreadCurrentCulture=culture;
System.Globalization.CultureInfo.DefaultThreadCurrentUICulture=new System.Globalization.CultureInfo("tr-TR");
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<ApplicationDbContext>(o => o.UseSqlite(builder.Configuration.GetConnectionString("Default") ?? "Data Source=paticare-final.db;Default Timeout=15"));
var app=builder.Build();
Console.WriteLine("Klinik veritabanı hazırlanıyor.");
using(var scope=app.Services.CreateScope()){
    await scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Database.MigrateAsync();
}
app.UseStaticFiles(); app.UseRouting();
app.MapControllers();
app.MapControllerRoute("default","{controller=Home}/{action=Index}/{id?}"); app.Run();
