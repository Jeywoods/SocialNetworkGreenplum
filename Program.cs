using GreenswampSite.Services;
using GreenswampSite.Data;
using Microsoft.EntityFrameworkCore;
using Middleware;
using Microsoft.AspNetCore.Mvc;
using GreenswampSite.Models;
using Microsoft.AspNetCore.Identity;

DotNetEnv.Env.Load();

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();

// Сервисы
builder.Services.AddControllersWithViews();
builder.Services.AddControllers(); // Добавлено для API контроллеров
builder.Services.AddHttpContextAccessor(); // ДОБАВИТЬ ЭТУ СТРОКУ
builder.Services.AddTransient<IMailService, MailService>();
builder.Services.AddTransient<ICsvService, CsvService>();
builder.Services.AddScoped<IHashtagService, HashtagService>();

// DbContext для основной БД
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// DbContext для Identity
builder.Services.AddDbContext<AppIdentityDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("IdentityConnection")));

// Identity
builder.Services.AddIdentity<Auth, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<AppIdentityDbContext>()
.AddDefaultTokenProviders();

// Настройка Cookie
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromDays(14);
    options.SlidingExpiration = true;
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); // Важно для доступа к загруженным файлам из папки wwwroot
app.UseRouting();

app.UseMiddleware<RequestLoggingMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

// Маршруты
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapControllers();

// Короткие маршруты для страниц
app.MapControllerRoute(name: "about", pattern: "about", defaults: new { controller = "Home", action = "About" });
app.MapControllerRoute(name: "contact", pattern: "contact", defaults: new { controller = "Home", action = "Contact" });
app.MapControllerRoute(name: "privacy", pattern: "privacy", defaults: new { controller = "Home", action = "Privacy" });
app.MapControllerRoute(name: "tos", pattern: "tos", defaults: new { controller = "Home", action = "Tos" });
app.MapControllerRoute(name: "feed", pattern: "feed", defaults: new { controller = "Feed", action = "Index" });
app.MapControllerRoute(name: "profile", pattern: "Profile/{username}", defaults: new { controller = "Profile", action = "Index" });
app.MapControllerRoute(name: "post", pattern: "Post/{id}", defaults: new { controller = "Post", action = "Index" });
app.MapControllerRoute(name: "ponds", pattern: "Ponds/{tag}", defaults: new { controller = "Ponds", action = "Index" });

// API для подписки
app.MapPost("/api/subscribe", async ([FromBody] string email, IMailService mailService) =>
{
    Console.WriteLine($"Email: {email}");
    if (string.IsNullOrEmpty(email)) return Results.BadRequest("Email required");
    try
    {
        bool result = mailService.SendEmail(email, "Welcome to Greenswamp!", "Thank you for subscribing!");
        return result ? Results.Ok("Email sent") : Results.Problem("Failed to send email");
    }
    catch (Exception ex)
    {
        return Results.Problem(ex.Message);
    }
});

// 404 для всего остального
app.MapFallback(context =>
{
    context.Response.Redirect("/Home/NotFound");
    return Task.CompletedTask;
});

app.Run();