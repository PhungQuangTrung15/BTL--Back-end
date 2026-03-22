using Microsoft.EntityFrameworkCore;
using WebDienThoai.Models;
using WebDienThoai.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<DienthoaiContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("MyStoreCtx")));

builder.Services.AddScoped<INavigationMenuService, NavigationMenuService>();

builder.Services.AddControllersWithViews();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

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

// Middleware kiểm tra admin
app.Use(async (context, next) =>
{
    var path = context.Request.Path.Value?.ToLower() ?? "";
    if (path.StartsWith("/admin"))
    {
        var role = context.Session.GetString("Role");
        if (role != "admin")
        {
            context.Response.Redirect("/Account/Login");
            return;
        }
    }
    await next.Invoke();
});

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
);

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();