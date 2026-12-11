using CommunityToolkit.Mvvm.Input;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Sonora.Views;
using Sonora.Services;

namespace Sonora.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    public WorkspaceToolbarViewModel WorkspaceToolbar { get; init; }

    public BottomToolbarViewModel BottomToolbar { get; init; }

    public BrowserViewModel Browser { get; init; }

    public PlaylistViewModel Playlist { get; init; }

    public PianoRollViewModel PianoRoll { get; init; }

    public AutomationEditorViewModel AutomationEditor { get; init; }

    public AudioEditorViewModel AudioEditor { get; init; }

    public MixerViewModel Mixer { get; init; }

    public MainWindowViewModel() {
        WorkspaceToolbar = new(this);
        BottomToolbar = new(this);
        Browser = new();
        Playlist = new(this);
        PianoRoll = new(this);
        AutomationEditor = new();
        AudioEditor = new();
        Mixer = new();

        WorkspaceToolbar.ToolbarItems = Playlist.ToolbarItems;
    }

    private MainWindow MainWindow => (MainWindow)View!;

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
    private void Merge() {
    }

    [RelayCommand]
    private void Export() {
    }

    [RelayCommand]
    private void Exit() {
        if (Application.Current!.ApplicationLifetime is ClassicDesktopStyleApplicationLifetime lifetime) {
            // Use TryShutdown instead of Shutdown. When calling Shutdown, I
            // didn't get a notification to save settings first.
            lifetime.TryShutdown(0);
        }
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
    public void ViewPlaylist() {
        if (MainWindow.HasMainContent<PlaylistView>()) {
            return;
        }
        MainWindow.SetMainContent(new PlaylistView {
            DataContext = Playlist
        });
        WorkspaceToolbar.ToolbarItems = Playlist.ToolbarItems;
    }

    [RelayCommand]
    public void ViewCommunity() {
    }

    [RelayCommand]
    public void ViewStore() {
    }

    [RelayCommand]
    public void ViewPianoRoll() {
        if (MainWindow.HasBottomContent<PianoRollView>()) {
            return;
        }
        MainWindow.SetBottomContent(new PianoRollView {
            DataContext = PianoRoll
        });
        BottomToolbar.ToolbarItems = PianoRoll.ToolbarItems;
        BottomToolbar.ChangeAccent("viewPianoRoll");
    }

    [RelayCommand]
    public void ViewAutomationEditor() {
        if (MainWindow.HasBottomContent<AutomationEditorView>()) {
            return;
        }
        MainWindow.SetBottomContent(new AutomationEditorView {
            DataContext = AutomationEditor
        });
        BottomToolbar.ToolbarItems = null;
        BottomToolbar.ChangeAccent("viewAutomationEditor");
    }

    [RelayCommand]
    public void ViewAudioEditor() {
        if (MainWindow.HasBottomContent<AudioEditorView>()) {
            return;
        }
        MainWindow.SetBottomContent(new AudioEditorView {
            DataContext = AudioEditor
        });
        BottomToolbar.ToolbarItems = null;
        BottomToolbar.ChangeAccent("viewAudioEditor");
    }

    [RelayCommand]
    public void ViewMixer() {
        if (MainWindow.HasBottomContent<MixerView>()) {
            return;
        }
        MainWindow.SetBottomContent(new MixerView {
            DataContext = Mixer
        });
        BottomToolbar.ToolbarItems = null;
        BottomToolbar.ChangeAccent("viewMixer");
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

#region Help menu
    [RelayCommand]
    private void Help() {
    }

    [RelayCommand]
    private void About() {
    }
#endregion
}
