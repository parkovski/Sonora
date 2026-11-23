using System.Collections.Generic;
using Sonora.Models;

namespace Sonora.ViewModels;

public class PlaylistViewModel : ViewModelBase {
    public IList<TrackViewModel> Tracks { get; init; } = new List<TrackViewModel>() {
        new(new(TrackKind.Midi, 0)),
        new(new(TrackKind.Midi, 1)),
        new(new(TrackKind.Automation, 2)),
        new(new(TrackKind.Automation, 3)),
        new(new(TrackKind.Audio, 4)),
    };

    public TrackViewModel SelectedTrack { get; set; }

    public PlaylistViewModel() {
        SelectedTrack = Tracks[0];
    }
}
