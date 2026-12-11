using System.Collections.Generic;
using Avalonia.Controls;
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

    public void ChangeAccent(string? accentedControl) {
        View!.Find<Control>("viewPianoRoll")!.Classes.Remove("accent");
        View!.Find<Control>("viewAutomationEditor")!.Classes.Remove("accent");
        View!.Find<Control>("viewAudioEditor")!.Classes.Remove("accent");
        View!.Find<Control>("viewMixer")!.Classes.Remove("accent");

        if (accentedControl != null) {
            View!.Find<Control>(accentedControl)!.Classes.Add("accent");
        }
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
