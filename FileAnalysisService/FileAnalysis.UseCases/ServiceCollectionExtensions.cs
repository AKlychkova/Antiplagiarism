using FileAnalysis.UseCases.AnalysisReports.GetAnalysisReport;
using FileAnalysis.UseCases.AnalysisReports.Plagiarism;
using FileAnalysis.UseCases.AnalysisReports.Statistics;
using FileAnalysis.UseCases.WordClouds.Get;
using Microsoft.Extensions.DependencyInjection;

namespace FileAnalysis.UseCases;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddUseCases(this IServiceCollection services)
    {
        services.AddScoped<IPlagiarismChecker, PlagiarismChecker>();
        services.AddScoped<IStatisticsCalculator, StatisticsCalculator>();
        services.AddScoped<IGetAnalysisReportUseCase, GetAnalysisReportUseCase>();
        services.AddScoped<IGetWordCloudUseCase, GetWordCloudUseCase>();

        return services;
    }
}