using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HotReloadStressTest.Services;

namespace HotReloadStressTest.ViewModels;

public partial class BackgroundTasksViewModel : ObservableObject
{
    private readonly IDataDownloadService _downloadService;
    private readonly IImageProcessingService _imageProcessingService;
    private readonly ICacheService _cacheService;
    private readonly IAnalyticsService _analyticsService;
    private readonly INetworkMonitorService _networkMonitorService;
    private readonly ICompressionService _compressionService;
    private readonly IEncryptionService _encryptionService;
    private readonly ILoggerService _loggerService;
    
    private CancellationTokenSource? _cancellationTokenSource;

    [ObservableProperty]
    private bool _isRunning;

    [ObservableProperty]
    private int _activeTasksCount;

    [ObservableProperty]
    private int _completedTasksCount;

    [ObservableProperty]
    private int _failedTasksCount;

    [ObservableProperty]
    private double _overallProgress;

    [ObservableProperty]
    private string _statusMessage = "Ready to start";

    [ObservableProperty]
    private int _networkLatency;

    [ObservableProperty]
    private long _totalBytesProcessed;

    [ObservableProperty]
    private string _lastError = "";

    public ObservableCollection<DownloadTask> DownloadTasks { get; } = new();
    public ObservableCollection<string> ActivityLog { get; } = new();

    public BackgroundTasksViewModel(
        IDataDownloadService downloadService,
        IImageProcessingService imageProcessingService,
        ICacheService cacheService,
        IAnalyticsService analyticsService,
        INetworkMonitorService networkMonitorService,
        ICompressionService compressionService,
        IEncryptionService encryptionService,
        ILoggerService loggerService)
    {
        _downloadService = downloadService;
        _imageProcessingService = imageProcessingService;
        _cacheService = cacheService;
        _analyticsService = analyticsService;
        _networkMonitorService = networkMonitorService;
        _compressionService = compressionService;
        _encryptionService = encryptionService;
        _loggerService = loggerService;

        _networkMonitorService.ConnectivityChanged += (s, connected) =>
        {
            AddLog($"Network connectivity: {(connected ? "Connected" : "Disconnected")}");
        };
    }

    [RelayCommand]
    private async Task StartAllTasksAsync()
    {
        if (IsRunning) return;

        IsRunning = true;
        _cancellationTokenSource = new CancellationTokenSource();
        var ct = _cancellationTokenSource.Token;

        StatusMessage = "Initializing downloads...";
        AddLog("Starting all background tasks");
        
        DownloadTasks.Clear();
        CompletedTasksCount = 0;
        FailedTasksCount = 0;
        TotalBytesProcessed = 0;

        // Create multiple download tasks
        var endpoints = new[]
        {
            "api/users", "api/products", "api/orders", "api/inventory",
            "api/analytics", "api/reports", "api/images", "api/documents",
            "api/settings", "api/notifications", "api/messages", "api/events"
        };

        foreach (var endpoint in endpoints)
        {
            DownloadTasks.Add(new DownloadTask
            {
                Name = endpoint,
                Status = "Pending",
                Progress = 0
            });
        }

        ActiveTasksCount = DownloadTasks.Count;
        await _analyticsService.TrackEventAsync("downloads_started", new Dictionary<string, string>
        {
            ["count"] = endpoints.Length.ToString()
        });

        // Run all tasks in parallel
        var tasks = DownloadTasks.Select((task, index) => ProcessDownloadTaskAsync(task, index, ct));
        
        // Also start monitoring tasks
        var monitoringTask = MonitorNetworkAsync(ct);
        var cacheCleanupTask = PeriodicCacheCleanupAsync(ct);

        try
        {
            await Task.WhenAll(tasks.Concat(new[] { monitoringTask, cacheCleanupTask }));
            StatusMessage = "All tasks completed!";
            AddLog("All background tasks finished successfully");
        }
        catch (OperationCanceledException)
        {
            StatusMessage = "Tasks cancelled";
            AddLog("Tasks were cancelled by user");
        }
        catch (Exception ex)
        {
            LastError = ex.Message;
            StatusMessage = $"Error: {ex.Message}";
            _loggerService.LogError("Task execution failed", ex);
        }
        finally
        {
            IsRunning = false;
            ActiveTasksCount = 0;
            UpdateOverallProgress();
        }
    }

    private async Task ProcessDownloadTaskAsync(DownloadTask task, int index, CancellationToken ct)
    {
        try
        {
            task.Status = "Downloading";
            AddLog($"Starting: {task.Name}");

            // Step 1: Download data
            var data = await _downloadService.DownloadDataAsync(task.Name, ct);
            task.Progress = 20;
            UpdateOverallProgress();

            // Step 2: Download binary content
            var binaryData = await _downloadService.DownloadBinaryAsync(task.Name, 10 + index * 5, ct);
            task.Progress = 40;
            UpdateOverallProgress();
            TotalBytesProcessed += binaryData.Length;

            // Step 3: Compress data
            task.Status = "Compressing";
            var compressed = await _compressionService.CompressAsync(binaryData, ct);
            task.Progress = 55;
            UpdateOverallProgress();

            // Step 4: Encrypt data
            task.Status = "Encrypting";
            var encrypted = await _encryptionService.EncryptAsync(compressed, ct);
            task.Progress = 70;
            UpdateOverallProgress();

            // Step 5: Process image (if applicable)
            task.Status = "Processing";
            var processResult = await _imageProcessingService.ProcessImageAsync(encrypted, ct);
            var hash = await _imageProcessingService.CalculateHashAsync(encrypted, ct);
            task.Progress = 85;
            UpdateOverallProgress();

            // Step 6: Cache the result
            task.Status = "Caching";
            await _cacheService.TryCacheDataAsync($"cache_{task.Name}", new { data, hash, processResult }, ct);
            task.Progress = 95;
            UpdateOverallProgress();

            // Track analytics
            await _analyticsService.TrackDownloadProgressAsync(task.Name, 100);

            task.Progress = 100;
            task.Status = "Completed";
            CompletedTasksCount++;
            ActiveTasksCount--;
            AddLog($"Completed: {task.Name} ({binaryData.Length} bytes)");
            _loggerService.LogInfo($"Task {task.Name} completed successfully");
        }
        catch (OperationCanceledException)
        {
            task.Status = "Cancelled";
            ActiveTasksCount--;
            throw;
        }
        catch (Exception ex)
        {
            task.Status = "Failed";
            task.ErrorMessage = ex.Message;
            FailedTasksCount++;
            ActiveTasksCount--;
            LastError = $"{task.Name}: {ex.Message}";
            _loggerService.LogError($"Task {task.Name} failed", ex);
        }
        finally
        {
            UpdateOverallProgress();
        }
    }

    private async Task MonitorNetworkAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            try
            {
                NetworkLatency = await _networkMonitorService.GetLatencyAsync(ct);
                await Task.Delay(2000, ct);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }

    private async Task PeriodicCacheCleanupAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            try
            {
                await Task.Delay(10000, ct);
                AddLog("Running periodic cache maintenance...");
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }

    [RelayCommand]
    private void StopAllTasks()
    {
        _cancellationTokenSource?.Cancel();
        StatusMessage = "Cancelling tasks...";
        AddLog("Stop requested - cancelling all tasks");
    }

    [RelayCommand]
    private async Task ClearCacheAsync()
    {
        await _cacheService.ClearCacheAsync();
        AddLog("Cache cleared");
        await _analyticsService.TrackEventAsync("cache_cleared");
    }

    [RelayCommand]
    private void ClearLog()
    {
        ActivityLog.Clear();
    }

    private void UpdateOverallProgress()
    {
        if (DownloadTasks.Count == 0)
        {
            OverallProgress = 0;
            return;
        }
        OverallProgress = DownloadTasks.Average(t => t.Progress);
    }

    private void AddLog(string message)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            ActivityLog.Insert(0, $"[{DateTime.Now:HH:mm:ss}] {message}");
            if (ActivityLog.Count > 50)
                ActivityLog.RemoveAt(ActivityLog.Count - 1);
        });
    }
}

public partial class DownloadTask : ObservableObject
{
    [ObservableProperty]
    private string _name = "";

    [ObservableProperty]
    private string _status = "Pending";

    [ObservableProperty]
    private double _progress;

    [ObservableProperty]
    private string _errorMessage = "";
}
