var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();


app.UseStaticFiles();
app.UseStatusCodePagesWithReExecute("/Home/PageNotFound");
app.UseRouting();

app.MapAreaControllerRoute(
    name: "help",
    areaName: "Help",
    pattern: "Help/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
