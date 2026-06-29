using Microsoft.EntityFrameworkCore;
using MyFirstUnitTestProject.Data;
using MyFirstUnitTestProject.Helpers;
using MyFirstUnitTestProject.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.
    Services.
    AddControllersWithViews();

builder.Services.AddScoped<IProduct, ImplementProduct>();

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default"));
});

var app = builder.Build();

app.UseStaticFiles();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
