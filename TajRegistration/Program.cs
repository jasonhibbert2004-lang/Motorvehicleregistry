// TAJ Motor Vehicle Registration website - entry point
// Users log in, view and link their vehicle registrations, and renew them for
// 6 months or 1 year. Before renewing, the site calls the Insurance and Fitness
// web services to make sure both are up to date.

using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TajRegistration.Data;
using TajRegistration.Models;
using TajRegistration.Services;

var builder = WebApplication.CreateBuilder(args);

// MVC, with anti-forgery tokens checked on every form POST (stops cross-site request forgery)
builder.Services.AddControllersWithViews(o => o.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));

builder.Services.AddScoped<ITajRepository, TajRepository>();
builder.Services.AddScoped<RenewalService>();
builder.Services.AddSingleton<IPasswordHasher<UserAccount>, PasswordHasher<UserAccount>>();

// Web service clients. Addresses come from appsettings.json ("Services" section).
builder.Services.AddHttpClient<InsuranceClient>(c =>
{
    c.BaseAddress = new Uri(builder.Configuration["Services:InsuranceBaseUrl"]!);
    c.Timeout = TimeSpan.FromSeconds(10);
});
builder.Services.AddHttpClient<FitnessClient>(c =>
{
    c.BaseAddress = new Uri(builder.Configuration["Services:FitnessBaseUrl"]!);
    c.Timeout = TimeSpan.FromSeconds(10);
});

// Login cookie: HTTPS only, hidden from JavaScript, expires after 30 idle minutes
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o =>
    {
        o.LoginPath = "/Account/Login";
        o.LogoutPath = "/Account/Logout";
        o.AccessDeniedPath = "/Account/Login";
        o.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        o.SlidingExpiration = true;
        o.Cookie.Name = "TAJ.Auth";
        o.Cookie.HttpOnly = true;
        o.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        o.Cookie.SameSite = SameSiteMode.Lax;
    });
builder.Services.AddAuthorization();

var app = builder.Build();

// User-friendly error handling: crashes go to a friendly error page (never a stack trace),
// and 404s etc. go to a friendly "page not found" page
app.UseExceptionHandler("/Home/Error");
app.UseStatusCodePagesWithReExecute("/Home/StatusCode/{0}");

// Security: HTTPS everywhere (HSTS tells browsers to stick to HTTPS)
if (!app.Environment.IsDevelopment()) app.UseHsts();
app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
