using System;
using Avalonia.Controls;

namespace Transmittal.Views;

public partial class MainWindow : Window
{
    private string? _selectedFile;
    private string? _selectedFolder;

    public MainWindow()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Обработчик выбора Excel-файла.
    /// </summary>
    [Obsolete("Obsolete")]
    private async void OnSelectFileClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        _selectedFile = await SelectExcelFileAsync();
        SetTextBlockText("SelectedFileText", _selectedFile);
    }

    /// <summary>
    /// Обработчик выбора папки для вывода.
    /// </summary>
    [Obsolete("Obsolete")]
    private async void OnSelectFolderClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        _selectedFolder = await SelectFolderAsync();
        SetTextBlockText("SelectedFolderText", _selectedFolder);
    }

    /// <summary>
    /// Обработчик кнопки запуска обработки transmittal.
    /// </summary>
    private async void OnProcessTransmittalClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var excelPath = GetExcelPathOrDefault();
        var outputRoot = GetOutputRootOrDefault();
        try
        {
            // Парсим Excel
            var parser = new ExcelTransmittalParser();
            var entries = await System.Threading.Tasks.Task.Run(() => parser.Parse(excelPath));
            if (entries.Count == 0)
            {
                SetStatus("В файле нет данных для обработки.");
                return;
            }
            // Создаём структуру
            var fileService = new FileService();
            await System.Threading.Tasks.Task.Run(() => fileService.CreateStructure(entries, outputRoot));
            SetStatus($"Готово! Файловая структура создана в: {outputRoot}");
        }
        catch (Exception ex)
        {
            SetStatus($"Ошибка: {ex.Message}");
        }
    }

    /// <summary>
    /// Открывает диалог выбора Excel-файла.
    /// </summary>
    [Obsolete("Obsolete")]
    private async System.Threading.Tasks.Task<string?> SelectExcelFileAsync()
    {
        try
        {
            var dialog = new OpenFileDialog
            {
                Title = "Выберите Excel-файл",
                AllowMultiple = false,
                Filters = { new FileDialogFilter { Name = "Excel", Extensions = { "xlsx", "xls" } } }
            };
            var result = await dialog.ShowAsync(this);
            return result is { Length: > 0 } ? result[0] : null;
        }
        catch (Exception ex)
        {
            SetStatus($"Ошибка выбора файла: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// Открывает диалог выбора папки.
    /// </summary>
    [Obsolete("Obsolete")]
    private async System.Threading.Tasks.Task<string?> SelectFolderAsync()
    {
        try
        {
            var dialog = new OpenFolderDialog { Title = "Выберите папку для вывода" };
            var result = await dialog.ShowAsync(this);
            return string.IsNullOrWhiteSpace(result) ? null : result;
        }
        catch (Exception ex)
        {
            SetStatus($"Ошибка выбора папки: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// Устанавливает текст в TextBlock по имени.
    /// </summary>
    private void SetTextBlockText(string name, string? text)
    {
        if (this.FindControl<TextBlock>(name) is { } tb)
            tb.Text = text ?? string.Empty;
    }

    /// <summary>
    /// Получает путь к Excel-файлу или значение по умолчанию.
    /// </summary>
    private string GetExcelPathOrDefault()
    {
        if (!string.IsNullOrWhiteSpace(_selectedFile))
            return _selectedFile;
        var binDir = AppContext.BaseDirectory;
        return System.IO.Path.Combine(binDir, "ТЗ.Transmittal.xlsx");
    }

    /// <summary>
    /// Получает путь к папке вывода или значение по умолчанию.
    /// </summary>
    private string GetOutputRootOrDefault()
    {
        if (!string.IsNullOrWhiteSpace(_selectedFolder))
            return _selectedFolder;
        return AppContext.BaseDirectory;
    }

    /// <summary>
    /// Устанавливает статус выполнения в основной TextBlock.
    /// </summary>
    private void SetStatus(string message)
    {
        SetTextBlockText("StatusText", message);
    }
}