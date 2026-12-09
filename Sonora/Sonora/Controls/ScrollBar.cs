using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Data;
using Avalonia.Input;
using System.Diagnostics.CodeAnalysis;

namespace Sonora.Controls;

public class ScrollEventArgs : EventArgs {
    public double PercentOffset { get; set; }
}

public class ResizeEventArgs : ScrollEventArgs {
    public double PercentSize { get; set; }
}

public class ScrollBar : Control {
    private const double MagicHandleSize = 8.0;
    private const double MinScrollerSize = 12.0;

    private double ScrollBodySize {
        get {
            double size;
            if (Orientation == Orientation.Vertical) {
                size = Bounds.Height - 2 * CrossSize;
            } else {
                size = Bounds.Width - 2 * CrossSize;
            }
            if (size <= 0) {
                size = 0.0001;
            }
            return size;
        }
    }

    private enum PointerTarget {
        None,
        UpLeftArrow,
        DownRightArrow,
        ScrollHandle,
        ScrollHandleUpLeft,
        ScrollHandleDownRight,
        ScrollBodyUpLeft,
        ScrollBodyDownRight,
    }

    private PointerTarget _pointerTarget = PointerTarget.None;
    private bool _pointerPressed = false;
    private double _pointerOffset;
    private double _percent = 0.0;
    private double _scrollerSize = MinScrollerSize;
    private Cursor _westEastCursor;
    private Cursor _northSouthCursor;

    private IBrush _bgBrush;
    private IBrush _thumbBrush;
    private IBrush _thumbPointerOverBrush;
    private IBrush _thumbPressedBrush;
    private IBrush _arrowForegroundBrush;
    private IBrush _arrowForegroundPointerOverBrush;
    private IBrush _arrowForegroundPressedBrush;
    private IBrush _arrowBackgroundBrush;
    private IBrush _arrowBackgroundPointerOverBrush;
    private IBrush _arrowBackgroundPressedBrush;
    private IPen _arrowForegroundPen;
    private IPen _arrowForegroundPointerOverPen;
    private IPen _arrowForegroundPressedPen;
    private StreamGeometry _chevronUpIcon;
    private StreamGeometry _chevronDownIcon;
    private StreamGeometry _chevronLeftIcon;
    private StreamGeometry _chevronRightIcon;

    public double PercentOffset => _percent;

    public double PercentSize => _scrollerSize / ScrollBodySize;

    public static readonly DirectProperty<ScrollBar, Orientation> OrientationProperty =
        AvaloniaProperty.RegisterDirect<ScrollBar, Orientation>(
            nameof(Orientation),
            o => o.Orientation,
            (o, v) => o.Orientation = v,
            defaultBindingMode: BindingMode.OneWay
        );

    Orientation _orientation = Orientation.Vertical;
    public Orientation Orientation {
        get => _orientation;
        set => SetAndRaise(OrientationProperty, ref _orientation, value);
    }

    public static readonly DirectProperty<ScrollBar, bool> MagicProperty =
        AvaloniaProperty.RegisterDirect<ScrollBar, bool>(
            nameof(Magic),
            o => o.Magic,
            (o, v) => o.Magic = v,
            defaultBindingMode: BindingMode.OneWay
        );

    bool _magic = false;

    // A magic scrollbar allows you to use the slider to resize the content
    // pane like the top toolbar of FL Studio's playlist or piano roll.
    public bool Magic {
        get => _magic;
        set => SetAndRaise(MagicProperty, ref _magic, value);
    }

    public event EventHandler<ScrollEventArgs>? Scrolled;

    public event EventHandler<ResizeEventArgs>? ScrollResized;

    public void SetContentSize(double visible, double total) {
        _scrollerSize = visible / total * ScrollBodySize;
        if (_scrollerSize < MinScrollerSize) {
            _scrollerSize = MinScrollerSize;
        } else if (_scrollerSize > ScrollBodySize) {
            _scrollerSize = ScrollBodySize;
        }
        InvalidateVisual();
    }

    public void ScrollTo(double percent) {
        if (percent < 0) {
            percent = 0;
        }
        if (percent > 1) {
            percent = 1;
        }
        if (percent != _percent) {
            _percent = percent;
            EmitScroll();
            InvalidateVisual();
        }
    }

    // <summary>
    // <paramref name="delta"/> is positive for a right/down scroll, which is
    // the opposite of the delta that Avalonia sends.
    // </summary>
    // <param name="delta">
    //  A single 'unit' of scroll, the size of which is determined by the thumb
    //  size vs the length of the whole scrollbar.
    // </param>
    public void ScrollBy(double delta) {
        delta *= 0.25 * _scrollerSize / ScrollBodySize;
        ScrollTo(_percent + delta);
    }

    public void ZoomAt(double pt, double delta) {
        if (pt < CrossSize) {
            pt = CrossSize;
        }
        if (pt > ScrollBodySize + CrossSize) {
            pt = ScrollBodySize + CrossSize;
        }
        pt -= CrossSize;

        // pt should stay in the same place and the scroll bar should scale
        // around it. This means when we scale by changing _percent and
        // _scrollerSize, pct should stay the same.
        // This algorithm works when the cursor is within the thumb bounds,
        // but when it is outside this area it's questionable. Figure this out
        // later.
        var ss0 = _scrollerSize;
        var x0 = _percent * (ScrollBodySize - _scrollerSize);
        _scrollerSize += delta * 15;
        if (_scrollerSize < MinScrollerSize) {
            _scrollerSize = MinScrollerSize;
        } else if (_scrollerSize > ScrollBodySize) {
            _scrollerSize = ScrollBodySize;
        }
        // TODO: We should actually zoom in on pt, but as it is, this zooms in
        // on pt and out away from pt. It should always focus in on pt.
        if (pt < x0) {
            // Scale to the left.
            pt = x0;
        } else if (pt > x0 + _scrollerSize) {
            // Scale to the right.
            pt = x0 + _scrollerSize;
        }
        if (_scrollerSize == ScrollBodySize) {
            _percent = 0;
        } else {
            // Scale around pt.
            var x1 = (pt * (ss0 - _scrollerSize) + x0 * _scrollerSize) / ss0;
            _percent = x1 / (ScrollBodySize - _scrollerSize);
        }
        if (_percent < 0) {
            _percent = 0;
        } else if (_percent > 1) {
            _percent = 1;
        }
        EmitResize();
        InvalidateVisual();
    }

    private double CrossSize =>
        Orientation == Orientation.Vertical
        ? Bounds.Width
        : Bounds.Height;

    private void SetScrollPointer(double pointer) {
        double coord = pointer - _pointerOffset;
        double size = ScrollBodySize - _scrollerSize;
        double percent;
        if (size <= 0 || coord <= 0) {
            percent = 0;
        } else if (coord > size) {
            percent = 1;
        } else {
            percent = coord / size;
        }
        if (percent != _percent) {
            _percent = percent;
            EmitScroll();
            InvalidateVisual();
        }
    }

    private void SetScrollPointerAndResize(double pointer, double size) {
        double coord = pointer - _pointerOffset;
        double percent;

        if (size >= ScrollBodySize) {
            size = ScrollBodySize;
        } else if (size <= MinScrollerSize) {
            size = MinScrollerSize;
        }

        if (coord <= 0) {
            percent = 0;
        } else if (coord > ScrollBodySize - size) {
            percent = 1;
        } else {
            percent = coord / (ScrollBodySize - size);
        }

        if (size != _scrollerSize) {
            _scrollerSize = size;
            _percent = percent;
            EmitResize();
            InvalidateVisual();
        } else if (percent != _percent) {
            _percent = percent;
            EmitScroll();
            InvalidateVisual();
        }
    }

    private void EmitScroll() {
        this.Scrolled?.Invoke(this, new ScrollEventArgs { PercentOffset = _percent });
    }

    private void EmitResize() {
        this.ScrollResized?.Invoke(this, new ResizeEventArgs{
            PercentOffset = _percent,
            PercentSize = PercentSize,
        });
    }

    // This gets the offset into the scrollable part of the scrollbar - it does
    // not include the size of the top/left button.
    private double GetScrollOffset() {
        double size = ScrollBodySize - _scrollerSize;
        if (size <= 0) {
            return 0;
        }
        return _percent * size;
    }

    [MemberNotNull(nameof(_bgBrush), nameof(_thumbBrush),
                   nameof(_thumbPointerOverBrush), nameof(_thumbPressedBrush),
                   nameof(_arrowForegroundBrush),
                   nameof(_arrowForegroundPointerOverBrush),
                   nameof(_arrowForegroundPressedBrush),
                   nameof(_arrowBackgroundBrush),
                   nameof(_arrowBackgroundPointerOverBrush),
                   nameof(_arrowBackgroundPressedBrush),
                   nameof(_arrowForegroundPen),
                   nameof(_arrowForegroundPointerOverPen),
                   nameof(_arrowForegroundPressedPen)
    )]
    private void RefreshResources() {
        _bgBrush = GetResource<IBrush>("ScrollBarTrackFill");
        _thumbBrush = GetResource<IBrush>("ScrollBarThumbBackground");
        _thumbPointerOverBrush = GetResource<IBrush>("ScrollBarThumbFillPointerOver");
        _thumbPressedBrush = GetResource<IBrush>("ScrollBarThumbFillPressed");
        _arrowForegroundBrush = GetResource<IBrush>("ScrollBarButtonArrowForeground");
        _arrowForegroundPointerOverBrush = GetResource<IBrush>("ScrollBarButtonArrowForegroundPointerOver");
        _arrowForegroundPressedBrush = GetResource<IBrush>("ScrollBarButtonArrowForegroundPressed");
        _arrowBackgroundBrush = GetResource<IBrush>("ScrollBarButtonBackground");
        _arrowBackgroundPointerOverBrush = GetResource<IBrush>("ScrollBarButtonBackgroundPointerOver");
        _arrowBackgroundPressedBrush = GetResource<IBrush>("ScrollBarButtonBackgroundPressed");
        _arrowForegroundPen = new Pen(_arrowForegroundBrush);
        _arrowForegroundPointerOverPen = new Pen(_arrowForegroundPointerOverBrush);
        _arrowForegroundPressedPen = new Pen(_arrowForegroundPressedBrush);
    }

    public ScrollBar() {
        _westEastCursor = new Cursor(StandardCursorType.SizeWestEast);
        _northSouthCursor = new Cursor(StandardCursorType.SizeNorthSouth);
        _chevronUpIcon = GetResource<StreamGeometry>("chevronUpIcon");
        _chevronDownIcon = GetResource<StreamGeometry>("chevronDownIcon");
        _chevronLeftIcon = GetResource<StreamGeometry>("chevronLeftIcon");
        _chevronRightIcon = GetResource<StreamGeometry>("chevronRightIcon");
        RefreshResources();
    }

    private void OnThemeVariantChanged(object? sender, EventArgs e) {
        RefreshResources();
        this.InvalidateVisual();
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e) {
        Application.Current!.ActualThemeVariantChanged += OnThemeVariantChanged;
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e) {
        Application.Current!.ActualThemeVariantChanged -= OnThemeVariantChanged;
    }

    private void CalcPointerTarget(Point pt) {
        var crossSize = CrossSize;

        if (Orientation == Orientation.Vertical) {
            var rcTopArrow = new Rect(0, 0, crossSize, crossSize);
            var rcBottomArrow = new Rect(0, Bounds.Height - crossSize,
                                         crossSize, crossSize);
            var y = crossSize
                + _percent * (Bounds.Height - _scrollerSize - crossSize * 2);
            var rcScroller = new Rect(0, y, crossSize, _scrollerSize);
            var rcMagicUp = new Rect(
                0,
                y - MagicHandleSize / 2,
                crossSize,
                MagicHandleSize
            );
            var rcMagicDown = new Rect(
                0,
                y + _scrollerSize - MagicHandleSize / 2,
                crossSize,
                MagicHandleSize
            );

            if (rcTopArrow.Contains(pt)) {
                _pointerTarget = PointerTarget.UpLeftArrow;
            } else if (rcBottomArrow.Contains(pt)) {
                _pointerTarget = PointerTarget.DownRightArrow;
            } else if (_magic && rcMagicUp.Contains(pt)) {
                _pointerTarget = PointerTarget.ScrollHandleUpLeft;
            } else if (_magic && rcMagicDown.Contains(pt)) {
                _pointerTarget = PointerTarget.ScrollHandleDownRight;
            } else if (rcScroller.Contains(pt)) {
                _pointerTarget = PointerTarget.ScrollHandle;
            } else if (pt.Y < rcScroller.Y) {
                _pointerTarget = PointerTarget.ScrollBodyUpLeft;
            } else if (pt.Y > rcScroller.Y + _scrollerSize) {
                _pointerTarget = PointerTarget.ScrollBodyDownRight;
            }
        } else {
            var rcLeftArrow = new Rect(0, 0, crossSize, crossSize);
            var rcRightArrow = new Rect(Bounds.Width - crossSize, 0,
                                        crossSize, crossSize);
            var x = crossSize
                + _percent * (Bounds.Width - _scrollerSize - crossSize * 2);
            var rcScroller = new Rect(x, 0, _scrollerSize, crossSize);
            var rcMagicLeft = new Rect(
                x - MagicHandleSize / 2,
                0,
                MagicHandleSize,
                crossSize
            );
            var rcMagicRight = new Rect(
                x + _scrollerSize - MagicHandleSize / 2,
                0,
                MagicHandleSize,
                crossSize
            );

            if (rcLeftArrow.Contains(pt)) {
                _pointerTarget = PointerTarget.UpLeftArrow;
            } else if (rcRightArrow.Contains(pt)) {
                _pointerTarget = PointerTarget.DownRightArrow;
            } else if (_magic && rcMagicLeft.Contains(pt)) {
                _pointerTarget = PointerTarget.ScrollHandleUpLeft;
            } else if (_magic && rcMagicRight.Contains(pt)) {
                _pointerTarget = PointerTarget.ScrollHandleDownRight;
            } else if (rcScroller.Contains(pt)) {
                _pointerTarget = PointerTarget.ScrollHandle;
            } else if (pt.X < rcScroller.X) {
                _pointerTarget = PointerTarget.ScrollBodyUpLeft;
            } else if (pt.X > rcScroller.X + _scrollerSize) {
                _pointerTarget = PointerTarget.ScrollBodyDownRight;
            }
        }
    }

    protected override void OnPointerMoved(PointerEventArgs e) {
        var pt = e.GetPosition(relativeTo: this);
        var oldTarget = _pointerTarget;
        var crossSize = CrossSize;

        if (_pointerPressed) {
            if (_pointerTarget == PointerTarget.ScrollHandle) {
                if (Orientation == Orientation.Vertical) {
                    SetScrollPointer(pt.Y);
                } else {
                    SetScrollPointer(pt.X);
                }
                return;
            } else if (_pointerTarget == PointerTarget.ScrollHandleUpLeft) {
                if (Orientation == Orientation.Vertical) {
                    var delta = GetScrollOffset() - pt.Y + _pointerOffset;
                    SetScrollPointerAndResize(pt.Y, _scrollerSize + delta);
                } else {
                    var delta = GetScrollOffset() - pt.X + _pointerOffset;
                    SetScrollPointerAndResize(pt.X, _scrollerSize + delta);
                }
                return;
            } else if (_pointerTarget == PointerTarget.ScrollHandleDownRight) {
                var offset = GetScrollOffset();
                if (Orientation == Orientation.Vertical) {
                    var height = ScrollBodySize;
                    var delta = pt.Y - GetScrollOffset() - _scrollerSize - crossSize;
                    _pointerOffset += delta;
                    _scrollerSize += delta;
                    if (_scrollerSize >= height) {
                        _scrollerSize = height;
                    } else if (_scrollerSize <= MinScrollerSize) {
                        _scrollerSize = MinScrollerSize;
                    }
                    if (height <= _scrollerSize) {
                        _percent = 0;
                    } else {
                        _percent = offset / (height - _scrollerSize);
                    }
                    if (_percent > 1) {
                        _percent = 1;
                    }
                } else {
                    var width = ScrollBodySize;
                    var delta = pt.X - GetScrollOffset() - _scrollerSize - crossSize;
                    _pointerOffset += delta;
                    _scrollerSize += delta;
                    if (_scrollerSize >= width) {
                        _scrollerSize = width;
                    } else if (_scrollerSize <= MinScrollerSize) {
                        _scrollerSize = MinScrollerSize;
                    }
                    if (width <= _scrollerSize) {
                        _percent = 0;
                    } else {
                        _percent = offset / (width - _scrollerSize);
                    }
                    if (_percent > 1) {
                        _percent = 1;
                    }
                }
                EmitResize();
                InvalidateVisual();
                return;
            }
        }

        CalcPointerTarget(pt);

        if (oldTarget != _pointerTarget) {
            InvalidateVisual();
            if (_pointerTarget == PointerTarget.ScrollHandleUpLeft
                || _pointerTarget == PointerTarget.ScrollHandleDownRight) {
                if (Orientation == Orientation.Vertical) {
                    this.Cursor = _northSouthCursor;
                } else {
                    this.Cursor = _westEastCursor;
                }
            } else {
                this.Cursor = Cursor.Default;
            }
        }
    }

    protected override void OnPointerExited(PointerEventArgs e) {
        if (_pointerPressed) {
            return;
        }
        if (_pointerTarget != PointerTarget.None) {
            _pointerTarget = PointerTarget.None;
            InvalidateVisual();
        }
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e) {
        if (!e.Properties.IsLeftButtonPressed) {
            return;
        }

        _pointerPressed = true;
        var pt = e.GetPosition(relativeTo: this);
        CalcPointerTarget(pt);
        switch (_pointerTarget) {
        case PointerTarget.ScrollHandle:
        case PointerTarget.ScrollHandleUpLeft:
        case PointerTarget.ScrollHandleDownRight:
            if (Orientation == Orientation.Vertical) {
                _pointerOffset = pt.Y - GetScrollOffset();
            } else {
                _pointerOffset = pt.X - GetScrollOffset();
            }
            break;
        }
        InvalidateVisual();
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e) {
        _pointerPressed = false;
        InvalidateVisual();
    }

    protected override void OnPointerWheelChanged(PointerWheelEventArgs e) {
        if (e.Delta.Y != 0) {
            ScrollBy(-e.Delta.Y);
        } else if (e.Delta.X != 0 && Orientation == Orientation.Horizontal) {
            ScrollBy(-e.Delta.X);
        }
    }

    public override void Render(DrawingContext context) {
        var area = new Rect(0, 0, Bounds.Width, Bounds.Height);
        context.DrawRectangle(_bgBrush, null, area);

        var crossSize = CrossSize;
        if (Orientation == Orientation.Vertical) {
            var rcTop = new Rect(0, 0, crossSize, crossSize);
            var rcBottom = new Rect(0, Bounds.Height - crossSize, crossSize,
                                    crossSize);

            if (_pointerTarget == PointerTarget.UpLeftArrow) {
                if (_pointerPressed) {
                    context.DrawRectangle(
                        _arrowBackgroundPressedBrush,
                        null,
                        rcTop
                    );
                } else {
                    context.DrawRectangle(
                        _arrowBackgroundPointerOverBrush,
                        null,
                        rcTop
                    );
                }
            } else {
                context.DrawRectangle(_arrowBackgroundBrush, null, rcTop);
            }

            if (_pointerTarget == PointerTarget.DownRightArrow) {
                if (_pointerPressed) {
                    context.DrawRectangle(
                        _arrowBackgroundPressedBrush,
                        null,
                        rcBottom
                    );
                } else {
                    context.DrawRectangle(
                        _arrowBackgroundPointerOverBrush,
                        null,
                        rcBottom
                    );
                }
            } else {
                context.DrawRectangle(_arrowBackgroundBrush, null, rcBottom);
            }

            var y = crossSize + _percent * (ScrollBodySize - _scrollerSize);
            var rcScroller = new Rect(0, y, crossSize, _scrollerSize);
            switch (_pointerTarget) {
            case PointerTarget.ScrollHandle:
            case PointerTarget.ScrollHandleUpLeft:
            case PointerTarget.ScrollHandleDownRight:
                if (_pointerPressed) {
                    context.DrawRectangle(_thumbPressedBrush, null, rcScroller);
                } else {
                    context.DrawRectangle(_thumbPointerOverBrush, null, rcScroller);
                }
                break;

            default:
                context.DrawRectangle(_thumbBrush, null, rcScroller);
                break;
            }

            var origSize = 24;
            var padding = 3.0 * Bounds.Width / origSize;
            var newSize = Bounds.Width - padding * 2;
            var scaleFactor = newSize / origSize;
            var translate = new TranslateTransform(
                (Bounds.Width - newSize) / 2,
                padding
            );
            var scale = new ScaleTransform(scaleFactor, scaleFactor);
            using (var state = context.PushTransform(translate.Value))
            using (var state2 = context.PushTransform(scale.Value)) {
                if (_pointerTarget == PointerTarget.UpLeftArrow) {
                    if (_pointerPressed) {
                        context.DrawGeometry(
                            null,
                            _arrowForegroundPressedPen,
                            _chevronUpIcon
                        );
                    } else {
                        context.DrawGeometry(
                            null,
                            _arrowForegroundPointerOverPen,
                            _chevronUpIcon
                        );
                    }
                } else {
                    context.DrawGeometry(null, _arrowForegroundPen, _chevronUpIcon);
                }
            }
            translate.Y = Bounds.Height - padding - newSize;
            using (var state = context.PushTransform(translate.Value))
            using (var state2 = context.PushTransform(scale.Value)) {
                if (_pointerTarget == PointerTarget.DownRightArrow) {
                    if (_pointerPressed) {
                        context.DrawGeometry(
                            null,
                            _arrowForegroundPressedPen,
                            _chevronDownIcon
                        );
                    } else {
                        context.DrawGeometry(
                            null,
                            _arrowForegroundPointerOverPen,
                            _chevronDownIcon
                        );
                    }
                } else {
                    context.DrawGeometry(null, _arrowForegroundPen, _chevronDownIcon);
                }
            }
        } else {
            var rcLeft = new Rect(0, 0, crossSize, crossSize);
            var rcRight = new Rect(Bounds.Width - crossSize, 0, crossSize,
                                   crossSize);

            if (_pointerTarget == PointerTarget.UpLeftArrow) {
                if (_pointerPressed) {
                    context.DrawRectangle(
                        _arrowBackgroundPressedBrush,
                        null,
                        rcLeft
                    );
                } else {
                    context.DrawRectangle(
                        _arrowBackgroundPointerOverBrush,
                        null,
                        rcLeft
                    );
                }
            } else {
                context.DrawRectangle(_arrowBackgroundBrush, null, rcLeft);
            }

            if (_pointerTarget == PointerTarget.DownRightArrow) {
                if (_pointerPressed) {
                    context.DrawRectangle(
                        _arrowBackgroundPressedBrush,
                        null,
                        rcRight
                    );
                } else {
                    context.DrawRectangle(
                        _arrowBackgroundPointerOverBrush,
                        null,
                        rcRight
                    );
                }
            } else {
                context.DrawRectangle(_arrowBackgroundBrush, null, rcRight);
            }

            var x = crossSize + _percent * (ScrollBodySize - _scrollerSize);
            var rcScroller = new Rect(x, 0, _scrollerSize, crossSize);
            switch (_pointerTarget) {
            case PointerTarget.ScrollHandle:
            case PointerTarget.ScrollHandleUpLeft:
            case PointerTarget.ScrollHandleDownRight:
                if (_pointerPressed) {
                    context.DrawRectangle(
                        _thumbPressedBrush,
                        null,
                        rcScroller
                    );
                } else {
                    context.DrawRectangle(
                        _thumbPointerOverBrush,
                        null,
                        rcScroller
                    );
                }
                break;

            default:
                context.DrawRectangle(_thumbBrush, null, rcScroller);
                break;
            }

            var origSize = 24;
            var padding = 3.0 * Bounds.Height / origSize;
            var newSize = Bounds.Height - padding * 2;
            var scaleFactor = newSize / origSize;
            var translate = new TranslateTransform(
                padding,
                (Bounds.Height - newSize) / 2
            );
            var scale = new ScaleTransform(scaleFactor, scaleFactor);
            using (var state = context.PushTransform(translate.Value))
            using (var state2 = context.PushTransform(scale.Value)) {
                if (_pointerTarget == PointerTarget.UpLeftArrow) {
                    if (_pointerPressed) {
                        context.DrawGeometry(
                            null,
                            _arrowForegroundPressedPen,
                            _chevronLeftIcon
                        );
                    } else {
                        context.DrawGeometry(
                            null,
                            _arrowForegroundPointerOverPen,
                            _chevronLeftIcon
                        );
                    }
                } else {
                    context.DrawGeometry(null, _arrowForegroundPen, _chevronLeftIcon);
                }
            }
            translate.X = Bounds.Width - padding - newSize;
            using (var state = context.PushTransform(translate.Value))
            using (var state2 = context.PushTransform(scale.Value)) {
                if (_pointerTarget == PointerTarget.DownRightArrow) {
                    if (_pointerPressed) {
                        context.DrawGeometry(
                            null,
                            _arrowForegroundPressedPen,
                            _chevronRightIcon
                        );
                    } else {
                        context.DrawGeometry(
                            null,
                            _arrowForegroundPointerOverPen,
                            _chevronRightIcon
                        );
                    }
                } else {
                    context.DrawGeometry(null, _arrowForegroundPen, _chevronRightIcon);
                }
            }
        }
    }
}
