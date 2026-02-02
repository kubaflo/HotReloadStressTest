using HotReloadStressTest.ViewModels;

namespace HotReloadStressTest.Pages;

public partial class BackgroundTasksPage : ContentPage
{
    public BackgroundTasksPage(BackgroundTasksViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
