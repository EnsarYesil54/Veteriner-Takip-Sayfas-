using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetTakip.Data;
using VetTakip.Models;
namespace VetTakip.Controllers;
[Authorize(Roles="Admin")]
public class AdminController(ApplicationDbContext db,UserManager<IdentityUser> users):Controller{

 public async Task<IActionResult> Index(){ViewBag.Pets=await db.Pets.CountAsync();ViewBag.Appointments=await db.Appointments.CountAsync();ViewBag.Vets=await db.Veterinarians.CountAsync();return View();}
 private IActionResult Block(string message,string action){TempData["Error"]=message;return RedirectToAction(action);}
 public async Task<IActionResult> Clinic()=>View(await db.Clinics.SingleAsync());
 [HttpPost,ValidateAntiForgeryToken]public async Task<IActionResult> Clinic([Bind("Name,Address,OpensAt,ClosesAt")] Clinic input){
    if(input.OpensAt>=input.ClosesAt)ModelState.AddModelError("","Kapanış açılıştan sonra olmalı.");
    if(!ModelState.IsValid)return View(input);
    var c=await db.Clinics.SingleAsync();c.Name=input.Name;c.Address=input.Address;c.OpensAt=input.OpensAt;c.ClosesAt=input.ClosesAt;await db.SaveChangesAsync();return RedirectToAction(nameof(Index));}
 public async Task<IActionResult> Services()=>View(await db.Services.Include(x=>x.Clinic).ToListAsync());
 public async Task<IActionResult> CreateService()=>await ServiceForm(null);
 public async Task<IActionResult> EditService(int id)=>await ServiceForm(id);
 private async Task<IActionResult> ServiceForm(int? id){var s=id.HasValue?await db.Services.FindAsync(id.Value):new ServiceOffering();if(s is null)return NotFound();ViewBag.Clinics=await db.Clinics.ToListAsync();return View(s);}
 [HttpPost,ValidateAntiForgeryToken]public Task<IActionResult> CreateService([Bind("Name,Price,DurationMinutes,ClinicId")]ServiceOffering input)=>StoreService(null,input);
 [HttpPost,ValidateAntiForgeryToken]public Task<IActionResult> EditService(int id,[Bind("Name,Price,DurationMinutes,ClinicId")]ServiceOffering input)=>StoreService(id,input);
 private async Task<IActionResult> StoreService(int? id,ServiceOffering input){
    if(!await db.Clinics.AnyAsync(c=>c.Id==input.ClinicId))ModelState.AddModelError("","Klinik bulunamadı.");
    if(!ModelState.IsValid){ViewBag.Clinics=await db.Clinics.ToListAsync();return View(input);}
    var s=id.HasValue?await db.Services.FindAsync(id.Value):new ServiceOffering();if(s is null)return NotFound();
    if(!id.HasValue)db.Add(s);s.Name=input.Name;s.DurationMinutes=input.DurationMinutes;s.Price=input.Price;s.ClinicId=input.ClinicId;
    await db.SaveChangesAsync();return RedirectToAction(nameof(Services));}
 [HttpPost,ValidateAntiForgeryToken]public async Task<IActionResult> DeleteService(int id){
    if(await db.Appointments.AnyAsync(x=>x.ServiceOfferingId==id))return Block("Randevu geçmişi bulunan hizmet silinemez.",nameof(Services));
    await db.Services.Where(x=>x.Id==id).ExecuteDeleteAsync();return RedirectToAction(nameof(Services));}
}
