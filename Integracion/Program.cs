using Integracion.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

//  Conexión a la base de datos IntegracionDB
builder.Services.AddDbContext<IntegracionDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("connectionDB")));

//  Cliente HTTP para llamar al Core
builder.Services.AddHttpClient("CoreAPI", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["CoreApiUrl"] ?? "https://localhost:44341/");
});

//  Controladores
builder.Services.AddControllers();

//  Swagger para documentación
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Redirigir a Swagger automáticamente
app.Use(async (context, next) =>
{
    if (context.Request.Path == "/")
    {
        context.Response.Redirect("/swagger/index.html", permanent: false);
        return;
    }
    await next();
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
