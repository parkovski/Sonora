using System.ComponentModel;
using Avalonia.Controls;
using Avalonia.Media;
using Sonora.ViewModels;

namespace Sonora.Controls;

public class PianoRoll : Control {
    private PianoRollViewModel ViewModel => (PianoRollViewModel)DataContext!;

    private IBrush GetBackground() {
        return GetResource<IBrush>("SystemControlHighlightListAccentLowBrush");
    }

    private IBrush GetHighlightBrush() {
        return GetResource<IBrush>("SystemControlHighlightListAccentHighBrush");
    }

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
        var rowHeight = Piano.DefaultTrackHeight;
        var rowsOnScreen = Math.Min(
            Bounds.Height / rowHeight,
            Piano.Tracks
        );
        var startRowDbl = ViewModel.VerticalOffset
            * (Piano.Tracks - rowsOnScreen);
        startRow = (int)Math.Floor(startRowDbl);
        yOffset = ((double)startRow - startRowDbl) * rowHeight;
        height = Math.Min(
            Bounds.Height,
            rowsOnScreen * Piano.DefaultTrackHeight
        );
    }

    public PianoRoll() {
    }

    private void OnThemeVariantChanged(object? sender, EventArgs e) {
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

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e) {
        Application.Current!.ActualThemeVariantChanged += OnThemeVariantChanged;
        ViewModel.PropertyChanged += OnPropertyChanged;
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e) {
        Application.Current!.ActualThemeVariantChanged -= OnThemeVariantChanged;
        ViewModel.PropertyChanged -= OnPropertyChanged;
    }

    public override void Render(DrawingContext context) {
        var hl = new Pen(GetHighlightBrush());
        var rc = new Rect(0, 0, Bounds.Width, Bounds.Height);
        context.DrawRectangle(GetBackground(), hl, rc);

        GetColInfo(out var colWidth, out var startCol, out var xOffset);
        GetRowInfo(out var startRow, out var yOffset, out var height);
        for (int i = startCol; i < ViewModel.Length; ++i) {
            var x = (i + 1 - startCol) * colWidth + xOffset;
            if (x > Bounds.Width) {
                break;
            }
            context.DrawLine(hl, new(x, 0), new(x, height));
        }

        for (int i = startRow; i < Piano.Tracks; ++i) {
            var y = (i + 1 - startRow) * Piano.DefaultTrackHeight + yOffset;
            if (y > Bounds.Height) {
                break;
            }
            context.DrawLine(hl, new(0, y), new(Bounds.Width, y));
        }
    }
}
