using System.Globalization;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Data;
using Avalonia.Input;
using Sonora.ViewModels;
using System.ComponentModel;

namespace Sonora.Controls;

public class TrackList : Control {
    private bool _pointerPressed = false;

    public static readonly DirectProperty<TrackList, PlaylistViewModel> ViewModelProperty =
        AvaloniaProperty.RegisterDirect<TrackList, PlaylistViewModel>(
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

    private IBrush GetHighlightBackground() {
        Application.Current!.TryGetResource(
            "SystemControlHighlightListLowBrush",
            Application.Current.ActualThemeVariant,
            out object? bg
        );
        return (IBrush)bg!;
    }

    private IBrush GetPointerPressedBackground() {
        Application.Current!.TryGetResource(
            "ButtonBackgroundPressed",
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

    private void GetRowInfo(out int startRow, out double yOffset,
                            out double height) {
        var rowHeight = Playlist.DefaultTrackHeight;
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
            rowsOnScreen * Playlist.DefaultTrackHeight
        );
    }

    static TrackList() {
        AffectsRender<TrackList>(BackgroundProperty);
        AffectsRender<TrackList>(ForegroundProperty);
        AffectsRender<TrackList>(SeparatorBrushProperty);
    }

    public TrackList() {
    }

    private void OnThemeVariantChanged(object? sender, EventArgs e) {
        this.InvalidateVisual();
    }

    private void OnPropertyChanged(object? sender, PropertyChangedEventArgs e) {
        if (e.PropertyName == nameof(ViewModel.VerticalScale)
            || e.PropertyName == nameof(ViewModel.VerticalOffset)) {
            InvalidateVisual();
        }
        // else if tracks changed...
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e) {
        Application.Current!.ActualThemeVariantChanged += OnThemeVariantChanged;
        ViewModel.PropertyChanged += OnPropertyChanged;
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e) {
        Application.Current!.ActualThemeVariantChanged -= OnThemeVariantChanged;
        ViewModel.PropertyChanged -= OnPropertyChanged;
    }

    protected override void OnPointerMoved(PointerEventArgs e) {
        if (ViewModel is null) {
            return;
        }
    }

    protected override void OnPointerExited(PointerEventArgs e) {
        _pointerPressed = false;
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e) {
        if (ViewModel is null) {
            return;
        }

        _pointerPressed = true;
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e) {
        if (_pointerPressed) {
            _pointerPressed = false;
            InvalidateVisual();
        }

        var pt = e.GetPosition(relativeTo: this);
        // TODO: Account for track resizing.
        GetRowInfo(out var startRow, out var yOffset, out _);
        var track = (int)((pt.Y - yOffset) / Playlist.DefaultTrackHeight)
            + startRow;
        if (track >= ViewModel.Tracks.Count) {
            return;
        } else if (track == ViewModel.SelectedIndex) {
            ViewModel.SelectedIndex = -1;
        } else {
            ViewModel.SelectedIndex = track;
        }
        InvalidateVisual();
    }

    public override void Render(DrawingContext context) {
        if (ViewModel is null) {
            return;
        }

        var background = GetBackground();
        var foreground = GetForeground();
        var fgPen = new Pen(foreground);
        var separatorBrush = GetSeparatorBrush();
        var separatorPen = new Pen(separatorBrush);
        var ellipsis = GetResource<StreamGeometry>("ellipsisIcon");
        var translate = new TranslateTransform();
        var scale = new ScaleTransform();

        GetRowInfo(out var startRow, out var yOffset, out var height);

        context.DrawRectangle(background, null,
                              new Rect(0, 0, Bounds.Width, Bounds.Height));
        context.DrawRectangle(null, separatorPen,
                              new Rect(0, 0, Bounds.Width, height));

        for (int i = startRow; i < ViewModel.Tracks.Count; ++i) {
            var text = new FormattedText(
                ViewModel.Tracks[i].Name,
                CultureInfo.CurrentCulture,
                FlowDirection.LeftToRight,
                Typeface.Default,
                12,
                foreground
            );

            var y = (i - startRow) * Playlist.DefaultTrackHeight + yOffset;
            if (i == ViewModel.SelectedIndex) {
                var rightArrow = GetResource<StreamGeometry>("chevronRightIcon");
                translate.X = 0;
                translate.Y = y + 3;
                scale.ScaleX = 0.75;
                scale.ScaleY = 0.75;
                using (var state1 = context.PushTransform(translate.Value))
                using (var state2 = context.PushTransform(scale.Value)) {
                    context.DrawGeometry(null, fgPen, rightArrow);
                }
                context.DrawText(text, new(0 + 16, y + 4));
            } else {
                context.DrawText(text, new(4, y + 4));
            }

            translate.X = 3;
            translate.Y = y + Playlist.DefaultTrackHeight - 15;
            scale.ScaleX = 1.5;
            scale.ScaleY = 1.5;
            using (var state = context.PushTransform(translate.Value))
            using (var state2 = context.PushTransform(scale.Value)) {
                context.DrawGeometry(null, separatorPen, ellipsis);
            }

            context.DrawLine(
                separatorPen,
                new(0, y + Playlist.DefaultTrackHeight),
                new(Bounds.Width, y + Playlist.DefaultTrackHeight)
            );
        }
    }
}
