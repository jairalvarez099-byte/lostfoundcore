# Lost & Found System — Modelo de datos (Diagrama Entidad-Relación)

Diagrama en formato **Mermaid** (se renderiza en GitHub, VS Code y https://mermaid.live para exportar a PNG/SVG).

## Diagrama E-R

```mermaid
erDiagram
    ApplicationUser ||--o{ Item : "reporta"
    Item ||--o{ Match : "es el objeto perdido"
    Item ||--o{ Match : "es el objeto encontrado"
    ApplicationUser ||--o{ UserRole : "tiene"
    Role ||--o{ UserRole : "asignado a"

    ApplicationUser {
        string Id PK "GUID"
        string Email
        string UserName
        string FirstName "Nombre"
        string LastName "Apellido"
        string Phone "Teléfono"
        string PasswordHash
    }

    Item {
        int Id PK
        string Title "Título (requerido)"
        string Description "Descripción"
        string Category "Mochila, Teléfono, etc."
        string Status "Lost / Found / Returned"
        datetime DateLostFound "Fecha del suceso"
        string Location "Lugar"
        string ImageUrl "Foto (opcional)"
        datetime CreatedAt "Fecha de registro"
        string UserId FK "Dueño del reporte"
    }

    Match {
        int Id PK
        int LostItemId FK "Item perdido"
        int FoundItemId FK "Item encontrado"
        double MatchScore "Similitud 0-100"
        string Status "Pending / Confirmed / Rejected"
        datetime NotifiedAt "Fecha de la coincidencia"
    }

    Role {
        string Id PK
        string Name "Admin"
    }

    UserRole {
        string UserId FK
        string RoleId FK
    }
```

## Cardinalidades y reglas

| Relación | Cardinalidad | Detalle |
|---|---|---|
| **ApplicationUser → Item** | 1 a N | Un usuario reporta muchos objetos. `Item.UserId` puede ser nulo (objeto sin dueño asociado). |
| **Item → Match** (como perdido) | 1 a N | Un objeto perdido puede aparecer en varias coincidencias. FK `LostItemId`. |
| **Item → Match** (como encontrado) | 1 a N | Un objeto encontrado puede aparecer en varias coincidencias. FK `FoundItemId`. |
| **ApplicationUser ↔ Role** | N a N | A través de la tabla intermedia `UserRole` (Identity). El rol clave es **Admin**. |

### Reglas de integridad (configuradas en `ApplicationDbContext`)
- `Match → Item`: **sin borrado en cascada** (`DeleteBehavior.Restrict`). Por eso, al eliminar un objeto,
  primero se borran manualmente sus coincidencias en `ItemsController`/`AdminController`.
- `Item → ApplicationUser`: `UserId` es **opcional** (clave foránea anulable).

## Mapeo a tablas reales (Entity Framework Core + SQLite)

| Entidad del modelo | Tabla en la base de datos |
|---|---|
| `ApplicationUser` | `AspNetUsers` (incluye además columnas estándar de Identity) |
| `Role` | `AspNetRoles` |
| `UserRole` | `AspNetUserRoles` (tabla de unión) |
| `Item` | `Items` |
| `Match` | `Matches` |

> Identity genera tablas adicionales (`AspNetUserClaims`, `AspNetUserLogins`, `AspNetUserTokens`,
> `AspNetRoleClaims`) que no se muestran porque no forman parte de la lógica del dominio.
