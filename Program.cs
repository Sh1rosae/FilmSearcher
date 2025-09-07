using FilmSearcher.Models;
using FilmSearcher.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using System.IO;

var builder = WebApplication.CreateBuilder(args);

// Получаем строку подключения из конфигурации (appsettings.json)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// Настраиваем DataProtection: сохраняем ключи в папке "keys" и задаем имя приложения
builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(Path.Combine(builder.Environment.ContentRootPath, "keys")))
    .SetApplicationName("FilmSearcherApp");

// Регистрируем контекст базы данных с использованием строки подключения
builder.Services.AddDbContext<FilmSearcherSiteContext>(options =>
    options.UseSqlServer(connectionString));

// Регистрируем контроллеры и представления
builder.Services.AddControllersWithViews();

// Настройка аутентификации с cookie
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Auth/Login";
        options.AccessDeniedPath = "/Home/Error";
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;    
        options.Cookie.SameSite = Microsoft.AspNetCore.Http.SameSiteMode.None;
        options.ExpireTimeSpan = TimeSpan.FromDays(1);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();
builder.Services.AddTransient<EmailService>();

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
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
