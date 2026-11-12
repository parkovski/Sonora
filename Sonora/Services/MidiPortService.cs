using System.Runtime.InteropServices;
using static Sonora.Native.Native;

namespace Sonora.Services;

public class MidiPortChangedEventArgs : EventArgs {
    public required Native.MidiPortInfo Info { get; init; }
}

public class MidiPortService : IDisposable {
    private GCHandle _handle;
    private nint _midiState;
    bool _disposed = false;

    public event EventHandler<MidiPortChangedEventArgs>? PortAdded;
    public event EventHandler<MidiPortChangedEventArgs>? PortRemoved;

    private static void _PortAdded(nint receiver, [In] Native.MidiPortInfo info) {
        GCHandle handle = GCHandle.FromIntPtr(receiver);
        MidiPortService self = (MidiPortService)handle.Target!;
        self.PortAdded?.Invoke(self, new MidiPortChangedEventArgs {
            Info = info,
        });
    }

    private static void _PortRemoved(nint receiver, [In] Native.MidiPortInfo info) {
        GCHandle handle = GCHandle.FromIntPtr(receiver);
        MidiPortService self = (MidiPortService)handle.Target!;
        self.PortRemoved?.Invoke(self, new MidiPortChangedEventArgs {
            Info = info,
        });
    }

    public MidiPortService() {
        _handle = GCHandle.Alloc(this);
        nint receiver = GCHandle.ToIntPtr(_handle);
        _midiState = SnrMidiStateNew(receiver, _PortAdded, _PortRemoved);
    }

    public void Dispose() {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing) {
        if (!_disposed) {
            if (disposing) {
            }
            _handle.Free();
            SnrMidiStateFree(_midiState);
            _disposed = true;
        }
    }

    ~MidiPortService() => Dispose(false);

    public void Listen() {
        SnrMidiStateListen(_midiState);
    }

    public bool OpenPort(Native.MidiDirection dir, string id) {
        return SnrMidiStateOpenPort(_midiState, dir, id);
    }

    public void ClosePort(Native.MidiDirection dir, string id) {
        SnrMidiStateClosePort(_midiState, dir, id);
    }
}
