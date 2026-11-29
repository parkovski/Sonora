using Avalonia.Controls;
using Avalonia.Media;

namespace Sonora.Controls;

public class Piano : Control {
    public const double DefaultTrackHeight = 16;
    public const int Tracks = 88;
    private const double DefaultBlackKeyHeight = DefaultTrackHeight;
    private const double DefaultWhiteKeyHeight = 24;
    private const double BlackKeyWidthDifference = 24;

    public Piano() {
    }

    public override void Render(DrawingContext context) {
        var grayPen = new Pen(Brushes.Gray);

        var trackHeight = DefaultTrackHeight;

        for (double y = 0; y < Bounds.Height; y += trackHeight * 12) {
            double yofs = 0;
            for (var i = 0; i < 7; ++i) {
                double height;
                if (i == 0 || i == 3 || i == 4 || i == 6) {
                    height = 1.5 * trackHeight;
                } else {
                    height = 2.0 * trackHeight;
                }
                var rc = new Rect(0, y + yofs, Bounds.Width, height);
                context.DrawRectangle(Brushes.White, grayPen, rc);
                yofs += height;
            }
            for (var i = 0; i < 3; ++i) {
                var rc = new Rect(
                    0,
                    y + (i * 2 + 1) * trackHeight,
                    Bounds.Width - BlackKeyWidthDifference,
                    trackHeight
                );
                context.DrawRectangle(Brushes.Black, null, rc);
            }
            for (var i = 0; i < 2; ++i) {
                var rc = new Rect(
                    0,
                    y + (i * 2 + 8) * trackHeight,
                    Bounds.Width - BlackKeyWidthDifference,
                    trackHeight
                );
                context.DrawRectangle(Brushes.Black, null, rc);
            }
        }
    }
}
