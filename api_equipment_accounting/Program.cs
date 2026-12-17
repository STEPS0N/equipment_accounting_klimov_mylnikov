using api_equipment_accounting.DbConfig;
using api_equipment_accounting.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.EnableAnnotations();

    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Система учёта оборудования техникума",
        Version = "v1",
        Description = "API для управления реестром оборудования, типами и историей перемещений."
    });
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddHttpClient("ExternalAuth", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ExternalAuth:BaseUrl"]!);
});

builder.Services.AddHttpClient("ExternalRooms", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ExternalAuth:RoomsBaseUrl"]!);
    client.Timeout = TimeSpan.FromMinutes(5);
});

builder.Services.AddHttpClient<GigaChatImageService>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(90);
})
.ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
{
    ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.UseStaticFiles();

app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

app.Run();