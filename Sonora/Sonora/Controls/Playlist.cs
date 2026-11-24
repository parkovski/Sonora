using Avalonia.Controls;
using Avalonia.Media;

namespace Sonora.Controls;

public partial class Playlist : Control {
    public static readonly StyledProperty<IBrush?> BackgroundProperty =
        AvaloniaProperty.Register<Playlist, IBrush?>(
            nameof(Background),
            defaultValue: null
        );

    public IBrush? Background {
        get => GetValue(BackgroundProperty);
        set => SetValue(BackgroundProperty, value);
    }

    private IBrush GetBackground() {
        if (Background is not null) {
            return Background;
        }
        Application.Current!.TryGetResource(
            "SystemControlHighlightListAccentLowBrush",
            Application.Current.ActualThemeVariant,
            out object? bg
        );
        return (IBrush)bg!;
    }

    static Playlist() {
        AffectsRender<Playlist>(BackgroundProperty);
    }

    public Playlist() {
        Application.Current!.ActualThemeVariantChanged += (s, e) => {
            this.InvalidateVisual();
        };
    }

    public override void Render(DrawingContext context) {
        var rc = new Rect(0, 0, Bounds.Width, Bounds.Height);
        context.DrawRectangle(GetBackground(), null, rc);
    }
}
