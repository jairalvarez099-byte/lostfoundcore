# Lost & Found System — versión ASP.NET Core (.NET 10)

Port multiplataforma del proyecto original (ASP.NET MVC 5 / .NET Framework 4.8.1, solo Windows)
a **ASP.NET Core MVC 10 + Entity Framework Core + SQLite**, por lo que corre nativo en macOS / Linux / Windows.

## Requisitos
- .NET SDK 10 — descarga: https://dotnet.microsoft.com/download

## 🚀 Desplegar (un solo comando)

Copia la carpeta del proyecto y ejecuta:

**macOS / Linux:**
```bash
./run.sh
```

**Windows:**
```bat
run.bat
```
(o simplemente doble clic en `run.bat`)

Luego abre **http://localhost:5080** en el navegador.
La base de datos (`app.db`), las migraciones y el usuario administrador se crean **automáticamente** al arrancar.

> Si prefieres el comando manual: `dotnet run` dentro de la carpeta del proyecto.

## Usuario administrador sembrado
- **Correo:** `admin@lostfound.com`
- **Contraseña:** `Admin123!`

Cualquier usuario nuevo se registra desde `/Account/Register`.

## Funcionalidades
- Registro / login con Nombre, Apellido y Teléfono (ASP.NET Core Identity).
- Publicación de objetos perdidos/encontrados con subida de imagen (a `wwwroot/uploads`).
- **Motor de coincidencias automático**: al crear un objeto, busca el estado opuesto en la misma
  categoría y calcula un puntaje de similitud (categoría, título, ubicación, descripción). Si es ≥ 50 %
  registra una coincidencia.
- Historial de objetos devueltos.
- Panel de administración (`/Admin/Dashboard`) con estadísticas, protegido por el rol `Admin`.

## Estructura del proyecto

```
LostFoundCore/
├─ Program.cs                # Configuración y arranque (DI, Identity, rutas, seeding)
├─ appsettings.json          # Cadena de conexión y configuración
│
├─ Controllers/              # Reciben las peticiones HTTP
│   ├─ HomeController.cs        · inicio, acerca de, contacto
│   ├─ AccountController.cs     · registro, login, logout
│   ├─ ItemsController.cs       · CRUD de objetos + validación de imagen
│   └─ AdminController.cs       · panel y gestión (rol Admin)
│
├─ Models/                   # Clases de datos, separadas por responsabilidad
│   ├─ Entities/                · tablas de la BD (Item, Match, ApplicationUser)
│   ├─ ViewModels/              · datos que viajan a las vistas (no exponen entidades)
│   └─ Constants.cs             · estados y categorías (sin "magic strings")
│
├─ Services/                 # Lógica de negocio reutilizable
│   └─ MatchingService.cs       · motor de coincidencias
│
├─ Data/                     # Capa de acceso a datos
│   ├─ ApplicationDbContext.cs  · contexto de EF Core
│   └─ SeedData.cs              · crea el rol Admin y el usuario inicial
│
├─ Migrations/               # Migraciones de EF Core (esquema de la BD)
│
├─ Views/                    # Interfaz (Razor + Bootstrap 5)
│   ├─ Home/ · Account/ · Items/ · Admin/
│   └─ Shared/                  · _Layout, _ItemCard, _SearchFilter, _LoginPartial
│
├─ wwwroot/                  # Archivos estáticos
│   ├─ css/site.css             · tema visual propio
│   ├─ js/ · lib/               · scripts y librerías (Bootstrap, jQuery)
│   └─ uploads/                 · imágenes subidas por los usuarios
│
└─ docs/                     # Documentación y material de exposición
    ├─ FLUJO.md · MODELO-DATOS.md
    └─ PRESENTACion.pdf / .html
```

### Cómo leer el flujo del código
1. **`Program.cs`** registra los servicios (base de datos, Identity, `MatchingService`) y las rutas.
2. Una petición llega a un **Controller** (p. ej. `ItemsController.Create`).
3. El controller usa los **Services** y el **DbContext** (`Data/`) para la lógica y los datos.
4. Devuelve una **View** (`Views/`) con un **ViewModel** (`Models/ViewModels/`).
5. Las **Entities** (`Models/Entities/`) se mapean a tablas vía **EF Core** y **Migrations**.

## Diferencias respecto al original
- SQL Server LocalDB → **SQLite** (sin dependencias de servidor).
- EF6 → **EF Core**; `HttpPostedFileBase` → `IFormFile`; `Server.MapPath` → `IWebHostEnvironment`.
- Se eliminó la acción de depuración `TestMatch` (era anónima y permitía crear coincidencias arbitrarias).
