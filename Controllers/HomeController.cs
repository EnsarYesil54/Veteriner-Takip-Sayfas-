using Microsoft.AspNetCore.Mvc;
namespace VetTakip.Controllers;
public class HomeController : Controller { public IActionResult Index() => View(); public IActionResult Error() => Problem("Bir hata oluştu."); }
