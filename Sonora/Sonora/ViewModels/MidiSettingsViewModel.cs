using System.Collections.ObjectModel;
using System.Collections.Generic;
using System.Threading;
using System.ComponentModel;
using Avalonia.Threading;
using Sonora.Services;
using Sonora.Native;

namespace Sonora.ViewModels;

public class MidiPortActiveInfo {
    public MidiPortInfo PortInfo { get; set; }
    public bool Active { get; set; }

    public MidiPortActiveInfo(MidiPortInfo info) {
        PortInfo = info;
    }
}

public partial class MidiSettingsViewModel : ViewModelBase {
    private MidiPortService _ports;
    private Lock _lock;
    private HashSet<string> _activeInputs;
    private HashSet<string> _activeOutputs;

    // These are OneWay bindings and must be protected by the lock.
    public ObservableCollection<MidiPortActiveInfo> Inputs { get; }
    public ObservableCollection<MidiPortActiveInfo> Outputs { get; }

    private MidiPortActiveInfo? _selectedInput;
    public MidiPortActiveInfo? SelectedInput {
        get => _selectedInput;
        set {
            if (_selectedInput != value) {
                _selectedInput = value;
                OnPropertyChanged(
                    new PropertyChangedEventArgs(nameof(SelectedInput))
                );
                IsInputEnabled = _activeInputs.Contains(value!.PortInfo.Id);
            }
        }
    }

    private MidiPortActiveInfo? _selectedOutput;
    public MidiPortActiveInfo? SelectedOutput {
        get => _selectedOutput;
        set {
            if (_selectedOutput != value) {
                _selectedOutput = value;
                OnPropertyChanged(
                    new PropertyChangedEventArgs(nameof(SelectedOutput))
                );
                IsOutputEnabled = _activeOutputs.Contains(value!.PortInfo.Id);
            }
        }
    }

    private bool _isInputEnabled;
    public bool IsInputEnabled {
        get => _isInputEnabled;
        set {
            _isInputEnabled = value;
            lock(_lock) {
                MidiPortActiveInfo? info = null;
                foreach (var inp in Inputs) {
                    if (inp.PortInfo.Id == SelectedInput!.PortInfo.Id) {
                        info = inp;
                        break;
                    }
                }
                if (value) {
                    _activeInputs.Add(SelectedInput!.PortInfo.Id);
                    if (info is not null) {
                        info.Active = true;
                    }
                } else {
                    _activeInputs.Remove(SelectedInput!.PortInfo.Id);
                    if (info is not null) {
                        info.Active = false;
                    }
                }
            }
            // Always update this property, because it can be set to the same
            // value by clicking a different item in the list box.
            OnPropertyChanged(
                new PropertyChangedEventArgs(nameof(IsInputEnabled))
            );
        }
    }

    private bool _isOutputEnabled;
    public bool IsOutputEnabled {
        get => _isOutputEnabled;
        set {
            _isOutputEnabled = value;
            lock(_lock) {
                MidiPortActiveInfo? info = null;
                foreach (var outp in Outputs) {
                    if (outp.PortInfo.Id == SelectedInput!.PortInfo.Id) {
                        info = outp;
                        break;
                    }
                }
                if (value) {
                    _activeOutputs.Add(SelectedOutput!.PortInfo.Id);
                    if (info is not null) {
                        info.Active = true;
                    }
                } else {
                    _activeOutputs.Remove(SelectedOutput!.PortInfo.Id);
                    if (info is not null) {
                        info.Active = false;
                    }
                }
            }
            // Always update this property, because it can be set to the same
            // value by clicking a different item in the list box.
            OnPropertyChanged(
                new PropertyChangedEventArgs(nameof(IsOutputEnabled))
            );
        }
    }

    public MidiSettingsViewModel(MidiPortService ports) {
        _ports = ports;
        _lock = new();
        _activeInputs = new();
        _activeOutputs = new();
        Inputs = new();
        Outputs = new();

        LoadPortSettings();

        _ports.PortAdded += (s, e) => {
            if (e.Info.Direction == MidiDirection.In) {
                Dispatcher.UIThread.Post(() => {
                    lock (_lock) {
                        var info = new MidiPortActiveInfo(e.Info);
                        if (_activeInputs.Contains(e.Info.Id)) {
                            info.Active = true;
                        }
                        Inputs.Add(info);
                    }
                });
            } else {
                Dispatcher.UIThread.Post(() => {
                    lock (_lock) {
                        var info = new MidiPortActiveInfo(e.Info);
                        if (_activeOutputs.Contains(e.Info.Id)) {
                            info.Active = true;
                        }
                        Outputs.Add(info);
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
                            if (Inputs[i].PortInfo.Id == e.Info.Id) {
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
                            if (Outputs[i].PortInfo.Id == e.Info.Id) {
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

    public bool HasActiveInput(string id) {
        return _activeInputs.Contains(id);
    }

    public bool HasActiveOutput(string id) {
        return _activeOutputs.Contains(id);
    }

    public void LoadPortSettings() {
        if (App.Current is null) {
            return;
        }

        lock(_lock) {
            _activeInputs.Clear();
            _activeOutputs.Clear();

            var app = App.Current;
            foreach (var inp in app.Settings.MidiInputs) {
                _activeInputs.Add(inp);
            }
            foreach (var outp in app.Settings.MidiOutputs) {
                _activeOutputs.Add(outp);
            }
        }
    }

    public void SavePortSettings() {
        if (App.Current is null) {
            return;
        }

        lock(_lock) {
            var app = App.Current;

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
