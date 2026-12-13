using System;
using System.IO;
using Xunit;
using RoRoRo.UrOcr.Storage;

namespace RoRoRo.UrOcr.Tests.Storage;

/// <summary>Dry run used to live in memory only and turned off on every restart (#15).</summary>
public class DryRunSettingTests : IDisposable
{
    private readonly string _path = Path.Combine(Path.GetTempPath(), $"urocr-settings-{Guid.NewGuid()}.json");

    public void Dispose()
    {
        if (File.Exists(_path)) File.Delete(_path);
    }

    [Fact]
    public void Dry_run_is_off_by_default()
    {
        Assert.False(new SettingsStore(_path).Current.DryRun);
    }

    [Fact]
    public void Dry_run_survives_a_restart()
    {
        new SettingsStore(_path).SetDryRun(true);
        Assert.True(new SettingsStore(_path).Current.DryRun);

        new SettingsStore(_path).SetDryRun(false);
        Assert.False(new SettingsStore(_path).Current.DryRun);
    }

    [Fact]
    public void Setting_dry_run_keeps_the_other_settings()
    {
        var s = new SettingsStore(_path);
        s.Save(new Settings { TickRateHz = 10, PauseAllHotkey = "F8", KeyHoldMs = 50 });
        s.SetDryRun(true);

        var reloaded = new SettingsStore(_path).Current;
        Assert.Equal(10, reloaded.TickRateHz);
        Assert.Equal("F8", reloaded.PauseAllHotkey);
        Assert.Equal(50, reloaded.KeyHoldMs);
        Assert.True(reloaded.DryRun);
    }
}
