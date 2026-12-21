using System.Diagnostics.CodeAnalysis;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Sonora.ViewModels;

namespace Sonora.Controls;

public abstract partial class EditableGrid : Control {
    protected enum PointerState {
        None,
        Selecting,
        Moving,
        Resizing,
        Deleting,
    }
    protected PointerState _pointerState;

    protected readonly Color _selectionColor = Color.FromRgb(0xb0, 0x10, 0x10);

    protected IBrush _backgroundBrush;
    protected IBrush _highlightBrush;
    protected IPen _highlightPen;
    protected IPen _highlightPen2;
    protected IBrush _selectedBackgroundBrush;
    protected IBrush _selectedHeaderBrush;
    protected IPen _selectedBorderPen;
    protected Cursor _movingCursor;
    protected Cursor _resizeCursor;

    [GeneratedDirectProperty]
    public partial ScrollBar? HScroll { get; set; }

    [GeneratedDirectProperty]
    public partial ScrollBar? VScroll { get; set; }

    [GeneratedDirectProperty]
    public partial ScrollSizer? ScrollSizer { get; set; }

    private EditableGridViewModelBase ViewModel =>
        (EditableGridViewModelBase)DataContext!;

    protected uint GetQuantize(double colWidth) {
        if (ViewModel.Quantize == PlaylistViewModel.QuantizeToGrid) {
            return EditableGridViewModelBase.PPQ * (uint)DrawColumnsEvery(colWidth);
        }
        return ViewModel.Quantize;
    }

    // One column is one quarter note (default 96 ticks).
    protected void GetColInfo(out double colWidth, out int startCol,
                              out double xOffset) {
        colWidth = Bounds.Width * EditableGridViewModelBase.PPQ
            / (ViewModel.HorizontalScale * ViewModel.Length);
        var colsOnScreen = Bounds.Width / colWidth;
        var startColDbl = ViewModel.HorizontalOffset
            * (ViewModel.Length / EditableGridViewModelBase.PPQ - colsOnScreen);
        startCol = (int)Math.Floor(startColDbl);
        xOffset = ((double)startCol - startColDbl) * colWidth;
    }

    protected int DrawColumnsEvery(double colWidth) {
        if (colWidth < 0.375) {
            return 64;
        }
        if (colWidth < 0.75) {
            return 32;
        }
        if (colWidth < 1.5) {
            return 16;
        }
        if (colWidth < 3) {
            return 8;
        }
        if (colWidth < 5) {
            return 4;
        }
        if (colWidth < 10) {
            return 2;
        }
        return 1;
    }

    [MemberNotNull(nameof(_backgroundBrush), nameof(_highlightBrush),
                   nameof(_highlightPen), nameof(_highlightPen2))]
    protected void RefreshResources() {
        _backgroundBrush = GetResource<IBrush>("SystemControlHighlightListAccentLowBrush");
        _highlightBrush = GetResource<IBrush>("SystemControlHighlightListAccentHighBrush");
        _highlightPen = new Pen(_highlightBrush);
        _highlightPen2 = new Pen(_highlightBrush, 2.5);
    }

    public EditableGrid() {
        RefreshResources();
        _movingCursor = new Cursor(StandardCursorType.SizeAll);
        _resizeCursor = new Cursor(StandardCursorType.SizeWestEast);
        _selectedBackgroundBrush =
            new SolidColorBrush(Color.FromArgb(
                0x80, _selectionColor.R, _selectionColor.G, _selectionColor.B
            ));
        _selectedHeaderBrush =
            new SolidColorBrush(_selectionColor);
        var selHsl = _selectionColor.ToHsl();
        _selectedBorderPen =
            new Pen(new SolidColorBrush(
                HslColor.FromHsl(selHsl.H, selHsl.S, selHsl.L * 0.5).ToRgb()
            ));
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

    protected void DrawBackgroundAndColumnsEx(
        DrawingContext context, double colWidth, int startCol, double xOffset,
        double height, int maxColumn, int boldColumn
    ) {
        var rc = new Rect(0, 0, Bounds.Width, Bounds.Height);

        context.DrawRectangle(_backgroundBrush, _highlightPen, rc);

        for (int i = startCol; i < maxColumn; ++i) {
            var x = (i + 1 - startCol) * colWidth + xOffset;
            if (x < 0) {
                continue;
            }
            if (x > Bounds.Width) {
                break;
            }
            var drawEvery = DrawColumnsEvery(colWidth);
            if ((i + 1) % drawEvery != 0) {
                continue;
            }
            var pen = _highlightPen;
            if ((i + 1) % boldColumn == 0 && drawEvery < boldColumn) {
                pen = _highlightPen2;
            }
            context.DrawLine(pen, new(x, 0), new(x, height));
        }
    }

    protected void DrawBackgroundAndColumns(
        DrawingContext context, double colWidth, int startCol, double xOffset,
        double height
    ) {
        DrawBackgroundAndColumnsEx(
            context, colWidth, startCol, xOffset, height,
            ViewModel.Length / (int)EditableGridViewModelBase.PPQ, 4
        );
    }
}
