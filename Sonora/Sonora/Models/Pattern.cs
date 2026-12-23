using System.Collections.Generic;
using System.Runtime.InteropServices;
using Sonora.Native;
using static Sonora.Native.Native;

namespace Sonora.Models;

public class PatternSelection : IDisposable {
    bool _disposed = false;
    nint _nativeHandle;

    public PatternSelection(Pattern pattern) {
        _nativeHandle = SnrPatternSelectionNew(pattern.NativeHandle);
    }

    ~PatternSelection() => Dispose(false);

    public void Dispose() {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected void Dispose(bool disposing) {
        if (!_disposed) {
            if (disposing) {
            }
            SnrPatternSelectionFree(_nativeHandle);
            _disposed = true;
        }
    }

    public void ForEachNote(Action<NoteData> action) {
        var handle = GCHandle.Alloc(action);
        nint pAction = GCHandle.ToIntPtr(handle);
        try {
            SnrPatternSelectionEnumNotes(_nativeHandle, (note, data) => {
                var handle = GCHandle.FromIntPtr(data);
                var action = (Action<NoteData>)handle.Target!;
                action(note);
            }, pAction);
        } finally {
            handle.Free();
        }
    }

    public IList<NoteData> GetNotes() {
        var notes = new List<NoteData>();
        ForEachNote(note => notes.Add(note));
        return notes;
    }

    public void AddPoint(uint x, byte y) {
        SnrPatternSelectionAddPoint(_nativeHandle, x, y);
    }

    public void AddRange(uint x0, uint x1) {
        SnrPatternSelectionAddRange(_nativeHandle, x0, x1);
    }

    public void AddRect(uint x0, uint x1, byte y0, byte y1) {
        SnrPatternSelectionAddRect(_nativeHandle, x0, x1, y0, y1);
    }

    public void Move(int dx, sbyte dy) {
        SnrPatternSelectionMove(_nativeHandle, dx, dy);
    }

    void Resize(int dx) {
        SnrPatternSelectionResize(_nativeHandle, dx);
    }

    void DeleteNotes() {
        SnrPatternSelectionDeleteNotes(_nativeHandle);
    }
}

public class Pattern : IDisposable {
    private bool _disposed = false;
    private nint _nativeHandle;

    public Track Track { get; set; }

    public string Name { get; set; }

    public nint NativeHandle => _nativeHandle;

    public Pattern(Track track, string name) {
        Track = track;
        Name = name;

        _nativeHandle = SnrPatternNew();
        var note = new NoteData {
            Start = 0,
            Length = ViewModels.PianoRollViewModel.PPQ * 2,
            Note = 20,
            Channel = 0,
            Velocity = 100,
            _Muted = 0,
        };
        SnrPatternAddNote(_nativeHandle, note);

        note = new NoteData {
            Start = ViewModels.PianoRollViewModel.PPQ * 8,
            Length = ViewModels.PianoRollViewModel.PPQ * 2,
            Note = 20,
            Channel = 0,
            Velocity = 100,
            _Muted = 0,
        };
        SnrPatternAddNote(_nativeHandle, note);
    }

    ~Pattern() => Dispose(false);

    public void Dispose() {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing) {
        if (!_disposed) {
            if (disposing) {
            }
            SnrPatternFree(_nativeHandle);
            _disposed = true;
        }
    }

    public void ForEachNote(Action<NoteData> action) {
        var handle = GCHandle.Alloc(action);
        nint pAction = GCHandle.ToIntPtr(handle);
        try {
            SnrPatternEnumNotes(_nativeHandle, (note, data) => {
                var handle = GCHandle.FromIntPtr(data);
                var action = (Action<NoteData>)handle.Target!;
                action(note);
            }, pAction);
        } finally {
            handle.Free();
        }
    }

    public void ForEachNoteInRect(uint x0, uint x1, byte y0, byte y1,
                                  Action<NoteData> action) {
        var handle = GCHandle.Alloc(action);
        nint pAction = GCHandle.ToIntPtr(handle);
        try {
            SnrPatternEnumNotesInRect(_nativeHandle, x0, x1, y0, y1,
                                      (note, data) => {
                var handle = GCHandle.FromIntPtr(data);
                var action = (Action<NoteData>)handle.Target!;
                action(note);
            }, pAction);
        } finally {
            handle.Free();
        }
    }

    public IList<NoteData> GetNotes() {
        var notes = new List<NoteData>();
        ForEachNote(note => notes.Add(note));
        return notes;
    }

    public NoteData? HitTest(uint x, byte y) {
        var result = SnrPatternHitTest(_nativeHandle, x, y);
        if (result.Note == InvalidNote) {
            return null;
        }
        return result;
    }

    public void DeleteNote(uint x, byte y) {
        SnrPatternDeleteNote(_nativeHandle, x, y);
    }

    public void AddNote(NoteData data) {
        SnrPatternAddNote(_nativeHandle, data);
    }
}
