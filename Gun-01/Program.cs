using Microsoft.AspNetCore.Identity;


Console.WriteLine("Klinik uygulaması başlatılıyor.");
// HTML number alanları ve jQuery ondalık sayıyı noktayla gönderir.
var culture=(System.Globalization.CultureInfo)new System.Globalization.CultureInfo("tr-TR").Clone();
culture.NumberFormat=(System.Globalization.NumberFormatInfo)System.Globalization.CultureInfo.InvariantCulture.NumberFormat.Clone();
System.Globalization.CultureInfo.DefaultThreadCurrentCulture=culture;
System.Globalization.CultureInfo.DefaultThreadCurrentUICulture=new System.Globalization.CultureInfo("tr-TR");
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
var app=builder.Build();
Console.WriteLine("Klinik veritabanı hazırlanıyor.");
app.UseStaticFiles(); app.UseRouting();
app.MapControllers();
app.MapControllerRoute("default","{controller=Home}/{action=Index}/{id?}"); app.Run();
