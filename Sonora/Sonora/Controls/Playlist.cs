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
        _title = title;
        Color = Color.FromRgb(0, 0x40, 0xbf);
    }

    public PatternRef(PatternRef other, uint track, uint offset) {
        _envelope = new(MinX: offset, MinY: track, MaxX: offset + other.Length,
                        MaxY: track);
        Header = other.Header;
        _title = other.Title;
        _color = other._color;
        _transparentColor = other._transparentColor;
        _borderColor = other._borderColor;
        _headerBrush = other._headerBrush;
        _backgroundBrush = other._backgroundBrush;
        _borderPen = other._borderPen;
    }
}

public partial class Playlist : EditableGrid {
    public const double DefaultTrackHeight = 48;

    private RBush<PatternRef> _patterns;
    private IList<PatternRef>? _selectedPatterns;

    // x tick (smallest quantized value) offset.
    private uint _xTick = 0;
    // y track value.
    private uint _yTrack = 0;

    // Quantized delta x value.
    private int _qx = 0;

    // When dragging - pointer's start x coordinate.
    private double _ptStartX = 0;
    // When dragging - pointer's start y coordinate.
    private double _ptStartY = 0;

    private PlaylistViewModel ViewModel => (PlaylistViewModel)DataContext!;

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

    public Playlist() {
        _patterns = new();
        _patterns.Insert(new(0, 4 * PlaylistViewModel.PPQ,
                             PlaylistViewModel.PPQ * 4 * 4, "Pattern"));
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

    private Throttle<PointerEventArgs> _pointerMovedThrottle = new(100);
    protected override void OnPointerMoved(PointerEventArgs e) {
        if (!_pointerMovedThrottle.HasAction()) {
            _pointerMovedThrottle.SetAction(e => {
                var pt = e.GetPosition(this);
                GetColInfo(out var colWidth, out var startCol, out var xOffset);
                GetRowInfo(out var startRow, out var yOffset, out var height);
                var x = startCol * PlaylistViewModel.PPQ
                    + Math.Floor((pt.X - xOffset) * PlaylistViewModel.PPQ / colWidth);
                var y = startRow + Math.Floor((pt.Y - yOffset) / DefaultTrackHeight);
                _xTick = (uint)x;
                _yTrack = (uint)y;

                all: switch (_pointerState) {
                case PointerState.None:
                    {
                        var patterns = _patterns.Search(
                            new(MinX: x, MinY: y, MaxX: x, MaxY: y)
                        );
                        if (patterns.Count != 0) {
                            ref readonly var env = ref patterns[0].Envelope;
                            double pmin = (env.MinX / PlaylistViewModel.PPQ - startCol)
                                    * colWidth + xOffset,
                                pmax = (env.MaxX / PlaylistViewModel.PPQ - startCol)
                                    * colWidth + xOffset;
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
                    break;

                case PointerState.Moving:
                    {
                        if (_selectedPatterns is null) {
                            break;
                        }

                        var dx = pt.X - _ptStartX;
                        var dy = pt.Y - _ptStartY;
                        var quantize = GetQuantize(colWidth);
                        var qx = (int)(Math.Round(
                            dx * PlaylistViewModel.PPQ / (colWidth * quantize)
                        ) * quantize);
                        if (qx != _qx) {
                            foreach (var pat in _selectedPatterns) {
                                if (pat.Offset + qx < 0) {
                                    if (_qx != -(int)pat.Offset) {
                                        _qx = -(int)pat.Offset;
                                        InvalidateVisual();
                                    }
                                    break all;
                                }
                                _qx = qx;
                                if (pat.Offset + pat.Length >= ViewModel.Length) {
                                    ViewModel.Length =
                                        (int)(Math.Ceiling(
                                            (double)(pat.Offset + pat.Length)
                                                / (double)quantize
                                        ) * (double)quantize);
                                    // TODO: How to make this actually show up
                                    // in the playlist?
                                }
                            }
                            InvalidateVisual();
                        }
                    }
                    break;
                }
            });
        }
        _pointerMovedThrottle.Run(e);
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e) {
        var pt = e.GetPosition(this);
        _ptStartX = pt.X;
        _ptStartY = pt.Y;
        _qx = 0;
        var patterns = _patterns.Search(
            new(MinX: _xTick, MinY: _yTrack, MaxX: _xTick, MaxY: _yTrack)
        );
        if (patterns.Count == 0) {
            // What to do depends on the selected tool.
        } else {
            _pointerState = PointerState.Moving;
            _selectedPatterns = new[] { patterns[0] };
            patterns[0].Selected = true;
            InvalidateVisual();
        }
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e) {
        _pointerState = PointerState.None;
        if (_selectedPatterns is not null) {
            if (_qx == 0) {
                foreach (var pattern in _selectedPatterns) {
                    pattern.Selected = false;
                }
            } else {
                foreach (var pattern in _selectedPatterns) {
                    _patterns.Delete(pattern);
                    _patterns.Insert(
                        new(pattern, pattern.Track, (uint)(pattern.Offset + _qx))
                    );
                }
            }
            _selectedPatterns = null;
            InvalidateVisual();
        }
    }

    private void GetPatternRects(PatternRef pattern, out RoundedRect rc,
                                 out RoundedRect rcHeader, bool adjust = false) {
        GetColInfo(out var colWidth, out var startCol, out var xOffset);
        GetRowInfo(out var startRow, out var yOffset, out var height);

        var px0 = pattern.Envelope.MinX / PlaylistViewModel.PPQ;
        if (adjust) {
            px0 += (double)_qx / PlaylistViewModel.PPQ;
        }
        var x = (px0 - startCol) * colWidth + xOffset;
        var y = (pattern.Track - startRow) * DefaultTrackHeight + yOffset;
        var length = pattern.Length * colWidth / PlaylistViewModel.PPQ;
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
        GetPatternRects(pattern, out var rc, out var rcHeader, adjust: true);
        context.DrawRectangle(_selectedBackgroundBrush, null, rc);
        context.DrawRectangle(_selectedHeaderBrush, null, rcHeader);
        context.DrawRectangle(null, _selectedBorderPen, rc);
        context.DrawText(
            pattern.GetHeaderSelected(_selectionColor),
            new(rc.Rect.Left + 3, rc.Rect.Top + 1)
        );
    }

    public override void Render(DrawingContext context) {
        GetColInfo(out var colWidth, out var startCol, out var xOffset);
        GetRowInfo(out var startRow, out var yOffset, out var height);
        DrawBackgroundAndColumns(context, colWidth, startCol, xOffset, height);

        for (int i = startRow; i < ViewModel.Tracks.Count; ++i) {
            var y = (i + 1 - startRow) * DefaultTrackHeight + yOffset;
            if (y > Bounds.Height) {
                break;
            }
            context.DrawLine(_highlightPen, new(0, y), new(Bounds.Width, y));
        }

        if (ViewModel.Tracks.Count >= 1) {
            var x0 = startCol * PlaylistViewModel.PPQ;
            var x1 = x0 + Math.Ceiling(Bounds.Width / colWidth) * PlaylistViewModel.PPQ;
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
