using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonelYonetim.Data;

namespace PersonelYonetim.Controllers;

public class AuthController : Controller
{
    private readonly AppDbContext _context;

    public AuthController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
public async Task<IActionResult> Login(string username, string password)
{
    var user = await _context.Users
        .FirstOrDefaultAsync(u => u.Username == username && u.Password == password);

    if (user == null)
    {
        ViewBag.Error = "Hatalı kullanıcı adı veya şifre.";
        return View();
    }

    HttpContext.Session.SetString("logged", "true");
    HttpContext.Session.SetString("username", user.Username); 

    return RedirectToAction("Index", "Personel");
}

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }
}