using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LostFoundCore.Models;

public class Item
{
    [Key]
    public int Id { get; set; }

    [Required]
    [Display(Name = "Título")]
    public string Title { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Descripción")]
    public string Description { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Categoría")]
    public string Category { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Estado")]
    public string Status { get; set; } = string.Empty; // Lost, Found, Returned

    [Required]
    [Display(Name = "Fecha")]
    [DataType(DataType.Date)]
    public DateTime DateLostFound { get; set; }

    [Required]
    [Display(Name = "Lugar")]
    public string Location { get; set; } = string.Empty;

    [Display(Name = "Latitud")]
    public double? Latitude { get; set; }

    [Display(Name = "Longitud")]
    public double? Longitude { get; set; }

    [Display(Name = "Imagen")]
    public string? ImageUrl { get; set; }

    public DateTime CreatedAt { get; set; }

    [ForeignKey("User")]
    public string? UserId { get; set; }

    public virtual ApplicationUser? User { get; set; }
}
