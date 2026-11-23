using Avalonia.Controls;
using Sonora.ViewModels;

namespace Sonora.Views;

public partial class MainWindow : Window {
    public MainWindow() {
        InitializeComponent();

        this.Opened += (s, e) => {
            var vm = (MainWindowViewModel)DataContext!;
            InitView<BrowserView, BrowserViewModel>(browser, vm.Browser);
            InitView<PlaylistView, PlaylistViewModel>(playlist, vm.Playlist);
            //InitView<PianoRollView, PianoRollViewModel>(pianoRoll, vm.PianoRoll);
            InitView<MixerView, MixerViewModel>(mixer, vm.Mixer);
        };
    }
}
