namespace Sonora.ViewModels;

public class EditableGridViewModelBase : ViewModelBase {
    protected int _length;
    // Length in ticks (PPQ units).
    public int Length {
        get => _length;
        set {
            _length = value;
            this.OnPropertyChanged(nameof(Length));
        }
    }

    protected double _hscale;
    public double HorizontalScale {
        get => _hscale;
        set {
            _hscale = value;
            this.OnPropertyChanged(nameof(HorizontalScale));
        }
    }

    protected double _hoffset;
    public double HorizontalOffset {
        get => _hoffset;
        set {
            _hoffset = value;
            this.OnPropertyChanged(nameof(HorizontalOffset));
        }
    }

    protected double _vscale;
    public double VerticalScale {
        get => _vscale;
        set {
            _vscale = value;
            this.OnPropertyChanged(nameof(VerticalScale));
        }
    }

    protected double _voffset;
    public double VerticalOffset {
        get => _voffset;
        set {
            _voffset = value;
            this.OnPropertyChanged(nameof(VerticalOffset));
        }
    }

    public EditableGridViewModelBase(int length, int cellsOnScreen) {
        _length = length;
        _hscale = (double)cellsOnScreen / length;
        _hoffset = 0;
        _vscale = Controls.ScrollSizer.DefaultPercentSize;
        _voffset = 0;
    }
}
