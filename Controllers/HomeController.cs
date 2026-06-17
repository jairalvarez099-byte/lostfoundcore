using System.Diagnostics;
using LostFoundCore.Data;
using Microsoft.AspNetCore.Mvc;
using LostFoundCore.Models;
using Microsoft.EntityFrameworkCore;

namespace LostFoundCore.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _db;

    public HomeController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        ViewBag.TotalItems = await _db.Items.CountAsync();
        ViewBag.LostItems = await _db.Items.CountAsync(i => i.Status == ItemStatus.Lost);
        ViewBag.FoundItems = await _db.Items.CountAsync(i => i.Status == ItemStatus.Found);
        ViewBag.ReturnedItems = await _db.Items.CountAsync(i => i.Status == ItemStatus.Returned);
        ViewBag.RecentItems = await _db.Items
            .Where(i => i.Status != ItemStatus.Returned)
            .OrderByDescending(i => i.CreatedAt)
            .Take(3)
            .Select(i => new ItemCardVm
            {
                Id = i.Id,
                Title = i.Title,
                Description = i.Description,
                Category = i.Category,
                Status = i.Status,
                Location = i.Location,
                ImageUrl = i.ImageUrl,
                DateLostFound = i.DateLostFound,
                CreatedAt = i.CreatedAt
            })
            .ToListAsync();
        return View();
    }

    public IActionResult About()
    {
        return View();
    }

    public IActionResult Contact()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
