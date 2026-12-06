using Avalonia.Media;

namespace Sonora.Utility;

public static class ColorExtensions {
    public static double RelativeLuminance(this Color color) {
        return
            0.2126 * color.R / 255.0
            + 0.7152 * color.G / 255.0
            + 0.0722 * color.B / 255.0;
    }
}
