using System.Collections.Generic;
using Avalonia.Media;
using Sonora.Models;

namespace Sonora.ViewModels;

public class TrackViewModel : ViewModelBase {
    private Track _track;

    public TrackKind Kind => _track.Kind;

    public string Name {
        get => _track.Name;
        set {
            if (_track.Name != value) {
                _track.Name = value;
                this.OnPropertyChanged(nameof(Name));
            }
        }
    }

    private double _scale;
    public double Scale {
        get => _scale;
        set {
            _scale = value;
            this.OnPropertyChanged(nameof(Scale));
        }
    }

    public bool GroupedWithAboveTrack {
        get => _track.Grouped;
        set {
            if (_track.Grouped != value) {
                _track.Grouped = value;
                this.OnPropertyChanged(nameof(GroupedWithAboveTrack));
            }
        }
    }

    public uint MixerTrack {
        get => _track.MixerTrack;
        set {
            if (_track.MixerTrack != value) {
                _track.MixerTrack = value;
                this.OnPropertyChanged(nameof(MixerTrack));
            }
        }
    }

    public Color Color {
        get => _track.Color;
        set {
            if (_track.Color != value) {
                _track.Color = value;
                this.OnPropertyChanged(nameof(Color));
            }
        }
    }

    public Color HighlightColor => Color.FromRgb(0xCC, 0xCC, 0xCC);

    public Color TextColor => Color.FromRgb(0, 0, 0);

    public IList<Pattern> Patterns => _track.Patterns;

    public TrackViewModel(Track track) {
        _track = track;
    }
}
