using LostFoundCore.Data;
using LostFoundCore.Models;
using LostFoundCore.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// En hosting como Render/Railway el puerto se entrega por la variable de entorno PORT
var port = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrWhiteSpace(port))
    builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

// Resolver la ruta del archivo SQLite a una ruta absoluta bajo el directorio del proyecto,
// para que la base de datos sea siempre la misma sin importar el directorio de trabajo.
var sqliteBuilder = new Microsoft.Data.Sqlite.SqliteConnectionStringBuilder(connectionString);
if (!string.IsNullOrEmpty(sqliteBuilder.DataSource) && !Path.IsPathRooted(sqliteBuilder.DataSource))
{
    sqliteBuilder.DataSource = Path.Combine(builder.Environment.ContentRootPath, sqliteBuilder.DataSource);
}
connectionString = sqliteBuilder.ConnectionString;

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
    {
        // Sin confirmación por correo (no hay servidor de email en este entorno)
        options.SignIn.RequireConfirmedAccount = false;
        // Reglas de contraseña razonables (mín. 6 caracteres)
        options.Password.RequiredLength = 6;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireLowercase = false;
        options.Password.RequireDigit = false;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddScoped<IMatchingService, MatchingService>();
builder.Services.AddScoped<IAppEmailSender, EmailSender>();
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Aplicar migraciones y sembrar datos iniciales (rol Admin + usuario admin)
using (var scope = app.Services.CreateScope())
{
    await SeedData.InitializeAsync(scope.ServiceProvider);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// La redirección a HTTPS solo aplica en desarrollo local; en Render/Railway
// el proxy de la plataforma ya termina el TLS y reenvía HTTP al contenedor.
if (app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

// Sirve archivos físicos de wwwroot subidos en tiempo de ejecución (p. ej. wwwroot/uploads).
// MapStaticAssets solo entrega los assets conocidos en tiempo de compilación, por eso
// las imágenes que suben los usuarios necesitan además UseStaticFiles.
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();

app.Run();
