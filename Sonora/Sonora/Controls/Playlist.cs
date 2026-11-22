using Avalonia.Controls;
using Avalonia.Media;

namespace Sonora.Controls;

public partial class Playlist : Control {
    public Playlist() {
    }

    public override void Render(DrawingContext context) {
        var rc = new Rect(0, 0, Bounds.Width, Bounds.Height);
        context.DrawRectangle(Brushes.Green, new Pen(Brushes.Blue), rc);
    }
}
