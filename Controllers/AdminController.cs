using LostFoundCore.Data;
using LostFoundCore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LostFoundCore.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public AdminController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    // Dashboard del administrador
    public async Task<IActionResult> Dashboard()
    {
        var currentUser = await _userManager.GetUserAsync(User);

        var vm = new AdminDashboardVm
        {
            AdminName = currentUser?.DisplayName ?? "Administrador",
            TotalItems = await _db.Items.CountAsync(),
            LostItems = await _db.Items.CountAsync(i => i.Status == ItemStatus.Lost),
            FoundItems = await _db.Items.CountAsync(i => i.Status == ItemStatus.Found),
            ReturnedItems = await _db.Items.CountAsync(i => i.Status == ItemStatus.Returned),
            TodayItems = await _db.Items.CountAsync(i => i.CreatedAt.Date == DateTime.Today),
            TotalMatches = await _db.Matches.CountAsync(),
            PendingMatches = await _db.Matches.CountAsync(m => m.Status == MatchStatus.Pending),
            TotalUsers = await _db.Users.CountAsync(),
            RecentItems = await _db.Items
                .OrderByDescending(i => i.CreatedAt)
                .Take(5)
                .Select(i => new AdminItemVm
                {
                    Id = i.Id,
                    Title = i.Title,
                    Category = i.Category,
                    Status = i.Status,
                    ImageUrl = i.ImageUrl,
                    CreatedAt = i.CreatedAt
                })
                .ToListAsync(),
            RecentMatches = await _db.Matches
                .OrderByDescending(m => m.NotifiedAt)
                .Take(5)
                .Select(m => new AdminRecentMatchVm
                {
                    LostItemId = m.LostItemId,
                    LostTitle = m.LostItem!.Title,
                    FoundTitle = m.FoundItem!.Title,
                    Score = m.MatchScore,
                    Status = m.Status,
                    NotifiedAt = m.NotifiedAt
                })
                .ToListAsync()
        };

        return View(vm);
    }

    // Listar y filtrar todos los objetos (proyectado, sin cargar ApplicationUser completo)
    public async Task<IActionResult> Items(string? search, string? status, string? category)
    {
        var query = _db.Items.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(i => i.Title.Contains(term) || i.Description.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(status) &&
            (status == ItemStatus.Lost || status == ItemStatus.Found || status == ItemStatus.Returned))
            query = query.Where(i => i.Status == status);

        if (!string.IsNullOrWhiteSpace(category) && category != ItemCategories.Any)
            query = query.Where(i => i.Category == category);

        var items = await query
            .OrderByDescending(i => i.CreatedAt)
            .Select(i => new AdminItemVm
            {
                Id = i.Id,
                Title = i.Title,
                Category = i.Category,
                Status = i.Status,
                ImageUrl = i.ImageUrl,
                CreatedAt = i.CreatedAt,
                ReportedByName = i.User == null
                    ? "—"
                    : (i.User.FirstName != null && i.User.LastName != null
                        ? i.User.FirstName + " " + i.User.LastName
                        : (i.User.FirstName ?? i.User.Email ?? "—"))
            })
            .ToListAsync();

        return View(new AdminItemsVm
        {
            Items = items,
            Search = search,
            Status = status,
            Category = category,
            TotalCount = items.Count
        });
    }

    // Eliminar un objeto (solo admin)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteItem(int id)
    {
        var item = await _db.Items.FindAsync(id);
        if (item != null)
        {
            var matches = await _db.Matches
                .Where(m => m.LostItemId == id || m.FoundItemId == id)
                .ToListAsync();
            _db.Matches.RemoveRange(matches);
            _db.Items.Remove(item);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Objeto eliminado correctamente.";
        }
        return RedirectToAction(nameof(Items));
    }
}
