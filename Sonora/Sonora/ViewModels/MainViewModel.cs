using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Avalonia.Controls;
using Sonora.Views;
using Sonora.Services;

namespace Sonora.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    public partial string Greeting { get; set; } = "Welcome to Avalonia!";

    [RelayCommand]
    private void MidiSettings() {
        if (View is Window window) {
            var dialog = new MidiSettingsDialog();
            dialog.DataContext =
                new MidiSettingsViewModel(new MidiPortService()) {
                    View = dialog
                };
            dialog.ShowDialog<bool>(window);
        }
    }
}
