using Microsoft.EntityFrameworkCore;
using movie_AI_BE.Options;
using Npgsql;

namespace movie_AI_BE.Persistence;

public static class PersistenceDependencyInjection
{
    public static IServiceCollection AddDatabaseConnection(this IServiceCollection service, IConfiguration configuration)
    {
        var options = configuration.GetSection(DatabaseOption.SectionName).Get<DatabaseOption>() ?? throw new InvalidOperationException("Database configuration section is missing.");

        if (string.IsNullOrWhiteSpace(options.Host)) throw new InvalidOperationException("Database host is missing.");
        if (options.Port <= 0) throw new InvalidOperationException("Database port is missing or invalid.");
        if (string.IsNullOrWhiteSpace(options.Name)) throw new InvalidOperationException("Database name is missing.");
        if (string.IsNullOrWhiteSpace(options.UserName)) throw new InvalidOperationException("Database username is missing.");

        var connectingString = new NpgsqlConnectionStringBuilder
        {
            Host = options.Host,
            Port = options.Port,
            Database = options.Name,
            Username = options.UserName,
            Password = options.Password
        }.ConnectionString;

        service.AddDbContext<AppDbContext>(o => o.UseNpgsql(connectingString));

        return service;
    }
}