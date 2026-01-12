using System.Net;
using MiTiendaOnlineData.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.FileProviders;
using WebMarkupMin.AspNetCore6;

var builder = WebApplication.CreateBuilder(args);

// ==============================================
// CONFIGURACIÓN DE SERVICIOS (Antes de Build())
// ==============================================

// 1. Configuración de WebMarkupMin
builder.Services.AddWebMarkupMin(options =>
{
    options.AllowMinificationInDevelopmentEnvironment = true;
    options.AllowCompressionInDevelopmentEnvironment = true;
})
.AddHtmlMinification()
.AddHttpCompression();

// 2. Configuración de tipos MIME
var contentTypeProvider = new FileExtensionContentTypeProvider();
contentTypeProvider.Mappings[".woff2"] = "font/woff2";
contentTypeProvider.Mappings[".ttf"]  = "font/ttf";
contentTypeProvider.Mappings[".mp4"]  = "video/mp4";
contentTypeProvider.Mappings[".webm"] = "video/webm";

builder.Services.AddSingleton<IContentTypeProvider>(contentTypeProvider);

// 3. Configuración de la base de datos
builder.Services.AddDbContext<StoreContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 4. Configuración de MVC
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

// ==============================================
// CONFIGURACIÓN DE KESTREL Y URLs EXTERNAS
// ==============================================

// IMPORTANTE: Asegúrate de eliminar cualquier "applicationUrl" de launchSettings.json
// para que UseUrls tome efecto correctamente.
builder.WebHost
    // Fuerza URLs en todas las interfaces (IPv4 e IPv6)
    .UseUrls("http://0.0.0.0:5000", "https://0.0.0.0:5001")
    .ConfigureKestrel(options =>
    {
        // HTTP en IPv4 e IPv6, puerto 5000
        options.Listen(IPAddress.Any,    5000);
        options.Listen(IPAddress.IPv6Any,5000);

        // HTTPS en IPv4 e IPv6, puerto 5001
        options.Listen(IPAddress.Any,    5001, listenOptions => listenOptions.UseHttps());
        options.Listen(IPAddress.IPv6Any,5001, listenOptions => listenOptions.UseHttps());
    });

var app = builder.Build();

// ==============================================
// CONFIGURACIÓN DEL PIPELINE (Después de Build())
// ==============================================

// 1. Manejo de entornos
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// 2. Middlewares de seguridad y rendimiento
// En desarrollo, permitimos HTTP directo para LAN
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseWebMarkupMin();
app.UseStaticFiles();

// 3. Configuración de archivos estáticos
app.UseStaticFiles(new StaticFileOptions
{
    ContentTypeProvider = contentTypeProvider,
    OnPrepareResponse = ctx =>
    {
        ctx.Context.Response.Headers["Accept-Ranges"] = "bytes";
    }
});

// 4. Configuración específica para Font Awesome
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
        Path.Combine(app.Environment.ContentRootPath, "wwwroot/css/webfonts")),
    RequestPath = "/css/webfonts",
    ContentTypeProvider = contentTypeProvider
});

// 5. Enrutamiento y autenticación
app.UseRouting();
app.UseAuthorization();

// 6. Mapeo de endpoints
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

// 7. Verificación de archivos críticos (solo desarrollo)
if (app.Environment.IsDevelopment())
{
    var webRootPath = app.Environment.WebRootPath;
    var requiredFiles = new[]
    {
        "css/webfonts/fa-solid-900.woff2",
        "css/webfonts/fa-solid-900.ttf",
        "images/tratamiento1.jpg"
    };

    foreach (var file in requiredFiles)
    {
        var fullPath = Path.Combine(webRootPath, file);
        if (!File.Exists(fullPath))
        {
            throw new FileNotFoundException($"Archivo crítico no encontrado: {fullPath}");
        }
    }
}

app.Run();
