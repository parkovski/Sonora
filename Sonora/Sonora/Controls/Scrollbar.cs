using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Data;

namespace Sonora.Controls;

public class Scrollbar : Control {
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
        Application.Current!.TryGetResource(
            "SystemControlBackgroundChromeMediumLowBrush",
            Application.Current.ActualThemeVariant,
            out object? bg
        );
        return (IBrush)bg!;
    }

    private IBrush GetForeground() {
        if (Foreground is not null) {
            return Foreground;
        }
        Application.Current!.TryGetResource(
            "TextControlForeground",
            Application.Current.ActualThemeVariant,
            out object? fg
        );
        return (IBrush)fg!;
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

    public override void Render(DrawingContext context) {
        var bg = GetBackground();
        var fg = GetForeground();
        var fgPen = new Pen(fg);

        var area = new Rect(0, 0, Bounds.Width, Bounds.Height);
        context.DrawRectangle(bg, null, area);

        if (Orientation == Orientation.Vertical) {
            Application.Current!.TryGetResource(
                "chevronUpIcon",
                Application.Current.ActualThemeVariant,
                out object? icon
            );
            var upArrow = (StreamGeometry)icon!;

            Application.Current!.TryGetResource(
                "chevronDownIcon",
                Application.Current.ActualThemeVariant,
                out icon
            );
            var downArrow = (StreamGeometry)icon!;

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
            Application.Current!.TryGetResource(
                "chevronLeftIcon",
                Application.Current.ActualThemeVariant,
                out object? icon
            );
            var leftArrow = (StreamGeometry)icon!;

            Application.Current!.TryGetResource(
                "chevronRightIcon",
                Application.Current.ActualThemeVariant,
                out icon
            );
            var rightArrow = (StreamGeometry)icon!;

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
