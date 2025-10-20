using CRUDData;
using CRUDData.Modelo;
using Microsoft.Extensions.Configuration;

var builder = WebApplication.CreateBuilder(args);

// 🚀 Agregar soporte para controladores con vistas (MVC)
builder.Services.AddControllersWithViews();

builder.Services.AddHttpClient();

// 🔧 Configurar la cadena de conexión desde el appsettings.json
builder.Services.Configure<ConnectionStrings>(builder.Configuration.GetSection("ConnectionStrings"));

// Si necesitas acceder a la cadena de conexión directamente, puedes configurarla de la siguiente manera:
// builder.Services.AddSingleton<IConfiguration>(builder.Configuration);

builder.Services.AddSingleton<UsuariosDATA>();
builder.Services.AddScoped<UsuariosDATA>();

var app = builder.Build();

// 🌐 Middleware para desarrollo
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

// 🌐 Habilitar archivos estáticos (wwwroot)
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// 🔁 Agregar rutas MVC
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Usuario}/{action=Usuarios}/{id?}");

app.Run();
