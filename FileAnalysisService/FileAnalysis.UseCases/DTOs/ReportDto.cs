using FileAnalysis.Entities;

namespace FileAnalysis.UseCases.DTOs;

public sealed record ReportDto(
    string FileName,
    StatisticsDto Statistics,
    bool IsPlagiarised
);