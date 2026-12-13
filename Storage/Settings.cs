namespace RoRoRo.UrOcr.Storage;

public sealed class Settings
{
    public int TickRateHz { get; set; } = 5;
    public string PauseAllHotkey { get; set; } = "F9";
    public int KeyHoldMs { get; set; } = 30;

    /// <summary>Dry run: triggers match and log but press no keys and run no
    /// macros. Saved so a restart (RoRoRo restarts plugins on update) can't
    /// silently re-arm triggers the user was only testing (#15).</summary>
    public bool DryRun { get; set; }
}
