using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Input;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Collections.Specialized;
using Sonora.ViewModels;

namespace Sonora.Controls;

public partial class Playlist : Control {
    public const double DefaultTrackHeight = 48;

    private IBrush _backgroundBrush;
    private IBrush _highlightBrush;
    private Pen _highlightPen;

    [GeneratedDirectProperty]
    public partial ScrollBar? HScroll { get; set; }

    [GeneratedDirectProperty]
    public partial ScrollBar? VScroll { get; set; }

    [GeneratedDirectProperty]
    public partial ScrollSizer? ScrollSizer { get; set; }

    private PlaylistViewModel ViewModel => (PlaylistViewModel)DataContext!;

    private void GetColInfo(out double colWidth, out int startCol,
                            out double xOffset) {
        colWidth = Bounds.Width
            / (ViewModel.HorizontalScale * ViewModel.Length);
        var colsOnScreen = Bounds.Width / colWidth;
        var startColDbl = ViewModel.HorizontalOffset
            * (ViewModel.Length - colsOnScreen);
        startCol = (int)Math.Floor(startColDbl);
        xOffset = ((double)startCol - startColDbl) * colWidth;
    }

    private void GetRowInfo(out int startRow, out double yOffset,
                            out double height) {
        var rowHeight = DefaultTrackHeight;
        var rowsOnScreen = Math.Min(
            Bounds.Height / rowHeight,
            ViewModel.Tracks.Count
        );
        var startRowDbl = ViewModel.VerticalOffset
            * (ViewModel.Tracks.Count - rowsOnScreen);
        startRow = (int)Math.Floor(startRowDbl);
        yOffset = ((double)startRow - startRowDbl) * rowHeight;
        height = Math.Min(
            Bounds.Height,
            rowsOnScreen * DefaultTrackHeight
        );
    }

    [MemberNotNull(nameof(_backgroundBrush), nameof(_highlightBrush),
                   nameof(_highlightPen))]
    private void RefreshResources() {
        _backgroundBrush = GetResource<IBrush>("SystemControlHighlightListAccentLowBrush");
        _highlightBrush = GetResource<IBrush>("SystemControlHighlightListAccentHighBrush");
        _highlightPen = new Pen(_highlightBrush);
    }

    public Playlist() {
        RefreshResources();
    }

    private void OnThemeVariantChanged(object? sender, EventArgs e) {
        RefreshResources();
        this.InvalidateVisual();
    }

    private void OnPropertyChanged(object? sender, PropertyChangedEventArgs e) {
        if (e.PropertyName == nameof(ViewModel.HorizontalScale)
            || e.PropertyName == nameof(ViewModel.HorizontalOffset)
            || e.PropertyName == nameof(ViewModel.VerticalScale)
            || e.PropertyName == nameof(ViewModel.VerticalOffset)) {
            InvalidateVisual();
        }
    }

    private void OnCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e) {
        InvalidateVisual();
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e) {
        Application.Current!.ActualThemeVariantChanged += OnThemeVariantChanged;
        ViewModel.PropertyChanged += OnPropertyChanged;
        ViewModel.Tracks.CollectionChanged += OnCollectionChanged;
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e) {
        Application.Current!.ActualThemeVariantChanged -= OnThemeVariantChanged;
        ViewModel.PropertyChanged -= OnPropertyChanged;
        ViewModel.Tracks.CollectionChanged -= OnCollectionChanged;
    }

    protected override void OnPointerWheelChanged(PointerWheelEventArgs e) {
        if (e.Delta.Y != 0) {
            if (e.KeyModifiers.HasFlag(KeyModifiers.Shift)) {
                HScroll?.ScrollBy(-e.Delta.Y);
            } else if (e.KeyModifiers.HasFlag(KeyModifiers.Control)) {
                HScroll?.ZoomAt(e.GetPosition(this).X, -e.Delta.Y);
            } else if (e.KeyModifiers.HasFlag(KeyModifiers.Alt)) {
                ScrollSizer?.OffsetSize(-e.Delta.Y);
            } else {
                VScroll?.ScrollBy(-e.Delta.Y);
            }
        }
        if (e.Delta.X != 0) {
            HScroll?.ScrollBy(-e.Delta.X);
        }
    }

    public override void Render(DrawingContext context) {
        var rc = new Rect(0, 0, Bounds.Width, Bounds.Height);

        context.DrawRectangle(_backgroundBrush, _highlightPen, rc);

        GetColInfo(out var colWidth, out var startCol, out var xOffset);
        GetRowInfo(out var startRow, out var yOffset, out var height);
        for (int i = startCol; i < ViewModel.Length; ++i) {
            var x = (i + 1 - startCol) * colWidth + xOffset;
            if (x > Bounds.Width) {
                break;
            }
            context.DrawLine(_highlightPen, new(x, 0), new(x, height));
        }

        for (int i = startRow; i < ViewModel.Tracks.Count; ++i) {
            var y = (i + 1 - startRow) * DefaultTrackHeight + yOffset;
            if (y > Bounds.Height) {
                break;
            }
            context.DrawLine(_highlightPen, new(0, y), new(Bounds.Width, y));
        }
    }
}
