using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using RoRoRo.UrOcr.Storage;

namespace RoRoRo.UrOcr.UI;

public sealed class MainViewModel : INotifyPropertyChanged
{
    private readonly PluginRuntime _runtime;
    public ObservableCollection<TriggerRowViewModel> Triggers { get; } = new();
    public TriggerRowViewModel? Selected
    {
        get => _selected;
        set
        {
            _selected?.StopPreview();
            _selected = value;
            OnChanged();
            _selected?.StartPreview();
        }
    }
    private TriggerRowViewModel? _selected;

    public string StatusText { get; private set; }

    /// <summary>Header text. Paused stops everything, so it wins; then Dry run.</summary>
    internal static string StatusFor(bool paused, bool dryRun)
        => paused ? "Paused" : dryRun ? "Dry run" : "Watching";
    public ICommand AddTriggerCommand { get; }
    public ICommand DeleteTriggerCommand { get; }
    public ICommand TogglePauseCommand { get; }
    public ICommand ToggleDryRunCommand { get; }

    public MainViewModel(PluginRuntime runtime)
    {
        _runtime = runtime;
        // The coordinator may not exist yet; the saved setting is what it will start with.
        StatusText = StatusFor(runtime.Coordinator?.Paused == true,
                               runtime.Coordinator?.DryRun ?? runtime.Settings.Current.DryRun);
        foreach (var t in runtime.Triggers.All) Triggers.Add(new TriggerRowViewModel(t, runtime.Preview, runtime));
        AddTriggerCommand = new RelayCommand(_ =>
        {
            var pick = new RegionPickerOverlay();
            if (pick.ShowDialog() != true || pick.Picked is null) return;

            // Capture the picked region and let the user click a pixel to set the target color.
            using var captured = runtime.Capture.Capture(pick.Picked);
            var colorPicker = new ColorPickerDialog(captured);
            if (colorPicker.ShowDialog() != true || colorPicker.SelectedColor is null) return;

            var anchor = Engine.TriggerAnchor.ForPickedRegion(pick.Picked, runtime.Accounts.Pids, runtime.WindowMetrics);
            var t = new Trigger
            {
                Id = Guid.NewGuid(),
                Name = "New trigger",
                Region = anchor.Region,
                CoordSpace = anchor.CoordSpace,
                RecordedClientW = anchor.RecordedClientW,
                RecordedClientH = anchor.RecordedClientH,
                Mode = TriggerMode.Color,
                Color = new ColorCriteria(colorPicker.SelectedColor, colorPicker.Tolerance, ColorSamplingMode.SinglePixel),
                Keybind = new KeyCombo("F", Array.Empty<string>()),
            };
            _runtime.Triggers.Add(t);
            var row = new TriggerRowViewModel(t, _runtime.Preview, _runtime);
            Triggers.Add(row);
            Selected = row;
        });
        DeleteTriggerCommand = new RelayCommand(o =>
        {
            if (o is not TriggerRowViewModel row) return;
            _runtime.Triggers.Remove(row.Id);
            Triggers.Remove(row);
            if (ReferenceEquals(Selected, row)) Selected = null;
        });
        TogglePauseCommand = new RelayCommand(_ =>
        {
            if (runtime.Coordinator is not null)
                runtime.Coordinator.Paused = !runtime.Coordinator.Paused;
            StatusText = StatusFor(runtime.Coordinator?.Paused == true, runtime.Settings.Current.DryRun);
            OnChanged(nameof(StatusText));
        });
        ToggleDryRunCommand = new RelayCommand(_ =>
        {
            var on = !runtime.Settings.Current.DryRun;
            runtime.Settings.SetDryRun(on);
            if (runtime.Coordinator is not null)
                runtime.Coordinator.DryRun = on;
            StatusText = StatusFor(runtime.Coordinator?.Paused == true, on);
            OnChanged(nameof(StatusText));
        });
        var timer = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        timer.Tick += (_, _) => { foreach (var row in Triggers) row.Refresh(); };
        timer.Start();

        // Remember the alt you last focused so the live meter previews against it
        // (while editing, the Ur-OCR window is foreground, so the last alt sticks).
        var fgTimer = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromMilliseconds(250) };
        fgTimer.Tick += (_, _) => _runtime.Foreground.CaptureForegroundAlt();
        fgTimer.Start();
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
