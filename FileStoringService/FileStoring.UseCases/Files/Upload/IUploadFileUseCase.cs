namespace FileStoring.UseCases.Files.Upload;

public interface IUploadFileUseCase
{
    Task<Guid> InvokeAsync(string name, Stream content);
}