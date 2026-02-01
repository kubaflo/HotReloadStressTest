namespace HotReloadStressTest.Pages;

public partial class BasicHotReloadPage : ContentPage
{
    private int _count;

    public BasicHotReloadPage()
    {
        InitializeComponent();
    }

    private void OnCounterClicked(object? sender, EventArgs e)
    {
        _count++;
        counterButton.Text = $"Click Me (Counter: {_count})";
    }
}
