using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using RUNE.Database;
using RUNE.Models;

namespace RUNE.Database;

public static class DatabaseRegistration
{
    public static IServiceCollection AddRuneDatabase(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        var useDevelopmentSqlite = environment.IsDevelopment()
            && string.Equals(configuration["Database:Provider"], "Sqlite", StringComparison.OrdinalIgnoreCase);

        if (useDevelopmentSqlite)
        {
            var dataDirectory = Path.Combine(environment.ContentRootPath, "App_Data");
            Directory.CreateDirectory(dataDirectory);
            var databasePath = Path.Combine(dataDirectory, "rune-dev.db");
            services.AddDbContext<ApplicationDbContext>(options => options.UseSqlite($"Data Source={databasePath}"));
        }
        else
        {
            var connectionString = configuration.GetConnectionString("DATABASE_URL")
                ?? configuration["DATABASE_URL"];
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new InvalidOperationException("PostgreSQL connection string is missing. Set ConnectionStrings:DATABASE_URL or DATABASE_URL.");

            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseNpgsql(NormalizePostgresConnectionString(connectionString)));
        }

        return services;
    }

    private static string NormalizePostgresConnectionString(string value)
    {
        if (!Uri.TryCreate(value, UriKind.Absolute, out var databaseUri)
            || (databaseUri.Scheme != "postgres" && databaseUri.Scheme != "postgresql"))
        {
            var parts = value.Split(';', StringSplitOptions.RemoveEmptyEntries)
                .Where(part => !part.Split('=', 2)[0].Trim().Replace('_', ' ')
                    .Equals("channel binding", StringComparison.OrdinalIgnoreCase));
            return string.Join(";", parts);
        }

        var builder = new NpgsqlConnectionStringBuilder
        {
            Host = databaseUri.Host,
            Port = databaseUri.IsDefaultPort || databaseUri.Port < 0 ? 5432 : databaseUri.Port,
            Database = Uri.UnescapeDataString(databaseUri.AbsolutePath.TrimStart('/')),
        };
        var userInfo = databaseUri.UserInfo.Split(':', 2);
        if (userInfo.Length > 0 && !string.IsNullOrEmpty(userInfo[0]))
            builder.Username = Uri.UnescapeDataString(userInfo[0]);
        if (userInfo.Length > 1)
            builder.Password = Uri.UnescapeDataString(userInfo[1]);

        foreach (var parameter in databaseUri.Query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var parts = parameter.Split('=', 2);
            var key = Uri.UnescapeDataString(parts[0].Replace('+', ' '));
            if (key.Replace('_', ' ').Equals("channel binding", StringComparison.OrdinalIgnoreCase))
                continue;
            builder[key] = parts.Length > 1
                ? Uri.UnescapeDataString(parts[1].Replace('+', ' '))
                : string.Empty;
        }
        return builder.ConnectionString;
    }
}


