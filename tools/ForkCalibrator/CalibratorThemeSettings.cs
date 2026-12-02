using System.Text.Json;

namespace Stroik;

internal enum CalibratorTheme { MatchStroik, Light, Dark }

internal static class CalibratorThemeSettings
{
    private const string PreferenceFile = "Stroik-Kalibrator.settings.json";

    internal static CalibratorTheme Load(string directory)
    {
        var value = ReadProperty(Path.Combine(directory, PreferenceFile), "theme");
        return value is { ValueKind: JsonValueKind.String } &&
            Enum.TryParse(value.Value.GetString(), out CalibratorTheme choice) && Enum.IsDefined(choice)
            ? choice : CalibratorTheme.MatchStroik;
    }

    internal static bool IsDark(string directory, CalibratorTheme choice) => choice switch
    {
        CalibratorTheme.Dark => true,
        CalibratorTheme.Light => false,
        _ => ReadProperty(Path.Combine(directory, "Stroik.settings.json"), "DarkTheme") is { ValueKind: JsonValueKind.True }
    };

    internal static bool TrySave(string directory, CalibratorTheme choice)
    {
        string legacyDirectory = PortableData.LegacyDirectory;
        if (Path.IsPathFullyQualified(legacyDirectory) && PortableData.Contains(legacyDirectory, directory)) return false;
        string path = Path.Combine(directory, PreferenceFile);
        try
        {
            if (File.Exists(path)) PortableData.RejectLink(path);
            TuningFiles.Write(path, new { theme = choice.ToString() });
            return true;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }

    private static JsonElement? ReadProperty(string path, string name)
    {
        try
        {
            PortableData.RejectLink(path);
            using var stream = File.OpenRead(path);
            if (stream.Length > 1_000_000) return null;
            using var document = JsonDocument.Parse(stream);
            return document.RootElement.ValueKind == JsonValueKind.Object &&
                document.RootElement.TryGetProperty(name, out var value) ? value.Clone() : null;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or JsonException)
        {
            return null;
        }
    }
}
