using System.ComponentModel;
using Avalonia.Input;
using Avalonia.Media;
using Sonora.ViewModels;

namespace Sonora.Controls;

public partial class PianoRoll : EditableGrid {
    private PianoRollViewModel ViewModel => (PianoRollViewModel)DataContext!;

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

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e) {
        Application.Current!.ActualThemeVariantChanged += OnThemeVariantChanged;
        ViewModel.PropertyChanged += OnPropertyChanged;
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e) {
        Application.Current!.ActualThemeVariantChanged -= OnThemeVariantChanged;
        ViewModel.PropertyChanged -= OnPropertyChanged;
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
        GetColInfo(out var colWidth, out var startCol, out var xOffset);
        GetRowInfo(out var startRow, out var yOffset, out var height);

        var maxColumn = ViewModel.Length / (int)PianoRollViewModel.PPQ;
        var boldColumn = 4;
        if (colWidth > 64) {
            colWidth /= 4;
            startCol *= 4;
            maxColumn *= 4;
            boldColumn *= 4;
        } else if (colWidth > 32) {
            colWidth /= 2;
            startCol *= 2;
            maxColumn *= 2;
            boldColumn *= 2;
        }
        DrawBackgroundAndColumnsEx(
            context, colWidth, startCol, xOffset, height, maxColumn, boldColumn
        );

        for (int i = startRow; i < Piano.Tracks; ++i) {
            var y = (i + 1 - startRow) * Piano.DefaultTrackHeight + yOffset;
            if (y > Bounds.Height) {
                break;
            }
            context.DrawLine(_highlightPen, new(0, y), new(Bounds.Width, y));
        }
    }
}
