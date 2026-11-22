using Avalonia.Controls;
using Avalonia.Media;

namespace Sonora.Controls;

public class PianoRoll : Control {
    public PianoRoll() {
    }

    public override void Render(DrawingContext context) {
        var rc = new Rect(0, 0, Bounds.Width, Bounds.Height);
        context.DrawRectangle(Brushes.Red, new Pen(Brushes.Yellow), rc);
    }
}
