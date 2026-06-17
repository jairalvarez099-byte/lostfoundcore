namespace LostFoundCore.Models;

// Datos del panel principal del administrador
public class AdminDashboardVm
{
    public string AdminName { get; set; } = "Administrador";

    // KPIs
    public int TotalItems { get; set; }
    public int LostItems { get; set; }
    public int FoundItems { get; set; }
    public int ReturnedItems { get; set; }
    public int TodayItems { get; set; }
    public int TotalMatches { get; set; }
    public int PendingMatches { get; set; }
    public int TotalUsers { get; set; }

    // Tasa de resolución (objetos devueltos / total)
    public int ResolutionRate => TotalItems == 0 ? 0 : (int)Math.Round(ReturnedItems * 100.0 / TotalItems);

    // Objetos pendientes de resolver (no devueltos)
    public int ActiveItems => TotalItems - ReturnedItems;

    // Actividad reciente
    public IReadOnlyList<AdminItemVm> RecentItems { get; set; } = Array.Empty<AdminItemVm>();
    public IReadOnlyList<AdminRecentMatchVm> RecentMatches { get; set; } = Array.Empty<AdminRecentMatchVm>();
}

// Coincidencia reciente para el panel
public class AdminRecentMatchVm
{
    public int LostItemId { get; set; }
    public string LostTitle { get; set; } = string.Empty;
    public string FoundTitle { get; set; } = string.Empty;
    public double Score { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime NotifiedAt { get; set; }
}

// Listado de gestión con filtros
public class AdminItemsVm
{
    public IReadOnlyList<AdminItemVm> Items { get; set; } = Array.Empty<AdminItemVm>();
    public string? Search { get; set; }
    public string? Status { get; set; }
    public string? Category { get; set; }
    public int TotalCount { get; set; }
}
