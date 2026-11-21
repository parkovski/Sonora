using System.IO;
using System.Collections.Generic;
using System.Text.Json;

namespace Sonora.Services;

public class AppSettings {
    public string WaveBrowserPath { get; set; } =
        Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

    /// <summary>
    /// List of active inputs, not necessarily connected inputs. These are
    /// inputs that will become active if they are connected.
    /// </summary>
    public List<string> MidiInputs { get; set; } = new();

    /// <summary>
    /// List of active outputs, not necessarily connected outputs. These are
    /// outputs that will become active if they are connected.
    /// </summary>
    public List<string> MidiOutputs { get; set; } = new();
}

public static class SettingsService {
    private static readonly string SettingsFolder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "Sonora"
    );

    private static readonly string SettingsFilePath = Path.Combine(
        SettingsFolder,
        "settings.json"
    );

    static SettingsService() {
        if (!Directory.Exists(SettingsFolder)) {
            Directory.CreateDirectory(SettingsFolder);
        }
    }

    public static AppSettings Load() =>
        File.Exists(SettingsFilePath)
            ? JsonSerializer.Deserialize<AppSettings>(
                File.ReadAllText(SettingsFilePath),
                new JsonSerializerOptions {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                }
            ) ?? new AppSettings()
            : new AppSettings();

    public static void Save(AppSettings settings) =>
        File.WriteAllText(SettingsFilePath,
            JsonSerializer.Serialize(settings, new JsonSerializerOptions {
                WriteIndented = true,
                NewLine = "\n",
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            })
        );
}
