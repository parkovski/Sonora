using System.Collections.Generic;
using Sonora.Models;

namespace Sonora.ViewModels;

public class PlaylistViewModel : ViewModelBase {
    private const int DefaultLength = 64;

    public IList<TrackViewModel> Tracks { get; init; } = new List<TrackViewModel>() {
        new(new(TrackKind.Midi, 0)),
        new(new(TrackKind.Midi, 1)),
        new(new(TrackKind.Automation, 2)),
        new(new(TrackKind.Automation, 3)),
        new(new(TrackKind.Audio, 4)),
    };

    private int _selectedIndex = -1;
    public int SelectedIndex {
        get => _selectedIndex;
        set {
            _selectedIndex = value;
            this.OnPropertyChanged(nameof(SelectedIndex));
            this.OnPropertyChanged(nameof(SelectedTrack));
        }
    }

    public TrackViewModel? SelectedTrack =>
        SelectedIndex == -1 ? null : Tracks[SelectedIndex];

    private double _hscale;
    public double HorizontalScale {
        get => _hscale;
        set {
            _hscale = value;
            this.OnPropertyChanged(nameof(HorizontalScale));
        }
    }

    private double _hoffset;
    public double HorizontalOffset {
        get => _hoffset;
        set {
            _hoffset = value;
            this.OnPropertyChanged(nameof(HorizontalOffset));
        }
    }

    private double _vscale;
    public double VerticalScale {
        get => _vscale;
        set {
            _vscale = value;
            this.OnPropertyChanged(nameof(VerticalScale));
        }
    }

    private double _voffset;
    public double VerticalOffset {
        get => _voffset;
        set {
            _voffset = value;
            this.OnPropertyChanged(nameof(VerticalOffset));
        }
    }

    private int _length;
    public int Length {
        get => _length;
        set {
            _length = value;
            this.OnPropertyChanged(nameof(Length));
        }
    }

    public PlaylistViewModel() {
        SelectedIndex = 0;
        Length = DefaultLength;
    }
}
