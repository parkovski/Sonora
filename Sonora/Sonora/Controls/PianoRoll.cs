using System.ComponentModel;
using Avalonia.Input;
using Avalonia.Media;
using Sonora.ViewModels;
using Sonora.Models;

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

    public IBrush _channel1Brush;

    public PianoRoll() {
        _channel1Brush = new SolidColorBrush(Colors.LightGreen);
    }

    private void OnThemeVariantChanged(object? sender, EventArgs e) {
        RefreshResources();
        this.InvalidateVisual();
    }

    private void OnPropertyChanged(object? sender, PropertyChangedEventArgs e) {
        if (e.PropertyName == nameof(ViewModel.HorizontalScale)
            || e.PropertyName == nameof(ViewModel.HorizontalOffset)
            || e.PropertyName == nameof(ViewModel.VerticalScale)
            || e.PropertyName == nameof(ViewModel.VerticalOffset)
            || e.PropertyName == nameof(ViewModel.Pattern)) {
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
        var realStartCol = startCol;
        var realColWidth = colWidth;

        var columns = ViewModel.HorizontalScale * colWidth;
        var maxColumn = (int)(Math.Ceiling((Bounds.Width - xOffset) / colWidth))
            + startCol;
        var realMaxColumn = maxColumn;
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

        var pattern = ViewModel.Pattern;
        if (pattern == null) {
            Log.Debug("Pattern is null");
            return;
        }
        using (var selection = new PatternSelection(pattern)) {
            Log.Debug("Selecting {0} {1} {2} {3}",
                (uint)realStartCol * PianoRollViewModel.PPQ,
                (uint)realMaxColumn * PianoRollViewModel.PPQ + 1,
                (byte)startRow,
                (byte)(startRow + height / Piano.DefaultTrackHeight + 1)
            );
            selection.AddRect(
                (uint)realStartCol * PianoRollViewModel.PPQ,
                (uint)realMaxColumn * PianoRollViewModel.PPQ + 1,
                (byte)startRow,
                (byte)(startRow + height / Piano.DefaultTrackHeight + 1)
            );
            selection.ForEachNote(note => {
                var x = (note.Start / PianoRollViewModel.PPQ - realStartCol)
                    * realColWidth + xOffset;
                var y = (note.Note - startRow) * Piano.DefaultTrackHeight + yOffset;
                var w = note.Length * realColWidth / PianoRollViewModel.PPQ;
                var h = Piano.DefaultTrackHeight;
                Log.Debug("Draw note {0} {1} {2} {3}", x, y, w, h);
                if (x < 0) {
                    w += x;
                    x = 0;
                }
                if (x + w > Bounds.Width) {
                    w = Bounds.Width - x;
                }
                if (y < 0) {
                    h += y;
                    y = 0;
                }
                if (y + h > Bounds.Height) {
                    h = Bounds.Height - y;
                }
                var rr = new RoundedRect(new Rect(x, y, w, h), 5);
                context.DrawRectangle(_channel1Brush, null, rr);
            });
        }
    }
}
