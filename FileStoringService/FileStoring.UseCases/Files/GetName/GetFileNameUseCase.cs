namespace FileStoring.UseCases.Files.GetName;

public class GetFileNameUseCase(IFileMetadataRepository repository): IGetFileNameUseCase
{
    public async Task<string> InvokeAsync(Guid id)
    {
        string? name = await repository.GetNameByIdAsync(id);

        if (name == null)
        {
            throw new FileNotFoundException($"File with id {id} not found");
        }

        return name;
    }
}