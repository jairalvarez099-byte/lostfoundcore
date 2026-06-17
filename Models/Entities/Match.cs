using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LostFoundCore.Models;

public class Match
{
    [Key]
    public int Id { get; set; }

    [ForeignKey("LostItem")]
    public int LostItemId { get; set; }

    [ForeignKey("FoundItem")]
    public int FoundItemId { get; set; }

    public double MatchScore { get; set; }

    public string Status { get; set; } = "Pending";

    public DateTime NotifiedAt { get; set; }

    // Propiedades de navegación (sin eliminación en cascada)
    public virtual Item? LostItem { get; set; }
    public virtual Item? FoundItem { get; set; }
}
