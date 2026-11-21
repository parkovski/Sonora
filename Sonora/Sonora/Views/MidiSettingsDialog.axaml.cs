using Avalonia.Controls;
using Sonora.ViewModels;

namespace Sonora.Views;

public partial class MidiSettingsDialog : Window {
    public MidiSettingsDialog() {
        InitializeComponent();
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e) {
        if (DataContext is null) {
            return;
        }
        ((MidiSettingsViewModel)DataContext).LoadPortSettings();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e) {
        if (DataContext is null) {
            return;
        }
        ((MidiSettingsViewModel)DataContext).SavePortSettings();
    }
}
