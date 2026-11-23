using Avalonia.Media;
using System.Collections.Generic;

namespace Sonora.Models;

public enum TrackKind {
    Midi,
    Audio,
    Automation,
}

public class Track {
    public TrackKind Kind { get; set; }

    public string Name { get; set; }

    public bool Grouped { get; set; } = false;

    public uint MixerTrack { get; set; } = 0;

    public Color Color { get; set; } = Color.FromRgb(0xAA, 0xAA, 0xAA);

    public IList<Pattern> Patterns { get; } = new List<Pattern>();

    public Track(TrackKind kind, string name) {
        Kind = kind;
        Name = name;

        Patterns.Add(new(this, "Pattern 1"));
        Patterns.Add(new(this, "Pattern 2"));
        Patterns.Add(new(this, "Pattern 3"));
        Patterns.Add(new(this, "Pattern 4"));
        Patterns.Add(new(this, "Pattern 5"));
    }

    public Track(TrackKind kind, int index)
        : this(kind, "Track " + (index + 1))
    {}
}
