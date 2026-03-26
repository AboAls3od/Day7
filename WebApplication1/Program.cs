using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using LibraryManagementSystem;
using Microsoft.AspNetCore.Identity;
using LibraryManagementSystem.Entities;
using Microsoft.Extensions.Logging;

namespace WebApplication1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllersWithViews();

            builder.Services.AddDbContext<LibraryContext>(options =>
                options
                    .UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
                    .ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning))
            );

            builder.Services.AddScoped<LibraryManagementSystem.Repositories.BookRepository>();
            builder.Services.AddScoped<LibraryManagementSystem.Repositories.MemberRepository>();

            builder.Services.AddIdentity<Librarain, IdentityRole>(options =>
            {
                options.Password.RequireDigit           = true;
                options.Password.RequiredLength         = 6;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase       = false;
            })
                .AddEntityFrameworkStores<LibraryContext>()
                .AddDefaultTokenProviders();

            // Redirect to our custom Account/Login when [Authorize] is hit
            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath       = "/Account/Login";
                options.AccessDeniedPath = "/Account/Login";
            });
            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
                var db = scope.ServiceProvider.GetRequiredService<LibraryContext>();

                try
                {   
                    db.Database.Migrate();
                }
                catch (InvalidOperationException ex)
                {
                    logger.LogWarning(ex, "EF Core detected pending model changes. The application will continue, but the database schema may be out of sync with the model.");
                    logger.LogInformation("To bring database up-to-date create and apply a migration from the solution root:");
                    logger.LogInformation("  dotnet ef migrations add InitialCreate --project Task1 --startup-project WebApplication1");
                    logger.LogInformation("  dotnet ef database update --project Task1 --startup-project WebApplication1");
                    logger.LogInformation("  dotnet ef dbcontext list --project Task1 --startup-project WebApplication1");
                }

                // seed (safe to run even if migration was skipped)
                try
                {
                    WebApplication1.Data.SeedData.Initialize(scope.ServiceProvider);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "SeedData failed. If the database schema is not created, create/apply migrations first.");
                }
            }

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
        }
    }
}
