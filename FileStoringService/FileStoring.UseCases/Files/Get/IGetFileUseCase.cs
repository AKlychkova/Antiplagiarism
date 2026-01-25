using FileStoring.UseCases.DTOs;

namespace FileStoring.UseCases.Files.Get;

public interface IGetFileUseCase
{
    Task<FileDto> InvokeAsync(Guid id);
}