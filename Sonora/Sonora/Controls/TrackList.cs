using System.Globalization;
using Avalonia.Controls;
using Avalonia.Media;

namespace Sonora.Controls;

public class TrackList : Control {
    const int DefaultTrackHeight = 64;

    public TrackList() {
    }

    public override void Render(DrawingContext context) {
        var area = new Rect(0, 0, Bounds.Width, Bounds.Height);
        context.DrawRectangle(Brushes.OrangeRed, null, area);
        var pen = new Pen(Brushes.Red);
        for (int i = 0; i < DefaultTrackHeight * 5; i += DefaultTrackHeight) {
            var text = new FormattedText(
                "Track " + ((i / DefaultTrackHeight) + 1),
                CultureInfo.CurrentCulture,
                FlowDirection.LeftToRight,
                Typeface.Default,
                12,
                Brushes.Black
            );
            context.DrawText(text, new Point(4, i + 4));
            context.DrawLine(pen, new Point(0, i + DefaultTrackHeight), new Point(Bounds.Width, i + DefaultTrackHeight));
        }
    }
}
