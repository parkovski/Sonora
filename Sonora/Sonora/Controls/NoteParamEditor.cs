using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Media;
using Sonora.ViewModels;

namespace Sonora.Controls;

public partial class NoteParamEditor : Control {
    private const double PianoWidth = 64;

    private PianoRollViewModel ViewModel => (PianoRollViewModel)DataContext!;

    private double EditorWidth => Bounds.Width - PianoWidth;

    [GeneratedDirectProperty]
    public partial ScrollBar? HScroll { get; set; }

    private IBrush _foregroundBrush;
    private IBrush _backgroundBrush;
    private IBrush _highlightBrush;
    private IBrush _controlBackgroundBrush;
    private Pen _highlightPen;
    private FormattedText _veloText;

    private void GetColInfo(out double colWidth, out int startCol,
                            out double xOffset) {
        colWidth = EditorWidth * PianoRollViewModel.PPQ
            / (ViewModel.HorizontalScale * ViewModel.Length);
        var colsOnScreen = EditorWidth / colWidth;
        var startColDbl = ViewModel.HorizontalOffset
            * (ViewModel.Length / PianoRollViewModel.PPQ - colsOnScreen);
        startCol = (int)Math.Floor(startColDbl);
        xOffset = ((double)startCol - startColDbl) * colWidth;
    }

    [MemberNotNull(nameof(_foregroundBrush), nameof(_backgroundBrush),
                   nameof(_highlightBrush), nameof(_controlBackgroundBrush),
                   nameof(_highlightPen), nameof(_veloText))]
    private void RefreshResources() {
        _foregroundBrush = GetResource<IBrush>("TextControlForeground");
        _backgroundBrush = GetResource<IBrush>("SystemControlHighlightListAccentLowBrush");
        _highlightBrush = GetResource<IBrush>("SystemControlHighlightListAccentHighBrush");
        _controlBackgroundBrush = GetResource<IBrush>("SystemControlBackgroundChromeMediumLowBrush");
        _highlightPen = new Pen(_highlightBrush);
        _veloText = new FormattedText(
            "Velo",
            CultureInfo.CurrentCulture,
            FlowDirection.LeftToRight,
            Typeface.Default,
            12,
            _foregroundBrush

        );
    }

    public NoteParamEditor() {
        RefreshResources();
    }

    private void OnThemeVariantChanged(object? sender, EventArgs e) {
        RefreshResources();
        this.InvalidateVisual();
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e) {
        Application.Current!.ActualThemeVariantChanged += OnThemeVariantChanged;
        //ViewModel.PropertyChanged += OnPropertyChanged;
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e) {
        Application.Current!.ActualThemeVariantChanged -= OnThemeVariantChanged;
        //ViewModel.PropertyChanged -= OnPropertyChanged;
    }

    public override void Render(DrawingContext context) {
        var rc = new Rect(0, 0, Bounds.Width, Bounds.Height);
        context.DrawRectangle(_backgroundBrush, null, rc);

        var rcLeft = new Rect(0, 0, PianoWidth + 1, Bounds.Height);
        context.DrawRectangle(_controlBackgroundBrush, null, rcLeft);

        context.DrawText(_veloText, new(8, 8));

        GetColInfo(out var colWidth, out var startCol, out var xOffset);
        for (int i = startCol; i < ViewModel.Length / PianoRollViewModel.PPQ; ++i) {
            var x = (i + 1 - startCol) * colWidth + xOffset + PianoWidth;
            if (x > Bounds.Width) {
                break;
            }
            context.DrawLine(_highlightPen, new(x, 0), new(x, Bounds.Height));
        }
    }
}
