using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;

namespace HotReloadStressTest.ViewModels;

public partial class SubpageNavigationViewModel : ObservableObject
{
    [ObservableProperty] private int _navigationCount;
    [ObservableProperty] private int _modalCount;
    [ObservableProperty] private int _stackDepth;
    
    public ObservableCollection<string> NavigationHistory { get; } = new();
    
    public void RecordNavigation(string type, string pageName)
    {
        NavigationCount++;
        NavigationHistory.Insert(0, $"[{DateTime.Now:HH:mm:ss}] {type}: {pageName}");
    }
    
    public void RecordModal(string action)
    {
        ModalCount++;
        NavigationHistory.Insert(0, $"[{DateTime.Now:HH:mm:ss}] Modal: {action}");
    }
}
