using HotReloadStressTest.ViewModels;

namespace HotReloadStressTest.Pages;

public partial class LifecyclePage : ContentPage
{
    public LifecyclePage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        (BindingContext as LifecycleViewModel)?.OnAppearing();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        (BindingContext as LifecycleViewModel)?.OnDisappearing();
    }
}
