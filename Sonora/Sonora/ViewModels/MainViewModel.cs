using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Avalonia.Controls;
using Sonora.Views;
using Sonora.Services;

namespace Sonora.ViewModels;

public partial class MainViewModel : ViewModelBase
{
#region File menu
    [RelayCommand]
    private void New() {
    }

    [RelayCommand]
    private void Open() {
    }

    [RelayCommand]
    private void Save() {
    }

    [RelayCommand]
    private void SaveAs() {
    }

    [RelayCommand]
    private void Exit() {
    }
#endregion

#region Edit menu
    [RelayCommand]
    private void Undo() {
    }

    [RelayCommand]
    private void Redo() {
    }

    [RelayCommand]
    private void Cut() {
    }

    [RelayCommand]
    private void Copy() {
    }

    [RelayCommand]
    private void Paste() {
    }
#endregion

#region View menu
    [RelayCommand]
    private void ViewPlaylist() {
    }

    [RelayCommand]
    private void ViewPianoRoll() {
    }

    [RelayCommand]
    private void ViewMixer() {
    }

    [RelayCommand]
    private void ViewBrowser() {
    }
#endregion

#region Settings menu
    [RelayCommand]
    private void ProjectSettings() {
    }

    [RelayCommand]
    private void GeneralSettings() {
    }

    [RelayCommand]
    private void AudioSettings() {
    }

    [RelayCommand]
    private void MidiSettings() {
        if (View is Window window) {
            var dialog = InitView<MidiSettingsDialog, MidiSettingsViewModel>(
                new(new MidiPortService())
            );
            dialog.ShowDialog<bool>(window);
        }
    }

    [RelayCommand]
    private void PluginSettings() {
    }

    [RelayCommand]
    private void Customize() {
    }
#endregion
}
