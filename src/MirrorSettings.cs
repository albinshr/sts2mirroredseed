using System;
using System.IO;
using System.Text.Json;
using Godot;
using MegaCrit.Sts2.Core.Logging;

namespace MirroredSeed;

internal static class MirrorSettings
{
    internal const string EnabledKey = "enabled";
    private const bool DefaultEnabled = true;
    private static bool _fallbackEnabled = DefaultEnabled;

    private static bool Enabled => ModConfigBridge.IsAvailable
        ? ModConfigBridge.GetValue(EnabledKey, _fallbackEnabled)
        : _fallbackEnabled;

    public static void Initialize()
    {
        LoadOrCreateFallback();
    }

    public static bool EnabledForNewRun()
    {
        if (!ModConfigBridge.IsAvailable)
        {
            LoadOrCreateFallback();
        }
        return Enabled;
    }

    private static void LoadOrCreateFallback()
    {
        try
        {
            string path = ConfigPath();
            string? directory = Path.GetDirectoryName(path);
            if (directory != null)
            {
                Directory.CreateDirectory(directory);
            }

            if (!File.Exists(path))
            {
                _fallbackEnabled = DefaultEnabled;
                File.WriteAllText(path, "{\n  \"enabled\": true\n}\n");
                return;
            }

            using JsonDocument document = JsonDocument.Parse(File.ReadAllText(path));
            if (document.RootElement.TryGetProperty(EnabledKey, out JsonElement value) &&
                (value.ValueKind == JsonValueKind.True || value.ValueKind == JsonValueKind.False))
            {
                _fallbackEnabled = value.GetBoolean();
            }
        }
        catch (Exception ex)
        {
            Log.Error($"[MirroredSeed] settings load failed: {ex.Message}");
        }
    }

    private static string ConfigPath()
    {
        string directory = ProjectSettings.GlobalizePath("user://ModConfig");
        return Path.Combine(directory, "MirroredSeed.json");
    }
}
