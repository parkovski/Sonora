using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Input;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Collections.Specialized;
using System.Globalization;
using System.Collections.Generic;
using RBush;
using Sonora.ViewModels;

namespace Sonora.Controls;

public class PatternRef : ISpatialData {
    //Pattern _pattern;
    private readonly Envelope _envelope;
    public ref readonly Envelope Envelope => ref _envelope;

    public uint Track => (uint)(_envelope.MinY);
    public uint Offset => (uint)(_envelope.MinX);
    public uint Length => (uint)(_envelope.MaxX - _envelope.MinX);

    // If this pattern is selected, it should be drawn differently. It also
    // could be moving if the playlist is in moving mode. If it is moving, it
    // should be drawn in a different location than its regular track/offset.
    public bool Selected { get; set; } = false;

    public FormattedText Header { get; private set; }

    private FormattedText? _headerSelected;
    public FormattedText GetHeaderSelected(Color headerColor) {
        if (_headerSelected is not null) {
            return _headerSelected;
        }

        var luminance = headerColor.RelativeLuminance();
        IBrush brush;
        if (luminance < 0.5) {
            brush = Brushes.White;
        } else {
            brush = Brushes.Black;
        }
        _headerSelected = new(
            Title,
            CultureInfo.CurrentCulture,
            FlowDirection.LeftToRight,
            Typeface.Default,
            10,
            brush
        );
        return _headerSelected;
    }

    private string _title;
    public string Title {
        get => _title;

        [MemberNotNull(nameof(_title), nameof(Header))]
        set {
            _title = value;

            var luminance = _color.RelativeLuminance();
            IBrush headerBrush;
            if (luminance < 0.5) {
                headerBrush = Brushes.White;
            } else {
                headerBrush = Brushes.Black;
            }
            Header = new(
                Title,
                CultureInfo.CurrentCulture,
                FlowDirection.LeftToRight,
                Typeface.Default,
                10,
                headerBrush
            );
        }
    }

    private Color _color;
    private Color _transparentColor;
    private Color _borderColor;

    private IBrush _headerBrush;
    private IBrush _backgroundBrush;
    private IPen _borderPen;

    public Color Color {
        get => _color;

        [MemberNotNull(nameof(_color), nameof(_transparentColor),
                       nameof(_borderColor), nameof(_headerBrush),
                       nameof(_backgroundBrush), nameof(_borderPen),
                       nameof(Header)
        )]
        set {
            _color = value;
            _transparentColor = Color.FromArgb(0x80, _color.R, _color.G, _color.B);
            var hsv = _color.ToHsv();
            if (hsv.V < 0.5) {
                _borderColor = HsvColor.FromHsv(hsv.H, hsv.S, hsv.V + 0.25).ToRgb();
            } else {
                _borderColor = HsvColor.FromHsv(hsv.H, hsv.S, hsv.V * 0.5).ToRgb();
            }

            _headerBrush = new SolidColorBrush(_color);
            _backgroundBrush = new SolidColorBrush(_transparentColor);
            _borderPen = new Pen(new SolidColorBrush(_borderColor));

            // Refresh the title color.
            Title = Title;
        }
    }
    public Color BorderColor => _borderColor;
    public Color TransparentColor => _transparentColor;

    public IBrush HeaderBrush => _headerBrush;
    public IBrush BackgroundBrush => _backgroundBrush;
    public IPen BorderPen => _borderPen;

    public PatternRef(uint track, uint offset, uint length, string title) {
        _envelope = new(MinX: offset, MinY: track, MaxX: offset + length,
                        MaxY: track);
        Title = title;
        Color = Color.FromRgb(0, 0x80, 0xff);
    }
}

public partial class Playlist : Control {
    public const double DefaultTrackHeight = 48;
    private const uint PPQ = 96;

    private RBush<PatternRef> _patterns;
    private IList<PatternRef>? _selectedPatterns;

    private readonly Color _selectionColor = Color.FromRgb(0xff, 0, 0);

    private IBrush _backgroundBrush;
    private IBrush _highlightBrush;
    private IPen _highlightPen;
    private IBrush _selectedBackgroundBrush;
    private IBrush _selectedHeaderBrush;
    private IPen _selectedBorderPen;
    private Cursor _movingCursor;
    private Cursor _resizeCursor;

    // Quantized x value.
    private uint _qx = 0;
    // Quantized y value.
    private uint _qy = 0;

    private bool _pointerPressed = false;
    // When dragging - pointer's start x coordinate.
    private double _ptStartX = 0;
    // When dragging - pointer's start y coordinate.
    private double _ptStartY = 0;

    [GeneratedDirectProperty]
    public partial ScrollBar? HScroll { get; set; }

    [GeneratedDirectProperty]
    public partial ScrollBar? VScroll { get; set; }

    [GeneratedDirectProperty]
    public partial ScrollSizer? ScrollSizer { get; set; }

    private PlaylistViewModel ViewModel => (PlaylistViewModel)DataContext!;

    // One column is one quarter note (default 96 ticks).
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
        _patterns = new();
        _patterns.Insert(new(0, 4 * PPQ, PPQ * 4 * 4, "Pattern"));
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

    protected override void OnPointerMoved(PointerEventArgs e) {
        var pt = e.GetPosition(this);
        GetColInfo(out var colWidth, out var startCol, out var xOffset);
        GetRowInfo(out var startRow, out var yOffset, out var height);
        var x = startCol + Math.Floor((pt.X - xOffset) * PPQ / colWidth);
        var y = startRow + Math.Floor((pt.Y - yOffset) / DefaultTrackHeight);
        _qx = (uint)x;
        _qy = (uint)y;
        var patterns = _patterns.Search(
            new(MinX: x, MinY: y, MaxX: x, MaxY: y)
        );
        if (patterns.Count != 0) {
            ref readonly var env = ref patterns[0].Envelope;
            double pmin = (env.MinX / PPQ - startCol) * colWidth + xOffset,
                pmax = (env.MaxX / PPQ - startCol) * colWidth + xOffset;
            if ((pt.X < pmin + 8 && pt.X > pmin)
                || (pt.X > pmax - 8 && pt.X < pmax)) {
                this.Cursor = _resizeCursor;
            } else {
                this.Cursor = _movingCursor;
            }
        } else {
            this.Cursor = Cursor.Default;
        }
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e) {
        var pt = e.GetPosition(this);
        _pointerPressed = true;
        _ptStartX = pt.X;
        _ptStartY = pt.Y;
        var patterns = _patterns.Search(
            new(MinX: _qx, MinY: _qy, MaxX: _qx, MaxY: _qy)
        );
        if (patterns.Count == 0) {
            // What to do depends on the selected tool.
        } else {
            _selectedPatterns = new[] { patterns[0] };
            patterns[0].Selected = true;
            InvalidateVisual();
        }
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e) {
        _pointerPressed = false;
        if (_selectedPatterns is not null) {
            foreach (var pattern in _selectedPatterns) {
                pattern.Selected = false;
            }
            _selectedPatterns = null;
            InvalidateVisual();
        }
    }

    private void GetPatternRects(PatternRef pattern, out RoundedRect rc,
                                 out RoundedRect rcHeader) {
        GetColInfo(out var colWidth, out var startCol, out var xOffset);
        GetRowInfo(out var startRow, out var yOffset, out var height);

        var px0 = pattern.Envelope.MinX / PPQ;
        var x = (px0 - startCol) * colWidth + xOffset;
        var y = (0 - startRow) * DefaultTrackHeight + yOffset;
        var length = pattern.Length * colWidth / PPQ;
        rc = new RoundedRect(new(x, y, length, DefaultTrackHeight), 5);
        rcHeader = new RoundedRect(new(x, y, length, 16), 5, 5, 0, 0);
    }

    private void DrawPattern(DrawingContext context, PatternRef pattern) {
        GetPatternRects(pattern, out var rc, out var rcHeader);
        context.DrawRectangle(pattern.BackgroundBrush, null, rc);
        context.DrawRectangle(pattern.HeaderBrush, null, rcHeader);
        context.DrawRectangle(null, pattern.BorderPen, rc);
        context.DrawText(pattern.Header, new(rc.Rect.Left + 3, rc.Rect.Top + 1));
    }

    private void DrawSelectedPattern(DrawingContext context, PatternRef pattern) {
        GetPatternRects(pattern, out var rc, out var rcHeader);
        context.DrawRectangle(_selectedBackgroundBrush, null, rc);
        context.DrawRectangle(_selectedHeaderBrush, null, rcHeader);
        context.DrawRectangle(null, _selectedBorderPen, rc);
        context.DrawText(
            pattern.GetHeaderSelected(_selectionColor),
            new(rc.Rect.Left + 3, rc.Rect.Top + 1)
        );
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

        if (ViewModel.Tracks.Count >= 1) {
            var x0 = startCol * PPQ;
            var x1 = x0 + Math.Ceiling(Bounds.Width / colWidth) * PPQ;
            var y0 = startRow;
            var y1 = y0 + Math.Ceiling(height / DefaultTrackHeight);
            var patterns = _patterns.Search(
                new(MinX: x0, MinY: y0, MaxX: x1, MaxY: y1)
            );
            foreach (var pat in patterns) {
                if (!pat.Selected) {
                    DrawPattern(context, pat);
                }
            }
            if (_selectedPatterns is not null) {
                foreach (var pat in _selectedPatterns) {
                    DrawSelectedPattern(context, pat);
                }
            }
        }
    }
}
