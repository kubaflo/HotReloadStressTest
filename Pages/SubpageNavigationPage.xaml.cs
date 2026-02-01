using HotReloadStressTest.ViewModels;

namespace HotReloadStressTest.Pages;

public partial class SubpageNavigationPage : ContentPage
{
    private SubpageNavigationViewModel ViewModel => (SubpageNavigationViewModel)BindingContext;

    public SubpageNavigationPage()
    {
        InitializeComponent();
    }

    private async void OnSimpleSubpageClicked(object? sender, EventArgs e)
    {
        var page = new ContentPage
        {
            Title = "Simple Subpage",
            Content = new VerticalStackLayout
            {
                Spacing = 20,
                Padding = 20,
                Children =
                {
                    new Label { Text = "Simple Subpage", FontSize = 24, FontAttributes = FontAttributes.Bold },
                    new Label { Text = "This is a dynamically created page." },
                    new Button { Text = "Go Back", BackgroundColor = Colors.Gray, TextColor = Colors.White }
                }
            }
        };
        ((Button)((VerticalStackLayout)page.Content).Children[2]).Clicked += async (s, e) => await Navigation.PopAsync();
        
        ViewModel.RecordNavigation("Push", "Simple");
        await Navigation.PushAsync(page);
    }

    private async void OnContentSubpageClicked(object? sender, EventArgs e)
    {
        var counter = 0;
        var counterLabel = new Label { Text = "Counter: 0", FontSize = 18 };
        
        var page = new ContentPage
        {
            Title = "Content Subpage",
            Content = new VerticalStackLayout
            {
                Spacing = 20,
                Padding = 20,
                Children =
                {
                    new Label { Text = "Interactive Subpage", FontSize = 24, FontAttributes = FontAttributes.Bold },
                    counterLabel,
                    new Button { Text = "Increment", BackgroundColor = Colors.Green, TextColor = Colors.White },
                    new Button { Text = "Go Back", BackgroundColor = Colors.Gray, TextColor = Colors.White }
                }
            }
        };
        
        ((Button)((VerticalStackLayout)page.Content).Children[2]).Clicked += (s, e) =>
        {
            counter++;
            counterLabel.Text = $"Counter: {counter}";
        };
        ((Button)((VerticalStackLayout)page.Content).Children[3]).Clicked += async (s, e) => await Navigation.PopAsync();
        
        ViewModel.RecordNavigation("Push", "Content");
        await Navigation.PushAsync(page);
    }

    private async void OnModalPageClicked(object? sender, EventArgs e)
    {
        var page = new ContentPage
        {
            Title = "Modal Page",
            Content = new VerticalStackLayout
            {
                Spacing = 20,
                Padding = 20,
                VerticalOptions = LayoutOptions.Center,
                Children =
                {
                    new Label { Text = "Modal Page", FontSize = 24, FontAttributes = FontAttributes.Bold, HorizontalOptions = LayoutOptions.Center },
                    new Label { Text = "This is a modal page.", HorizontalOptions = LayoutOptions.Center },
                    new Button { Text = "Dismiss", BackgroundColor = Colors.Purple, TextColor = Colors.White }
                }
            }
        };
        ((Button)((VerticalStackLayout)page.Content).Children[2]).Clicked += async (s, e) => await Navigation.PopModalAsync();
        
        ViewModel.RecordModal("Open Modal");
        await Navigation.PushModalAsync(page);
    }

    private async void OnModalFormClicked(object? sender, EventArgs e)
    {
        var nameEntry = new Entry { Placeholder = "Name" };
        var emailEntry = new Entry { Placeholder = "Email", Keyboard = Keyboard.Email };
        
        var page = new ContentPage
        {
            Title = "Modal Form",
            Content = new VerticalStackLayout
            {
                Spacing = 15,
                Padding = 20,
                Children =
                {
                    new Label { Text = "Modal Form", FontSize = 24, FontAttributes = FontAttributes.Bold },
                    new Label { Text = "Name:" },
                    nameEntry,
                    new Label { Text = "Email:" },
                    emailEntry,
                    new HorizontalStackLayout
                    {
                        Spacing = 10,
                        HorizontalOptions = LayoutOptions.Center,
                        Children =
                        {
                            new Button { Text = "Cancel", BackgroundColor = Colors.Gray, TextColor = Colors.White },
                            new Button { Text = "Submit", BackgroundColor = Colors.Green, TextColor = Colors.White }
                        }
                    }
                }
            }
        };
        
        var buttons = (HorizontalStackLayout)((VerticalStackLayout)page.Content).Children[5];
        ((Button)buttons.Children[0]).Clicked += async (s, e) => await Navigation.PopModalAsync();
        ((Button)buttons.Children[1]).Clicked += async (s, e) =>
        {
            await DisplayAlertAsync("Submitted", $"Name: {nameEntry.Text}, Email: {emailEntry.Text}", "OK");
            await Navigation.PopModalAsync();
        };
        
        ViewModel.RecordModal("Open Form");
        await Navigation.PushModalAsync(page);
    }
}
