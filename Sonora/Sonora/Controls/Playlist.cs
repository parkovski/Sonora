using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Data;
using Sonora.ViewModels;

namespace Sonora.Controls;

public partial class Playlist : Control {
    public static readonly DirectProperty<Playlist, PlaylistViewModel> ViewModelProperty =
        AvaloniaProperty.RegisterDirect<Playlist, PlaylistViewModel>(
            nameof(ViewModel),
            o => o.ViewModel,
            (o, v) => o.ViewModel = v,
            defaultBindingMode: BindingMode.OneWay
        );

    PlaylistViewModel? _viewModel;
    public PlaylistViewModel ViewModel {
        get => _viewModel!;
        set => SetAndRaise(ViewModelProperty, ref _viewModel!, value);
    }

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

    private IBrush GetHighlightBrush() {
        return GetResource<IBrush>("SystemControlHighlightListAccentHighBrush");
    }

    static Playlist() {
        AffectsRender<Playlist>(BackgroundProperty);
    }

    public Playlist() {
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
        var rc = new Rect(0, 0, Bounds.Width, Bounds.Height);
        context.DrawRectangle(GetBackground(), null, rc);

        var hl = new Pen(GetHighlightBrush());
        var height = Math.Min(Bounds.Height, _viewModel!.Tracks.Count * 64);
        for (int x = 0; x < Bounds.Width; x += 20) {
            context.DrawLine(hl, new(x, 0), new(x, height));
        }

        for (int y = 0, i = 0; y < Bounds.Height && i <= _viewModel!.Tracks.Count; y += 64, ++i) {
            context.DrawLine(hl, new(0, y), new(Bounds.Width, y));
        }
    }
}
