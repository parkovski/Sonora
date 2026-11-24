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

    private string BaseName() {
        switch (Kind) {
        case TrackKind.Midi:
            return "Pattern";
        case TrackKind.Audio:
            return "Audio";
        case TrackKind.Automation:
            return "Automation";
        default:
            return "Error";
        }
    }

    public Track(TrackKind kind, string name) {
        Kind = kind;
        Name = name;

        var baseName = BaseName();
        Patterns.Add(new(this, baseName + " 1"));
        Patterns.Add(new(this, baseName + " 2"));
        Patterns.Add(new(this, baseName + " 3"));
        Patterns.Add(new(this, baseName + " 4"));
        Patterns.Add(new(this, baseName + " 5"));
    }

    public Track(TrackKind kind, int index)
        : this(kind, "Track " + (index + 1))
    {}
}
