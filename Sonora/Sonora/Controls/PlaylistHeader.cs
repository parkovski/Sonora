using Avalonia.Controls;
using Avalonia.Media;
using System.Globalization;

namespace Sonora.Controls;

public class PlaylistHeader : Control {
    public override void Render(DrawingContext context) {
        var bg = new Rect(0, 0, Bounds.Width, Bounds.Height);

        context.DrawRectangle(
            GetResource<IBrush>("SystemControlBackgroundChromeMediumLowBrush"),
            null,
            bg
        );

        for (int i = 0; i * 20 < Bounds.Width; ++i) {
            double fontSize = 8;
            double y = 4;
            double x = i * 20 - 3;
            if (i == 0) {
                x += 3;
            }
            if (i % 4 == 0) {
                fontSize = 10;
                y = 2;
            }
            var text = new FormattedText(
                i.ToString(),
                CultureInfo.CurrentCulture,
                FlowDirection.LeftToRight,
                Typeface.Default,
                fontSize,
                Brushes.White
            );

            context.DrawText(text, new Point(x, y));
        }
    }
}
