using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using Deprecabile.GitGui.Domain;

namespace Deprecabile.GitGui.Application;

/// <summary>Unico punto che conosce il formato di <c>settings.json</c>.</summary>
internal static class SettingsDocument
{
    private const string InitialFolder = "initialFolder";
    private const string RecentRepositories = "recentRepositories";
    private const string LargeFileThreshold = "largeFileThresholdMB";
    private const string WordWrap = "wordWrap";

    private static readonly UTF8Encoding StrictUtf8 = new(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);

    private static readonly JsonDocumentOptions ReadOptions = new()
    {
        CommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
    };

    private static readonly JsonWriterOptions WriteOptions = new()
    {
        Indented = true,
        NewLine = "\n",
        // Il file si legge e si modifica a mano: le lettere accentate restano tali.
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    /// <summary>Restituisce <c>null</c> se il contenuto non è un oggetto JSON.</summary>
    public static SettingsReading? Read(ReadOnlyMemory<byte> content)
    {
        if (ParseObject(content) is not { } values) return null;

        var defaults = UserSettings.Default;
        List<SettingReplaced> replaced = [];
        var settings = new UserSettings(
            Value(InitialFolder, ReadFolder, defaults.InitialFolder, $"\"{UserSettings.FormatFolder(defaults.InitialFolder)}\""),
            Integer(RecentRepositories, UserSettings.RecentRepositoriesRange, defaults.RecentRepositories),
            Integer(LargeFileThreshold, UserSettings.LargeFileThresholdRange, defaults.LargeFileThresholdMB),
            Value(WordWrap, ReadBoolean, (bool?)defaults.WordWrap, defaults.WordWrap ? "true" : "false")!.Value);
        return new SettingsReading(settings, replaced);

        int Integer(string key, IntegerRange range, int defaultValue) =>
            Value(key, element => ReadInteger(element, range), (int?)defaultValue, $"{defaultValue}")!.Value;

        T Value<T>(string key, Func<JsonElement, T?> read, T defaultValue, string defaultText)
        {
            if (!values.TryGetValue(key, out var element)) return defaultValue;
            if (read(element) is { } value) return value;
            replaced.Add(new SettingReplaced(key, defaultText));
            return defaultValue;
        }
    }

    public static byte[] Write(UserSettings settings)
    {
        using var stream = new MemoryStream();
        using (var writer = new Utf8JsonWriter(stream, WriteOptions))
        {
            writer.WriteStartObject();
            writer.WriteString(InitialFolder, UserSettings.FormatFolder(settings.InitialFolder));
            writer.WriteNumber(RecentRepositories, settings.RecentRepositories);
            writer.WriteNumber(LargeFileThreshold, settings.LargeFileThresholdMB);
            writer.WriteBoolean(WordWrap, settings.WordWrap);
            writer.WriteEndObject();
        }

        stream.WriteByte((byte)'\n');
        return stream.ToArray();
    }

    private static Dictionary<string, JsonElement>? ParseObject(ReadOnlyMemory<byte> content)
    {
        try
        {
            // Alcuni editor di Windows aggiungono un BOM, che il parser JSON non accetta.
            using var document = JsonDocument.Parse(StrictUtf8.GetString(content.Span).TrimStart('\uFEFF'), ReadOptions);
            if (document.RootElement.ValueKind != JsonValueKind.Object) return null;

            var values = new Dictionary<string, JsonElement>();
            foreach (var property in document.RootElement.EnumerateObject()) values[property.Name] = property.Value.Clone();
            return values;
        }
        // InvalidOperationException indica un nome come "\ud800": è JSON valido ma non è testo.
        catch (Exception error) when (error is JsonException or DecoderFallbackException or InvalidOperationException)
        {
            return null;
        }
    }

    private static string? ReadFolder(JsonElement element)
    {
        if (element.ValueKind != JsonValueKind.String) return null;
        try
        {
            return UserSettings.ParseFolder(element.GetString()!);
        }
        catch (InvalidOperationException)
        {
            // Come per i nomi: una sequenza come \ud800 non è testo.
            return null;
        }
    }

    private static int? ReadInteger(JsonElement element, IntegerRange range) =>
        element.ValueKind == JsonValueKind.Number && element.TryGetInt32(out var value) && range.Contains(value) ? value : null;

    private static bool? ReadBoolean(JsonElement element) =>
        element.ValueKind is JsonValueKind.True or JsonValueKind.False ? element.GetBoolean() : null;
}

/// <param name="Replaced">Valori non validi, sostituiti con quelli predefiniti.</param>
internal sealed record SettingsReading(UserSettings Settings, IReadOnlyList<SettingReplaced> Replaced);
