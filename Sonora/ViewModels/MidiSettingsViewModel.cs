using System.Collections.ObjectModel;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Threading;
using Sonora.Services;
using Avalonia.Threading;

namespace Sonora.ViewModels;

public class MidiSettingsViewModel : ViewModelBase {
    private MidiPortService _ports;
    private Lock _lock;
    private HashSet<string> _activeInputs;
    private HashSet<string> _activeOutputs;

    // These are OneWay bindings and must be protected by the lock.
    public ObservableCollection<MidiPortInfo> Inputs { get; }
    public ObservableCollection<MidiPortInfo> Outputs { get; }

    // Note, these are updated by the UI and therefore are not locked when
    // being accessed.
    public ObservableCollection<MidiPortInfo> SelectedInputs { get; }
    public ObservableCollection<MidiPortInfo> SelectedOutputs { get; }

    public MidiSettingsViewModel(MidiPortService ports) {
        _ports = ports;
        _lock = new();
        _activeInputs = new();
        _activeOutputs = new();
        Inputs = new();
        Outputs = new();
        SelectedInputs = new();
        SelectedOutputs = new();

        LoadPortSettings();

        var findInput = (MidiPortInfo info) => {
            for (int i = 0; i < Inputs.Count; ++i) {
                if (info.Id == Inputs[i].Id) {
                    return i;
                }
            }
            return -1;
        };

        var findOutput = (MidiPortInfo info) => {
            for (int i = 0; i < Outputs.Count; ++i) {
                if (info.Id == Outputs[i].Id) {
                    return i;
                }
            }
            return -1;
        };

        SelectedInputs.CollectionChanged += (s, e) => {
            lock (_lock) {
                switch (e.Action) {
                case NotifyCollectionChangedAction.Add:
                    foreach (var item in e.NewItems ?? Array.Empty<object>()) {
                        _activeInputs.Add(((MidiPortInfo)item).Id);
                    }
                    break;

                case NotifyCollectionChangedAction.Remove:
                    foreach (var item in e.OldItems ?? Array.Empty<object>()) {
                        if (findInput((MidiPortInfo)item) != -1) {
                            // It still exists in Inputs, meaning the user
                            // deselected it. If it doesn't exist in Inputs,
                            // that means the port is being removed but should
                            // still be remembered.
                            _activeInputs.Remove(((MidiPortInfo)item).Id);
                        }
                    }
                    break;

                case NotifyCollectionChangedAction.Replace:
                    foreach (var item in e.OldItems ?? Array.Empty<object>()) {
                        if (findInput((MidiPortInfo)item) != -1) {
                            _activeInputs.Remove(((MidiPortInfo)item).Id);
                        }
                    }
                    foreach (var item in e.NewItems ?? Array.Empty<object>()) {
                        _activeInputs.Add(((MidiPortInfo)item).Id);
                    }
                    break;

                case NotifyCollectionChangedAction.Reset:
                case NotifyCollectionChangedAction.Move:
                    break;
                }
            }
        };

        SelectedOutputs.CollectionChanged += (s, e) => {
            lock (_lock) {
                switch (e.Action) {
                case NotifyCollectionChangedAction.Add:
                    foreach (var item in e.NewItems ?? Array.Empty<object>()) {
                        _activeOutputs.Add(((MidiPortInfo)item).Id);
                    }
                    break;

                case NotifyCollectionChangedAction.Remove:
                    foreach (var item in e.OldItems ?? Array.Empty<object>()) {
                        if (findOutput((MidiPortInfo)item) != -1) {
                            // It still exists in Outputs, meaning the user
                            // deselected it. If it doesn't exist in Outputs,
                            // that means the port is being removed but should
                            // still be remembered.
                            _activeOutputs.Remove(((MidiPortInfo)item).Id);
                        }
                    }
                    break;

                case NotifyCollectionChangedAction.Replace:
                    foreach (var item in e.OldItems ?? Array.Empty<object>()) {
                        if (findOutput((MidiPortInfo)item) != -1) {
                            _activeOutputs.Remove(((MidiPortInfo)item).Id);
                        }
                    }
                    foreach (var item in e.NewItems ?? Array.Empty<object>()) {
                        _activeOutputs.Add(((MidiPortInfo)item).Id);
                    }
                    break;

                case NotifyCollectionChangedAction.Reset:
                case NotifyCollectionChangedAction.Move:
                    break;
                }
            }
        };

        _ports.PortAdded += (s, e) => {
            if (e.Info.Direction == MidiDirection.In) {
                Dispatcher.UIThread.Post(() => {
                    lock (_lock) {
                        Inputs.Add(e.Info);
                        if (_activeInputs.Contains(e.Info.Id)) {
                            SelectedInputs.Add(e.Info);
                        }
                    }
                });
            } else {
                Dispatcher.UIThread.Post(() => {
                    lock (_lock) {
                        Outputs.Add(e.Info);
                        if (_activeOutputs.Contains(e.Info.Id)) {
                            SelectedOutputs.Add(e.Info);
                        }
                    }
                });
            }
        };

        _ports.PortRemoved += (s, e) => {
            if (e.Info.Direction == MidiDirection.In) {
                Dispatcher.UIThread.Post(() => {
                    lock (_lock) {
                        int i = 0;
                        while (i < Inputs.Count) {
                            if (Inputs[i].Id == e.Info.Id) {
                                Inputs.RemoveAt(i);
                                break;
                            } else {
                                ++i;
                            }
                        }
                    }
                });
            } else {
                Dispatcher.UIThread.Post(() => {
                    lock (_lock) {
                        int i = 0;
                        while (i < Outputs.Count) {
                            if (Outputs[i].Id == e.Info.Id) {
                                Outputs.RemoveAt(i);
                                break;
                            } else {
                                ++i;
                            }
                        }
                    }
                });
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
            foreach (var inp in app.Settings.MidiInputs) {
                _activeInputs.Add(inp);
            }
            foreach (var outp in app.Settings.MidiOutputs) {
                _activeOutputs.Add(outp);
            }
        }
    }

    public void SavePortSettings() {
        if (Application.Current is null) {
            return;
        }

        lock(_lock) {
            var app = (App)Application.Current;

            app.Settings.MidiInputs.Clear();
            foreach (var inp in _activeInputs) {
                app.Settings.MidiInputs.Add(inp);
            }

            app.Settings.MidiOutputs.Clear();
            foreach (var outp in _activeOutputs) {
                app.Settings.MidiOutputs.Add(outp);
            }
        }
    }
}
