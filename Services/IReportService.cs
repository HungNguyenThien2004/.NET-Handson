using Handsondotnet.Models;

namespace Handsondotnet.Services;

public interface IReportService
{
    Task<Dictionary<string, List<StudentsByGradeResult>>> GenerateDetailedReports(
        List<Student> students, CancellationToken token);

    Task<List<GradeSummaryReport>> GenerateSummaryReport(
        List<Student> students, CancellationToken token);

    void ExportSummaryReport(List<GradeSummaryReport> summaryReport, string outputPath);

    void ExportDetailedReports(
        Dictionary<string, List<StudentsByGradeResult>> detailedReports, string outputDirectory);
}