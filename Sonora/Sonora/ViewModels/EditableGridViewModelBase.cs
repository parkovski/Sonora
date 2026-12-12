using CommunityToolkit.Mvvm.ComponentModel;

namespace Sonora.ViewModels;

public partial class EditableGridViewModelBase : ViewModelBase {
    public const uint QuantizeNone = 1;
    public const uint QuantizeToGrid = 2;
    public const uint PPQ = 96;

    // Length in ticks (PPQ units).
    [ObservableProperty]
    protected int _length;

    [ObservableProperty]
    protected double _horizontalScale;

    [ObservableProperty]
    protected double _horizontalOffset;

    [ObservableProperty]
    protected double _verticalScale;

    [ObservableProperty]
    protected double _verticalOffset;

    [ObservableProperty]
    protected uint _quantize;

    public EditableGridViewModelBase(int length, int cellsOnScreen) {
        Length = length;
        HorizontalScale = (double)cellsOnScreen * PPQ / length;
        HorizontalOffset = 0;
        VerticalScale = Controls.ScrollSizer.DefaultPercentSize;
        VerticalOffset = 0;
        Quantize = QuantizeToGrid;
    }
}
