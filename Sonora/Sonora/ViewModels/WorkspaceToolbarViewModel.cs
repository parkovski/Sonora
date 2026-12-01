using CommunityToolkit.Mvvm.Input;

namespace Sonora.ViewModels;

public partial class WorkspaceToolbarViewModel : ViewModelBase {
    private MainWindowViewModel _mainWindow;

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
