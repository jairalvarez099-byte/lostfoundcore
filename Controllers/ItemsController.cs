using System.Security.Claims;
using LostFoundCore.Data;
using LostFoundCore.Models;
using LostFoundCore.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LostFoundCore.Controllers;

[Authorize]
public class ItemsController : Controller
{
    private static readonly string[] AllowedImageExt = { ".jpg", ".jpeg", ".png", ".webp", ".gif" };
    private const long MaxImageBytes = 5 * 1024 * 1024; // 5 MB

    private readonly ApplicationDbContext _db;
    private readonly IWebHostEnvironment _env;
    private readonly IMatchingService _matching;

    public ItemsController(ApplicationDbContext db, IWebHostEnvironment env, IMatchingService matching)
    {
        _db = db;
        _env = env;
        _matching = matching;
    }

    private string? CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

    // Coordenadas enviadas por el mapa (formato invariante: punto decimal)
    private static double? ParseInvariantCoord(string? value)
        => double.TryParse(value, System.Globalization.NumberStyles.Float,
                           System.Globalization.CultureInfo.InvariantCulture, out var d)
            ? d
            : null;

    // GET: Items (página pública - objetos NO devueltos)
    [AllowAnonymous]
    public async Task<IActionResult> Index(string? search, string? category)
    {
        var items = await BuildCardQuery(includeReturned: false, search, category).ToListAsync();
        return View(new ItemsIndexVm
        {
            Items = items,
            Search = search,
            SelectedCategory = category
        });
    }

    // GET: Items/History (objetos devueltos)
    [AllowAnonymous]
    public async Task<IActionResult> History(string? search, string? category)
    {
        var items = await BuildCardQuery(includeReturned: true, search, category).ToListAsync();
        return View(new ItemsIndexVm
        {
            Items = items,
            Search = search,
            SelectedCategory = category
        });
    }

    // Consulta compartida por Index/History, con proyección a ItemCardVm (no carga ApplicationUser)
    private IQueryable<ItemCardVm> BuildCardQuery(bool includeReturned, string? search, string? category)
    {
        var query = includeReturned
            ? _db.Items.Where(i => i.Status == ItemStatus.Returned)
            : _db.Items.Where(i => i.Status != ItemStatus.Returned);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(i => i.Title.Contains(term) || i.Description.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(category) && category != ItemCategories.Any)
            query = query.Where(i => i.Category == category);

        return query
            .OrderByDescending(i => i.CreatedAt)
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
            });
    }

    // GET: Items/Create
    public IActionResult Create() => View();

    // POST: Items/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Item item, IFormFile? image)
    {
        // El dueño y la fecha de creación se asignan en el servidor
        ModelState.Remove(nameof(Item.UserId));
        ModelState.Remove(nameof(Item.User));

        // Las coordenadas las genera el mapa (JS) siempre con punto decimal.
        // Se parsean con cultura invariante para no depender de la cultura del servidor.
        item.Latitude = ParseInvariantCoord(Request.Form["Latitude"]);
        item.Longitude = ParseInvariantCoord(Request.Form["Longitude"]);
        ModelState.Remove(nameof(Item.Latitude));
        ModelState.Remove(nameof(Item.Longitude));

        // Validación de imagen
        if (image is { Length: > 0 })
        {
            var ext = Path.GetExtension(image.FileName).ToLowerInvariant();
            if (!AllowedImageExt.Contains(ext))
                ModelState.AddModelError("image", "Formato no permitido. Usa JPG, PNG, WebP o GIF.");
            else if (image.Length > MaxImageBytes)
                ModelState.AddModelError("image", "La imagen supera el tamaño máximo de 5 MB.");
        }

        if (!ModelState.IsValid)
            return View(item);

        if (image is { Length: > 0 })
        {
            var uploads = Path.Combine(_env.WebRootPath, "uploads");
            Directory.CreateDirectory(uploads);
            var fileName = Guid.NewGuid() + Path.GetExtension(image.FileName).ToLowerInvariant();
            var path = Path.Combine(uploads, fileName);
            await using (var stream = new FileStream(path, FileMode.Create))
            {
                await image.CopyToAsync(stream);
            }
            item.ImageUrl = "/uploads/" + fileName;
        }

        item.UserId = CurrentUserId;
        item.CreatedAt = DateTime.Now;

        _db.Items.Add(item);
        await _db.SaveChangesAsync();

        await _matching.CheckMatchesAsync(item);

        TempData["Success"] = "Objeto publicado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    // GET: Items/Details/5
    [AllowAnonymous]
    public async Task<IActionResult> Details(int id)
    {
        var item = await _db.Items
            .Where(i => i.Id == id)
            .Select(i => new ItemDetailsVm
            {
                Id = i.Id,
                Title = i.Title,
                Description = i.Description,
                Category = i.Category,
                Status = i.Status,
                Location = i.Location,
                Latitude = i.Latitude,
                Longitude = i.Longitude,
                ImageUrl = i.ImageUrl,
                DateLostFound = i.DateLostFound,
                CreatedAt = i.CreatedAt,
                UserId = i.UserId,
                ReportedByName = i.User == null
                    ? "Usuario"
                    : (i.User.FirstName != null && i.User.LastName != null
                        ? i.User.FirstName + " " + i.User.LastName
                        : (i.User.FirstName ?? i.User.Email ?? "Usuario"))
            })
            .FirstOrDefaultAsync();

        if (item == null) return NotFound();
        return View(item);
    }

    // POST: Items/MarkAsReturned
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAsReturned(int id)
    {
        var item = await _db.Items.FindAsync(id);
        if (item != null && item.UserId == CurrentUserId)
        {
            item.Status = ItemStatus.Returned;
            await _db.SaveChangesAsync();
            TempData["Success"] = "Objeto marcado como devuelto correctamente.";
        }
        return RedirectToAction(nameof(Details), new { id });
    }

    // GET: Items/Matches/5
    [AllowAnonymous]
    public async Task<IActionResult> Matches(int id)
    {
        var matches = await _db.Matches
            .Include(m => m.LostItem)
            .Include(m => m.FoundItem)
            .Where(m => m.LostItemId == id || m.FoundItemId == id)
            .ToListAsync();

        ViewBag.ItemId = id;
        return View(matches);
    }

    // POST: Items/Delete/5 (solo el dueño)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.Items.FindAsync(id);
        if (item != null && item.UserId == CurrentUserId)
        {
            var matches = await _db.Matches
                .Where(m => m.LostItemId == id || m.FoundItemId == id)
                .ToListAsync();
            _db.Matches.RemoveRange(matches);
            _db.Items.Remove(item);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Objeto eliminado correctamente.";
        }
        return RedirectToAction(nameof(Index));
    }

    // POST: Items/MarkAsFoundByOwner (el dueño encontró su propio objeto perdido)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAsFoundByOwner(int id)
    {
        var item = await _db.Items.FindAsync(id);
        if (item != null && item.UserId == CurrentUserId && item.Status == ItemStatus.Lost)
        {
            item.Status = ItemStatus.Returned;
            await _db.SaveChangesAsync();
            TempData["Success"] = "¡Excelente! Marcaste tu objeto como encontrado. Ha pasado al historial.";
        }
        return RedirectToAction(nameof(Details), new { id });
    }
}
