using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace HotReloadStressTest.ViewModels;

public partial class LifecycleViewModel : ObservableObject
{
    [ObservableProperty] private int _appearCount;
    [ObservableProperty] private int _disappearCount;
    [ObservableProperty] private string _lastAppearTime = "N/A";
    [ObservableProperty] private string _lastDisappearTime = "N/A";
    [ObservableProperty] private bool _isLoading;
    [ObservableProperty] private string _loadedData = "";
    
    public ObservableCollection<string> LifecycleLog { get; } = new();
    public ObservableCollection<DynamicItem> DynamicItems { get; } = new();
    
    public void OnAppearing()
    {
        AppearCount++;
        LastAppearTime = DateTime.Now.ToString("HH:mm:ss");
        LifecycleLog.Insert(0, $"[{DateTime.Now:HH:mm:ss}] OnAppearing #{AppearCount}");
    }
    
    public void OnDisappearing()
    {
        DisappearCount++;
        LastDisappearTime = DateTime.Now.ToString("HH:mm:ss");
        LifecycleLog.Insert(0, $"[{DateTime.Now:HH:mm:ss}] OnDisappearing #{DisappearCount}");
    }
    
    [RelayCommand]
    private async Task LoadDataAsync()
    {
        IsLoading = true;
        LoadedData = "";
        await Task.Delay(1500);
        LoadedData = $"Data loaded at {DateTime.Now:HH:mm:ss}";
        IsLoading = false;
    }
    
    [RelayCommand]
    private void AddDynamicItem()
    {
        DynamicItems.Add(new DynamicItem
        {
            Id = DynamicItems.Count + 1,
            Title = $"Dynamic Item {DynamicItems.Count + 1}",
            CreatedAt = DateTime.Now
        });
    }
    
    [RelayCommand]
    private void ClearLog()
    {
        LifecycleLog.Clear();
    }
}

public class DynamicItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}
