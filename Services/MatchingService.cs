using LostFoundCore.Data;
using LostFoundCore.Models;
using Microsoft.EntityFrameworkCore;

namespace LostFoundCore.Services;

public interface IMatchingService
{
    /// <summary>Busca y registra coincidencias para un objeto recién creado.</summary>
    Task CheckMatchesAsync(Item newItem);
}

public class MatchingService : IMatchingService
{
    // Umbral mínimo de similitud para registrar una coincidencia (porcentaje)
    private const double Threshold = 50;

    private readonly ApplicationDbContext _db;
    private readonly ILogger<MatchingService> _logger;

    public MatchingService(ApplicationDbContext db, ILogger<MatchingService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task CheckMatchesAsync(Item newItem)
    {
        // Si el nuevo objeto es "perdido", buscamos "encontrados" y viceversa
        var oppositeStatus = newItem.Status == ItemStatus.Lost ? ItemStatus.Found : ItemStatus.Lost;

        var candidates = await _db.Items
            .Where(i => i.Status == oppositeStatus && i.Category == newItem.Category && i.Id != newItem.Id)
            .ToListAsync();

        var created = 0;
        foreach (var candidate in candidates)
        {
            var score = CalculateMatchScore(newItem, candidate);
            if (score < Threshold) continue;

            var exists = await _db.Matches.AnyAsync(m =>
                (m.LostItemId == newItem.Id && m.FoundItemId == candidate.Id) ||
                (m.LostItemId == candidate.Id && m.FoundItemId == newItem.Id));
            if (exists) continue;

            var lostId = newItem.Status == ItemStatus.Lost ? newItem.Id : candidate.Id;
            var foundId = newItem.Status == ItemStatus.Found ? newItem.Id : candidate.Id;

            _db.Matches.Add(new Match
            {
                LostItemId = lostId,
                FoundItemId = foundId,
                MatchScore = score,
                Status = MatchStatus.Pending,
                NotifiedAt = DateTime.Now
            });
            created++;
        }

        if (created > 0)
        {
            // Una sola escritura para todas las coincidencias nuevas
            await _db.SaveChangesAsync();
            _logger.LogInformation("Motor de coincidencias: {Count} coincidencia(s) creada(s) para el objeto {ItemId}.",
                created, newItem.Id);
        }
    }

    // Puntaje de similitud entre dos objetos (0-100)
    public static double CalculateMatchScore(Item a, Item b)
    {
        double score = 0;

        // Misma categoría = 30 puntos
        if (a.Category == b.Category) score += 30;

        // Palabras comunes en el título = hasta 25 puntos
        var commonTitle = Words(a.Title).Intersect(Words(b.Title)).Count();
        if (commonTitle > 0) score += Math.Min(commonTitle * 8, 25);

        // Coincidencia de ubicación = hasta 25 puntos
        if (!string.IsNullOrEmpty(a.Location) && !string.IsNullOrEmpty(b.Location))
        {
            var la = a.Location.ToLowerInvariant();
            var lb = b.Location.ToLowerInvariant();
            if (la == lb) score += 25;
            else if (la.Contains(lb) || lb.Contains(la)) score += 15;
        }

        // Palabras comunes en la descripción = hasta 20 puntos
        var commonDesc = Words(a.Description).Intersect(Words(b.Description)).Count();
        score += Math.Min(commonDesc * 4, 20);

        return Math.Min(score, 100);
    }

    private static IEnumerable<string> Words(string? text) =>
        (text ?? string.Empty).ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries);
}
