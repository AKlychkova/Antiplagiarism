using FileStoring.UseCases.Files.Get;
using FileStoring.UseCases.Files.Upload;
using Microsoft.AspNetCore.Mvc;

namespace FileStoring.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FilesController : ControllerBase
{
    private readonly IGetFileUseCase _getUseCase;
    private readonly IUploadFileUseCase _uploadUseCase;

    public FilesController(IGetFileUseCase getFileUseCase, IUploadFileUseCase uploadUseCase)
    {
        _getUseCase = getFileUseCase;
        _uploadUseCase = uploadUseCase;
    }

    [HttpPost("[action]")]
    public async Task<IActionResult> UploadFile(IFormFile file)
    {
        if (!file.FileName.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest("Only .txt files are supported");
        }

        await using var stream = file.OpenReadStream();
        var fileId = await _uploadUseCase.InvokeAsync(file.FileName, stream);
        return Ok(fileId);
    }
    
    [HttpGet("[action]/{id}")]
    public async Task<IActionResult> Download(Guid id)
    {
        try
        {
            var metadata = await _getUseCase.InvokeAsync(id);
            return PhysicalFile(metadata.FullPath, "text/plain", metadata.Name);
        }
        catch (FileNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }
}