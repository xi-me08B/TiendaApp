using System.Diagnostics;
using System.Text;
using System.Security;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Errores centralizados también en desarrollo para evitar respuestas opacas.
app.UseExceptionHandler("/Home/Error");
if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

// Se instala antes de archivos estáticos y rutas MVC para observar cada petición.
// Las métricas ayudan a detectar cuellos de botella y dimensionar la infraestructura
// digital de forma eficiente, en apoyo al ODS 9 (industria, innovación e infraestructura).
app.Use(async (context, next) =>
{
    var stopwatch = Stopwatch.StartNew();
    var method = context.Request.Method;
    var path = context.Request.Path.HasValue ? context.Request.Path.Value : "/";
    context.Response.OnStarting(() =>
    {
        context.Response.Headers["X-Server-Performance"] = $"{stopwatch.ElapsedMilliseconds}ms";
        return Task.CompletedTask;
    });

    try
    {
        await next();
    }
    finally
    {
        stopwatch.Stop();
        if (!context.Response.HasStarted)
        {
            context.Response.Headers["X-Server-Performance"] = $"{stopwatch.ElapsedMilliseconds}ms";
        }
        Console.WriteLine($"[MONITOR] {method} {path} - {stopwatch.ElapsedMilliseconds}ms");
    }
});

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// Sitemap generado por petición: usa el host y esquema actuales y evita mantener
// enlaces duplicados que puedan quedar desactualizados al cambiar de dominio.
app.MapGet("/sitemap.xml", (HttpContext context) =>
{
    var baseUrl = $"{context.Request.Scheme}://{context.Request.Host}";
    var urls = new[]
    {
        ($"{baseUrl}/", "1.0", "daily"),
        ($"{baseUrl}/Productos", "0.9", "daily"),
        ($"{baseUrl}/promociones-del-mes/barrio-norte", "0.8", "weekly")
    };

    var xml = new StringBuilder();
    xml.AppendLine("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
    xml.AppendLine("<urlset xmlns=\"http://www.sitemaps.org/schemas/sitemap/0.9\">");
    foreach (var (loc, priority, changeFrequency) in urls)
    {
        xml.AppendLine("  <url>");
        xml.AppendLine($"    <loc>{SecurityElement.Escape(loc)}</loc>");
        xml.AppendLine($"    <changefreq>{changeFrequency}</changefreq>");
        xml.AppendLine($"    <priority>{priority}</priority>");
        xml.AppendLine("  </url>");
    }
    xml.AppendLine("</urlset>");
    return Results.Content(xml.ToString(), "application/xml", Encoding.UTF8);
});

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
