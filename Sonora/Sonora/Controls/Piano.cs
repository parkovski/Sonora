using System.ComponentModel;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Input;
using Sonora.ViewModels;

namespace Sonora.Controls;

public partial class Piano : Control {
    public const double DefaultTrackHeight = 16;
    public const int Tracks = 88;
    private const double DefaultBlackKeyHeight = DefaultTrackHeight;
    private const double DefaultWhiteKeyHeight = 24;
    private const double BlackKeyWidthDifference = 24;

    private IPen _grayPen;

    [GeneratedDirectProperty]
    public partial ScrollBar? HScroll { get; set; }

    [GeneratedDirectProperty]
    public partial ScrollBar? VScroll { get; set; }

    [GeneratedDirectProperty]
    public partial ScrollSizer? ScrollSizer { get; set; }

    private PianoRollViewModel ViewModel => (PianoRollViewModel)DataContext!;

    private void GetRowInfo(out int startRow, out double yOffset,
                            out double height) {
        var rowHeight = DefaultTrackHeight;
        var rowsOnScreen = Math.Min(Bounds.Height / rowHeight, Tracks);
        var startRowDbl = ViewModel.VerticalOffset * (Tracks - rowsOnScreen);
        startRow = (int)Math.Floor(startRowDbl);
        yOffset = ((double)startRow - startRowDbl) * rowHeight;
        height = Math.Min(Bounds.Height, rowsOnScreen * DefaultTrackHeight);
    }

    public Piano() {
        _grayPen = new Pen(Brushes.Gray);
    }

    private void OnThemeVariantChanged(object? sender, EventArgs e) {
        this.InvalidateVisual();
    }

    private void OnPropertyChanged(object? sender, PropertyChangedEventArgs e) {
        if (e.PropertyName == nameof(ViewModel.VerticalScale)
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

    private Rect GetBoundedRect(double x, double y, double width, double height) {
        if (y + height > Bounds.Height) {
            height = Bounds.Height - y;
        }
        return new Rect(x, y, width, height);
    }

    public override void Render(DrawingContext context) {
        var trackHeight = DefaultTrackHeight;

        GetRowInfo(out var startRow, out var yOffset, out var height);
        var mod = startRow % 12;
        startRow -= mod;
        yOffset -= trackHeight * mod;

        for (int i = startRow; i < Tracks; i += 12) {
            var y = (i - startRow) * trackHeight + yOffset;
            double yofs = 0;
            for (var j = 0; j < 7; ++j) {
                if (y + yofs >= Bounds.Height) {
                    break;
                }

                double keyHeight;
                if (j == 0 || j == 3 || j == 4 || j == 6) {
                    keyHeight = 1.5 * trackHeight;
                } else {
                    keyHeight = 2.0 * trackHeight;
                }
                var rc = GetBoundedRect(0, y + yofs, Bounds.Width, keyHeight);
                yofs += keyHeight;
                // Test for trackHeight * 1.5 because the white keys are
                // actually taller than a single track.
                if (y + yofs < 0) {
                    continue;
                }
                context.DrawRectangle(Brushes.White, _grayPen, rc);
            }
            for (var j = 0; j < 3; ++j) {
                yofs = (j * 2 + 1) * trackHeight;
                if (y + yofs + trackHeight < 0) {
                    continue;
                }
                if (y + yofs >= Bounds.Height) {
                    break;
                }
                var rc = GetBoundedRect(
                    0,
                    y + yofs,
                    Bounds.Width - BlackKeyWidthDifference,
                    trackHeight
                );
                context.DrawRectangle(Brushes.Black, null, rc);
            }
            for (var j = 0; j < 2; ++j) {
                yofs = (j * 2 + 8) * trackHeight;
                if (y + yofs + trackHeight < 0) {
                    continue;
                }
                if (y + yofs >= Bounds.Height) {
                    break;
                }
                var rc = GetBoundedRect(
                    0,
                    y + yofs,
                    Bounds.Width - BlackKeyWidthDifference,
                    trackHeight
                );
                context.DrawRectangle(Brushes.Black, null, rc);
            }
        }
    }
}
