using GymManagementSystemG02.Contexts;
using GymManagementSystemG02.DataSeeding;
using GymManagementSystemG02.Repositories.Classes;
using GymManagementSystemG02.Repositories.Interfaces;
using GymManagementSystemG02.Services.Classes;
using GymManagementSystemG02.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystemG02
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllersWithViews(options =>
            {
                // Session 06: every POST is anti-forgery checked, not only the actions that remember the attribute
                options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());

                // Friendly message when a dropdown value (like the "Choose a specialty" option) can't be bound
                options.ModelBindingMessageProvider.SetAttemptedValueIsInvalidAccessor((value, field) => $"Please choose a valid {field}");
            });

            // Use a connection string that actually works on this machine: the configured one,
            // or SQL Server LocalDB (the instance that ships with Visual Studio) as a fallback.
            // ResolveConnectionString also creates the database and applies the migrations.
            var connectionString = ResolveConnectionString(builder.Configuration);

            builder.Services.AddDbContext<GymDbContext>(options =>
            {
                options.UseSqlServer(connectionString);
            });

            // AutoMapper: the overload that takes a configuration action plus the assembly to scan for Profiles
            builder.Services.AddAutoMapper(cfg => { }, typeof(Program).Assembly);

            // Repositories
            builder.Services.AddScoped<IPlanRepository, PlanRepository>();
            builder.Services.AddScoped<IMembershipRepository, MembershipRepository>();
            builder.Services.AddScoped<IMemberRepository, MemberRepository>();
            builder.Services.AddScoped<ITrainerRepository, TrainerRepository>();
            builder.Services.AddScoped<ISessionRepository, SessionRepository>();

            // The generic repository itself: any IGenericRepository<TEntity> resolves to GenericRepository<TEntity>
            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

            // Services
            builder.Services.AddScoped<IPlanService, PlanService>();
            builder.Services.AddScoped<IMemberService, MemberService>();
            builder.Services.AddScoped<ITrainerService, TrainerService>();
            builder.Services.AddScoped<IMembershipService, MembershipService>();
            builder.Services.AddScoped<ISessionService, SessionService>();

            // Files: uploads, reads and deletes for every module that needs them
            builder.Services.AddScoped<IAttachmentService, AttachmentService>();

            var app = builder.Build();

            #region Data Seeding And Migrate Database

            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

            // Plans, Trainers and Members are filled the first time the app runs, from wwwroot/Files.
            var seedFilePath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "Files");
            GymDataSeeding.SeedAsync(dbContext, seedFilePath, logger).GetAwaiter().GetResult();

            #endregion

            app.UseStaticFiles();
            app.UseRouting();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Plan}/{action=Index}/{id?}");

            app.Run();
        }

        /// <summary>
        /// Returns the connection string the app should use, and makes sure the database exists.
        /// It tries the connection string from appsettings.json first, then SQL Server LocalDB
        /// (the instance that installs with Visual Studio), and applies the EF Core migrations
        /// with whichever one connects. The chosen connection is printed to the console.
        /// </summary>
        private static string ResolveConnectionString(IConfiguration configuration)
        {
            const string localDbConnection = @"Server=(localdb)\MSSQLLocalDB;Database=GymDb02;Trusted_Connection=True;TrustServerCertificate=True";
            var configuredConnection = configuration.GetConnectionString("DefaultConnection");

            var candidates = new List<(string Label, string Connection)>
            {
                ("the connection string in appsettings.json", configuredConnection ?? string.Empty),
                ("the SQL Server LocalDB fallback", localDbConnection),
            };

            var failures = new List<string>();
            var attempted = new List<string>();

            foreach (var (label, connection) in candidates)
            {
                if (string.IsNullOrWhiteSpace(connection))
                {
                    failures.Add($"{label}: no value set");
                    continue;
                }

                // Do not retry the same string twice (for example when appsettings.json
                // already points at LocalDB and that connection failed).
                if (attempted.Contains(connection))
                {
                    continue;
                }

                attempted.Add(connection);

                try
                {
                    var options = new DbContextOptionsBuilder<GymDbContext>()
                        .UseSqlServer(connection)
                        .Options;

                    using (var db = new GymDbContext(options))
                    {
                        db.Database.Migrate();
                    }

                    Console.WriteLine($"[Startup] Database ready using {label} ({Describe(connection)}).");
                    return connection;
                }
                catch (Exception ex)
                {
                    failures.Add($"{label} ({Describe(connection)}): {ex.Message}");
                }
            }

            Console.WriteLine("[Startup] Could not create or update the database with either connection string.");
            foreach (var failure in failures)
            {
                Console.WriteLine($"[Startup]   {failure}");
            }
            Console.WriteLine("[Startup] Fix ConnectionStrings:DefaultConnection in appsettings.json, or install SQL Server LocalDB. See README.md.");

            return configuredConnection ?? localDbConnection;
        }

        /// <summary>Server and database of a connection string, without any credentials.</summary>
        private static string Describe(string connectionString)
        {
            try
            {
                var parsed = new SqlConnectionStringBuilder(connectionString);
                return $"Server={parsed.DataSource};Database={parsed.InitialCatalog}";
            }
            catch
            {
                return "unreadable connection string";
            }
        }
    }
}
