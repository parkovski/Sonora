using System.Runtime.InteropServices;

namespace Sonora.Native;

#region MIDI
[StructLayout(LayoutKind.Sequential)]
public class MidiPortInfo {
    [MarshalAs(UnmanagedType.LPUTF8Str)]
    public required string _name;
    [MarshalAs(UnmanagedType.LPUTF8Str)]
    public required string _id;
    public ulong _number;
    public nint _port;
    public MidiDirection _direction;

    public string Name {
        get => _name;
        set => _name = value;
    }

    public string Id {
        get => _id;
        set => _id = value;
    }

    public ulong Number {
        get => _number;
        set => _number = value;
    }

    public nint Port {
        get => _port;
        set => _port = value;
    }

    public MidiDirection Direction {
        get => _direction;
        set => _direction = value;
    }

    public override string ToString() => Id;
    public override int GetHashCode() => Id.GetHashCode();
    public override bool Equals(object? obj) =>
        obj is MidiPortInfo info && this.Id == info.Id;
}

public enum MidiDirection {
    In,
    Out,
}

[StructLayout(LayoutKind.Sequential)]
public struct UMP {
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
    public uint[] Data;
    public long Timestamp;
}
#endregion

#region Audio devices
public enum ma_device_type {
    Playback = 1,
    Capture = 2,
    Duplex = 3,
    Loopback = 4,
}

public enum ma_format {
    Unknown = 0,
    U8      = 1,
    S16     = 2,
    S24     = 3,
    S32     = 4,
    F32     = 5,
}

[StructLayout(LayoutKind.Sequential)]
public struct ma_device_format {
    public ma_format Format;
    public uint Channels;
    public uint SampleRate;
    public uint Flags;
}
#endregion

#region Patterns
[StructLayout(LayoutKind.Sequential)]
public struct NoteData {
    public uint Start;
    public uint Length;
    public byte Note;
    public byte Channel;
    public byte Velocity;
    public byte _Muted;
    public bool Muted => _Muted != 0;
}
#endregion

public static partial class Native {
#region Startup / Shutdown
    [LibraryImport("Sonora.Native")]
    public static partial void SnrStartup();

    [LibraryImport("Sonora.Native")]
    public static partial void SnrShutdown();
#endregion

#region Logging
    [LibraryImport("Sonora.Native",
                   StringMarshalling = StringMarshalling.Utf8)]
    public static partial void SnrLogTrace(string s);

    [LibraryImport("Sonora.Native",
                   StringMarshalling = StringMarshalling.Utf8)]
    public static partial void SnrLogDebug(string s);

    [LibraryImport("Sonora.Native",
                   StringMarshalling = StringMarshalling.Utf8)]
    public static partial void SnrLogInfo(string s);

    [LibraryImport("Sonora.Native",
                   StringMarshalling = StringMarshalling.Utf8)]
    public static partial void SnrLogWarn(string s);

    [LibraryImport("Sonora.Native",
                   StringMarshalling = StringMarshalling.Utf8)]
    public static partial void SnrLogError(string s);

    [LibraryImport("Sonora.Native",
                   StringMarshalling = StringMarshalling.Utf8)]
    public static partial void SnrLogCritical(string s);
#endregion

#region Wave files
    [LibraryImport("Sonora.Native",
                   StringMarshalling = StringMarshalling.Utf8)]
    public static partial nint SnrWaveNewFromFile(string filename);

    [LibraryImport("Sonora.Native")]
    public static partial void SnrWaveFree(nint wave);

    [LibraryImport("Sonora.Native")]
    public static partial ulong SnrWaveGetFrames(nint wave);

    [LibraryImport("Sonora.Native")]
    public static partial uint SnrWaveGetChannels(nint wave);

    [LibraryImport("Sonora.Native")]
    public static partial ulong SnrWaveReadFrames(
        nint wave,
        [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 2)] float[] data,
        ulong size
    );
#endregion

#region MIDI
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void MidiPortAdded(nint receiver, [In] MidiPortInfo info);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void MidiPortRemoved(nint receiver, [In] MidiPortInfo info);

    [LibraryImport("Sonora.Native")]
    public static partial nint SnrMidiStateNew(
        nint receiver,
        MidiPortAdded added,
        MidiPortRemoved removed
    );

    [LibraryImport("Sonora.Native")]
    public static partial nint SnrMidiStateFree(nint state);

    [LibraryImport("Sonora.Native")]
    public static partial void SnrMidiStateListen(nint state);

    [LibraryImport("Sonora.Native",
                   StringMarshalling = StringMarshalling.Utf8)]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SnrMidiStateOpenPort(
        nint state, MidiDirection direction, string id
    );

    [LibraryImport("Sonora.Native",
                   StringMarshalling = StringMarshalling.Utf8)]
    public static partial void SnrMidiStateClosePort(
        nint state, MidiDirection direction, string id
    );
#endregion

#region Audio session and devices
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    [return: MarshalAs(UnmanagedType.I1)]
    public delegate bool DeviceEnumCallback(
        nint session, ma_device_type type, nint info, nint data
    );

    [LibraryImport("Sonora.Native")]
    public static partial nint
    SnrAudioSessionNew(uint sampleRate, uint frames);

    [LibraryImport("Sonora.Native")]
    public static partial void SnrAudioSessionFree(nint session);

    [LibraryImport("Sonora.Native")]
    public static partial void
    SnrAudioSessionEnumDevices(nint session, DeviceEnumCallback cb, nint data);

    [LibraryImport("Sonora.Native",
                   StringMarshalling = StringMarshalling.Utf8)]
    public static partial string SnrDeviceInfoGetName(nint info);

    [LibraryImport("Sonora.Native")]
    public static partial uint SnrDeviceInfoGetFormatCount(nint info);

    [LibraryImport("Sonora.Native")]
    public static partial void SnrDeviceInfoGetFormat(
        nint info, uint n, out ma_device_format format
    );
#endregion

#region Pattern and pattern selection
    public const byte MaxValidNote = 127;
    public const byte InvalidNote = 0xff;
    public const byte MaxChannel = 15;
    public const byte MaxVelocity = 127;

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void NoteEnumCallback([In] NoteData note, nint userData);

    [LibraryImport("Sonora.Native")]
    public static partial nint SnrPatternNew();

    [LibraryImport("Sonora.Native")]
    public static partial void SnrPatternFree(nint pattern);

    [LibraryImport("Sonora.Native")]
    public static partial void SnrPatternAddNote(nint pattern, NoteData data);

    [LibraryImport("Sonora.Native")]
    public static partial void SnrPatternDeleteNote(nint pattern, uint x, byte y);

    [LibraryImport("Sonora.Native")]
    public static partial NoteData SnrPatternHitTest(nint pattern, uint x, byte y);

    [LibraryImport("Sonora.Native")]
    public static partial void SnrPatternEnumNotes(
        nint pattern, NoteEnumCallback callback, nint userData
    );

    [LibraryImport("Sonora.Native")]
    public static partial void SnrPatternEnumNotesInRect(
        nint pattern, uint x0, uint x1, byte y0, byte y1,
        NoteEnumCallback callback, nint userData
    );

    [LibraryImport("Sonora.Native")]
    public static partial nint SnrPatternSelectionNew(nint pattern);

    [LibraryImport("Sonora.Native")]
    public static partial void SnrPatternSelectionFree(nint selection);

    [LibraryImport("Sonora.Native")]
    public static partial void SnrPatternSelectionEnumNotes(
        nint selection, NoteEnumCallback callback, nint userData
    );

    [LibraryImport("Sonora.Native")]
    public static partial void SnrPatternSelectionAddPoint(
        nint selection, uint x, byte y
    );

    [LibraryImport("Sonora.Native")]
    public static partial void SnrPatternSelectionAddRange(
        nint selection, uint x0, uint x1
    );

    [LibraryImport("Sonora.Native")]
    public static partial void SnrPatternSelectionAddRect(
        nint selection, uint x0, uint x1, byte y0, byte y1
    );

    [LibraryImport("Sonora.Native")]
    public static partial void SnrPatternSelectionMove(
        nint selection, int dx, sbyte dy
    );

    [LibraryImport("Sonora.Native")]
    public static partial void SnrPatternSelectionResize(nint selection, int dx);

    [LibraryImport("Sonora.Native")]
    public static partial void SnrPatternSelectionDeleteNotes(nint selection);
#endregion
}
