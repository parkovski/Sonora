namespace Sonora.ViewModels;

public class PianoRollViewModel : EditableGridViewModelBase {
    private const int DefaultLength = 16;
    private const int DefaultCellsOnScreen = 4;

    public PianoRollViewModel()
        : base(DefaultLength, DefaultCellsOnScreen)
    {}
}
