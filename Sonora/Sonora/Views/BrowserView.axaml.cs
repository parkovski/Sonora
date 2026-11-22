using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Platform.Storage;

namespace Sonora.Views;

public partial class BrowserView : UserControl {
    public BrowserView() {
        InitializeComponent();
    }

    async void OnPointerPressed(object? sender, PointerPressedEventArgs e) {
        base.OnPointerPressed(e);

        if (sender is not Control control) {
            return;
        }

        if (control.DataContext is string item) {
            var data = new DataTransfer();
            var dataItem = new DataTransferItem();
            var file = await TopLevel.GetTopLevel(this)!
                .StorageProvider
                .TryGetFileFromPathAsync(item);

            if (file is not null) {
                dataItem.Set(DataFormat.File, file);
                data.Add(dataItem);
                await DragDrop.DoDragDropAsync(e, data, DragDropEffects.Copy);
            }
        }
    }
}
