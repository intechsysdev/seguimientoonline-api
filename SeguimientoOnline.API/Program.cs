using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SeguimientoOnline.API.Documentacion;
using SeguimientoOnline.DataBase;
using SeguimientoOnline.Service.Command;

var builder = WebApplication.CreateBuilder(args);
ConfigurationManager configuration = builder.Configuration;
// Add services to the container.
builder.Services.AddTransient<IReportCommand, ReportCommand>();
builder.Services.AddDbContext<ApplicationDbContext>(
            options => options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection")
            ));
builder.Services.AddControllers();
// Documentacion: pagina en /docs y contrato en /swagger/v1/swagger.json. Ver Documentacion/README.md
builder.Services.AddDocumentacion();

// CORS: origenes permitidos en appsettings.json -> "Cors:AllowedOrigins"
// (Seguimiento en Azure Static Web Apps, desarrollo local, etc.)
var corsOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options =>
{
    options.AddPolicy("Front", policy => policy
        .WithOrigins(corsOrigins)
        .AllowAnyHeader()
        .AllowAnyMethod());
});

var app = builder.Build();


app.UseDocumentacion();


app.UseHttpsRedirection();

// CORS debe ir ANTES de UseAuthorization para que el preflight OPTIONS
// se responda correctamente.
app.UseCors("Front");

app.UseAuthorization();

app.MapControllers();
app.MapDocumentacion();

app.Run();