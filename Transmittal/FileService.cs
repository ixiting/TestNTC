using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Transmittal;

/// <summary>
/// Сервис для создания файловой структуры по transmittal.
/// </summary>
public class FileService
{
    public void CreateStructure(IEnumerable<TransmittalEntry> entries, string outputRoot)
    {
        if (string.IsNullOrWhiteSpace(outputRoot))
            throw new ArgumentException("Папка вывода не указана");
        foreach (var entry in entries)
        {
            var dir = BuildDirectoryPath(outputRoot, entry.Path);
            Directory.CreateDirectory(dir);
            var filePath = Path.Combine(dir, $"{entry.Name}.{entry.Extension}");
            CreateEmptyFileIfNotExists(filePath);
        }
    }

    private static string BuildDirectoryPath(string outputRoot, string? relativePath)
    {
        var pathParts = (relativePath ?? "").Split(['/', '\\'], StringSplitOptions.RemoveEmptyEntries);
        return Path.Combine(new[] { outputRoot }.Concat(pathParts).ToArray());
    }

    private static void CreateEmptyFileIfNotExists(string filePath)
    {
        if (!File.Exists(filePath))
            File.WriteAllText(filePath, string.Empty);
    }
}