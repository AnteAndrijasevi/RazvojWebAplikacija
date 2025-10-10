using Microsoft.EntityFrameworkCore;
using GameTracker.DataAccess.Data;
using GameTracker.DataAccess.Interfaces;
using GameTracker.DataAccess.Repositories;
using GameTracker.Common.Interfaces;
using GameTracker.Business.Services;
using GameTracker.Business.Interfaces;
using GameTrackerWeb.Mapping;
using GameTracker.Business.Mapping;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<GamePlatformContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IGameRepository, GameRepository>();
builder.Services.AddScoped<IGameTypeRepository, GameTypeRepository>();
builder.Services.AddScoped<IGenreRepository, GenreRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IReviewRepository, ReviewRepository>();

builder.Services.AddScoped<ILoggingService, LoggingService>();
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddScoped<IGameService, GameService>();
builder.Services.AddScoped<IGameTypeService, GameTypeService>();
builder.Services.AddScoped<IGenreService, GenreService>();
builder.Services.AddScoped<IReviewService, ReviewService>();

builder.Services.AddAutoMapper(typeof(BusinessMappingProfile), typeof(MvcMappingProfile));

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.MapGet("/", () => Results.Redirect("/Account/Login"));

if (app.Environment.IsDevelopment())
{
    using (var scope = app.Services.CreateScope())
    {
        var context = scope.ServiceProvider.GetRequiredService<GamePlatformContext>();
        var loggingService = scope.ServiceProvider.GetRequiredService<ILoggingService>();
        var authService = scope.ServiceProvider.GetRequiredService<IAuthService>();

        try
        {
            await context.Database.CanConnectAsync();

            await EnsureAdminUserExists(context, authService, loggingService);

            await loggingService.LogInfoAsync("MVC WebApp aplikacija je pokrenuta i povezana s bazom podataka. Repository pattern implementiran.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Greška pri povezivanju s bazom: {ex.Message}");
        }
    }
}

static async Task EnsureAdminUserExists(GamePlatformContext context, IAuthService authService, ILoggingService loggingService)
{
    try
    {
        Console.WriteLine(" Provjeravam admin korisnika...");

        var existingAdmin = await context.Users.FirstOrDefaultAsync(u => u.Username == "admin");

        if (existingAdmin != null)
        {
            Console.WriteLine($" Admin korisnik već postoji. ID: {existingAdmin.Id}");

            var testPassword = authService.VerifyPassword("admin123", existingAdmin.PasswordHash);
            Console.WriteLine($"   Test lozinke 'admin123': {(testPassword ? "VALJANA" : "NEVALJANA")}");

            if (!testPassword)
            {
                Console.WriteLine("Ažuriram lozinku admin korisnika...");
                existingAdmin.PasswordHash = authService.HashPassword("admin123");
                await context.SaveChangesAsync();
                Console.WriteLine("Lozinka ažurirana!");
            }

            return;
        }

        Console.WriteLine("🔄 Kreiranje admin korisnika...");

        var passwordHash = authService.HashPassword("admin123");
        Console.WriteLine($"   Generirani hash: {passwordHash.Substring(0, 20)}...");

        var hashTest = authService.VerifyPassword("admin123", passwordHash);
        Console.WriteLine($"   Test hasha: {(hashTest ? "ISPRAVAN" : "NEISPRAVAN")}");

        var adminUser = new GameTracker.DataAccess.Models.User
        {
            Username = "admin",
            Email = "admin@gameplatform.com",
            PasswordHash = passwordHash,
            FirstName = "Admin",
            LastName = "User",
            CreatedDate = DateTime.Now
        };

        context.Users.Add(adminUser);
        await context.SaveChangesAsync();

        await loggingService.LogInfoAsync("Kreiran admin korisnik: admin / admin123");
        Console.WriteLine("Admin korisnik uspješno kreiran!");
        Console.WriteLine("   Username: admin");
        Console.WriteLine("   Password: admin123");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Greška pri kreiranju admin korisnika: {ex.Message}");
        Console.WriteLine($"   Stack trace: {ex.StackTrace}");
    }
}

app.Run();