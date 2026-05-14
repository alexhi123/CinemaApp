using Microsoft.EntityFrameworkCore;
using Movie.Data;
using Movie.Services.Interfaces;
using Movie.Services.Implementations;
using Movie.Components;

var builder = WebApplication.CreateBuilder(args);

// 1. DbContext
builder.Services.AddDbContext<CinemaDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Blazor Server - ВАЖНО!
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// 3. Сервисы
builder.Services.AddScoped<IMovieService, MovieService>();

var app = builder.Build();

// 4. Middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

// 5. Mapping Razor Components - ВАЖНО!
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// 6. Инициализация БД
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CinemaDbContext>();
    try
    {
        await db.Database.MigrateAsync();
        await DbInitializer.Initialize(scope.ServiceProvider);
        Console.WriteLine("✅ База данных инициализирована");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ Ошибка: {ex.Message}");
    }
}

Console.WriteLine("🚀 Приложение запущено на http://localhost:5240");
app.Run();