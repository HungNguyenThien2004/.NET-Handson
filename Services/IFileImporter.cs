using System;
using System.Collections.Generic;

namespace Handsondotnet.Services
{
    /// <summary>
    /// Base interface for file-based importers (CSV, Excel, JSON, etc.)
    /// Provides metadata and common functionality for all file importers.
    /// </summary>
    public interface IFileImporter
    {
        public List<T> Import<T>(string path);

        IEnumerable<string> SupportedFileExtensions { get; }
        string ImporterName { get; }
        bool CanImport(string filePath);
    }
}
