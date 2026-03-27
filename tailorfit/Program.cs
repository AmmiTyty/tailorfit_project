using tailorfit.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ✅ Add Database (MySQL)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DefaultConnection"))
    ));

// ✅ Add MVC
builder.Services.AddControllersWithViews();

// ✅ Add Session (VERY IMPORTANT FOR CART)
builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// ✅ Error handling
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// ✅ IMPORTANT: Enable static files (CSS, Bootstrap, images)
app.UseStaticFiles();

app.UseRouting();

// ✅ Enable session BEFORE endpoints
app.UseSession();

app.UseAuthorization();

// ❌ REMOVE MapStaticAssets (it causes issues sometimes)
// app.MapStaticAssets();   ❌ REMOVE THIS

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// ❌ REMOVE .WithStaticAssets()
// .WithStaticAssets(); ❌ REMOVE THIS

app.Run();