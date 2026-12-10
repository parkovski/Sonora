using System.Collections.Generic;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Sonora.ViewModels;

public class ToolbarItem {
    public required string Name { get; set; }
    public required StreamGeometry Icon { get; set; }
    public required IRelayCommand Command { get; set; }
    public string? ToolTip { get; set; }
}

public partial class WorkspaceToolbarViewModel : ViewModelBase {
    private MainWindowViewModel _mainWindow;

    [ObservableProperty]
    private IList<ToolbarItem>? _toolbarItems;

    public WorkspaceToolbarViewModel(MainWindowViewModel mainWindow) {
        _mainWindow = mainWindow;
    }

    [RelayCommand]
    private void ViewPlaylist() {
        _mainWindow.ViewPlaylist();
    }

    [RelayCommand]
    private void ViewCommunity() {
        _mainWindow.ViewCommunity();
    }

    [RelayCommand]
    private void ViewStore() {
        _mainWindow.ViewStore();
    }
}
