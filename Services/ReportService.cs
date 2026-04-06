using Handsondotnet.Models;
using CsvHelper;
using System.Globalization;

namespace Handsondotnet.Services;

public class CsvReportService(StudentService studentService) : IReportService
{
    private readonly StudentService _studentService = studentService;

    public async Task<Dictionary<string, List<StudentsByGradeResult>>> GenerateDetailedReports(
        List<Student> students, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        return await _studentService.GetStudentsByClassAndGender(students);
    }

    public async Task<List<GradeSummaryReport>> GenerateSummaryReport(
        List<Student> students, CancellationToken token)
    {
        var detailedReports = await GenerateDetailedReports(students, token);
        var summaryReports = new List<GradeSummaryReport>();

        foreach (var (gradeName, gradeResults) in detailedReports)
        {
            token.ThrowIfCancellationRequested();
            foreach (var result in gradeResults)
            {
                foreach (var (grade, students_) in result.GradeGroups)
                {
                    summaryReports.Add(new GradeSummaryReport
                    {
                        Class = result.Class,
                        Gender = result.Gender,
                        Grade = grade,
                        StudentCount = students_.Count,
                    });
                }
            }
        }

        return [.. summaryReports
            .OrderBy(r => r.Class)
            .ThenBy(r => r.Gender)
            .ThenBy(r => r.Grade)];
    }

    public void ExportSummaryReport(List<GradeSummaryReport> summaryReport, string outputPath)
    {
        try
        {
            using var writer = new StreamWriter(outputPath);
            using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);
            csv.WriteRecords(summaryReport);
            Console.WriteLine($"Summary report exported to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error exporting summary report: {ex.Message}");
        }
    }

    public void ExportDetailedReports(
        Dictionary<string, List<StudentsByGradeResult>> detailedReports, string outputDirectory)
    {
        try
        {
            Directory.CreateDirectory(outputDirectory);

            var orderedEntries = detailedReports.Values
                .SelectMany(v => v)
                .OrderBy(r => r.Class)
                .ThenBy(r => r.Gender);

            foreach (var classGenderResult in orderedEntries)
            {
                foreach (var (gradeKey, gradeStudents) in classGenderResult.GradeGroups.OrderBy(g => g.Key))
                {
                    var fileName = Path.Combine(outputDirectory,
                        $"{classGenderResult.Class}_{classGenderResult.Gender}_{gradeKey}.csv");

                    using var writer = new StreamWriter(fileName);
                    using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);

                    csv.WriteField("Class"); csv.WriteField("Gender"); csv.WriteField("Grade");
                    csv.WriteField("Student ID"); csv.WriteField("Student Name"); csv.WriteField("Average Grade");
                    csv.NextRecord();

                    foreach (var student in gradeStudents.OrderBy(s => s.Name))
                    {
                        csv.WriteField(classGenderResult.Class);
                        csv.WriteField(classGenderResult.Gender);
                        csv.WriteField(gradeKey);
                        csv.WriteField(student.Id);
                        csv.WriteField(student.Name);
                        csv.WriteField(student.AverageGrade().ToString("F2"));
                        csv.NextRecord();
                    }

                    Console.WriteLine($"Report exported to: {fileName}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error exporting detailed reports: {ex.Message}");
        }
    }
}