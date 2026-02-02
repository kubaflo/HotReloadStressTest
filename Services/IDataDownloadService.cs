namespace HotReloadStressTest.Services;

public interface IDataDownloadService
{
    Task<string> DownloadDataAsync(string endpoint, CancellationToken cancellationToken = default);
    Task<byte[]> DownloadBinaryAsync(string endpoint, int sizeKb, CancellationToken cancellationToken = default);
}

public interface IImageProcessingService
{
    Task<string> ProcessImageAsync(byte[] data, CancellationToken cancellationToken = default);
    Task<int> CalculateHashAsync(byte[] data, CancellationToken cancellationToken = default);
}

public interface ICacheService
{
    Task<bool> TryCacheDataAsync(string key, object data, CancellationToken cancellationToken = default);
    Task<object?> GetFromCacheAsync(string key, CancellationToken cancellationToken = default);
    Task ClearCacheAsync(CancellationToken cancellationToken = default);
}

public interface IAnalyticsService
{
    Task TrackEventAsync(string eventName, Dictionary<string, string>? properties = null);
    Task TrackDownloadProgressAsync(string downloadId, double progress);
}

public interface INetworkMonitorService
{
    bool IsConnected { get; }
    event EventHandler<bool>? ConnectivityChanged;
    Task<int> GetLatencyAsync(CancellationToken cancellationToken = default);
}

public interface ICompressionService
{
    Task<byte[]> CompressAsync(byte[] data, CancellationToken cancellationToken = default);
    Task<byte[]> DecompressAsync(byte[] data, CancellationToken cancellationToken = default);
}

public interface IEncryptionService
{
    Task<byte[]> EncryptAsync(byte[] data, CancellationToken cancellationToken = default);
    Task<byte[]> DecryptAsync(byte[] data, CancellationToken cancellationToken = default);
}

public interface ILoggerService
{
    void LogInfo(string message);
    void LogWarning(string message);
    void LogError(string message, Exception? ex = null);
}
