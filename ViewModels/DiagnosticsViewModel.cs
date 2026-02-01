using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace HotReloadStressTest.ViewModels;

public partial class DiagnosticsViewModel : ObservableObject
{
    [ObservableProperty]
    private string _hotReloadStatus = "Active";
    
    [ObservableProperty]
    private int _reloadCount;
    
    [ObservableProperty]
    private string _lastReloadTime = "N/A";
    
    [ObservableProperty]
    private string _platformInfo = "";
    
    [ObservableProperty]
    private string _debugInfo = "";
    
    public DiagnosticsViewModel()
    {
        PlatformInfo = $"{DeviceInfo.Platform} {DeviceInfo.VersionString}";
        DebugInfo = $"Model: {DeviceInfo.Model}, Manufacturer: {DeviceInfo.Manufacturer}";
    }
    
    [RelayCommand]
    private void SimulateReload()
    {
        ReloadCount++;
        LastReloadTime = DateTime.Now.ToString("HH:mm:ss");
    }
}
