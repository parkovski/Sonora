using Avalonia.Markup.Xaml;
using Avalonia.Styling;

namespace Sonora.Utility;

public class ThemeSwitchExtension : MarkupExtension {
    public required string Light { get; set; }
    public required string Dark { get; set; }

    public override string ProvideValue(IServiceProvider provider) {
        if (Application.Current!.ActualThemeVariant == ThemeVariant.Dark) {
            return Dark;
        } else {
            return Light;
        }
    }
}
