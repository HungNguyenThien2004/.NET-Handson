// CsvImporter.cs
using CsvHelper;
using CsvHelper.Configuration;
using Handsondotnet.Models;
using Handsondotnet.Services;
using System.Globalization;

public class CsvImporter : IFileImporter
{
    public IEnumerable<string> SupportedFileExtensions => new[] { ".csv" };

    public string ImporterName => "CSV Importer";

    public bool CanImport(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            return false;

        var extension = Path.GetExtension(filePath).ToLowerInvariant();
        return SupportedFileExtensions.Contains(extension);
    }

    public List<T> Import<T>(string filePath)
    {
        if (!CanImport(filePath))
        {
            throw new ArgumentException($"File '{filePath}' is not a supported CSV file.", nameof(filePath));
        }

        if (!File.Exists(filePath))
        {
            Console.WriteLine($"File not found: {filePath}");
            throw new FileNotFoundException("File Not Found");
        }

        if (typeof(T) != typeof(Student))
        {
            throw new NotSupportedException($"Import of type {typeof(T).Name} is not supported.");
        }

        var result = new List<Student>();

        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true,
            TrimOptions = TrimOptions.Trim,
            MissingFieldFound = null,      // ignore missing fields silently
            BadDataFound = null,           // ignore bad data silently
        };

        using var reader = new StreamReader(filePath);
        using var csv = new CsvReader(reader, config);

        // Read header row first
        csv.Read();
        csv.ReadHeader();

        var headers = csv.HeaderRecord!;

        // Find fixed column names (case-insensitive)
        string nameHeader = headers.First(h => h.Equals("Name", StringComparison.OrdinalIgnoreCase));
        string classHeader = headers.First(h => h.Equals("Class", StringComparison.OrdinalIgnoreCase));
        string genderHeader = headers.First(h => h.Equals("Gender", StringComparison.OrdinalIgnoreCase));

        // Everything else is a subject
        var fixedHeaders = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            { nameHeader, classHeader, genderHeader };

        var subjectHeaders = headers
            .Where(h => !fixedHeaders.Contains(h))
            .ToList();

        Console.WriteLine($"Detected {subjectHeaders.Count} subject(s): " +
                          string.Join(", ", subjectHeaders));

        // Read data rows
        int id = 1;
        while (csv.Read())
        {
            var hs = new Student
            {
                Id = id++,
                Name = csv.GetField<string>(nameHeader)!.Trim(),
                Class = csv.GetField<string>(classHeader)!.Trim(),
                Gender = csv.GetField<string>(genderHeader)!.Trim()

            };

            foreach (var subject in subjectHeaders)
            {
                var raw = csv.GetField<string>(subject);

                if (float.TryParse(raw, NumberStyles.Float,
                    CultureInfo.InvariantCulture, out float score))
                {
                    hs.Grades.Add(new Grade(subject, score));
                }
            }

            result.Add(hs);
        }

        return (result as List<T>)!;
    }
}