using System.Collections.Generic;
using System.Collections.ObjectModel;
using Avalonia.Controls;
using Avalonia.Media;
using CommunityToolkit.Mvvm.Input;
using Sonora.Models;
using Sonora.Controls;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Sonora.ViewModels;

public partial class PlaylistViewModel : EditableGridViewModelBase {
    public const uint QuantizeNone = 1;
    public const uint QuantizeToGrid = 2;

    private const int DefaultLength = 64 * 4 * (int)Playlist.PPQ;
    private const int DefaultCellsOnScreen = 16 * 4 * (int)Playlist.PPQ;

    private MainWindowViewModel _mainWindow;

    public ObservableCollection<TrackViewModel> Tracks { get; init; } = new();

    public IList<ToolbarItem> ToolbarItems => new ToolbarItem[] {
        new() {
            Name = "snapToGridButton",
            Icon = GetResource<StreamGeometry>("magnetIcon"),
            ToolTip = "Snap to grid (G)",
            Command = SnapToGridCommand,
        },
        new() {
            Name = "brushToolButton",
            Icon = GetResource<StreamGeometry>("brushIcon"),
            ToolTip = "Brush tool (B)",
            Command = BrushToolCommand,
        },
        new() {
            Name = "pencilToolButton",
            Icon = GetResource<StreamGeometry>("pencilIcon"),
            ToolTip = "Pencil tool (C)",
            Command = PencilToolCommand,
        },
        new() {
            Name = "selectToolButton",
            Icon = GetResource<StreamGeometry>("marqueeIcon"),
            ToolTip = "Select tool (S)",
            Command = SelectToolCommand,
        },
        new() {
            Name = "eraseToolButton",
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

    [ObservableProperty]
    private uint _quantize = Playlist.PPQ;

    public PlaylistViewModel(MainWindowViewModel mainWindow)
        : base(DefaultLength, DefaultCellsOnScreen)
    {
        _mainWindow = mainWindow;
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
        var menu = new ContextMenu() {
            ItemsSource = new object[] {
                new MenuItem {
                    Header = "None",
                    Icon = new RadioButton {
                        GroupName = "snapGroup",
                        IsChecked = Quantize == QuantizeNone,
                        Command = SetQuantizeCommand,
                        CommandParameter = QuantizeNone,
                    },
                    Command = SetQuantizeCommand,
                    CommandParameter = QuantizeNone,
                },
                new MenuItem {
                    Header = "Grid",
                    Icon = new RadioButton {
                        GroupName = "snapGroup",
                        IsChecked = Quantize == QuantizeToGrid,
                        Command = SetQuantizeCommand,
                        CommandParameter = QuantizeToGrid,
                    },
                    Command = SetQuantizeCommand,
                    CommandParameter = QuantizeToGrid,
                },
                new Separator(),
                new MenuItem {
                    Header = "Measure",
                    Icon = new RadioButton {
                        GroupName = "snapGroup",
                        IsChecked = Quantize == Playlist.PPQ * 4,
                        Command = SetQuantizeCommand,
                        CommandParameter = Playlist.PPQ * 4,
                    },
                    Command = SetQuantizeCommand,
                    CommandParameter = Playlist.PPQ * 4,
                },
                new MenuItem {
                    Header = "Beat",
                    Icon = new RadioButton {
                        GroupName = "snapGroup",
                        IsChecked = Quantize == Playlist.PPQ,
                        Command = SetQuantizeCommand,
                        CommandParameter = Playlist.PPQ,
                    },
                    Command = SetQuantizeCommand,
                    CommandParameter = Playlist.PPQ,
                },
                new MenuItem {
                    Header = "1/2 beat",
                    Icon = new RadioButton {
                        GroupName = "snapGroup",
                        IsChecked = Quantize == Playlist.PPQ / 2,
                        Command = SetQuantizeCommand,
                        CommandParameter = Playlist.PPQ / 2,
                    },
                    Command = SetQuantizeCommand,
                    CommandParameter = Playlist.PPQ / 2,
                },
                new MenuItem {
                    Header = "1/3 beat",
                    Icon = new RadioButton {
                        GroupName = "snapGroup",
                        IsChecked = Quantize == Playlist.PPQ / 3,
                        Command = SetQuantizeCommand,
                        CommandParameter = Playlist.PPQ / 3,
                    },
                    Command = SetQuantizeCommand,
                    CommandParameter = Playlist.PPQ / 3,
                },
                new MenuItem {
                    Header = "1/4 beat",
                    Icon = new RadioButton {
                        GroupName = "snapGroup",
                        IsChecked = Quantize == Playlist.PPQ / 4,
                        Command = SetQuantizeCommand,
                        CommandParameter = Playlist.PPQ / 4,
                    },
                    Command = SetQuantizeCommand,
                    CommandParameter = Playlist.PPQ / 4,
                },
                new MenuItem {
                    Header = "1/6 beat",
                    Icon = new RadioButton {
                        GroupName = "snapGroup",
                        IsChecked = Quantize == Playlist.PPQ / 6,
                        Command = SetQuantizeCommand,
                        CommandParameter = Playlist.PPQ / 6,
                    },
                    Command = SetQuantizeCommand,
                    CommandParameter = Playlist.PPQ / 6,
                },
            },
        };
        // Can't find the button for some reason.
        menu.Open(
            _mainWindow.WorkspaceToolbar.View!.Find<Control>("workspaceToolbar")
        );
    }

    [RelayCommand]
    public void SetQuantize(object? quantize) {
        Quantize = (uint)quantize!;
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
