namespace Deprecabile.GitGui.Application;

/// <summary>Problema trovato leggendo le preferenze, di cui avvisare l'utente.</summary>
internal interface ISettingsNotice;

/// <param name="DefaultText">Valore usato al posto di quello non valido, come si scrive nel file.</param>
internal sealed record SettingReplaced(string Key, string DefaultText) : ISettingsNotice;

/// <summary>Il contenuto non si può interpretare. L'originale è conservato nella copia.</summary>
internal sealed record SettingsUnreadable(string CopyPath) : ISettingsNotice;

/// <summary>Il file esiste ma non si può aprire, oppure non si può mettere da parte: è rimasto com'era.</summary>
internal sealed record SettingsUntouched(int ErrorCode) : ISettingsNotice;

internal sealed record SettingsNotCreated(int ErrorCode) : ISettingsNotice;
