using FacturasApi.Models;
using FacturasApi.Pdf;
using FacturasApi.Services;
using QuestPDF.Infrastructure;

// Licencia Community de QuestPDF: gratuita para uso académico, personal y empresas con
// ingresos anuales menores a 1 millón de USD (https://www.questpdf.com/license/).
QuestPDF.Settings.License = LicenseType.Community;

var builder = WebApplication.CreateBuilder(args);

// ---------- Configuración (appsettings.json) ----------
builder.Services.Configure<Empresa>(builder.Configuration.GetSection("Empresa"));
builder.Services.Configure<OpcionesFactura>(builder.Configuration.GetSection("Factura"));

// ---------- Servicios de la aplicación (inyección de dependencias) ----------
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<IClienteRepository, ClienteRepositoryMock>();   // datos mock
builder.Services.AddSingleton<IProductoRepository, ProductoRepositoryMock>(); // datos mock
builder.Services.AddScoped<IFacturaService, FacturaService>();
builder.Services.AddSingleton<IFacturaPdfService, FacturaPdfService>();

builder.Services.AddControllers();

// Errores en formato estándar ProblemDetails (JSON) con su código HTTP.
builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();   // 500 en JSON sin mostrar detalles internos
app.UseStatusCodePages();
app.UseHttpsRedirection();

app.MapControllers();

app.Run();

// Necesario para las pruebas de integración (WebApplicationFactory<Program>).
public partial class Program;
