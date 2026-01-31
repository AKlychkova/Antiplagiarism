using FileStoring.UseCases.Files.Get;
using FileStoring.UseCases.Files.GetName;
using FileStoring.UseCases.Files.Upload;
using Microsoft.AspNetCore.Mvc;

namespace FileStoring.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FilesController : ControllerBase
{
    private readonly IGetFileUseCase _getUseCase;
    private readonly IUploadFileUseCase _uploadUseCase;
    private readonly IGetFileNameUseCase _getFileNameUseCase;

    public FilesController(
        IGetFileUseCase getFileUseCase,
        IUploadFileUseCase uploadUseCase,
        IGetFileNameUseCase getFileNameUseCase
    )
    {
        _getUseCase = getFileUseCase;
        _uploadUseCase = uploadUseCase;
        _getFileNameUseCase = getFileNameUseCase;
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

    [HttpGet("[action]/{id:guid}")]
    public async Task<IActionResult> Download(Guid id)
    {
        try
        {
            var file = await _getUseCase.InvokeAsync(id);
            return File(file.Content, "text/plain", file.Name);
        }
        catch (FileNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpGet("name/{id:guid}")]
    public async Task<IActionResult> GetFileName(Guid id)
    {
        try
        {
            var name = await _getFileNameUseCase.InvokeAsync(id);
            return Ok(name);
        }
        catch (FileNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }
}