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

    [Obsolete("Obsolete")]
    private async void OnSelectFileClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Title = "Выберите Excel-файл",
            AllowMultiple = false,
            Filters = { new FileDialogFilter { Name = "Excel", Extensions = { "xlsx", "xls" } } }
        };
        var result = await dialog.ShowAsync(this);
        if (result is not { Length: > 0 }) return;
        _selectedFile = result[0];
        if (this.FindControl<TextBlock>("SelectedFileText") is { } tb)
            tb.Text = _selectedFile;
    }

    [Obsolete("Obsolete")]
    private async void OnSelectFolderClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var dialog = new OpenFolderDialog
        {
            Title = "Выберите папку для вывода"
        };
        var result = await dialog.ShowAsync(this);
        if (string.IsNullOrWhiteSpace(result)) return;
        _selectedFolder = result;
        if (this.FindControl<TextBlock>("SelectedFolderText") is { } tb)
            tb.Text = _selectedFolder;
    }

    private void OnProcessTransmittalClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        // Если не выбран файл, используем файл из bin
        var excelPath = _selectedFile;
        if (string.IsNullOrWhiteSpace(excelPath))
        {
            var binDir = AppContext.BaseDirectory;
            excelPath = System.IO.Path.Combine(binDir, "ТЗ.Transmittal.xlsx");
        }

        // Если не выбрана папка, используем bin
        var outputRoot = _selectedFolder;
        if (string.IsNullOrWhiteSpace(outputRoot))
        {
            outputRoot = AppContext.BaseDirectory;
        }

        var statusText = this.FindControl<TextBlock>("StatusText");
        try
        {
            TransmittalProcessor.ProcessTransmittal(excelPath, outputRoot);
            if (statusText != null)
                statusText.Text = $"Готово! Файловая структура создана в: {outputRoot}";
        }
        catch (Exception ex)
        {
            if (statusText != null)
                statusText.Text = $"Ошибка: {ex.Message}";
        }
    }
}