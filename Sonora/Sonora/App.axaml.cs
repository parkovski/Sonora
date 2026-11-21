global using Avalonia;
global using System;

using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using AvaDevTools;
using Sonora.ViewModels;
using Sonora.Views;
using Sonora.Services;
using Sonora.Utility;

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

            desktop.MainWindow = new MainWindow();
            desktop.MainWindow.DataContext = new MainViewModel() {
                View = desktop.MainWindow
            };
        } else if (ApplicationLifetime is IActivityApplicationLifetime singleViewFactoryApplicationLifetime) {
            singleViewFactoryApplicationLifetime.MainViewFactory = () => {
                var view = new MainView();
                view.DataContext = new MainViewModel() {
                    View = view
                };
                return view;
            };
        } else if (ApplicationLifetime is ISingleViewApplicationLifetime singleViewPlatform) {
            singleViewPlatform.MainView = new MainView();
            singleViewPlatform.MainView.DataContext = new MainViewModel() {
                View = singleViewPlatform.MainView
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}
