using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Sonora.Models;

namespace Sonora.ViewModels;

public partial class PianoRollViewModel : EditableGridViewModelBase {
    private const int DefaultLength = 16 * (int)PPQ;
    private const int DefaultCellsOnScreen = 8;

    private MainWindowViewModel _mainWindow;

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

    [ObservableProperty]
    private Pattern? _pattern;

    public PianoRollViewModel(MainWindowViewModel mainWindow)
        : base(DefaultLength, DefaultCellsOnScreen)
    {
        _mainWindow = mainWindow;
        _mainWindow.Playlist.PropertyChanged += (s, e) => {
            if (e.PropertyName == nameof(PlaylistViewModel.SelectedPatternIndex)) {
                var index = _mainWindow.Playlist.SelectedPatternIndex;
                Log.Debug("Selected pattern {0}", index);
                if (index == -1) {
                    Pattern = null;
                } else {
                    Pattern = _mainWindow.Playlist.SelectedTrack!.Patterns[index];
                }
            }
        };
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
                    Header = "Beat",
                    Icon = new RadioButton {
                        GroupName = "snapGroup",
                        IsChecked = Quantize == PPQ,
                        Command = SetQuantizeCommand,
                        CommandParameter = PPQ,
                    },
                    Command = SetQuantizeCommand,
                    CommandParameter = PPQ,
                },
                new MenuItem {
                    Header = "1/2 beat",
                    Icon = new RadioButton {
                        GroupName = "snapGroup",
                        IsChecked = Quantize == PPQ / 2,
                        Command = SetQuantizeCommand,
                        CommandParameter = PPQ / 2,
                    },
                    Command = SetQuantizeCommand,
                    CommandParameter = PPQ / 2,
                },
                new MenuItem {
                    Header = "1/3 beat",
                    Icon = new RadioButton {
                        GroupName = "snapGroup",
                        IsChecked = Quantize == PPQ / 3,
                        Command = SetQuantizeCommand,
                        CommandParameter = PPQ / 3,
                    },
                    Command = SetQuantizeCommand,
                    CommandParameter = PPQ / 3,
                },
                new MenuItem {
                    Header = "1/6 beat",
                    Icon = new RadioButton {
                        GroupName = "snapGroup",
                        IsChecked = Quantize == PPQ / 6,
                        Command = SetQuantizeCommand,
                        CommandParameter = PPQ / 6,
                    },
                    Command = SetQuantizeCommand,
                    CommandParameter = PPQ / 6,
                },
                new Separator(),
                new MenuItem {
                    Header = "Step (1/4 beat)",
                    Icon = new RadioButton {
                        GroupName = "snapGroup",
                        IsChecked = Quantize == PPQ / 4,
                        Command = SetQuantizeCommand,
                        CommandParameter = PPQ / 4,
                    },
                    Command = SetQuantizeCommand,
                    CommandParameter = PPQ / 4,
                },
                new MenuItem {
                    Header = "1/2 step (1/8 beat)",
                    Icon = new RadioButton {
                        GroupName = "snapGroup",
                        IsChecked = Quantize == PPQ / 8,
                        Command = SetQuantizeCommand,
                        CommandParameter = PPQ / 8,
                    },
                    Command = SetQuantizeCommand,
                    CommandParameter = PPQ / 2,
                },
                new MenuItem {
                    Header = "1/3 step (1/12 beat)",
                    Icon = new RadioButton {
                        GroupName = "snapGroup",
                        IsChecked = Quantize == PPQ / 12,
                        Command = SetQuantizeCommand,
                        CommandParameter = PPQ / 12,
                    },
                    Command = SetQuantizeCommand,
                    CommandParameter = PPQ / 12,
                },
                new MenuItem {
                    Header = "1/4 step (1/16 beat)",
                    Icon = new RadioButton {
                        GroupName = "snapGroup",
                        IsChecked = Quantize == PPQ / 16,
                        Command = SetQuantizeCommand,
                        CommandParameter = PPQ / 16,
                    },
                    Command = SetQuantizeCommand,
                    CommandParameter = PPQ / 16,
                },
                new MenuItem {
                    Header = "1/6 step (1/24 beat)",
                    Icon = new RadioButton {
                        GroupName = "snapGroup",
                        IsChecked = Quantize == PPQ / 24,
                        Command = SetQuantizeCommand,
                        CommandParameter = PPQ / 24,
                    },
                    Command = SetQuantizeCommand,
                    CommandParameter = PPQ / 24,
                },
            },
        };

        // Can't find the button for some reason.
        menu.Open(
            _mainWindow.BottomToolbar.View!.Find<Control>("bottomToolbar")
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
