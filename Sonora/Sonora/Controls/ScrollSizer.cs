using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;

namespace Sonora.Controls;

public class ScrollSizer : Control {
    private bool _pointerOver = false;

    static ScrollSizer() {
    }

    public ScrollSizer() {
        this.Cursor = new Cursor(StandardCursorType.SizeNorthSouth);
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

    protected override void OnPointerEntered(PointerEventArgs e) {
        _pointerOver = true;
        InvalidateVisual();
    }

    protected override void OnPointerExited(PointerEventArgs e) {
        _pointerOver = false;
        InvalidateVisual();
    }

    public override void Render(DrawingContext context) {
        var bgArea = new Rect(0, 0, Bounds.Width, Bounds.Height);
        var sizerArea = new Rect(2, 10, 20, 4);

        var fg = _pointerOver
            ? GetResource<IBrush>("ScrollBarThumbFillPointerOver")
            : GetResource<IBrush>("ScrollBarPanningThumbBackground");

        context.DrawRectangle(
            GetResource<IBrush>("ScrollBarTrackFill"),
            null,
            bgArea
        );
        context.DrawRectangle(fg, null, sizerArea);
    }
}
