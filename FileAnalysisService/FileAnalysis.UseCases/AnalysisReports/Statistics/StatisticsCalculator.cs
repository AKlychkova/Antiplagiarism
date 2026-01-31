using FileAnalysis.Entities;

namespace FileAnalysis.UseCases.AnalysisReports.Statistics;

public class StatisticsCalculator : IStatisticsCalculator
{
    public async Task<FileStatistics> CalculateAsync(Stream stream)
    {
        ulong characters = 0;
        ulong words = 0;
        ulong paragraphs = 0;
        
        stream.Position = 0;
        using var reader = new StreamReader(stream, leaveOpen: true);
        
        bool previousLineEmpty = true;
        while (!reader.EndOfStream)
        {
            var line = await reader.ReadLineAsync().ConfigureAwait(false);
            if (line == null)
                break;
            
            characters += (ulong)line.Length;
            words += CountWords(line);
            
            if (string.IsNullOrWhiteSpace(line))
            {
                previousLineEmpty = true;
            }
            else if (previousLineEmpty)
            {
                paragraphs++;
                previousLineEmpty = false;
            }
        }
        return new FileStatistics(paragraphs, words, characters);
    }
    
    private static ulong CountWords(string line)
    {
        ulong count = 0;
        bool inWord = false;

        foreach (var ch in line)
        {
            if (char.IsWhiteSpace(ch))
            {
                inWord = false;
            }
            else if (!inWord)
            {
                count++;
                inWord = true;
            }
        }

        return count;
    }
}