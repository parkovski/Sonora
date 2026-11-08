using System.Collections.ObjectModel;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Threading;
using Sonora.Services;

namespace Sonora.ViewModels;

public class MidiSettingsViewModel : ViewModelBase {
    private MidiPortService _ports;
    private HashSet<string> _activeInputs;
    private HashSet<string> _activeOutputs;
    private Lock _lock;

    // These are OneWay bindings and must be protected by the lock.
    public ObservableCollection<MidiPortInfo> Inputs { get; }
    public ObservableCollection<MidiPortInfo> Outputs { get; }

    // Note, these are updated by the UI and therefore are not locked when
    // being accessed.
    public ObservableCollection<MidiPortInfo> SelectedInputs { get; }
    public ObservableCollection<MidiPortInfo> SelectedOutputs { get; }

    public MidiSettingsViewModel(MidiPortService ports) {
        _ports = ports;
        _activeInputs = new();
        _activeOutputs = new();
        _lock = new();
        Inputs = new();
        Outputs = new();
        SelectedInputs = new();
        SelectedOutputs = new();

        LoadPortSettings();

        SelectedInputs.CollectionChanged += (s, e) => {
            switch (e.Action) {
            case NotifyCollectionChangedAction.Add:
                lock (_lock) {
                    foreach (var item in e.NewItems ?? Array.Empty<object>()) {
                        _activeInputs.Add(((MidiPortInfo)item).Id);
                    }
                }
                break;

            case NotifyCollectionChangedAction.Remove:
                lock (_lock) {
                    foreach (var item in e.OldItems ?? Array.Empty<object>()) {
                        _activeInputs.Remove(((MidiPortInfo)item).Id);
                    }
                }
                break;

            case NotifyCollectionChangedAction.Replace:
            case NotifyCollectionChangedAction.Reset:
                lock (_lock) {
                    foreach (var item in e.OldItems ?? Array.Empty<object>()) {
                        _activeInputs.Remove(((MidiPortInfo)item).Id);
                    }
                    foreach (var item in e.NewItems ?? Array.Empty<object>()) {
                        _activeInputs.Add(((MidiPortInfo)item).Id);
                    }
                }
                break;

            case NotifyCollectionChangedAction.Move:
                break;
            }
        };

        SelectedOutputs.CollectionChanged += (s, e) => {
            switch (e.Action) {
            case NotifyCollectionChangedAction.Add:
                lock (_lock) {
                    foreach (var item in e.NewItems ?? Array.Empty<object>()) {
                        _activeOutputs.Add(((MidiPortInfo)item).Id);
                    }
                }
                break;

            case NotifyCollectionChangedAction.Remove:
                lock (_lock) {
                    foreach (var item in e.OldItems ?? Array.Empty<object>()) {
                        _activeOutputs.Remove(((MidiPortInfo)item).Id);
                    }
                }
                break;

            case NotifyCollectionChangedAction.Replace:
            case NotifyCollectionChangedAction.Reset:
                lock (_lock) {
                    foreach (var item in e.OldItems ?? Array.Empty<object>()) {
                        _activeOutputs.Remove(((MidiPortInfo)item).Id);
                    }
                    foreach (var item in e.NewItems ?? Array.Empty<object>()) {
                        _activeOutputs.Add(((MidiPortInfo)item).Id);
                    }
                }
                break;

            case NotifyCollectionChangedAction.Move:
                break;
            }
        };

        _ports.PortAdded += (s, e) => {
            lock (_lock) {
                if (e.Info.Direction == MidiDirection.In) {
                    Inputs.Add(e.Info);
                    if (_activeInputs.Contains(e.Info.Id)) {
                        SelectedInputs.Add(e.Info);
                    }
                } else {
                    Outputs.Add(e.Info);
                    if (_activeOutputs.Contains(e.Info.Id)) {
                        SelectedOutputs.Add(e.Info);
                    }
                }
            }
        };

        _ports.PortRemoved += (s, e) => {
            lock (_lock) {
                if (e.Info.Direction == MidiDirection.In) {
                    for (int i = 0; i < Inputs.Count; ++i) {
                        if (Inputs[i].Id == e.Info.Id) {
                            Inputs.RemoveAt(i);
                            break;
                        }
                    }
                } else {
                    for (int i = 0; i < Outputs.Count; ++i) {
                        if (Outputs[i].Id == e.Info.Id) {
                            Outputs.RemoveAt(i);
                            break;
                        }
                    }
                }
            }
        };

        _ports.Listen();
    }

    public void LoadPortSettings() {
        if (Application.Current is null) {
            return;
        }

        lock(_lock) {
            _activeInputs.Clear();
            _activeOutputs.Clear();

            var app = (App)Application.Current;
            if (app.Settings.MidiInputs is not null) {
                foreach (var inp in app.Settings.MidiInputs) {
                    _activeInputs.Add(inp);
                }
            }
            if (app.Settings.MidiOutputs is not null) {
                foreach (var outp in app.Settings.MidiOutputs) {
                    _activeOutputs.Add(outp);
                }
            }
        }
    }

    public void SavePortSettings() {
        if (Application.Current is null) {
            return;
        }

        lock(_lock) {
            var app = (App)Application.Current;
            if (app.Settings.MidiInputs is null) {
                app.Settings.MidiInputs = new List<string>();
            }
            if (app.Settings.MidiOutputs is null) {
                app.Settings.MidiOutputs = new List<string>();
            }

            foreach (var inp in app.Settings.MidiInputs) {
                _activeInputs.Add(inp);
            }
            app.Settings.MidiInputs.Clear();
            foreach (var inp in _activeInputs) {
                app.Settings.MidiInputs.Add(inp);
            }

            foreach (var outp in app.Settings.MidiOutputs) {
                _activeOutputs.Add(outp);
            }
            app.Settings.MidiOutputs.Clear();
            foreach (var outp in _activeOutputs) {
                app.Settings.MidiOutputs.Add(outp);
            }
        }
    }
}
