using FileAnalysis.Entities;
using JetBrains.Annotations;

namespace FileAnalysis.Tests.Entities;

[TestSubject(typeof(AnalysisReport))]
public class AnalysisReportTest
{
    [Fact]
    public void Ctor_EmptyFileId_ThrowsArgumentException()
    {
        // Arrange
        var fileId = Guid.Empty;
        var stats = new FileStatistics(0, 0, 0);
        var isPlagiarised = false;
        var hash = Hash.Empty;

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new AnalysisReport(
                fileId,
                stats,
                isPlagiarised,
                hash)
        );
    }
}