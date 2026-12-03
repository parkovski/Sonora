using System.Collections.Generic;
using CommunityToolkit.Mvvm.Input;
using Sonora.Models;

namespace Sonora.ViewModels;

public partial class PlaylistViewModel : EditableGridViewModelBase {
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
            this.NewPatternCommand.NotifyCanExecuteChanged();
        }
    }

    public TrackViewModel? SelectedTrack =>
        SelectedIndex == -1 ? null : Tracks[SelectedIndex];

    private int _selectedPatternIndex;
    public int SelectedPatternIndex {
        get => _selectedPatternIndex;
        set {
            _selectedPatternIndex = value;
            this.OnPropertyChanged(nameof(SelectedPatternIndex));
            this.DuplicatePatternCommand.NotifyCanExecuteChanged();
        }
    }

    public PlaylistViewModel()
        : base(DefaultLength, DefaultCellsOnScreen)
    {
        _selectedIndex = -1;
        _selectedPatternIndex = -1;
    }

    [RelayCommand(CanExecute = nameof(CanAddPattern))]
    public void NewPattern() {
    }

    [RelayCommand(CanExecute = nameof(CanDuplicatePattern))]
    public void DuplicatePattern() {
    }

    public bool CanAddPattern() {
        return SelectedIndex != -1;
    }

    public bool CanDuplicatePattern() {
        return SelectedIndex != -1 && SelectedPatternIndex != -1;
    }
}
