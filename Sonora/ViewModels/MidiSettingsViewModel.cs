using System.Collections.ObjectModel;
using System.Collections.Generic;
using System.Collections.Specialized;
using Sonora.Services;

namespace Sonora.ViewModels;

public class MidiSettingsViewModel : ViewModelBase {
    private MidiPortService _ports;
    private HashSet<string> _activeInputs;
    private HashSet<string> _activeOutputs;
    private bool _disposed;

    public ObservableCollection<MidiPortInfo> Inputs { get; }
    public ObservableCollection<MidiPortInfo> Outputs { get; }

    public ObservableCollection<MidiPortInfo> SelectedInputs { get; }
    public ObservableCollection<MidiPortInfo> SelectedOutputs { get; }

    public MidiSettingsViewModel(MidiPortService ports) {
        _ports = ports;
        _activeInputs = new();
        _activeOutputs = new();
        Inputs = new();
        Outputs = new();
        SelectedInputs = new();
        SelectedOutputs = new();

        LoadPortSettings();

        SelectedInputs.CollectionChanged += (s, e) => {
            switch (e.Action) {
            case NotifyCollectionChangedAction.Add:
                foreach (var item in e.NewItems!) {
                    _activeInputs.Add(((MidiPortInfo)item).Id);
                }
                break;

            case NotifyCollectionChangedAction.Remove:
                foreach (var item in e.OldItems!) {
                    _activeInputs.Remove(((MidiPortInfo)item).Id);
                }
                break;

            case NotifyCollectionChangedAction.Replace:
            case NotifyCollectionChangedAction.Reset:
                foreach (var item in e.OldItems ?? Array.Empty<string>()) {
                    _activeInputs.Remove(((MidiPortInfo)item).Id);
                }
                foreach (var item in e.NewItems ?? Array.Empty<string>()) {
                    _activeInputs.Add(((MidiPortInfo)item).Id);
                }
                break;

            case NotifyCollectionChangedAction.Move:
                break;
            }
        };

        SelectedOutputs.CollectionChanged += (s, e) => {
            switch (e.Action) {
            case NotifyCollectionChangedAction.Add:
                foreach (var item in e.NewItems!) {
                    _activeOutputs.Add(((MidiPortInfo)item).Id);
                }
                break;

            case NotifyCollectionChangedAction.Remove:
                foreach (var item in e.OldItems!) {
                    _activeOutputs.Remove(((MidiPortInfo)item).Id);
                }
                break;

            case NotifyCollectionChangedAction.Replace:
            case NotifyCollectionChangedAction.Reset:
                foreach (var item in e.OldItems ?? Array.Empty<string>()) {
                    _activeOutputs.Remove(((MidiPortInfo)item).Id);
                }
                foreach (var item in e.NewItems ?? Array.Empty<string>()) {
                    _activeOutputs.Add(((MidiPortInfo)item).Id);
                }
                break;

            case NotifyCollectionChangedAction.Move:
                break;
            }
        };

        _ports.PortAdded += (s, e) => {
            // Don't need to lock because the C++ side has locked a mutex
            // already. This is only ok as long as we only touch inputs/outputs
            // when C++ is holding the lock.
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
        };

        _ports.PortRemoved += (s, e) => {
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
        };

        _ports.Listen();
    }

    public void LoadPortSettings() {
        if (Application.Current is null) {
            return;
        }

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

    public void SavePortSettings() {
        if (Application.Current is null) {
            return;
        }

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
