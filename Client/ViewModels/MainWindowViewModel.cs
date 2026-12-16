using Client.Enums;
using Client.Factories;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Client.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly PageViewFactory? _pageViewFactory;

    // sidan som visas till höger om menyn
    [ObservableProperty]
    public partial ViewModelBase CurrentView { get; set; } = new();

    [ObservableProperty]
    public partial bool IsBusy { get; set; }

    public MainWindowViewModel() { }

    public MainWindowViewModel(PageViewFactory pageViewFactory)
    {
        _pageViewFactory = pageViewFactory;
        GoToHome();
    }

    [RelayCommand]
    private void GoToHome() => CurrentView = _pageViewFactory!.LoadPageViewModel(PageViewsEnum.Home);

    [RelayCommand]
    private void GoToSuppliers() => CurrentView = _pageViewFactory!.LoadPageViewModel(PageViewsEnum.Suppliers);

    [RelayCommand]
    private void GoToIngredients() => CurrentView = _pageViewFactory!.LoadPageViewModel(PageViewsEnum.Ingredients);

    [RelayCommand]
    private void GoToAddSupplier() => CurrentView = _pageViewFactory!.LoadPageViewModel(PageViewsEnum.AddSupplier);

    [RelayCommand]
    private void GoToAddIngredient() => CurrentView = _pageViewFactory!.LoadPageViewModel(PageViewsEnum.AddIngredient);
}
