namespace Deprecabile.GitGui.Application;

internal interface ISettingsSaveOutcome;

/// <param name="CopyPath">Copia del file precedente, se il programma non era riuscito a leggerlo.</param>
internal sealed record SettingsSaved(string? CopyPath) : ISettingsSaveOutcome;

internal sealed record SettingsNotSaved(int ErrorCode) : ISettingsSaveOutcome;
