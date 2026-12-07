using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SupportHub.Business.Extensions;
using SupportHub.Data;
using SupportHub.Data.Entities;
using SupportHub.Data.Extensions;
using SupportHub.Data.Seed;
using SupportHub.Web.Services;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");

// Data (DbContext + repositories) and Business (services)
builder.Services.AddDataLayer(connectionString);
builder.Services.AddBusinessServices();

// Identity
builder.Services
    .AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.User.RequireUniqueEmail = true;
        options.Password.RequiredLength = 8;
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireNonAlphanumeric = true;
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;
    options.Cookie.HttpOnly = true;
});

// Every POST requires an anti-forgery token
builder.Services.AddControllersWithViews(options =>
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));

// Seeding (SuperAdmin credentials come from User Secrets in development)
builder.Services.AddSingleton(new SuperAdminSeedOptions(
    builder.Configuration["SuperAdmin:Email"],
    builder.Configuration["SuperAdmin:Password"],
    builder.Configuration["SuperAdmin:FullName"]));
builder.Services.AddHostedService<DatabaseSeedService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// 404 / 403 / etc. are re-executed through HomeController.HttpStatus
app.UseStatusCodePagesWithReExecute("/Home/HttpStatus", "?code={0}");

//app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
