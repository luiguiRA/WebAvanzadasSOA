using CoreWCF;
using CoreWCF.Configuration;
using CoreWCF.Description;
using Microsoft.EntityFrameworkCore;
using ProductosTest.Data;
using ProductosTest.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Configurar DB (PostgreSQL)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql("Host=localhost;Port=5432;Database=postgres;Username=postgres;Password=admin04")
);

// 2. Configurar CoreWCF
builder.Services.AddServiceModelServices();
builder.Services.AddServiceModelMetadata();
builder.Services.AddTransient<InventarioService>();

// 3. Configurar CORS para Angular
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", p =>
        p.AllowAnyOrigin()
         .AllowAnyHeader()
         .AllowAnyMethod());
});

var app = builder.Build();

app.UseCors("AllowAngular");

// 4. Exponer el endpoint SOAP
app.UseServiceModel(serviceBuilder =>
{
    serviceBuilder.AddService<InventarioService>(); 
    serviceBuilder.AddServiceEndpoint<InventarioService, IInventarioService>(
        new BasicHttpBinding(), 
        "/InventarioService.svc"); // [cite: 121, 122]

    // --- ESTA ES LA PARTE QUE SOLUCIONA TU ERROR ---
    var serviceMetadataBehavior = app.Services.GetRequiredService<ServiceMetadataBehavior>();
    serviceMetadataBehavior.HttpGetEnabled = true; // Permite obtener el WSDL vía navegador
});

app.Run();
