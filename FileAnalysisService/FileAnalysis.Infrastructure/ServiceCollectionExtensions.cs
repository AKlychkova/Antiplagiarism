using FileAnalysis.Infrastructure.Connectors;
using FileAnalysis.Infrastructure.Database;
using FileAnalysis.Infrastructure.Repositories;
using FileAnalysis.Infrastructure.Services;
using FileAnalysis.UseCases.AnalysisReports;
using FileAnalysis.UseCases.Files;
using FileAnalysis.UseCases.Hashes;
using FileAnalysis.UseCases.WordClouds;
using FileStoring.UseCases.Files;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FileAnalysis.Infrastructure;

public static class ServiceCollectionExtensions
{
    private const string FileStoringServerUrlPath = "FileStoringServer:Url";
    
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddDbContext<AppDbContext>((serviceProvider, options) =>
        {
            var configuration = serviceProvider.GetRequiredService<IConfiguration>();
            var connectionString = configuration.GetConnectionString("PostgreSQL");

            options.UseNpgsql(connectionString);
        });

        services.AddHostedService<DatabaseMigrator>();

        services.AddScoped<IAnalysisReportRepository, AnalysisReportRepository>();
        services.AddScoped<IWordCloudRepository, WordCloudRepository>();

        services.AddSingleton<IFileStoringServiceConnector>(sp =>
        {
            var configuration = sp.GetRequiredService<IConfiguration>();
            var storingServerUrl = 
                configuration.GetSection(FileStoringServerUrlPath).Value 
                ?? throw new InvalidOperationException($"File storing server URL not found in configuration at path: {FileStoringServerUrlPath}");

            var httpClient = new HttpClient
            {
                BaseAddress = new Uri(storingServerUrl),
                Timeout = TimeSpan.FromSeconds(15)
            };

            return new FileStoringServiceConnector(httpClient);
        });
        services.AddSingleton<IWordCloudApiConnector>( _ =>
        {
            var httpClient = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(15)
            };
            return new WordCloudApiConnector(httpClient);
        });
        
        services.AddSingleton<ILocalStorageService, LocalStorageService>();
        services.AddSingleton<IHashService, HashService>();

        return services;
    }
}