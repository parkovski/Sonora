using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Input;
using System.Collections.Generic;
using System.Globalization;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using Sonora.ViewModels;

namespace Sonora.Controls;

public partial class GridHeader : Control {
    private IList<FormattedText> _numbers;

    private IBrush _foregroundBrush;
    private IBrush _backgroundBrush;

    [GeneratedDirectProperty]
    public partial ScrollBar? HScroll { get; set; }

    private void GenerateNumbers(bool regen) {
        int i;
        if (regen) {
            _numbers.Clear();
            i = 0;
        } else {
            i = _numbers.Count;
        }
        for (; i <= ViewModel.Length / 4 * EditableGridViewModelBase.PPQ; ++i) {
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
                _foregroundBrush
            );
            _numbers.Add(text);
        }
    }

    private EditableGridViewModelBase ViewModel =>
        (EditableGridViewModelBase)DataContext!;

    [MemberNotNull(nameof(_foregroundBrush), nameof(_backgroundBrush))]
    private void RefreshResources() {
        _foregroundBrush = GetResource<IBrush>("TextControlForeground");
        _backgroundBrush = GetResource<IBrush>("SystemControlBackgroundChromeMediumLowBrush");
    }

    private void OnThemeVariantChanged(object? sender, EventArgs e) {
        RefreshResources();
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

    protected override void OnPointerWheelChanged(PointerWheelEventArgs e) {
        if (e.Delta.Y != 0) {
            HScroll?.ZoomAt(e.GetPosition(this).X, -e.Delta.Y);
        } else if (e.Delta.X != 0) {
            HScroll?.ZoomAt(e.GetPosition(this).X, -e.Delta.X);
        }
    }

    public GridHeader() {
        _numbers = new List<FormattedText>();
        this.Loaded += (s, e) => InvalidateVisual();
        RefreshResources();
    }

    public override void Render(DrawingContext context) {
        var bg = new Rect(0, 0, Bounds.Width, Bounds.Height);

        context.DrawRectangle(_backgroundBrush, null, bg);

        var colWidth = Bounds.Width * EditableGridViewModelBase.PPQ
            / (ViewModel.HorizontalScale * ViewModel.Length);
        var colsOnScreen = Bounds.Width / colWidth;
        var startColDbl = ViewModel.HorizontalOffset
            * (ViewModel.Length / EditableGridViewModelBase.PPQ - colsOnScreen);
        int startCol = (int)Math.Floor(startColDbl);
        double xOffset = ((double)startCol - startColDbl) * colWidth;
        for (int i = startCol;
             i <= ViewModel.Length / EditableGridViewModelBase.PPQ;
             ++i
        ) {
            if (i % 4 != 0) {
                continue;
            }

            double y = 2;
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
            if (i % (4 * 4) == 0) {
                y = 0;
            }
            if (colWidth < 16 / 4 && (i % (4 * 4)) != 0) {
                continue;
            }

            context.DrawText(_numbers[i / 4], new Point(x, y));
        }
    }
}
