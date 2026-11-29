using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Data;
using System.ComponentModel;
using Sonora.ViewModels;

namespace Sonora.Controls;

public partial class Playlist : Control {
    public const double DefaultTrackHeight = 64;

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

    private void GetColInfo(out double colWidth, out int startCol,
                            out double xOffset) {
        colWidth = Bounds.Width
            / (ViewModel.HorizontalScale * ViewModel.Length);
        var colsOnScreen = Bounds.Width / colWidth;
        var startColDbl = ViewModel.HorizontalOffset
            * (ViewModel.Length - colsOnScreen);
        startCol = (int)Math.Floor(startColDbl);
        xOffset = ((double)startCol - startColDbl) * colWidth;

    }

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

    static Playlist() {
        AffectsRender<Playlist>(BackgroundProperty);
    }

    public Playlist() {
    }

    private void OnThemeVariantChanged(object? sender, EventArgs e) {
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

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e) {
        Application.Current!.ActualThemeVariantChanged += OnThemeVariantChanged;
        ViewModel.PropertyChanged += OnPropertyChanged;
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e) {
        Application.Current!.ActualThemeVariantChanged -= OnThemeVariantChanged;
        ViewModel.PropertyChanged -= OnPropertyChanged;
    }

    public override void Render(DrawingContext context) {
        var rc = new Rect(0, 0, Bounds.Width, Bounds.Height);
        var hl = new Pen(GetHighlightBrush());

        context.DrawRectangle(GetBackground(), hl, rc);

        GetColInfo(out var colWidth, out var startCol, out var xOffset);
        GetRowInfo(out var startRow, out var yOffset, out var height);
        for (int i = startCol; i < ViewModel.Length; ++i) {
            var x = (i + 1 - startCol) * colWidth + xOffset;
            if (x > Bounds.Width) {
                break;
            }
            context.DrawLine(hl, new(x, 0), new(x, height));
        }

        for (int i = startRow; i < ViewModel.Tracks.Count; ++i) {
            var y = (i + 1 - startRow) * DefaultTrackHeight + yOffset;
            if (y > Bounds.Height) {
                break;
            }
            context.DrawLine(hl, new(0, y), new(Bounds.Width, y));
        }
    }
}
