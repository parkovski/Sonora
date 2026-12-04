using Avalonia.Controls;
using Avalonia.Interactivity;
using Sonora.Controls;
using Sonora.ViewModels;

namespace Sonora.Views;

public partial class PlaylistView : UserControl {
    private PlaylistViewModel ViewModel => (PlaylistViewModel)DataContext!;

    public PlaylistView() {
        InitializeComponent();
        Loaded += (_, _) => {
            hscroll.ScrollTo(ViewModel.HorizontalOffset);
            vscroll.ScrollTo(ViewModel.VerticalOffset);
            sizer.SetSize(ViewModel.VerticalScale);
        };
    }

    private void addTrack_Click(object? sender, RoutedEventArgs e) {
        var btn = (Button)sender!;
        var menu = new ContextMenu {
            ItemsSource = new[] {
                new MenuItem {
                    Header = "MIDI track",
                    Command = ViewModel.NewMidiTrackCommand,
                },
                new MenuItem {
                    Header = "Automation track",
                    Command = ViewModel.NewAutomationTrackCommand,
                },
                new MenuItem {
                    Header = "Audio track",
                    Command = ViewModel.NewAudioTrackCommand,
                },
            }
        };
        menu.Open(btn);
    }

    private void ScrolledHorizontal(object sender, ScrollEventArgs e) {
        ViewModel.HorizontalOffset = e.PercentOffset;
    }

    private void ScrollResizedHorizontal(object sender, ResizeEventArgs e) {
        ViewModel.HorizontalScale = e.PercentSize;
        ViewModel.HorizontalOffset = e.PercentOffset;
    }

    private void ScrolledVertical(object sender, ScrollEventArgs e) {
        ViewModel.VerticalOffset = e.PercentOffset;
    }

    private void ScrollSizerResized(object sender, ResizeEventArgs e) {
        ViewModel.VerticalScale = e.PercentSize;
    }

    private void PlaylistSizeChanged(object sender, SizeChangedEventArgs e) {
        if (e.HeightChanged) {
            vscroll.SetContentSize(
                e.NewSize.Height,
                Playlist.DefaultTrackHeight * ViewModel.Tracks.Count
            );
        }
        if (e.WidthChanged) {
            hscroll.SetContentSize(
                e.NewSize.Width,
                e.NewSize.Width / ViewModel.HorizontalScale
            );
        }
    }
}
