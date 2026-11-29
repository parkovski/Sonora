using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Data;
using System.ComponentModel;
using System.Globalization;
using System.Collections.Generic;
using Sonora.ViewModels;

namespace Sonora.Controls;

public class PlaylistHeader : Control {
    private IList<FormattedText> _numbers;

    private void GenerateNumbers(bool regen) {
        int i;
        if (regen) {
            _numbers.Clear();
            i = 0;
        } else {
            i = _numbers.Count;
        }
        var fg = GetResource<IBrush>("TextControlForeground");
        for (; i <= ViewModel.Length; ++i) {
            double fontSize = 8;
            if (i % 4 == 0) {
                fontSize = 10;
            }
            var text = new FormattedText(
                (i + 1).ToString(),
                CultureInfo.CurrentCulture,
                FlowDirection.LeftToRight,
                Typeface.Default,
                fontSize,
                fg
            );
            _numbers.Add(text);
        }
    }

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
        GenerateNumbers(regen: true);
        this.InvalidateVisual();
    }

    private void OnPropertyChanged(object? sender, PropertyChangedEventArgs e) {
        if (e.PropertyName == nameof(ViewModel.HorizontalScale)
            || e.PropertyName == nameof(ViewModel.HorizontalOffset)) {
            InvalidateVisual();
        } else if (e.PropertyName == nameof(ViewModel.Length)) {
            GenerateNumbers(regen: false);
        }
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e) {
        GenerateNumbers(regen: true);
        Application.Current!.ActualThemeVariantChanged += OnThemeVariantChanged;
        ViewModel.PropertyChanged += OnPropertyChanged;
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e) {
        Application.Current!.ActualThemeVariantChanged -= OnThemeVariantChanged;
        ViewModel.PropertyChanged -= OnPropertyChanged;
    }

    public PlaylistHeader() {
        _numbers = new List<FormattedText>();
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

        var colWidth = Bounds.Width
            / (ViewModel.HorizontalScale * ViewModel.Length);
        var colsOnScreen = Bounds.Width / colWidth;
        var startColDbl = ViewModel.HorizontalOffset * (ViewModel.Length - colsOnScreen);
        int startCol = (int)Math.Floor(startColDbl);
        double xOffset = ((double)startCol - startColDbl) * colWidth;
        for (int i = startCol; i <= ViewModel.Length; ++i) {
            double y = 4;
            double x = (i - startCol) * colWidth + xOffset - 4;
            if (x > Bounds.Width - 8) {
                break;
            }
            if (x < -4) {
                continue;
            }
            if (x <= 4) {
                x += 4;
            }
            if (i % 4 == 0) {
                y = 2;
            }
            if (colWidth < 16 && (i % 4) != 0) {
                continue;
            }

            context.DrawText(_numbers[i], new Point(x, y));
        }
    }
}
