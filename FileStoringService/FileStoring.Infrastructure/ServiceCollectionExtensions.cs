using FileStoring.Infrastructure.Database;
using FileStoring.Infrastructure.Hash;
using FileStoring.Infrastructure.LocalStorage;
using FileStoring.Infrastructure.Repositories;
using FileStoring.UseCases.Files;
using FileStoring.UseCases.Hash;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FileStoring.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IHashService, HashService>();
        services.AddSingleton<ILocalStorageService, LocalStorageService>();
        services.AddScoped<IFileMetadataRepository, FileMetadataRepository>();
        
        services.AddDbContext<AppDbContext>((serviceProvider, options) =>
        {
            var configuration = serviceProvider.GetRequiredService<IConfiguration>();
            var connectionString = configuration.GetConnectionString("PostgreSQL");

            options.UseNpgsql(connectionString);
        });

        services.AddHostedService<DatabaseMigrator>();
        
        return services;
    }
}