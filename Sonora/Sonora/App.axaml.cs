global using Avalonia;
global using System;
global using Sonora.Utility;
global using static Sonora.Utility.ViewStatics;

using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using AvaDevTools;
using Sonora.ViewModels;
using Sonora.Views;
using Sonora.Services;

namespace Sonora;

public partial class App : Application {
    public AppSettings Settings { get; init; }

    public static new App? Current => (App?)Application.Current;

    public App() {
        Log.Debug("Loading settings.");
        Settings = SettingsService.Load();
    }

    public override void Initialize() {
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

            desktop.MainWindow = InitView<MainWindow, MainWindowViewModel>(new());
        } else if (ApplicationLifetime is IActivityApplicationLifetime singleViewFactoryApplicationLifetime) {
            singleViewFactoryApplicationLifetime.MainViewFactory = () => {
                return InitView<MainView, MainViewModel>(new());
            };
        } else if (ApplicationLifetime is ISingleViewApplicationLifetime singleViewPlatform) {
            singleViewPlatform.MainView = InitView<MainView, MainViewModel>(new());
        }

        base.OnFrameworkInitializationCompleted();
    }
}
