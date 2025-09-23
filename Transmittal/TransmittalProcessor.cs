using System;
using System.IO;
using System.Linq;
using ExcelDataReader;

namespace Transmittal
{
    /// <summary>
    /// Сервис для обработки transmittal-файла и создания файловой структуры.
    /// </summary>
    public static class TransmittalProcessor
    {
        /// <summary>
        /// Обрабатывает Excel-файл transmittal и создает файловую структуру.
        /// </summary>
        /// <param name="excelPath">Путь к Excel-файлу</param>
        /// <param name="outputRoot">Корневая папка для вывода</param>
        public static void ProcessTransmittal(string? excelPath, string? outputRoot)
        {
            if (string.IsNullOrWhiteSpace(excelPath) || string.IsNullOrWhiteSpace(outputRoot))
                throw new ArgumentException("Путь к файлу и папке не должен быть пустым");

            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

            using var stream = File.Open(excelPath, FileMode.Open, FileAccess.Read);
            using var reader = ExcelReaderFactory.CreateReader(stream);
            var result = reader.AsDataSet();
            var table = result.Tables[0];

            for (var i = 1; i < table.Rows.Count; i++)
            {
                var entry = ParseEntry(table.Rows[i]);
                if (entry == null)
                    continue;

                var dir = BuildDirectoryPath(outputRoot, entry.Path);
                Directory.CreateDirectory(dir);

                var filePath = Path.Combine(dir, $"{entry.Name}.{entry.Extension}");
                CreateEmptyFileIfNotExists(filePath);
            }
        }

        /// <summary>
        /// Парсит строку DataRow в TransmittalEntry, если данные валидны.
        /// </summary>
        private static TransmittalEntry? ParseEntry(System.Data.DataRow row)
        {
            var name = row[0].ToString();
            var path = row[1].ToString();
            var ext = row[2].ToString();
            return !IsValidRow(name, path, ext) ? null : new TransmittalEntry(name!, path!, ext!);
        }

        /// <summary>
        /// Проверяет, что строка валидна для создания файла.
        /// </summary>
        private static bool IsValidRow(string? name, string? path, string? ext)
            => !string.IsNullOrWhiteSpace(name) && !string.IsNullOrWhiteSpace(path) && !string.IsNullOrWhiteSpace(ext);

        /// <summary>
        /// Собирает полный путь к директории из outputRoot и относительного пути.
        /// </summary>
        private static string BuildDirectoryPath(string outputRoot, string? relativePath)
        {
            var pathParts = (relativePath ?? "").Split(['/', '\\'], StringSplitOptions.RemoveEmptyEntries);
            return Path.Combine(new[] { outputRoot }.Concat(pathParts).ToArray());
        }

        /// <summary>
        /// Создает пустой файл, если он не существует.
        /// </summary>
        private static void CreateEmptyFileIfNotExists(string filePath)
        {
            if (!File.Exists(filePath))
                File.WriteAllText(filePath, string.Empty);
        }
    }
}