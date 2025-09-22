using System;
using System.IO;
using System.Linq;
using ExcelDataReader;

namespace Transmittal;

public abstract class TransmittalProcessor
{
    public static void ProcessTransmittal(string? excelPath, string? outputRoot)
    {
        System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

        if (excelPath == null) return;
        using var stream = File.Open(excelPath, FileMode.Open, FileAccess.Read);
        using var reader = ExcelReaderFactory.CreateReader(stream);
        var result = reader.AsDataSet();

        var table = result.Tables[0];
            
        for (var i = 1; i < table.Rows.Count; i++)
        {
            var row = table.Rows[i];
            var name = row[0].ToString();
            var path = row[1].ToString();
            var ext = row[2].ToString();

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(path) || string.IsNullOrWhiteSpace(ext))
                continue;

            string?[] pathParts = path.Split(['/', '\\'], StringSplitOptions.RemoveEmptyEntries);
            var dir = Path.Combine(new[] { outputRoot }.Concat(pathParts).ToArray()!);
            Directory.CreateDirectory(dir);

            var filePath = Path.Combine(dir, $"{name}.{ext}");
            if (!File.Exists(filePath))
                File.WriteAllText(filePath, "");
        }
    }
}