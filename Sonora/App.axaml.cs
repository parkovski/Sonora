using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Sonora.ViewModels;
using Sonora.Views;
using Sonora.Services;
using AvaDevTools;

namespace Sonora;

public partial class App : Application {
    public AppSettings Settings { get; private set; } = new();

    public override void Initialize() {
        Settings = SettingsService.Load();

        AvaloniaXamlLoader.Load(this);

#if DEBUG
        this.AttachAvaDevTools();
#endif
    }

    public override void OnFrameworkInitializationCompleted() {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop) {
            desktop.ShutdownRequested += (s, e) => {
                Log.Debug("Saving settings.");
                SettingsService.Save(Settings);
            };

            desktop.MainWindow = new MainWindow {
                DataContext = new MainViewModel(),
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}
