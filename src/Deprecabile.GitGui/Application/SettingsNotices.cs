namespace Deprecabile.GitGui.Application;

/// <summary>Problema trovato leggendo le preferenze, di cui avvisare l'utente.</summary>
internal interface ISettingsNotice;

/// <param name="DefaultText">Valore usato al posto di quello non valido, come si scrive nel file.</param>
internal sealed record SettingReplaced(string Key, string DefaultText) : ISettingsNotice;

/// <summary>Il contenuto non si può interpretare. L'originale è conservato nella copia.</summary>
internal sealed record SettingsUnreadable(string CopyPath) : ISettingsNotice;

/// <summary>Il file esiste ma non si può leggere, oppure non se ne può fare una copia: è rimasto com'era.</summary>
internal sealed record SettingsUntouched(int ErrorCode) : ISettingsNotice;

/// <summary>Il file con i valori predefiniti non si può scrivere.</summary>
internal sealed record SettingsNotWritten(int ErrorCode) : ISettingsNotice;
