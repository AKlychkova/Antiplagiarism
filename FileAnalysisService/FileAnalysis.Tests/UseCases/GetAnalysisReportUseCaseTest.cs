using System.Text;
using FileAnalysis.Entities;
using FileAnalysis.UseCases.AnalysisReports;
using FileAnalysis.UseCases.AnalysisReports.GetAnalysisReport;
using FileAnalysis.UseCases.AnalysisReports.Plagiarism;
using FileAnalysis.UseCases.AnalysisReports.Statistics;
using FileAnalysis.UseCases.DTOs;
using FileAnalysis.UseCases.Files;
using FileAnalysis.UseCases.Hashes;
using JetBrains.Annotations;
using NSubstitute;

namespace FileAnalysis.Tests.UseCases;

[TestSubject(typeof(GetAnalysisReportUseCase))]
public class GetAnalysisReportUseCaseTest
{
    private readonly IStatisticsCalculator _statisticsCalculator = Substitute.For<IStatisticsCalculator>();
    private readonly IPlagiarismChecker _plagiarismChecker = Substitute.For<IPlagiarismChecker>();
    private readonly IFileStoringServiceConnector _storingServiceConnector = Substitute.For<IFileStoringServiceConnector>();
    private readonly IAnalysisReportRepository _reportRepository = Substitute.For<IAnalysisReportRepository>();
    private readonly IHashService _hashService = Substitute.For<IHashService>();

    private GetAnalysisReportUseCase CreateUseCase()
        => new GetAnalysisReportUseCase(
            _statisticsCalculator,
            _plagiarismChecker,
            _storingServiceConnector,
            _reportRepository,
            _hashService
        );
    
    [Fact]
    public async Task InvokeAsync_WhenReportExists_ReturnsExistingReport()
    {
        // Arrange
        var fileId = Guid.Parse("feedface-dead-beef-cafe-babecafebabe");
        var existingReport = new AnalysisReport(
            fileId,
            new FileStatistics(1, 2, 3),
            true,
            Hash.Empty
        );

        _reportRepository.GetByFileIdAsync(fileId)
                         .Returns(existingReport);

        _storingServiceConnector.GetFileNameAsync(fileId)
                                .Returns("test_file.txt");

        var useCase = CreateUseCase();

        // Act
        var result = await useCase.InvokeAsync(fileId);

        // Assert
        Assert.Equal("test_file.txt", result.FileName);
        Assert.Equal(1UL, result.Statistics.ParagraphCount);
        Assert.Equal(2UL, result.Statistics.WordCount);
        Assert.Equal(3UL, result.Statistics.CharacterCount);
        Assert.True(result.IsPlagiarised);

        // Ensure no new report is added
        await _reportRepository.DidNotReceive().AddAsync(Arg.Any<AnalysisReport>());
    }

    [Fact]
    public async Task InvokeAsync_WhenReportDoesNotExist_CreatesAndSavesNewReport()
    {
        // Arrange
        var fileId = Guid.Parse("feedface-dead-beef-cafe-babecafebabe");
        _reportRepository.GetByFileIdAsync(fileId)
                         .Returns(Task.FromResult<AnalysisReport?>(null));

        var fileContent = new MemoryStream("Hello world"u8.ToArray());
        var fileDto = new FileDto("new_file.txt", fileContent);

        _storingServiceConnector.GetFileAsync(fileId)
                                .Returns(Task.FromResult(fileDto));

        var hash = Hash.Empty;
        _hashService.ComputeHashAsync(fileContent).Returns(hash);
        _plagiarismChecker.CheckAsync(hash).Returns(Task.FromResult(true));

        var stats = new FileStatistics(1, 2, 3);
        _statisticsCalculator.CalculateAsync(fileContent).Returns(stats);

        var useCase = CreateUseCase();

        // Act
        var result = await useCase.InvokeAsync(fileId);

        // Assert
        Assert.Equal("new_file.txt", result.FileName);
        Assert.Equal(stats.ParagraphCount, result.Statistics.ParagraphCount);
        Assert.Equal(stats.WordCount, result.Statistics.WordCount);
        Assert.Equal(stats.CharacterCount, result.Statistics.CharacterCount);
        Assert.True(result.IsPlagiarised);

        // Ensure report is saved
        await _reportRepository.Received(1).AddAsync(Arg.Is<AnalysisReport>(r =>
            r.FileId == fileId &&
            r.Statistics == stats &&
            r.IsPlagiarised == true &&
            r.FileHash == hash
        ));
    }
}