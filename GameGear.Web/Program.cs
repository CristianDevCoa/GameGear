using GameGear.Core.Data;
using GameGear.Core.Interfaces;
using GameGear.Core.Services;
using GameGear.Core.Services.Sql;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// El filtro de antifalsificación exige un token en cada formulario POST (los formularios
// con asp-action lo incluyen solos). Evita que otra página envíe acciones a nombre del usuario.
builder.Services.AddControllersWithViews(opciones =>
{
    opciones.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
});
builder.Services.AddHttpContextAccessor();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Interruptor en appsettings.json:
//   "UsarBaseDeDatos": true   -> los datos se guardan en SQL Server
//   "UsarBaseDeDatos": false  -> los datos viven en memoria (se pierden al cerrar)
// Gracias a las interfaces, los controladores y las vistas no se enteran del cambio.
bool usarBaseDeDatos = builder.Configuration.GetValue<bool>("UsarBaseDeDatos");

if (usarBaseDeDatos)
{
    string cadenaConexion = builder.Configuration.GetConnectionString("GameGear");

    builder.Services.AddSingleton(new ConexionBD(cadenaConexion));
    builder.Services.AddSingleton<IGestorUsuarios, GestorUsuariosSql>();
    builder.Services.AddSingleton<IGestorProductos, GestorProductosSql>();
    builder.Services.AddSingleton<IGestorPedidos, GestorPedidosSql>();
    builder.Services.AddSingleton<IGestorCalificaciones, GestorCalificacionesSql>();
}
else
{
    builder.Services.AddSingleton<IGestorUsuarios, GestorUsuarios>();
    builder.Services.AddSingleton<IGestorProductos, GestorProductos>();
    builder.Services.AddSingleton<IGestorPedidos, GestorPedidos>();
    builder.Services.AddSingleton<IGestorCalificaciones, GestorCalificaciones>();
}

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseSession();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Catalogo}/{action=Index}/{id?}");

app.Run();
