using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Sonora.ViewModels;

public partial class BottomToolbarViewModel : ViewModelBase {
    private MainWindowViewModel _mainWindow;

    [ObservableProperty]
    private IList<ToolbarItem>? _toolbarItems;

    public BottomToolbarViewModel(MainWindowViewModel mainWindow) {
        _mainWindow = mainWindow;
    }

    [RelayCommand]
    private void ViewPianoRoll() {
        _mainWindow.ViewPianoRoll();
    }

    [RelayCommand]
    private void ViewAutomationEditor() {
        _mainWindow.ViewAutomationEditor();
    }

    [RelayCommand]
    private void ViewAudioEditor() {
        _mainWindow.ViewAudioEditor();
    }

    [RelayCommand]
    private void ViewMixer() {
        _mainWindow.ViewMixer();
    }
}
