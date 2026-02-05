using FileAnalysis.Entities;
using FileAnalysis.UseCases.AnalysisReports;
using FileAnalysis.UseCases.AnalysisReports.Plagiarism;
using JetBrains.Annotations;
using NSubstitute;

namespace FileAnalysis.Tests.UseCases;

[TestSubject(typeof(PlagiarismChecker))]
public class PlagiarismCheckerTest
{
    private static readonly Hash DummyHash = Hash.Empty;

    private static readonly AnalysisReport DummyReport = new AnalysisReport(
        Guid.Parse("deadbeef-dead-beef-dead-beefdeadbeef"),
        new FileStatistics(0, 0, 0),
        false,
        DummyHash
    );

    [Fact]
    public async Task CheckAsync_NotPlagiarised_ReturnsFalse()
    {
        // Arrange
        var repository = Substitute.For<IAnalysisReportRepository>();
        repository
            .GetByFileHashAsync(Arg.Any<Hash>())
            .Returns(Task.FromResult<AnalysisReport?>(null));
        var subject = new PlagiarismChecker(repository);

        // Act
        var result = await subject.CheckAsync(DummyHash);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task CheckAsync_Plagiarised_ReturnsTrue()
    {
        // Arrange
        var repository = Substitute.For<IAnalysisReportRepository>();
        repository
            .GetByFileHashAsync(Arg.Any<Hash>())
            .Returns(DummyReport);
        var subject = new PlagiarismChecker(repository);

        // Act
        var result = await subject.CheckAsync(DummyHash);

        // Assert
        Assert.True(result);
    }
}