//using Microsoft.EntityFrameworkCore;
//using Project_MVC_Core.Model;

//var builder = WebApplication.CreateBuilder(args);
//builder.Services.AddDbContext<FoodDbContext>(op => op.UseSqlServer(builder.Configuration.GetConnectionString("db")));
//builder.Services.AddControllersWithViews();
//var app = builder.Build();
//app.UseStaticFiles();
//app.MapDefaultControllerRoute();

//app.Run();

using Microsoft.EntityFrameworkCore;
using Project_MVC_Core.Model;

var builder = WebApplication.CreateBuilder(args);

// Configure services
builder.Services.AddDbContext<FoodDbContext>(op =>
    op.UseSqlServer(builder.Configuration.GetConnectionString("db")));
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization(); // If you use [Authorize]

// Configure route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=FoodItems}/{action=Index}/{id?}");

app.Run();

