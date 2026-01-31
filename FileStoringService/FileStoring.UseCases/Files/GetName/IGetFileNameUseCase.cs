namespace FileStoring.UseCases.Files.GetName;

public interface IGetFileNameUseCase
{
    Task<string> InvokeAsync(Guid fileId);
}