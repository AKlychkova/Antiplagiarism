using FileAnalysis.UseCases.AnalysisReports.GetAnalysisReport;
using FileAnalysis.UseCases.DTOs;
using FileAnalysis.UseCases.WordClouds.Get;
using Microsoft.AspNetCore.Mvc;

namespace FileAnalysis.Web.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AnalysisController : ControllerBase
{
    private readonly IGetAnalysisReportUseCase _getReportUseCase;
    private readonly IGetWordCloudUseCase _getWordCloudUseCase;

    public AnalysisController(
        IGetAnalysisReportUseCase getReportUseCase,
        IGetWordCloudUseCase getWordCloudUseCase
    )
    {
        _getReportUseCase = getReportUseCase;
        _getWordCloudUseCase = getWordCloudUseCase;
    }

    [HttpGet("{fileId:guid}")]
    public async Task<IActionResult> GetReport(Guid fileId)
    {
        ReportDto report = await _getReportUseCase.InvokeAsync(fileId);
        return Ok(report);
    }

    [HttpGet("wordcloud/{fileId:guid}")]
    public async Task<IActionResult> GetWordCloud(Guid fileId)
    {
        var imageStream = await _getWordCloudUseCase.InvokeAsync(fileId);
        return File(imageStream, "image/png", "word_cloud.png");
    }
}