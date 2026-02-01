using CommunityToolkit.Mvvm.ComponentModel;

namespace HotReloadStressTest.ViewModels;

public partial class MainViewModel : ObservableObject
{
    [ObservableProperty]
    private DateTime _currentTime = DateTime.Now;
    
    [ObservableProperty]
    private string _appVersion = "1.0.0";
    
    public MainViewModel()
    {
        var timer = Application.Current?.Dispatcher.CreateTimer();
        if (timer != null)
        {
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += (s, e) => CurrentTime = DateTime.Now;
            timer.Start();
        }
    }
}
