using FileStoring.UseCases.Files.Get;
using FileStoring.UseCases.Files.GetName;
using FileStoring.UseCases.Files.Upload;
using Microsoft.Extensions.DependencyInjection;

namespace FileStoring.UseCases;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddUseCases(this IServiceCollection services)
    {
        services.AddScoped<IUploadFileUseCase, UploadFileUseCase>();
        services.AddScoped<IGetFileUseCase, GetFileUseCase>();
        services.AddScoped<IGetFileNameUseCase, GetFileNameUseCase>();

        return services;
    }
}