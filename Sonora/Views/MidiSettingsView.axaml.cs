using Sonora.ViewModels;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Styling;
using Avalonia.VisualTree;

namespace Sonora.Views;

public partial class MidiSettingsView : UserControl {
    public MidiSettingsView() {
        InitializeComponent();
    }

    public void SetupItemStyles() {
        foreach (var item in midiInListBox.Items) {
            var container = midiInListBox.ContainerFromItem(item);
            TextBlock? textBlock = null;
            if (container is ListBoxItem listBoxItem) {
                textBlock = listBoxItem.FindDescendantOfType<TextBlock>();
                if (((MidiSettingsViewModel)DataContext!)
                    .HasActiveInput(textBlock!.Text!)) {
                    textBlock.Classes.Add("portEnabled");
                }
            }
        }

        foreach (var item in midiOutListBox.Items) {
            var container = midiOutListBox.ContainerFromItem(item);
            TextBlock? textBlock = null;
            if (container is ListBoxItem listBoxItem) {
                textBlock = listBoxItem.FindDescendantOfType<TextBlock>();
                if (((MidiSettingsViewModel)DataContext!)
                    .HasActiveOutput(textBlock!.Text!)) {
                    textBlock.Classes.Add("portEnabled");
                }
            }
        }
    }

    protected override void OnLoaded(RoutedEventArgs e) {
        SetupItemStyles();
        ((MidiSettingsViewModel)DataContext!).PropertyChanged += (s, e) => {
            if (e.PropertyName == "IsInputEnabled") {
                var vm = (MidiSettingsViewModel)s!;
                TextBlock? textBlock = null;
                var container = midiInListBox.ContainerFromItem(midiInListBox.SelectedItem);
                if (container is ListBoxItem listBoxItem) {
                    textBlock = listBoxItem.FindDescendantOfType<TextBlock>();
                }
                if (vm.IsInputEnabled) {
                    textBlock?.Classes.Add("portEnabled");
                } else {
                    textBlock?.Classes.Remove("portEnabled");
                }
            } else if (e.PropertyName == "IsOutputEnabled") {
                var vm = (MidiSettingsViewModel)s!;
                TextBlock? textBlock = null;
                var container = midiOutListBox.ContainerFromItem(midiOutListBox.SelectedItem);
                if (container is ListBoxItem listBoxItem) {
                    textBlock = listBoxItem.FindDescendantOfType<TextBlock>();
                }
                if (vm.IsOutputEnabled) {
                    textBlock?.Classes.Add("portEnabled");
                } else {
                    textBlock?.Classes.Remove("portEnabled");
                }
            }
        };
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
