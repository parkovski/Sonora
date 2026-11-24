using System.Globalization;
using Avalonia.Controls;
using Avalonia.Media;

namespace Sonora.Controls;

public class TrackList : Control {
    const int DefaultTrackHeight = 64;

    public static readonly StyledProperty<IBrush?> BackgroundProperty =
        AvaloniaProperty.Register<TrackList, IBrush?>(
            nameof(Background),
            defaultValue: null
        );

    public IBrush? Background {
        get => GetValue(BackgroundProperty);
        set => SetValue(BackgroundProperty, value);
    }

    public static readonly StyledProperty<IBrush?> ForegroundProperty =
        AvaloniaProperty.Register<TrackList, IBrush?>(
            nameof(Foreground),
            defaultValue: null
        );

    public IBrush? Foreground {
        get => GetValue(ForegroundProperty);
        set => SetValue(ForegroundProperty, value);
    }

    public static readonly StyledProperty<IBrush?> SeparatorBrushProperty =
        AvaloniaProperty.Register<TrackList, IBrush?>(
            nameof(SeparatorBrush),
            defaultValue: null
        );

    public IBrush? SeparatorBrush {
        get => GetValue(SeparatorBrushProperty);
        set => SetValue(SeparatorBrushProperty, value);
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

    private IBrush GetSeparatorBrush() {
        if (SeparatorBrush is not null) {
            return SeparatorBrush;
        }
        Application.Current!.TryGetResource(
            "SystemControlHighlightListLowBrush",
            Application.Current.ActualThemeVariant,
            out object? sep
        );
        return (IBrush)sep!;
    }

    public TrackList() {
    }

    public override void Render(DrawingContext context) {
        var background = GetBackground();
        var foreground = GetForeground();
        var separatorBrush = GetSeparatorBrush();

        var area = new Rect(0, 0, Bounds.Width, Bounds.Height);
        context.DrawRectangle(background, null, area);
        var pen = new Pen(separatorBrush);
        context.DrawLine(pen, new(0, 0), new(Bounds.Width, 0));
        for (int i = 0; i < 5; ++i) {
            var text = new FormattedText(
                "Track " + (i + 1),
                CultureInfo.CurrentCulture,
                FlowDirection.LeftToRight,
                Typeface.Default,
                12,
                foreground
            );
            context.DrawText(text, new(4, (i * DefaultTrackHeight) + 4));
            context.DrawLine(
                pen,
                new(0, (i + 1) * DefaultTrackHeight),
                new(Bounds.Width, (i + 1) * DefaultTrackHeight)
            );
            context.DrawLine(
                pen,
                new(0, i * DefaultTrackHeight),
                new(0, (i + 1) * DefaultTrackHeight)
            );
        }
    }
}
