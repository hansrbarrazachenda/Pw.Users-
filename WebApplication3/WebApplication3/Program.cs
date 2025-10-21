using Microsoft.EntityFrameworkCore;
using UsuariosWebEFCore.Models;

var builder = WebApplication.CreateBuilder(args);

// ?? Agregar EF Core en memoria
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("UsuariosDB"));

// MVC
builder.Services.AddControllersWithViews();

var app = builder.Build();

// ?? Configurar la app web
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Usuarios}/{action=Index}/{id?}");

app.Run();