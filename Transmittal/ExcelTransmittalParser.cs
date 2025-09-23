using System.Collections.Generic;
using System.Data;
using System.IO;
using ExcelDataReader;

namespace Transmittal;

/// <summary>
/// Парсер transmittal Excel-файла.
/// </summary>
public class ExcelTransmittalParser
{
    public IReadOnlyList<TransmittalEntry> Parse(string excelPath)
    {
        if (!File.Exists(excelPath))
            throw new FileNotFoundException($"Файл не найден: {excelPath}");

        System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
        using var stream = File.Open(excelPath, FileMode.Open, FileAccess.Read);
        using var reader = ExcelReaderFactory.CreateReader(stream);
        var result = reader.AsDataSet();
        var table = result.Tables[0];
        var entries = new List<TransmittalEntry>();
        for (var i = 1; i < table.Rows.Count; i++)
        {
            var entry = ParseEntry(table.Rows[i]);
            if (entry != null)
                entries.Add(entry);
        }

        return entries;
    }

    private static TransmittalEntry? ParseEntry(DataRow row)
    {
        var name = row[0].ToString();
        var path = row[1].ToString();
        var ext = row[2].ToString();
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(path) || string.IsNullOrWhiteSpace(ext))
            return null;
        return new TransmittalEntry(name, path, ext);
    }
}