using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.OpenApi.Models;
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
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "SeguimientoOnline.API", Version = "v1" });
});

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


app.UseSwagger();
app.UseSwaggerUI();


app.UseHttpsRedirection();

// CORS debe ir ANTES de UseAuthorization para que el preflight OPTIONS
// se responda correctamente.
app.UseCors("Front");

app.UseAuthorization();

app.MapControllers();

app.Run();