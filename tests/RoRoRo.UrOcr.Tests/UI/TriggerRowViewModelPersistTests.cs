using System;
using System.Collections.Generic;
using System.IO;
using Xunit;
using RoRoRo.UrOcr.Storage;
using RoRoRo.UrOcr.UI;

namespace RoRoRo.UrOcr.Tests.UI;

/// <summary>
/// Every field in the edit panel must reach triggers.json. Before this, only Add,
/// Delete and Re-pick region wrote the file: unchecking Enabled, renaming, or
/// switching the action changed the running trigger in memory and was lost on
/// restart, so a trigger the user had turned off came back armed.
/// </summary>
public class TriggerRowViewModelPersistTests : IDisposable
{
    private readonly string _tempPath = Path.Combine(Path.GetTempPath(), $"urocr-rowvm-{Guid.NewGuid()}.json");

    public void Dispose()
    {
        if (File.Exists(_tempPath)) File.Delete(_tempPath);
    }

    private (TriggerStore store, TriggerRowViewModel row) NewRow()
    {
        var store = new TriggerStore(_tempPath);
        var t = new Trigger
        {
            Id = Guid.NewGuid(),
            Name = "New trigger",
            Region = new RegionRect(0, 0, 10, 10),
            Mode = TriggerMode.Color,
            Color = new ColorCriteria(new Rgb(255, 218, 0), 15, ColorSamplingMode.SinglePixel),
            Keybind = new KeyCombo("F", Array.Empty<string>()),
        };
        store.Add(t);
        return (store, new TriggerRowViewModel(t, preview: null, runtime: null, store));
    }

    private Trigger Reloaded() => Assert.Single(new TriggerStore(_tempPath).All);

    [Fact]
    public void Unchecking_Enabled_survives_a_restart()
    {
        var (_, row) = NewRow();
        row.Enabled = false;
        Assert.False(Reloaded().Enabled);
    }

    [Fact]
    public void Rename_survives_a_restart_and_updates_the_list_label()
    {
        var (_, row) = NewRow();
        var changed = new List<string?>();
        row.PropertyChanged += (_, e) => changed.Add(e.PropertyName);

        row.Name = "Spot a color";

        Assert.Equal("Spot a color", Reloaded().Name);
        Assert.Contains(nameof(TriggerRowViewModel.Name), changed);
    }

    [Fact]
    public void Switching_to_a_macro_action_survives_a_restart()
    {
        var (_, row) = NewRow();
        row.IsRunMacro = true;
        row.MacroId = "0e5a0000-0000-4000-8000-000000000003";

        var t = Reloaded();
        Assert.Equal(TriggerAction.RunMacro, t.Action);
        Assert.Equal("0e5a0000-0000-4000-8000-000000000003", t.MacroId);
    }

    [Fact]
    public void Switching_back_to_a_keybind_survives_a_restart()
    {
        var (_, row) = NewRow();
        row.IsRunMacro = true;
        Assert.Equal(TriggerAction.RunMacro, Reloaded().Action);

        row.IsKeyChord = true;
        Assert.Equal(TriggerAction.KeyChord, Reloaded().Action);
    }

    [Fact]
    public void Keybind_cooldown_and_account_aware_survive_a_restart()
    {
        var (_, row) = NewRow();
        row.Keybind = new KeyCombo("G", new[] { "Ctrl" });
        row.CooldownMs = 4500;
        row.AccountAware = false;

        var t = Reloaded();
        Assert.Equal("G", t.Keybind.Key);
        Assert.Equal(new[] { "Ctrl" }, t.Keybind.Modifiers);
        Assert.Equal(4500, t.CooldownMs);
        Assert.False(t.AccountAware);
    }
}
