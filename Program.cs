using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Serilog;
using yousssef.Data;
using yousssef.Models;
using yousssef.Repositories.Implementations;
using yousssef.Repositories.Interfaces;
using yousssef.Services.Implementations;
using yousssef.Services.Interfaces;

namespace yousssef
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            // ✅ STEP 1: Configure Serilog for comprehensive logging
            Log.Logger = new LoggerConfiguration()
                .WriteTo.Console()
                .WriteTo.File("logs/portfolio-.txt", rollingInterval: RollingInterval.Day)
                .Enrich.FromLogContext()
                .MinimumLevel.Information()
                .CreateLogger();

            try
            {
                Log.Information("🚀 Starting Portfolio Application...");

                var builder = WebApplication.CreateBuilder(args);

                // ✅ STEP 2: Add Serilog
                builder.Host.UseSerilog();

                // ✅ STEP 3: Add MVC Controllers with Views
                builder.Services.AddControllersWithViews();

                // ✅ STEP 4: Configure Database with retry policy
                builder.Services.AddDbContext<ApplicationDbContext>(options =>
                {
                    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                        ?? "Server=(localdb)\\mssqllocaldb;Database=PortfolioDB;Trusted_Connection=true;MultipleActiveResultSets=true;TrustServerCertificate=true";

                    options.UseSqlServer(connectionString, sqlOptions =>
                    {
                        sqlOptions.EnableRetryOnFailure(
                            maxRetryCount: 5,
                            maxRetryDelay: TimeSpan.FromSeconds(10),
                            errorNumbersToAdd: null);
                        sqlOptions.CommandTimeout(60);
                    });

                    // Enable detailed errors in development
                    if (builder.Environment.IsDevelopment())
                    {
                        options.EnableSensitiveDataLogging();
                        options.EnableDetailedErrors();
                    }
                });

                // ✅ STEP 5: Configure Identity with secure settings
                builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
                {
                    // Password settings
                    options.Password.RequireDigit = true;
                    options.Password.RequireLowercase = true;
                    options.Password.RequireUppercase = true;
                    options.Password.RequireNonAlphanumeric = true;
                    options.Password.RequiredLength = 8;

                    // Lockout settings
                    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
                    options.Lockout.MaxFailedAccessAttempts = 5;
                    options.Lockout.AllowedForNewUsers = true;

                    // User settings
                    options.User.RequireUniqueEmail = true;

                    // Sign-in settings
                    options.SignIn.RequireConfirmedEmail = false;
                })
                .AddEntityFrameworkStores<ApplicationDbContext>()
                .AddDefaultTokenProviders();

                // ✅ STEP 6: Configure Cookie & Authentication
                builder.Services.ConfigureApplicationCookie(options =>
                {
                    options.LoginPath = "/Account/Login";
                    options.LogoutPath = "/Account/Logout";
                    options.AccessDeniedPath = "/Account/AccessDenied";
                    options.ExpireTimeSpan = TimeSpan.FromDays(7);
                    options.SlidingExpiration = true;
                    options.Cookie.HttpOnly = true;
                    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                    options.Cookie.SameSite = SameSiteMode.Strict;
                });

                // ✅ STEP 7: Register Repository Pattern & Services
                builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
                builder.Services.AddScoped<ICloudinaryService, CloudinaryService>();
                builder.Services.AddScoped<IFileUploadService, FileUploadService>();
                builder.Services.AddScoped<IEmailService, EmailService>();

                // ✅ STEP 8: Add Session Support
                builder.Services.AddSession(options =>
                {
                    options.IdleTimeout = TimeSpan.FromMinutes(30);
                    options.Cookie.HttpOnly = true;
                    options.Cookie.IsEssential = true;
                    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                });

                // ✅ STEP 9: Add Memory Cache for performance
                builder.Services.AddMemoryCache();

                // ✅ STEP 10: Add Response Compression
                builder.Services.AddResponseCompression(options =>
                {
                    options.EnableForHttps = true;
                });

                var app = builder.Build();

                // ✅ STEP 11: Initialize Database & Seed Data (CRITICAL for first run)
                using (var scope = app.Services.CreateScope())
                {
                    var services = scope.ServiceProvider;
                    try
                    {
                        Log.Information("📦 Initializing database...");

                        var context = services.GetRequiredService<ApplicationDbContext>();

                        // Apply all pending migrations (this creates database if not exists)
                        var pendingMigrations = await context.Database.GetPendingMigrationsAsync();
                        if (pendingMigrations.Any())
                        {
                            Log.Information($"📊 Applying {pendingMigrations.Count()} pending migrations...");
                            await context.Database.MigrateAsync();
                            Log.Information("✅ Migrations applied successfully");
                        }
                        else
                        {
                            Log.Information("✅ Database is up to date");
                        }

                        // Seed initial data
                        Log.Information("🌱 Seeding database...");
                        await DbSeeder.SeedDataAsync(services);

                        Log.Information("✅ Database initialized successfully");
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex, "❌ An error occurred while initializing the database");
                        Log.Error("💡 Try: dotnet ef database drop -f && dotnet ef migrations add InitialCreate && dotnet run");
                        throw; // Re-throw to prevent app from starting with bad database
                    }
                }

                // ✅ STEP 12: Configure HTTP Request Pipeline (Environment-specific)
                if (app.Environment.IsDevelopment())
                {
                    // Development: Show detailed errors
                    app.UseDeveloperExceptionPage();
                    Log.Information("🔧 Running in DEVELOPMENT mode");
                }
                else
                {
                    // Production: Use custom error page
                    app.UseExceptionHandler("/Home/Error");
                    app.UseHsts();
                    Log.Information("🚀 Running in PRODUCTION mode");
                }

                // ✅ STEP 13: Enable Response Compression
                app.UseResponseCompression();

                // ✅ STEP 14: HTTPS Redirection
                app.UseHttpsRedirection();

                // ✅ STEP 15: Static Files (wwwroot)
                app.UseStaticFiles();

                // ✅ STEP 16: Routing
                app.UseRouting();

                // ✅ STEP 17: Authentication & Authorization
                app.UseAuthentication();
                app.UseAuthorization();

                // ✅ STEP 18: Session
                app.UseSession();

                // ✅ STEP 19: Custom 404 Error Handler
                app.UseStatusCodePagesWithReExecute("/Home/NotFound");

                // ✅ STEP 20: Map Static Assets
                app.MapStaticAssets();

                // ✅ STEP 21: Configure Routes
                // Admin Area Route (must come before default)
                app.MapControllerRoute(
                    name: "admin",
                    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

                // Default Route
                app.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}")
                    .WithStaticAssets();

                // ✅ STEP 22: Start Application
                Log.Information("✅ Application configured successfully");
                Log.Information("🌐 Navigate to: http://localhost:5099 or https://localhost:7224");
                Log.Information("🔐 Admin Panel: /Admin/Dashboard");

                await app.RunAsync();
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "💥 Application terminated unexpectedly");
                throw;
            }
            finally
            {
                await Log.CloseAndFlushAsync();
            }
        }
    }
}

