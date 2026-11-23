using System.Collections.Generic;

namespace Sonora.ViewModels;

public class PlaylistViewModel : ViewModelBase {
    public IList<string> Patterns { get; set; } = new[] {
        "Pattern 1", "Pattern 2", "Pattern 3", "Pattern 4"
    };
}
