using Sonora.ViewModels;

namespace Sonora.Utility;

public static class Statics {
    public static T GetResource<T>(string rc) where T : class {
        Application.Current!.TryGetResource(
            rc,
            Application.Current.ActualThemeVariant,
            out object? obj
        );
        return (T)obj!;
    }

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
