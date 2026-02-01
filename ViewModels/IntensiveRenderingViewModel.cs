using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace HotReloadStressTest.ViewModels;

public partial class IntensiveRenderingViewModel : ObservableObject
{
    private System.Timers.Timer? _fastTimer;
    private System.Timers.Timer? _slowTimer;
    private System.Timers.Timer? _progressTimer;
    
    [ObservableProperty] private bool _isRunning;
    [ObservableProperty] private int _frameCount;
    [ObservableProperty] private int _updateCount;
    [ObservableProperty] private double _fps;
    [ObservableProperty] private double _progress;
    [ObservableProperty] private string _statusText = "Stopped";
    [ObservableProperty] private bool _pulseActive;
    [ObservableProperty] private double _animationValue;
    
    private DateTime _startTime;
    
    [RelayCommand]
    private void ToggleRendering()
    {
        if (IsRunning) StopRendering();
        else StartRendering();
    }
    
    private void StartRendering()
    {
        IsRunning = true;
        StatusText = "Running";
        _startTime = DateTime.Now;
        FrameCount = 0;
        
        _fastTimer = new System.Timers.Timer(50); // 20 FPS
        _fastTimer.Elapsed += (s, e) => MainThread.BeginInvokeOnMainThread(() =>
        {
            FrameCount++;
            var elapsed = (DateTime.Now - _startTime).TotalSeconds;
            Fps = elapsed > 0 ? FrameCount / elapsed : 0;
            AnimationValue = Math.Sin(FrameCount * 0.1) * 50 + 50;
        });
        _fastTimer.Start();
        
        _slowTimer = new System.Timers.Timer(500);
        _slowTimer.Elapsed += (s, e) => MainThread.BeginInvokeOnMainThread(() =>
        {
            UpdateCount++;
            PulseActive = !PulseActive;
        });
        _slowTimer.Start();
        
        _progressTimer = new System.Timers.Timer(100);
        _progressTimer.Elapsed += (s, e) => MainThread.BeginInvokeOnMainThread(() =>
        {
            Progress = (Progress + 1) % 100;
        });
        _progressTimer.Start();
    }
    
    private void StopRendering()
    {
        IsRunning = false;
        StatusText = "Stopped";
        _fastTimer?.Stop();
        _slowTimer?.Stop();
        _progressTimer?.Stop();
    }
    
    [RelayCommand]
    private void Reset()
    {
        StopRendering();
        FrameCount = 0;
        UpdateCount = 0;
        Fps = 0;
        Progress = 0;
    }
}
