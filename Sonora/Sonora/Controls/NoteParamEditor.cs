using System.Diagnostics.CodeAnalysis;
using Avalonia.Controls;
using Avalonia.Media;
using Sonora.ViewModels;

namespace Sonora.Controls;

public partial class NoteParamEditor : Control {
    private const double PianoWidth = 64;

    private PianoRollViewModel ViewModel => (PianoRollViewModel)DataContext!;

    [GeneratedDirectProperty]
    public partial ScrollBar? HScroll { get; set; }

    private IBrush _backgroundBrush;
    private IBrush _controlBackgroundBrush;

    [MemberNotNull(nameof(_backgroundBrush), nameof(_controlBackgroundBrush))]
    private void RefreshResources() {
        _backgroundBrush = GetResource<IBrush>("SystemControlHighlightListAccentLowBrush");
        _controlBackgroundBrush = GetResource<IBrush>("SystemControlBackgroundChromeMediumLowBrush");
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

        var rcLeft = new Rect(0, 0, PianoWidth, Bounds.Height);
        context.DrawRectangle(_controlBackgroundBrush, null, rcLeft);
    }
}
