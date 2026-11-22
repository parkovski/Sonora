using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Sonora.ViewModels;

public partial class BrowserViewModel : ViewModelBase {
    [ObservableProperty] IList<string> _files;
    [ObservableProperty] string? _selectedFile;
    [ObservableProperty] string _directory;

    public BrowserViewModel() {
        Files = new List<string>();
        this.PropertyChanged += (s, e) => {
            if (e.PropertyName == nameof(Directory)) {
                Files = System.IO.Directory.EnumerateFiles(Directory)
                    .Where(name => name.EndsWith(".wav"))
                    .ToList();
            }
        };

        if (App.Current is not null) {
            Directory = App.Current.Settings.WaveBrowserPath;
        } else {
            Directory = Environment.CurrentDirectory;
        }
    }

    [RelayCommand]
    async Task ChooseDirectory() {
        if (TopLevel?.StorageProvider is { CanPickFolder: true } provider) {
            var folders = await provider.OpenFolderPickerAsync(new());
            if (folders.Count > 0) {
                Directory = folders[0].Path.LocalPath;
                App.Current?.Settings.WaveBrowserPath = Directory;
            }
        }
    }
}
