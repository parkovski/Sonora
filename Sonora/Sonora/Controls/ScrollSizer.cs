using Avalonia.Controls;
using Avalonia.Media;

namespace Sonora.Controls;

public class ScrollSizer : Control {
    public static readonly StyledProperty<IBrush?> BackgroundProperty =
        AvaloniaProperty.Register<ScrollSizer, IBrush?>(
            nameof(Background),
            defaultValue: null
        );

    public IBrush? Background {
        get => GetValue(BackgroundProperty);
        set => SetValue(BackgroundProperty, value);
    }

    public static readonly StyledProperty<IBrush?> ForegroundProperty =
        AvaloniaProperty.Register<ScrollSizer, IBrush?>(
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
            "SystemControlHighlightListLowBrush",
            Application.Current.ActualThemeVariant,
            out object? fg
        );
        return (IBrush)fg!;
    }

    static ScrollSizer() {
        AffectsRender<ScrollSizer>(BackgroundProperty);
        AffectsRender<ScrollSizer>(ForegroundProperty);
    }

    public ScrollSizer() {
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
        var area = new Rect(0, 0, Bounds.Width, Bounds.Height);
        var area2 = new Rect(2, 10, 20, 4);

        context.DrawRectangle(GetBackground(), null, area);
        context.DrawRectangle(GetForeground(), null, area2);
    }
}
