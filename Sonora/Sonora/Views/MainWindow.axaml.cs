using Avalonia.Controls;
using Sonora.ViewModels;

namespace Sonora.Views;

public partial class MainWindow : Window {
    public MainWindow() {
        InitializeComponent();

        this.Opened += (s, e) => {
            var vm = (MainWindowViewModel)DataContext!;
            InitView<WorkspaceToolbarView, WorkspaceToolbarViewModel>(
                workspaceToolbar, vm.WorkspaceToolbar
            );
            InitView<BottomToolbarView, BottomToolbarViewModel>(
                bottomToolbar, vm.BottomToolbar
            );
            InitView<BrowserView, BrowserViewModel>(browser, vm.Browser);
            InitView<PlaylistView, PlaylistViewModel>(playlist, vm.Playlist);
            //InitView<PianoRollView, PianoRollViewModel>(pianoRoll, vm.PianoRoll);
            InitView<MixerView, MixerViewModel>(mixer, vm.Mixer);
        };
    }

    public bool HasMainContent<T>() {
        return mainContent.Content is T;
    }

    public void SetMainContent(object content) {
        mainContent.Content = content;

        if (content is PlaylistView) {
            viewPlaylistRadio.IsChecked = true;
        }
    }

    public bool HasBottomContent<T>() {
        return bottomContent.Content is T;
    }

    public void SetBottomContent(object content) {
        bottomContent.Content = content;

        if (content is PianoRollView) {
            viewPianoRollRadio.IsChecked = true;
        } else if (content is AutomationEditorView) {
            viewAutomationRadio.IsChecked = true;
        } else if (content is AudioEditorView) {
            viewAudioRadio.IsChecked = true;
        } else if (content is MixerView) {
            viewMixerRadio.IsChecked = true;
        }
    }
}
