namespace Transmittal;

/// <summary>
/// Модель строки из transmittal-файла.
/// </summary>
public record TransmittalEntry(string Name, string Path, string Extension);