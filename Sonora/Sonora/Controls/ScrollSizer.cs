using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;

namespace Sonora.Controls;

public class ScrollSizer : Control {
    private const double MinPercentSize = 0.1;
    public const double DefaultPercentSize = 0.25;
    private const double ScrollerMargin = 2.5;

    private bool _pointerOver = false;
    private bool _pointerPressed = false;
    private double _pointerY;
    private double _percentSize = DefaultPercentSize;

    public double PercentSize => _percentSize;

    public event EventHandler<ResizeEventArgs>? ScrollResized;

    public void SetSize(double percent) {
        _percentSize = percent;
        InvalidateVisual();
    }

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

    protected override void OnPointerPressed(PointerPressedEventArgs e) {
        if (e.Properties.IsMiddleButtonPressed) {
            _percentSize = DefaultPercentSize;
            ScrollResized?.Invoke(
                this,
                new ResizeEventArgs {
                    PercentOffset = 0,
                    PercentSize = _percentSize,
                }
            );
            InvalidateVisual();
        } else if (e.Properties.IsLeftButtonPressed) {
            _pointerPressed = true;
            _pointerY = e.GetPosition(relativeTo: this).Y;
            InvalidateVisual();
        }
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e) {
        _pointerPressed = false;
        InvalidateVisual();
    }

    protected override void OnPointerMoved(PointerEventArgs e) {
        if (_pointerPressed) {
            var delta = _pointerY - e.GetPosition(relativeTo: this).Y;
            _pointerY -= delta;
            _percentSize += delta * .0125;
            if (_percentSize < MinPercentSize) {
                _percentSize = MinPercentSize;
            } else if (_percentSize > 1.0) {
                _percentSize = 1.0;
            }
            ScrollResized?.Invoke(
                this,
                new ResizeEventArgs {
                    PercentOffset = 0,
                    PercentSize = _percentSize,
                }
            );
            InvalidateVisual();
        }
    }

    public override void Render(DrawingContext context) {
        var bgArea = new Rect(0, 0, Bounds.Width, Bounds.Height);
        var height = (Bounds.Height - ScrollerMargin * 2) * _percentSize;
        var sizerArea = new Rect(
            ScrollerMargin,
            (Bounds.Height - height) * 0.5,
            Bounds.Width - ScrollerMargin * 2,
            height
        );

        IBrush fg;
        if (_pointerPressed) {
            fg = GetResource<IBrush>("ScrollBarThumbFillPressed");
        } else if (_pointerOver) {
            fg = GetResource<IBrush>("ScrollBarThumbFillPointerOver");
        } else {
            fg = new SolidColorBrush(
                GetResource<Color>("ScrollBarThumbBackgroundColor")
            );
        }

        context.DrawRectangle(
            GetResource<IBrush>("ScrollBarTrackFill"),
            null,
            bgArea
        );
        context.DrawRectangle(fg, null, sizerArea);
    }
}
