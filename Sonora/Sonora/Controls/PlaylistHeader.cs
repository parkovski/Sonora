using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Data;
using System.ComponentModel;
using System.Globalization;
using Sonora.ViewModels;

namespace Sonora.Controls;

public class PlaylistHeader : Control {
    public static readonly DirectProperty<PlaylistHeader, PlaylistViewModel> ViewModelProperty =
        AvaloniaProperty.RegisterDirect<PlaylistHeader, PlaylistViewModel>(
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

    private void OnThemeVariantChanged(object? sender, EventArgs e) {
        this.InvalidateVisual();
    }

    private void OnPropertyChanged(object? sender, PropertyChangedEventArgs e) {
        if (e.PropertyName == "HorizontalScale" || e.PropertyName == "HorizontalOffset") {
            InvalidateVisual();
        }
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e) {
        Application.Current!.ActualThemeVariantChanged += OnThemeVariantChanged;
        ViewModel.PropertyChanged += OnPropertyChanged;
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e) {
        Application.Current!.ActualThemeVariantChanged -= OnThemeVariantChanged;
        ViewModel.PropertyChanged -= OnPropertyChanged;
    }

    public PlaylistHeader() {
        this.Loaded += (s, e) => InvalidateVisual();
    }

    public override void Render(DrawingContext context) {
        var bg = new Rect(0, 0, Bounds.Width, Bounds.Height);
        var fg = GetResource<IBrush>("TextControlForeground");

        context.DrawRectangle(
            GetResource<IBrush>("SystemControlBackgroundChromeMediumLowBrush"),
            null,
            bg
        );

        var hscale = ViewModel.HorizontalScale;
        if (hscale == 0) {
            hscale = 1;
        }
        var colWidth = Playlist.MinCellWidth / hscale;
        for (int i = 0; i * colWidth < Bounds.Width; ++i) {
            double fontSize = 8;
            double y = 4;
            double x = i * colWidth - 4;
            if (i == 0) {
                x += 4;
            }
            if (i % 4 == 0) {
                fontSize = 10;
                y = 2;
            }
            if (colWidth < 16 && (i % 4) != 0) {
                continue;
            }
            var text = new FormattedText(
                (i + 1).ToString(),
                CultureInfo.CurrentCulture,
                FlowDirection.LeftToRight,
                Typeface.Default,
                fontSize,
                fg
            );

            context.DrawText(text, new Point(x, y));
        }
    }
}
