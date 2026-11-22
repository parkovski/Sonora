using Avalonia.Controls;
using Sonora.ViewModels;

namespace Sonora.Views;

public partial class MainWindow : Window {
    public MainWindow() {
        InitializeComponent();

        InitView<BrowserView, BrowserViewModel>(browser, new());
    }
}
