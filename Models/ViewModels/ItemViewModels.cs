namespace LostFoundCore.Models;

// Datos mínimos para renderizar una tarjeta de objeto (sin cargar ApplicationUser)
public class ItemCardVm
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public DateTime DateLostFound { get; set; }
    public DateTime CreatedAt { get; set; }
}

// Listado con filtros (reemplaza el uso de ViewBag y Request.Query en la vista)
public class ItemsIndexVm
{
    public IReadOnlyList<ItemCardVm> Items { get; set; } = Array.Empty<ItemCardVm>();
    public string? Search { get; set; }
    public string? SelectedCategory { get; set; }
    public IReadOnlyList<string> Categories { get; set; } = ItemCategories.WithAny;
}

// Detalle de un objeto, exponiendo solo el nombre del reportante
public class ItemDetailsVm
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public string? ImageUrl { get; set; }
    public DateTime DateLostFound { get; set; }
    public DateTime CreatedAt { get; set; }
    public string ReportedByName { get; set; } = "Usuario";
    public string? UserId { get; set; }
}

// Fila para la tabla de gestión del admin
public class AdminItemVm
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public string ReportedByName { get; set; } = "—";
    public DateTime CreatedAt { get; set; }
}
