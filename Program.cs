using Microsoft.Extensions.Configuration;
using Handsondotnet.Models;
using Handsondotnet.Services;

var config = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
    .Build();

string csvPath = config["CSV_PATH"]
    ?? throw new InvalidOperationException("'CSV_PATH' is required in appsettings.json.");

string reportOutputDir = config["Reports:OutputDirectory"] ?? "Reports";
string summaryFileName = config["Reports:SummaryReportFile"] ?? "Summary_Report.csv";

// --- Load students ---
Console.WriteLine("Loading students from CSV...\n");
var students = new CsvImporter().Import<Student>(csvPath);
Console.WriteLine($"Loaded {students.Count} students.\n");

// --- Setup cancellation ---
using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) =>
{
    Console.WriteLine("\nCancellation requested...");
    e.Cancel = true;
    cts.Cancel();
};

// --- Build services ---
IReportService reportService = new CsvReportService(
    new StudentService(new SchemaService(config)));

// --- Generate reports ---
Console.WriteLine("Generating reports...\n");

Dictionary<string, List<StudentsByGradeResult>> detailedReports;
List<GradeSummaryReport> summaryReport;

try
{
    detailedReports = await reportService.GenerateDetailedReports(students, cts.Token);
    summaryReport = await reportService.GenerateSummaryReport(students, cts.Token);
}
catch (OperationCanceledException)
{
    Console.WriteLine("Operation was cancelled. Exiting...");
    return; // graceful exit
}
catch (Exception ex)
{
    Console.WriteLine($"Unexpected error: {ex.Message}");
    return;
}

// --- Display summary ---
Console.WriteLine("=== SUMMARY REPORT ===\n");
Console.WriteLine($"{"Class",-10} {"Gender",-10} {"Grade",-10} {"Count",-10}");
Console.WriteLine(new string('-', 40));
foreach (var r in summaryReport)
    Console.WriteLine($"{r.Class,-10} {r.Gender,-10} {r.Grade,-10} {r.StudentCount,-10}");

// --- Export ---
Console.WriteLine($"\nExporting reports to: {reportOutputDir}\n");
reportService.ExportDetailedReports(detailedReports, reportOutputDir);
reportService.ExportSummaryReport(summaryReport, Path.Combine(reportOutputDir, summaryFileName));

while (true)
{
    if (cts.IsCancellationRequested)
    {
        Console.WriteLine("Exiting due to cancellation...");
        break;
    }

    await Task.Delay(100, cts.Token).ContinueWith(_ => { }); // non-blocking wait, swallow cancel
}
Console.WriteLine("Exiting...");