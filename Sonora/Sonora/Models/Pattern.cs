namespace Sonora.Models;

public class MidiData {
}

public class AutomationData {
}

public class AudioData {
}

public union PatternData(MidiData, AutomationData, AudioData);

public class Pattern {
    public Track Track { get; set; }

    public string Name { get; set; }

    public PatternData Data { get; set; }

    public Pattern(Track track, string name) {
        Track = track;
        Name = name;
    }
}
