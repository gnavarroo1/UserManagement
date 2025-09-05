using Microsoft.EntityFrameworkCore;
using UserManagementAPI.Configuration;
using UserManagementAPI.Data;
using UserManagementAPI.Enums;
using UserManagementAPI.Services.Providers;
using Microsoft.Extensions.Options;

namespace UserManagementAPI.Services
{
    public static class DatabaseServiceFactory
    {
        public static void ConfigureDatabaseServices(this IServiceCollection services, IConfiguration configuration)
        {
            var dbConfig = configuration.GetSection("Database").Get<DatabaseConfiguration>() ?? new DatabaseConfiguration();
            services.Configure<DatabaseConfiguration>(configuration.GetSection("Database"));

            switch (dbConfig.Provider)
            {
                case DatabaseProvider.InMemory:
                    services.AddDbContext<UserManagementDbContext>(options =>
                        options.UseInMemoryDatabase(dbConfig.DatabaseName));
                    services.AddScoped<IDatabaseService, InMemoryDatabaseService>();
                    break;

                case DatabaseProvider.SQLite:
                    services.AddDbContext<UserManagementDbContext>(options =>
                        options.UseSqlite(dbConfig.ConnectionString));
                    services.AddScoped<IDatabaseService, SqliteDatabaseService>();
                    break;

                case DatabaseProvider.MySQL:
                    services.AddDbContext<UserManagementDbContext>(options =>
                        options.UseMySql(dbConfig.ConnectionString, ServerVersion.AutoDetect(dbConfig.ConnectionString)));
                    services.AddScoped<IDatabaseService, MySqlDatabaseService>();
                    break;

                case DatabaseProvider.SqlServer:
                    services.AddDbContext<UserManagementDbContext>(options =>
                        options.UseSqlServer(dbConfig.ConnectionString));
                    services.AddScoped<IDatabaseService, SqlServerDatabaseService>();
                    break;

                case DatabaseProvider.PostgreSQL:
                    services.AddDbContext<UserManagementDbContext>(options =>
                        options.UseNpgsql(dbConfig.ConnectionString));
                    services.AddScoped<IDatabaseService, PostgreSqlDatabaseService>();
                    break;

                case DatabaseProvider.MongoDB:
                    // MongoDB requiere una implementación especial ya que no usa EF Core
                    services.AddScoped<IDatabaseService, MongoDbDatabaseService>();
                    break;

                default:
                    throw new ArgumentException($"Unsupported database provider: {dbConfig.Provider}");
            }
        }
    }
}