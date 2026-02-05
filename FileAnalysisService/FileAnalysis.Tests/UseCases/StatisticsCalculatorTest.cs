using System.Text;
using FileAnalysis.UseCases.AnalysisReports.Statistics;
using JetBrains.Annotations;

namespace FileAnalysis.Tests.UseCases;

[TestSubject(typeof(StatisticsCalculator))]
public class StatisticsCalculatorTest
{
    private const string TestText = """
                                    Programming is often about small, predictable pieces working together.
                                    A unit test checks one tiny part of the code, making sure it behaves 
                                    exactly as expected. If the test fails, it’s usually not the universe 
                                    collapsing — just a missing semicolon doing its evil work.
                                    
                                    Good tests give developers confidence. When code changes, tests act 
                                    like a loyal guard dog: quiet when everything is fine, very loud when 
                                    something breaks. And yes, sometimes the test itself is wrong — but 
                                    we don’t talk about that in production.
                                    """;

    [Fact]
    public async Task CalculateAsync_ReturnsCorrectStatistics()
    {
        // Arrange
        Stream textStream = new MemoryStream(Encoding.UTF8.GetBytes(TestText));
        var calculator = new StatisticsCalculator();
        
        // Act
        var stats = await calculator.CalculateAsync(textStream);
        
        // Assert
        Assert.Equal(512UL, stats.CharacterCount);
        Assert.Equal(87UL, stats.WordCount);
        Assert.Equal(2UL, stats.ParagraphCount);
    }
}