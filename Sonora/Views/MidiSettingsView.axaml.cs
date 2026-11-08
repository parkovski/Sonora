using Sonora.ViewModels;
using Avalonia.Controls;

namespace Sonora.Views;

public partial class MidiSettingsView : UserControl {
    public MidiSettingsView() {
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
