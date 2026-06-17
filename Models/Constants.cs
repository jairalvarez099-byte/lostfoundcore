namespace LostFoundCore.Models;

// Estados posibles de un objeto
public static class ItemStatus
{
    public const string Lost = "Lost";
    public const string Found = "Found";
    public const string Returned = "Returned";
}

// Estado de una coincidencia
public static class MatchStatus
{
    public const string Pending = "Pending";
    public const string Confirmed = "Confirmed";
    public const string Rejected = "Rejected";
}

// Catálogo central de categorías (única fuente de verdad)
public static class ItemCategories
{
    public const string Any = "Todos";

    public static readonly string[] All =
    {
        "Mochila", "Teléfono", "Billetera", "Documento", "Lentes", "Reloj", "Otro"
    };

    // Incluye "Todos" al inicio, para los filtros
    public static readonly string[] WithAny =
        new[] { Any }.Concat(All).ToArray();
}
