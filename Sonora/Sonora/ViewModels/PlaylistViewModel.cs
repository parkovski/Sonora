using System.Collections.Generic;
using Sonora.Models;

namespace Sonora.ViewModels;

public class PlaylistViewModel : EditableGridViewModelBase {
    private const int DefaultLength = 64;
    private const int DefaultCellsOnScreen = 16;

    public IList<TrackViewModel> Tracks { get; init; } = new List<TrackViewModel>() {
        new(new(TrackKind.Midi, 0)),
        new(new(TrackKind.Midi, 1)),
        new(new(TrackKind.Automation, 2)),
        new(new(TrackKind.Automation, 3)),
        new(new(TrackKind.Audio, 4)),
    };

    private int _selectedIndex;
    public int SelectedIndex {
        get => _selectedIndex;
        set {
            _selectedIndex = value;
            this.OnPropertyChanged(nameof(SelectedIndex));
            this.OnPropertyChanged(nameof(SelectedTrack));
        }
    }

    public TrackViewModel? SelectedTrack =>
        SelectedIndex == -1 ? null : Tracks[SelectedIndex];

    public PlaylistViewModel()
        : base(DefaultLength, DefaultCellsOnScreen)
    {
        _selectedIndex = -1;
    }
}
