using Sonora.Controls;

namespace Sonora.ViewModels;

public class PianoRollViewModel : ViewModelBase {
    private const int DefaultLength = 16;
    private const double DefaultCellsOnScreen = 4;

    private int _length;
    public int Length {
        get => _length;
        set {
            _length = value;
            this.OnPropertyChanged(nameof(Length));
        }
    }

    private double _hscale;
    public double HorizontalScale {
        get => _hscale;
        set {
            _hscale = value;
            this.OnPropertyChanged(nameof(HorizontalScale));
        }
    }

    private double _hoffset;
    public double HorizontalOffset {
        get => _hoffset;
        set {
            _hoffset = value;
            this.OnPropertyChanged(nameof(HorizontalOffset));
        }
    }

    private double _vscale;
    public double VerticalScale {
        get => _vscale;
        set {
            _vscale = value;
            this.OnPropertyChanged(nameof(VerticalScale));
        }
    }

    private double _voffset;
    public double VerticalOffset {
        get => _voffset;
        set {
            _voffset = value;
            this.OnPropertyChanged(nameof(VerticalOffset));
        }
    }

    public PianoRollViewModel() {
        _length = DefaultLength;
        _hscale = DefaultCellsOnScreen / _length;
        _hoffset = 0;
        _vscale = ScrollSizer.DefaultPercentSize;
        _voffset = 0;
    }
}
