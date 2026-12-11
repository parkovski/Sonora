namespace Sonora.ViewModels;

public class PianoRollViewModel : EditableGridViewModelBase {
    private const int DefaultLength = 16 * (int)PPQ;
    private const int DefaultCellsOnScreen = 4 * (int)PPQ;

    public PianoRollViewModel()
        : base(DefaultLength, DefaultCellsOnScreen)
    {}
}
