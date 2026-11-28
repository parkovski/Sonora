using Avalonia.Controls;
using Sonora.Controls;

namespace Sonora.Views;

public partial class PlaylistView : UserControl {
    public PlaylistView() {
        InitializeComponent();
    }

    private void ScrolledHorizontal(object sender, ScrollEventArgs e) {
    }

    private void ScrollResizedHorizontal(object sender, ResizeEventArgs e) {
    }

    private void ScrolledVertical(object sender, ScrollEventArgs e) {
    }

    private void ScrollSizerResized(object sender, ResizeEventArgs e) {
    }

    private void PlaylistSizeChanged(object sender, SizeChangedEventArgs e) {
        if (e.HeightChanged) {
            vscroll.SetContentSize(e.NewSize.Height, 64 * 5);
        }
        if (e.WidthChanged) {
            // TODO
        }
    }
}
