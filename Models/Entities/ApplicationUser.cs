using Microsoft.AspNetCore.Identity;

namespace LostFoundCore.Models;

// Usuario de la aplicación con campos personalizados (Nombre, Apellido, Teléfono)
public class ApplicationUser : IdentityUser
{
    public string? FirstName { get; set; }   // Nombre
    public string? LastName { get; set; }     // Apellido
    public string? Phone { get; set; }        // Teléfono de contacto

    // Nombre para mostrar en la interfaz
    public string DisplayName =>
        !string.IsNullOrEmpty(FirstName) && !string.IsNullOrEmpty(LastName)
            ? $"{FirstName} {LastName}"
            : !string.IsNullOrEmpty(FirstName)
                ? FirstName
                : (Email ?? UserName ?? "Usuario");
}
