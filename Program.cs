using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Performance_Management.ApplicationDbContext;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

#region Configure Authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login/Index"; 
        options.AccessDeniedPath = "/Login/AccessDenied"; 
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30); 
        options.SlidingExpiration = true; 
    });
#endregion

#region SqlServer Connection
builder.Services.AddDbContext<PM_DbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("PM_DBConnection"));
    options.EnableSensitiveDataLogging(); // Add this for detailed SQL logging
});
#endregion



var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=home}/{id?}");

app.Run();
