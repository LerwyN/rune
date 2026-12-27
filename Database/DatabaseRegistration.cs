using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using RUNE.Database;
using RUNE.Models;

namespace RUNE.Database;

public static class DatabaseRegistration
{
    private static string? GetPostgresConnectionString(IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DATABASE_URL");
        return string.IsNullOrWhiteSpace(connectionString)
            ? configuration["DATABASE_URL"]
            : connectionString;
    }

    public static bool UsesSqlite(IConfiguration configuration)
    {
        // Ortamda sağlayıcı açıkça seçilmişse bu seçim bağlantı dizesinden önceliklidir.
        var provider = configuration["Database:Provider"];
        if (string.Equals(provider, "Sqlite", StringComparison.OrdinalIgnoreCase))
            return true;
        if (string.Equals(provider, "PostgreSql", StringComparison.OrdinalIgnoreCase)
            || string.Equals(provider, "Postgres", StringComparison.OrdinalIgnoreCase))
            return false;

        // Sağlayıcı belirtilmediyse DATABASE_URL tanımlı olması PostgreSQL'i seçer.
        var connectionString = GetPostgresConnectionString(configuration);
        if (!string.IsNullOrWhiteSpace(connectionString))
            return false;

        return true;
    }

    public static IServiceCollection AddRuneDatabase(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        var useSqlite = UsesSqlite(configuration);

        if (useSqlite)
        {
            var configuredPath = configuration["Database:SqlitePath"];
            var databasePath = string.IsNullOrWhiteSpace(configuredPath)
                ? Path.Combine(environment.ContentRootPath, "App_Data", environment.IsDevelopment() ? "rune-dev.db" : "rune.db")
                : Path.GetFullPath(configuredPath, environment.ContentRootPath);
            var dataDirectory = Path.GetDirectoryName(databasePath)!;
            Directory.CreateDirectory(dataDirectory);
            services.AddDbContext<ApplicationDbContext>(options => options.UseSqlite($"Data Source={databasePath}"));
        }
        else
        {
            var connectionString = GetPostgresConnectionString(configuration);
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


