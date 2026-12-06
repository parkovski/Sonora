using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Input;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Collections.Specialized;
using System.Globalization;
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

    public FormattedText Header { get; private set; }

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
            IBrush headerBrush;
            if (hsv.V < 0.5) {
                _borderColor = HsvColor.FromHsv(hsv.H, hsv.S, hsv.V + 0.25).ToRgb();
            } else {
                _borderColor = HsvColor.FromHsv(hsv.H, hsv.S, hsv.V * 0.5).ToRgb();
            }
            var luminance = _color.RelativeLuminance();
            Log.Debug("Luminance = {0}", luminance);
            if (luminance < 0.5) {
                headerBrush = Brushes.White;
            } else {
                headerBrush = Brushes.Black;
            }

            _headerBrush = new SolidColorBrush(_color);
            _backgroundBrush = new SolidColorBrush(_transparentColor);
            _borderPen = new Pen(new SolidColorBrush(_borderColor));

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
    public Color BorderColor => _borderColor;
    public Color TransparentColor => _transparentColor;

    public IBrush HeaderBrush => _headerBrush;
    public IBrush BackgroundBrush => _backgroundBrush;
    public IPen BorderPen => _borderPen;

    public PatternRef(uint track, uint offset, uint length, string title) {
        _envelope = new(MinX: offset, MinY: track, MaxX: offset + length,
                        MaxY: track + 1);
        Title = title;
        Color = Color.FromRgb(0xc8, 0xc8, 0);
    }
}

public partial class Playlist : Control {
    public const double DefaultTrackHeight = 48;

    private RBush<PatternRef> _patterns;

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
        _patterns = new();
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

    public void DrawPattern(DrawingContext context, PatternRef pattern) {
        GetColInfo(out var colWidth, out var startCol, out var xOffset);
        GetRowInfo(out var startRow, out var yOffset, out var height);

        var x = (0 - startCol) * colWidth + xOffset;
        var y = (0 - startRow) * DefaultTrackHeight + yOffset;
        var length = pattern.Length / 96.0 / 4.0 * colWidth;
        var rc = new RoundedRect(new(x, y, length, DefaultTrackHeight), 5);
        context.DrawRectangle(new SolidColorBrush(pattern.TransparentColor),
                              null, rc);
        var rcHeader = new RoundedRect(new(x, y, length, 16), 5, 5, 0, 0);
        context.DrawRectangle(new SolidColorBrush(pattern.Color), null, rcHeader);
        context.DrawRectangle(
            null,
            new Pen(new SolidColorBrush(pattern.BorderColor)),
            rc
        );
        context.DrawText(pattern.Header, new(x + 3, y + 1));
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
            DrawPattern(context, new(0, 0, 96 * 4 * 4, "Pattern"));
        }
    }
}
