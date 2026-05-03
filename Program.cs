using GreenswampSite.Services;
using GreenswampSite.Data;
using Microsoft.EntityFrameworkCore;
using Middleware;
using Microsoft.AspNetCore.Mvc;

// Загружаем .env файл
DotNetEnv.Env.Load();

var builder = WebApplication.CreateBuilder(args);

// Настройка логирования
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

builder.Services.AddRazorPages();
builder.Services.AddTransient<IMailService, MailService>();
builder.Services.AddTransient<ICsvService, CsvService>();
builder.Services.AddScoped<IHashtagService, HashtagService>();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// Middleware для логирования
app.UseMiddleware<RequestLoggingMiddleware>();

app.MapRazorPages();

// Endpoint для подписки
app.MapPost("/api/subscribe", async ([FromBody] string email, IMailService mailService) =>
{
    Console.WriteLine($"=== SUBSCRIBE ATTEMPT ===");
    Console.WriteLine($"Email: {email}");

    if (string.IsNullOrEmpty(email))
    {
        Console.WriteLine("Email is empty");
        return Results.BadRequest("Email required");
    }

    try
    {
        bool result = mailService.SendEmail(email, "Welcome to Greenswamp!", "Thank you for subscribing!");
        Console.WriteLine($"Send result: {result}");

        if (result)
        {
            Console.WriteLine($"Success! Email sent to {email}");
            return Results.Ok("Email sent");
        }
        else
        {
            Console.WriteLine($"Failed to send email to {email}");
            return Results.Problem("Failed to send email");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"EXCEPTION: {ex.Message}");
        Console.WriteLine($"Stack trace: {ex.StackTrace}");
        return Results.Problem(ex.Message);
    }
});

// Резервный маршрут для 404
app.MapFallbackToPage("/404");

// Настройка 404
app.UseStatusCodePagesWithReExecute("/404");

app.Run();