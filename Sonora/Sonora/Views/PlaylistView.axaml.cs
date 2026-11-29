using Avalonia.Controls;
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
