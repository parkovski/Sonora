using System.Collections.Generic;
using System.Collections.ObjectModel;
using Avalonia.Media;
using CommunityToolkit.Mvvm.Input;
using Sonora.Models;

namespace Sonora.ViewModels;

public partial class PlaylistViewModel : EditableGridViewModelBase {
    private const int DefaultLength = 64 * 4 * (int)Controls.Playlist.PPQ;
    private const int DefaultCellsOnScreen = 16 * 4 * (int)Controls.Playlist.PPQ;

    public ObservableCollection<TrackViewModel> Tracks { get; init; } = new();

    public IList<ToolbarItem> ToolbarItems => new ToolbarItem[] {
        new() {
            Icon = GetResource<StreamGeometry>("magnetIcon"),
            ToolTip = "Snap to grid (G)",
            Command = SnapToGridCommand,
        },
        new() {
            Icon = GetResource<StreamGeometry>("brushIcon"),
            ToolTip = "Brush tool (B)",
            Command = BrushToolCommand,
        },
        new() {
            Icon = GetResource<StreamGeometry>("pencilIcon"),
            ToolTip = "Pencil tool (C)",
            Command = PencilToolCommand,
        },
        new() {
            Icon = GetResource<StreamGeometry>("marqueeIcon"),
            ToolTip = "Select tool (S)",
            Command = SelectToolCommand,
        },
        new() {
            Icon = GetResource<StreamGeometry>("cancelIcon"),
            ToolTip = "Erase tool (X)",
            Command = EraseToolCommand,
        }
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
        Tracks[_selectedIndex].AddPattern();
    }

    [RelayCommand(CanExecute = nameof(CanDuplicatePattern))]
    public void DuplicatePattern() {
        Tracks[_selectedIndex].DuplicatePattern(_selectedPatternIndex);
    }

    public bool CanAddPattern() {
        return SelectedIndex != -1;
    }

    public bool CanDuplicatePattern() {
        return SelectedIndex != -1 && SelectedPatternIndex != -1;
    }

    [RelayCommand]
    public void NewMidiTrack() {
        Tracks.Add(new(new(TrackKind.Midi, Tracks.Count)));
    }

    [RelayCommand]
    public void NewAutomationTrack() {
        Tracks.Add(new(new(TrackKind.Automation, Tracks.Count)));
    }

    [RelayCommand]
    public void NewAudioTrack() {
        Tracks.Add(new(new(TrackKind.Audio, Tracks.Count)));
    }

    [RelayCommand]
    public void SnapToGrid() {
    }

    [RelayCommand]
    public void BrushTool() {
    }

    [RelayCommand]
    public void PencilTool() {
    }

    [RelayCommand]
    public void SelectTool() {
    }

    [RelayCommand]
    public void EraseTool() {
    }
}
