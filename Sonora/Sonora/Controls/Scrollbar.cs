using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Data;
using Avalonia.Input;

namespace Sonora.Controls;

public class Scrollbar : Control {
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

    private PointerTarget _currentTarget = PointerTarget.None;

    public static readonly DirectProperty<Scrollbar, Orientation> OrientationProperty =
        AvaloniaProperty.RegisterDirect<Scrollbar, Orientation>(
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

    public static readonly DirectProperty<Scrollbar, bool> MagicProperty =
        AvaloniaProperty.RegisterDirect<Scrollbar, bool>(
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

    public static readonly StyledProperty<IBrush?> BackgroundProperty =
        AvaloniaProperty.Register<Scrollbar, IBrush?>(
            nameof(Background),
            defaultValue: null
        );

    public IBrush? Background {
        get => GetValue(BackgroundProperty);
        set => SetValue(BackgroundProperty, value);
    }

    public static readonly StyledProperty<IBrush?> ForegroundProperty =
        AvaloniaProperty.Register<Scrollbar, IBrush?>(
            nameof(Foreground),
            defaultValue: null
        );

    public IBrush? Foreground {
        get => GetValue(ForegroundProperty);
        set => SetValue(ForegroundProperty, value);
    }

    private IBrush GetBackground() {
        if (Background is not null) {
            return Background;
        }
        return GetResource<IBrush>("SystemControlBackgroundChromeMediumLowBrush");
    }

    private IBrush GetForeground() {
        if (Foreground is not null) {
            return Foreground;
        }
        return GetResource<IBrush>("TextControlForeground");
    }

    private IBrush GetScrollerBrush() {
        return GetResource<IBrush>("SystemControlHighlightListLowBrush");
    }

    static Scrollbar() {
        AffectsRender<Scrollbar>(BackgroundProperty);
        AffectsRender<Scrollbar>(ForegroundProperty);
    }

    public Scrollbar() {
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
        var oldTarget = _currentTarget;
        if (Orientation == Orientation.Vertical) {
            var rcTopArrow = new Rect(0, 0, 24, 24);
            var rcBottomArrow = new Rect(0, Bounds.Height - 24, 24, 24);
            var rcScroller = new Rect(0, 24, 24, 24);

            if (rcTopArrow.Contains(pt)) {
                _currentTarget = PointerTarget.UpLeftArrow;
            } else if (rcBottomArrow.Contains(pt)) {
                _currentTarget = PointerTarget.DownRightArrow;
            } else if (rcScroller.Contains(pt)) {
                _currentTarget = PointerTarget.ScrollHandle;
                // TODO: if magic && pt at edge of scroller...
            } else if (pt.Y < rcScroller.Y) {
                _currentTarget = PointerTarget.ScrollBodyUpLeft;
            } else if (pt.Y > rcScroller.Y + 24) {
                _currentTarget = PointerTarget.ScrollBodyDownRight;
            }
        } else {
            var rcLeftArrow = new Rect(0, 0, 24, 24);
            var rcRightArrow = new Rect(Bounds.Width - 24, 0, 24, 24);
            var rcScroller = new Rect(24, 0, 24, 24);

            if (rcLeftArrow.Contains(pt)) {
                _currentTarget = PointerTarget.UpLeftArrow;
            } else if (rcRightArrow.Contains(pt)) {
                _currentTarget = PointerTarget.DownRightArrow;
            } else if (rcScroller.Contains(pt)) {
                _currentTarget = PointerTarget.ScrollHandle;
                // TODO: magic
            } else if (pt.X < rcScroller.X) {
                _currentTarget = PointerTarget.ScrollBodyUpLeft;
            } else if (pt.X > rcScroller.X + 24) {
                _currentTarget = PointerTarget.ScrollBodyDownRight;
            }
        }

        if (oldTarget != _currentTarget) {
            InvalidateVisual();
        }
    }

    protected override void OnPointerExited(PointerEventArgs e) {
        _currentTarget = PointerTarget.None;
    }

    public override void Render(DrawingContext context) {
        var bg = GetBackground();
        var fg = GetForeground();
        var scroller = GetScrollerBrush();
        var fgPen = new Pen(fg);

        var area = new Rect(0, 0, Bounds.Width, Bounds.Height);
        context.DrawRectangle(bg, null, area);

        if (Orientation == Orientation.Vertical) {
            var upArrow = GetResource<StreamGeometry>("chevronUpIcon");
            var downArrow = GetResource<StreamGeometry>("chevronDownIcon");

            var rcTop = new Rect(0, 0, 24, 24);
            var rcBottom = new Rect(0, Bounds.Height - 24, 24, 24);
            context.DrawRectangle(scroller, null, rcTop);
            context.DrawRectangle(scroller, null, rcBottom);

            var rcScroller = new Rect(0, 24, 24, 24);
            context.DrawRectangle(scroller, null, rcScroller);

            var translate = new TranslateTransform(
                Bounds.Width / 2 - 9.0,
                3.0
            );
            var scale = new ScaleTransform(0.75, 0.75);
            using (var state = context.PushTransform(translate.Value))
            using (var state2 = context.PushTransform(scale.Value)) {
                context.DrawGeometry(null, fgPen, upArrow);
            }
            translate.Y = Bounds.Height - 3.0 - 18.0;
            using (var state = context.PushTransform(translate.Value))
            using (var state2 = context.PushTransform(scale.Value)) {
                context.DrawGeometry(null, fgPen, downArrow);
            }
        } else {
            var leftArrow = GetResource<StreamGeometry>("chevronLeftIcon");
            var rightArrow = GetResource<StreamGeometry>("chevronRightIcon");

            var rcLeft = new Rect(0, 0, 24, 24);
            var rcRight = new Rect(Bounds.Width - 24, 0, 24, 24);
            context.DrawRectangle(scroller, null, rcLeft);
            context.DrawRectangle(scroller, null, rcRight);

            var rcScroller = new Rect(24, 0, 24, 24);
            context.DrawRectangle(scroller, null, rcScroller);

            var translate = new TranslateTransform(
                3.0,
                Bounds.Height / 2 - 9.0
            );
            var scale = new ScaleTransform(0.75, 0.75);
            using (var state = context.PushTransform(translate.Value))
            using (var state2 = context.PushTransform(scale.Value)) {
                context.DrawGeometry(null, fgPen, leftArrow);
            }
            translate.X = Bounds.Width - 3.0 - 18.0;
            using (var state = context.PushTransform(translate.Value))
            using (var state2 = context.PushTransform(scale.Value)) {
                context.DrawGeometry(null, fgPen, rightArrow);
            }
        }
    }
}
