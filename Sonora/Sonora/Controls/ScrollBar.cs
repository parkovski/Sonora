using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Data;
using Avalonia.Input;

namespace Sonora.Controls;

public class ScrollBar : Control {
    private const double MagicHandleSize = 6.0;
    private const double MinScrollerSize = 24.0;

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

    public double ScrollPercent => _percent;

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

    private double CrossSize =>
        Orientation == Orientation.Vertical
        ? Bounds.Width
        : Bounds.Height;

    private void SetScrollPercent(double pointer) {
        if (Orientation == Orientation.Vertical) {
            double y = pointer - _pointerOffset;
            double height = Bounds.Height - CrossSize * 2 - _scrollerSize;
            if (height <= 0 || y <= 0) {
                _percent = 0;
            } else if (y > height) {
                _percent = 1;
            } else {
                _percent = y / height;
            }
        } else {
            double x = pointer - _pointerOffset;
            double width = Bounds.Width - CrossSize * 2 - _scrollerSize;
            if (width <= 0 || x <= 0) {
                _percent = 0;
            } else if (x > width) {
                _percent = 1;
            } else {
                _percent = x / width;
            }
        }
    }

    // This gets the offset into the scrollable part of the scrollbar - it does
    // not include the size of the top/left button.
    private double GetScrollOffset() {
        if (Orientation == Orientation.Vertical) {
            double height = Bounds.Height - CrossSize * 2 - _scrollerSize;
            if (height <= 0) {
                return 0;
            }
            return _percent * height;
        } else {
            double width = Bounds.Width - CrossSize * 2 - _scrollerSize;
            if (width <= 0) {
                return 0;
            }
            return _percent * width;
        }
    }

    static ScrollBar() {
    }

    public ScrollBar() {
        _westEastCursor = new Cursor(StandardCursorType.SizeWestEast);
        _northSouthCursor = new Cursor(StandardCursorType.SizeNorthSouth);
    }

    private void OnThemeVariantChanged(object? sender, EventArgs e) {
        this.InvalidateVisual();
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e) {
        Application.Current!.ActualThemeVariantChanged += OnThemeVariantChanged;
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e) {
        Application.Current!.ActualThemeVariantChanged -= OnThemeVariantChanged;
    }

    protected override void OnPointerMoved(PointerEventArgs e) {
        var pt = e.GetPosition(relativeTo: this);
        var oldTarget = _pointerTarget;
        var crossSize = CrossSize;

        if (_pointerPressed) {
            if (_pointerTarget == PointerTarget.ScrollHandle) {
                if (Orientation == Orientation.Vertical) {
                    SetScrollPercent(pt.Y);
                    InvalidateVisual();
                } else {
                    SetScrollPercent(pt.X);
                    InvalidateVisual();
                }
                return;
            } else if (_pointerTarget == PointerTarget.ScrollHandleUpLeft) {
                if (Orientation == Orientation.Vertical) {
                    var delta = GetScrollOffset() - pt.Y + _pointerOffset;
                    _scrollerSize += delta;
                    SetScrollPercent(pt.X);
                    if (_scrollerSize >= Bounds.Height - 2 * CrossSize) {
                        _scrollerSize = Bounds.Height - 2 * CrossSize;
                    } else if (_scrollerSize <= MinScrollerSize) {
                        _scrollerSize = MinScrollerSize;
                    }
                    SetScrollPercent(pt.Y);
                } else {
                    var delta = GetScrollOffset() - pt.X + _pointerOffset;
                    _scrollerSize += delta;
                    SetScrollPercent(pt.X);
                    if (_scrollerSize >= Bounds.Width - 2 * CrossSize) {
                        _scrollerSize = Bounds.Width - 2 * CrossSize;
                    } else if (_scrollerSize <= MinScrollerSize) {
                        _scrollerSize = MinScrollerSize;
                    }
                    SetScrollPercent(pt.X);
                }
                InvalidateVisual();
                return;
            } else if (_pointerTarget == PointerTarget.ScrollHandleDownRight) {
                var offset = GetScrollOffset();
                if (Orientation == Orientation.Vertical) {
                    var height = Bounds.Height - 2 * CrossSize;
                    var delta = pt.Y - GetScrollOffset() - _scrollerSize - CrossSize;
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
                    var width = Bounds.Width - 2 * CrossSize;
                    var delta = pt.X - GetScrollOffset() - _scrollerSize - CrossSize;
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
                InvalidateVisual();
                return;
            }
        }

        if (Orientation == Orientation.Vertical) {
            var rcTopArrow = new Rect(0, 0, crossSize, crossSize);
            var rcBottomArrow = new Rect(0, Bounds.Height - crossSize,
                                         crossSize, crossSize);
            var y = crossSize
                + _percent * (Bounds.Height - _scrollerSize - crossSize * 2);
            var rcScroller = new Rect(0, y, crossSize, _scrollerSize);

            if (rcTopArrow.Contains(pt)) {
                _pointerTarget = PointerTarget.UpLeftArrow;
            } else if (rcBottomArrow.Contains(pt)) {
                _pointerTarget = PointerTarget.DownRightArrow;
            } else if (rcScroller.Contains(pt)) {
                _pointerTarget = PointerTarget.ScrollHandle;
                if (_magic) {
                    if (pt.Y < rcScroller.Y + MagicHandleSize) {
                        _pointerTarget = PointerTarget.ScrollHandleUpLeft;
                    } else if (pt.Y > rcScroller.Y + rcScroller.Height - MagicHandleSize) {
                        _pointerTarget = PointerTarget.ScrollHandleDownRight;
                    }
                }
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

            if (rcLeftArrow.Contains(pt)) {
                _pointerTarget = PointerTarget.UpLeftArrow;
            } else if (rcRightArrow.Contains(pt)) {
                _pointerTarget = PointerTarget.DownRightArrow;
            } else if (rcScroller.Contains(pt)) {
                _pointerTarget = PointerTarget.ScrollHandle;
                if (_magic) {
                    if (pt.X < rcScroller.X + MagicHandleSize) {
                        _pointerTarget = PointerTarget.ScrollHandleUpLeft;
                    } else if (pt.X > rcScroller.X + rcScroller.Width - MagicHandleSize) {
                        _pointerTarget = PointerTarget.ScrollHandleDownRight;
                    }
                }
            } else if (pt.X < rcScroller.X) {
                _pointerTarget = PointerTarget.ScrollBodyUpLeft;
            } else if (pt.X > rcScroller.X + _scrollerSize) {
                _pointerTarget = PointerTarget.ScrollBodyDownRight;
            }
        }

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
        if (oldTarget != _pointerTarget) {
            InvalidateVisual();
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
        _pointerPressed = true;
        var pt = e.GetPosition(relativeTo: this);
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

    public override void Render(DrawingContext context) {
        var bg = GetResource<IBrush>("ScrollBarTrackFill");
        var arrowFg = GetResource<IBrush>("ScrollBarButtonArrowForeground");
        var arrowBg = GetResource<IBrush>("ScrollBarButtonBackground");
        var fgPen = new Pen(arrowFg);

        var area = new Rect(0, 0, Bounds.Width, Bounds.Height);
        context.DrawRectangle(bg, null, area);

        var crossSize = CrossSize;
        if (Orientation == Orientation.Vertical) {
            var upArrow = GetResource<StreamGeometry>("chevronUpIcon");
            var downArrow = GetResource<StreamGeometry>("chevronDownIcon");

            var rcTop = new Rect(0, 0, crossSize, crossSize);
            var rcBottom = new Rect(0, Bounds.Height - crossSize, crossSize,
                                    crossSize);

            if (_pointerTarget == PointerTarget.UpLeftArrow) {
                if (_pointerPressed) {
                    context.DrawRectangle(
                        GetResource<IBrush>("ScrollBarButtonBackgroundPressed"),
                        null,
                        rcTop
                    );
                } else {
                    context.DrawRectangle(
                        GetResource<IBrush>("ScrollBarButtonBackgroundPointerOver"),
                        null,
                        rcTop
                    );
                }
            } else {
                context.DrawRectangle(arrowBg, null, rcTop);
            }

            if (_pointerTarget == PointerTarget.DownRightArrow) {
                if (_pointerPressed) {
                    context.DrawRectangle(
                        GetResource<IBrush>("ScrollBarButtonBackgroundPressed"),
                        null,
                        rcBottom
                    );
                } else {
                    context.DrawRectangle(
                        GetResource<IBrush>("ScrollBarButtonBackgroundPointerOver"),
                        null,
                        rcBottom
                    );
                }
            } else {
                context.DrawRectangle(arrowBg, null, rcBottom);
            }

            var y = crossSize
                + _percent * (Bounds.Height - _scrollerSize - crossSize * 2);
            var rcScroller = new Rect(0, y, crossSize, _scrollerSize);
            switch (_pointerTarget) {
            case PointerTarget.ScrollHandle:
            case PointerTarget.ScrollHandleUpLeft:
            case PointerTarget.ScrollHandleDownRight:
                if (_pointerPressed) {
                    context.DrawRectangle(
                        GetResource<IBrush>("ScrollBarThumbFillPressed"),
                        null,
                        rcScroller
                    );
                } else {
                    context.DrawRectangle(
                        GetResource<IBrush>("ScrollBarThumbFillPointerOver"),
                        null,
                        rcScroller
                    );
                }
                break;

            default:
                context.DrawRectangle(
                    GetResource<IBrush>("ScrollBarPanningThumbBackground"),
                    null,
                    rcScroller
                );
                break;
            }

            // TODO: Scale these to match CrossSize.
            var translate = new TranslateTransform(
                Bounds.Width / 2 - 9.0,
                3.0
            );
            var scale = new ScaleTransform(0.75, 0.75);
            using (var state = context.PushTransform(translate.Value))
            using (var state2 = context.PushTransform(scale.Value)) {
                if (_pointerTarget == PointerTarget.UpLeftArrow) {
                    if (_pointerPressed) {
                        context.DrawGeometry(
                            null,
                            new Pen(GetResource<IBrush>("ScrollBarButtonArrowForegroundPressed")),
                            upArrow
                        );
                    } else {
                        context.DrawGeometry(
                            null,
                            new Pen(GetResource<IBrush>("ScrollBarButtonArrowForegroundPointerOver")),
                            upArrow
                        );
                    }
                } else {
                    context.DrawGeometry(null, fgPen, upArrow);
                }
            }
            translate.Y = Bounds.Height - 3.0 - 18.0;
            using (var state = context.PushTransform(translate.Value))
            using (var state2 = context.PushTransform(scale.Value)) {
                if (_pointerTarget == PointerTarget.DownRightArrow) {
                    if (_pointerPressed) {
                        context.DrawGeometry(
                            null,
                            new Pen(GetResource<IBrush>("ScrollBarButtonArrowForegroundPressed")),
                            downArrow
                        );
                    } else {
                        context.DrawGeometry(
                            null,
                            new Pen(GetResource<IBrush>("ScrollBarButtonArrowForegroundPointerOver")),
                            downArrow
                        );
                    }
                } else {
                    context.DrawGeometry(null, fgPen, downArrow);
                }
            }
        } else {
            var leftArrow = GetResource<StreamGeometry>("chevronLeftIcon");
            var rightArrow = GetResource<StreamGeometry>("chevronRightIcon");

            var rcLeft = new Rect(0, 0, crossSize, crossSize);
            var rcRight = new Rect(Bounds.Width - crossSize, 0, crossSize,
                                   crossSize);

            if (_pointerTarget == PointerTarget.UpLeftArrow) {
                if (_pointerPressed) {
                    context.DrawRectangle(
                        GetResource<IBrush>("ScrollBarButtonBackgroundPressed"),
                        null,
                        rcLeft
                    );
                } else {
                    context.DrawRectangle(
                        GetResource<IBrush>("ScrollBarButtonBackgroundPointerOver"),
                        null,
                        rcLeft
                    );
                }
            } else {
                context.DrawRectangle(arrowBg, null, rcLeft);
            }

            if (_pointerTarget == PointerTarget.DownRightArrow) {
                if (_pointerPressed) {
                    context.DrawRectangle(
                        GetResource<IBrush>("ScrollBarButtonBackgroundPressed"),
                        null,
                        rcRight
                    );
                } else {
                    context.DrawRectangle(
                        GetResource<IBrush>("ScrollBarButtonBackgroundPointerOver"),
                        null,
                        rcRight
                    );
                }
            } else {
                context.DrawRectangle(arrowBg, null, rcRight);
            }

            var x = crossSize
                + _percent * (Bounds.Width - _scrollerSize - crossSize * 2);
            var rcScroller = new Rect(x, 0, _scrollerSize, crossSize);
            switch (_pointerTarget) {
            case PointerTarget.ScrollHandle:
            case PointerTarget.ScrollHandleUpLeft:
            case PointerTarget.ScrollHandleDownRight:
                if (_pointerPressed) {
                    context.DrawRectangle(
                        GetResource<IBrush>("ScrollBarThumbFillPressed"),
                        null,
                        rcScroller
                    );
                } else {
                    context.DrawRectangle(
                        GetResource<IBrush>("ScrollBarThumbFillPointerOver"),
                        null,
                        rcScroller
                    );
                }
                break;

            default:
                context.DrawRectangle(
                    GetResource<IBrush>("ScrollBarPanningThumbBackground"),
                    null,
                    rcScroller
                );
                break;
            }

            // TODO: Scale these to match CrossSize.
            var translate = new TranslateTransform(
                3.0,
                Bounds.Height / 2 - 9.0
            );
            var scale = new ScaleTransform(0.75, 0.75);
            using (var state = context.PushTransform(translate.Value))
            using (var state2 = context.PushTransform(scale.Value)) {
                if (_pointerTarget == PointerTarget.UpLeftArrow) {
                    if (_pointerPressed) {
                        context.DrawGeometry(
                            null,
                            new Pen(GetResource<IBrush>("ScrollBarButtonArrowForegroundPressed")),
                            leftArrow
                        );
                    } else {
                        context.DrawGeometry(
                            null,
                            new Pen(GetResource<IBrush>("ScrollBarButtonArrowForegroundPointerOver")),
                            leftArrow
                        );
                    }
                } else {
                    context.DrawGeometry(null, fgPen, leftArrow);
                }
            }
            translate.X = Bounds.Width - 3.0 - 18.0;
            using (var state = context.PushTransform(translate.Value))
            using (var state2 = context.PushTransform(scale.Value)) {
                if (_pointerTarget == PointerTarget.DownRightArrow) {
                    if (_pointerPressed) {
                        context.DrawGeometry(
                            null,
                            new Pen(GetResource<IBrush>("ScrollBarButtonArrowForegroundPressed")),
                            rightArrow
                        );
                    } else {
                        context.DrawGeometry(
                            null,
                            new Pen(GetResource<IBrush>("ScrollBarButtonArrowForegroundPointerOver")),
                            rightArrow
                        );
                    }
                } else {
                    context.DrawGeometry(null, fgPen, rightArrow);
                }
            }
        }
    }
}
