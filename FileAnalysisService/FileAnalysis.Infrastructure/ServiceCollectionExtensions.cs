using FileAnalysis.Infrastructure.Connectors;
using FileAnalysis.Infrastructure.Database;
using FileAnalysis.Infrastructure.Hash;
using FileAnalysis.Infrastructure.LocalStorage;
using FileAnalysis.Infrastructure.Repositories;
using FileAnalysis.UseCases.AnalysisReports;
using FileAnalysis.UseCases.Files;
using FileAnalysis.UseCases.Hash;
using FileAnalysis.UseCases.WordClouds;
using FileStoring.UseCases.Files;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FileAnalysis.Infrastructure;

public static class ServiceCollectionExtensions
{
    private const string FileStoringServerUrlPath = "FileStoringServer:Url";
    private const string WordCloudApiUrlPath = "WordCloudApi:Url";
    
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
                BaseAddress = new Uri(storingServerUrl)
            };

            return new FileStoringServiceConnector(httpClient);
        });
        services.AddSingleton<IWordCloudApiConnector>(new WordCloudApiConnector(new HttpClient()));
        services.AddSingleton<ILocalStorageService, LocalStorageService>();
        services.AddSingleton<IHashService, HashService>();

        return services;
    }
}