using Sonora.ViewModels;

namespace Sonora.Utility;

public static class ViewStatics {
    public static V InitView<V, VM>(VM viewModel)
        where V : Visual, new()
        where VM : ViewModelBase
    {
        var view = new V();
        viewModel.View = view;
        view.DataContext = viewModel;
        return view;
    }

    public static void InitView<V, VM>(V view, VM viewModel)
        where V : Visual
        where VM : ViewModelBase
    {
        viewModel.View = view;
        view.DataContext = viewModel;
    }
}
