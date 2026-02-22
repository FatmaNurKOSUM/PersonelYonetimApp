using Microsoft.AspNetCore.Mvc;
using PersonelYonetim.Models;
using PersonelYonetim.Services;
using Microsoft.AspNetCore.Mvc.Filters;

namespace PersonelYonetim.Controllers;

public class PersonelController : Controller
{
    private readonly IPersonelService _service;

    public PersonelController(IPersonelService service)
    {
        _service = service;
    }

    // 🔐 Tüm actionlardan önce çalışır
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        if (HttpContext.Session.GetString("logged") != "true")
        {
            context.Result = RedirectToAction("Login", "Auth");
        }

        base.OnActionExecuting(context);
    }

    public async Task<IActionResult> Index(string? searchString, int page = 1)
    {
        int pageSize = 10;

        var result = await _service.GetPagedAsync(searchString, page, pageSize);

        int totalCount = result.TotalCount;
        int start = totalCount == 0 ? 0 : (page - 1) * pageSize + 1;
        int end = totalCount == 0 ? 0 : Math.Min(page * pageSize, totalCount);

        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
        ViewBag.SearchString = searchString;
        ViewBag.TotalCount = totalCount;
        ViewBag.Start = start;
        ViewBag.End = end;

        return View(result.Items);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(Personel personel)
    {
        if (!ModelState.IsValid)
            return View(personel);

        await _service.AddAsync(personel);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var personel = await _service.GetByIdOrThrowAsync(id);
        return View(personel);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(Personel personel)
    {
        if (!ModelState.IsValid)
            return View(personel);

        await _service.UpdateAsync(personel);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var personel = await _service.GetByIdOrThrowAsync(id);
        return View(personel);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _service.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}