using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Godot;
using MegaCrit.Sts2.Core.Logging;

namespace MirroredSeed;

internal static class ModConfigBridge
{
    private static bool _available;
    private static bool _registered;
    private static Type? _apiType;
    private static Type? _entryType;
    private static Type? _configTypeEnum;

    internal static bool IsAvailable => _available;

    internal static void DeferredRegister()
    {
        if (Engine.GetMainLoop() is SceneTree tree)
        {
            tree.ProcessFrame += OnNextFrame;
        }
        else
        {
            Detect();
            if (_available)
            {
                Register();
            }
        }
    }

    internal static T GetValue<T>(string key, T fallback)
    {
        if (!_available)
        {
            return fallback;
        }

        try
        {
            object? result = _apiType!
                .GetMethod("GetValue", BindingFlags.Public | BindingFlags.Static)
                ?.MakeGenericMethod(typeof(T))
                .Invoke(null, new object[] { ModEntry.ModId, key });
            return result != null ? (T)result : fallback;
        }
        catch
        {
            return fallback;
        }
    }

    private static void OnNextFrame()
    {
        if (Engine.GetMainLoop() is SceneTree tree)
        {
            tree.ProcessFrame -= OnNextFrame;
        }

        Detect();
        if (_available)
        {
            Register();
        }
    }

    private static void Detect()
    {
        try
        {
            _apiType = FindType("ModConfig.ModConfigApi");
            _entryType = FindType("ModConfig.ConfigEntry");
            _configTypeEnum = FindType("ModConfig.ConfigType");
            _available = _apiType != null && _entryType != null && _configTypeEnum != null;
        }
        catch
        {
            _available = false;
        }
    }

    private static Type? FindType(string fullName)
    {
        return AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(SafeTypes)
            .FirstOrDefault(type => type.FullName == fullName);
    }

    private static IEnumerable<Type> SafeTypes(Assembly assembly)
    {
        try
        {
            return assembly.GetTypes();
        }
        catch
        {
            return Type.EmptyTypes;
        }
    }

    private static void Register()
    {
        if (_registered)
        {
            return;
        }
        _registered = true;

        try
        {
            Array entries = BuildEntries();
            Dictionary<string, string> displayNames = new Dictionary<string, string>
            {
                ["en"] = "Mirrored Seed"
            };

            MethodInfo registerMethod = _apiType!
                .GetMethods(BindingFlags.Public | BindingFlags.Static)
                .Where(method => method.Name == "Register")
                .OrderByDescending(method => method.GetParameters().Length)
                .First();

            if (registerMethod.GetParameters().Length == 4)
            {
                registerMethod.Invoke(null, new object[] { ModEntry.ModId, "Mirrored Seed", displayNames, entries });
            }
            else
            {
                registerMethod.Invoke(null, new object[] { ModEntry.ModId, "Mirrored Seed", entries });
            }

            Log.Info("[MirroredSeed] ModConfig toggle registered");
        }
        catch (Exception ex)
        {
            Log.Error($"[MirroredSeed] ModConfig registration failed: {ex.Message}");
        }
    }

    private static Array BuildEntries()
    {
        Array entries = Array.CreateInstance(_entryType!, 1);
        object entry = Activator.CreateInstance(_entryType!)
            ?? throw new InvalidOperationException("Could not create ModConfig entry");

        Set(entry, "Key", MirrorSettings.EnabledKey);
        Set(entry, "Label", "Mirror same-character RNG");
        Set(entry, "Type", Enum.Parse(_configTypeEnum!, "Toggle"));
        Set(entry, "DefaultValue", (object)true);
        Set(entry, "Description", "Players using the same character receive identical card rewards, shops, transformations, and event RNG. Applies to new runs.");
        entries.SetValue(entry, 0);
        return entries;
    }

    private static void Set(object target, string property, object value)
    {
        _entryType!.GetProperty(property)?.SetValue(target, value);
    }
}
