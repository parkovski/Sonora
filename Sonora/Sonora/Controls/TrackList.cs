using System.Globalization;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Data;
using Avalonia.Input;
using Sonora.ViewModels;

namespace Sonora.Controls;

public class TrackList : Control {
    const int DefaultTrackHeight = 64;

    private bool _mouseOverNewButton = false;
    private bool _pointerPressed = false;
    private ContextMenu _newTrackMenu;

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

    static TrackList() {
        AffectsRender<TrackList>(BackgroundProperty);
        AffectsRender<TrackList>(ForegroundProperty);
        AffectsRender<TrackList>(SeparatorBrushProperty);
    }

    public TrackList() {
        _newTrackMenu = new ContextMenu();
        _newTrackMenu.Items.Add(new MenuItem { Header = "MIDI Track" });
        _newTrackMenu.Items.Add(new MenuItem { Header = "Automation Track" });
        _newTrackMenu.Items.Add(new MenuItem { Header = "Audio Track" });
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
        if (ViewModel is null) {
            return;
        }

        var pt = e.GetPosition(relativeTo: this);
        // TODO: Account for scrolling.
        var y = DefaultTrackHeight * ViewModel.Tracks.Count;
        if (new Rect(0, y, Bounds.Width, 18 + 16).Contains(pt)) {
            if (!_mouseOverNewButton) {
                _mouseOverNewButton = true;
                InvalidateVisual();
            }
        } else if (_mouseOverNewButton) {
            _mouseOverNewButton = false;
            InvalidateVisual();
        }
    }

    protected override void OnPointerExited(PointerEventArgs e) {
        _pointerPressed = false;
        if (_mouseOverNewButton) {
            _mouseOverNewButton = false;
            InvalidateVisual();
        }
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e) {
        if (ViewModel is null) {
            return;
        }

        _pointerPressed = true;

        if (_mouseOverNewButton) {
            InvalidateVisual();
        }
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e) {
        if (_pointerPressed) {
            _pointerPressed = false;
            InvalidateVisual();
        }

        var pt = e.GetPosition(relativeTo: this);
        // TODO: Account for scrolling and track resizing.
        var track = (int)(pt.Y / DefaultTrackHeight);
        if (_mouseOverNewButton) {
            _newTrackMenu.Open(this);
        } else if (track >= ViewModel.Tracks.Count) {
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
        var ellipsis = GetResource<StreamGeometry>("ellipsisIcon");
        var translate = new TranslateTransform();
        var scale = new ScaleTransform();

        var area = new Rect(0, 0, Bounds.Width, Bounds.Height);
        context.DrawRectangle(background, null, area);
        var separatorPen = new Pen(separatorBrush);
        context.DrawLine(separatorPen, new(0, 0), new(Bounds.Width, 0));
        for (int i = 0; i < ViewModel.Tracks.Count; ++i) {
            var text = new FormattedText(
                ViewModel.Tracks[i].Name,
                CultureInfo.CurrentCulture,
                FlowDirection.LeftToRight,
                Typeface.Default,
                12,
                foreground
            );

            if (i == ViewModel.SelectedIndex) {
                var rightArrow = GetResource<StreamGeometry>("chevronRightIcon");
                translate.X = 0;
                translate.Y = 3 + (i * DefaultTrackHeight);
                scale.ScaleX = 0.75;
                scale.ScaleY = 0.75;
                using (var state1 = context.PushTransform(translate.Value))
                using (var state2 = context.PushTransform(scale.Value)) {
                    context.DrawGeometry(null, fgPen, rightArrow);
                }
                context.DrawText(text, new(0 + 18, (i * DefaultTrackHeight) + 4));
            } else {
                context.DrawText(text, new(4, (i * DefaultTrackHeight) + 4));
            }

            translate.X = 3;
            translate.Y = (i + 1) * DefaultTrackHeight - 15;
            scale.ScaleX = 1.5;
            scale.ScaleY = 1.5;
            using (var state = context.PushTransform(translate.Value))
            using (var state2 = context.PushTransform(scale.Value)) {
                context.DrawGeometry(null, separatorPen, ellipsis);
            }

            context.DrawLine(
                separatorPen,
                new(0.5, (i + 1) * DefaultTrackHeight),
                new(Bounds.Width, (i + 1) * DefaultTrackHeight)
            );
            context.DrawLine(
                separatorPen,
                new(0.5, i * DefaultTrackHeight),
                new(0.5, (i + 1) * DefaultTrackHeight)
            );
        }

        if (_mouseOverNewButton) {
            context.DrawRectangle(
                _pointerPressed
                    ? GetPointerPressedBackground()
                    : GetHighlightBackground(),
                null,
                new Rect(
                    0, DefaultTrackHeight * ViewModel.Tracks.Count,
                    Bounds.Width, 16 + 18
                )
            );
        }

        Application.Current!.TryGetResource(
            "plusIcon",
            Application.Current.ActualThemeVariant,
            out object? plus
        );
        StreamGeometry geom = (StreamGeometry)plus!;
        translate.X = Bounds.Width / 2 - 9.0;
        translate.Y = DefaultTrackHeight * ViewModel.Tracks.Count + 8.0;
        scale.ScaleX = 1.5;
        scale.ScaleY = 1.5;
        using (var state1 = context.PushTransform(translate.Value))
        using (var state2 = context.PushTransform(scale.Value)) {
            context.DrawGeometry(foreground, fgPen, geom);
        }
    }
}
