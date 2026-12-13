using System;
using System.IO;
using System.Text.Json;

namespace RoRoRo.UrOcr.Storage;

public sealed class SettingsStore
{
    private readonly string _path;
    public Settings Current { get; private set; }

    public SettingsStore() : this(PluginPaths.SettingsFile) { }

    public SettingsStore(string path)
    {
        _path = path;
        Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
        Current = File.Exists(_path)
            ? JsonSerializer.Deserialize<Settings>(File.ReadAllText(_path), TriggerJsonOptions.Default) ?? new Settings()
            : new Settings();
    }

    /// <summary>Save the Dry run switch without touching the other settings.</summary>
    public void SetDryRun(bool on)
    {
        Current.DryRun = on;
        Save(Current);
    }

    public void Save(Settings s)
    {
        Current = s;
        AtomicFile.WriteAllText(_path, JsonSerializer.Serialize(s, TriggerJsonOptions.Default));
    }
}
