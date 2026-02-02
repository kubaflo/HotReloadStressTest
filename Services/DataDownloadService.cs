namespace HotReloadStressTest.Services;

public class DataDownloadService : IDataDownloadService
{
    private readonly Random _random = new();

    public async Task<string> DownloadDataAsync(string endpoint, CancellationToken cancellationToken = default)
    {
        // Simulate network latency
        await Task.Delay(_random.Next(100, 500), cancellationToken);
        return $"Data from {endpoint} at {DateTime.Now:HH:mm:ss.fff}";
    }

    public async Task<byte[]> DownloadBinaryAsync(string endpoint, int sizeKb, CancellationToken cancellationToken = default)
    {
        // Simulate downloading binary data
        var data = new byte[sizeKb * 1024];
        for (int i = 0; i < 10; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            await Task.Delay(_random.Next(50, 150), cancellationToken);
        }
        _random.NextBytes(data);
        return data;
    }
}

public class ImageProcessingService : IImageProcessingService
{
    public async Task<string> ProcessImageAsync(byte[] data, CancellationToken cancellationToken = default)
    {
        await Task.Delay(200, cancellationToken);
        return $"Processed {data.Length} bytes";
    }

    public async Task<int> CalculateHashAsync(byte[] data, CancellationToken cancellationToken = default)
    {
        await Task.Delay(100, cancellationToken);
        return data.GetHashCode();
    }
}

public class CacheService : ICacheService
{
    private readonly Dictionary<string, object> _cache = new();

    public async Task<bool> TryCacheDataAsync(string key, object data, CancellationToken cancellationToken = default)
    {
        await Task.Delay(50, cancellationToken);
        _cache[key] = data;
        return true;
    }

    public async Task<object?> GetFromCacheAsync(string key, CancellationToken cancellationToken = default)
    {
        await Task.Delay(25, cancellationToken);
        return _cache.TryGetValue(key, out var value) ? value : null;
    }

    public async Task ClearCacheAsync(CancellationToken cancellationToken = default)
    {
        await Task.Delay(100, cancellationToken);
        _cache.Clear();
    }
}

public class AnalyticsService : IAnalyticsService
{
    public async Task TrackEventAsync(string eventName, Dictionary<string, string>? properties = null)
    {
        await Task.Delay(30);
    }

    public async Task TrackDownloadProgressAsync(string downloadId, double progress)
    {
        await Task.Delay(10);
    }
}

public class NetworkMonitorService : INetworkMonitorService
{
    private readonly Random _random = new();
    
    public bool IsConnected => true;
    
#pragma warning disable CS0067
    public event EventHandler<bool>? ConnectivityChanged;
#pragma warning restore CS0067

    public async Task<int> GetLatencyAsync(CancellationToken cancellationToken = default)
    {
        await Task.Delay(50, cancellationToken);
        return _random.Next(20, 200);
    }
}

public class CompressionService : ICompressionService
{
    public async Task<byte[]> CompressAsync(byte[] data, CancellationToken cancellationToken = default)
    {
        await Task.Delay(150, cancellationToken);
        return data.Take(data.Length / 2).ToArray();
    }

    public async Task<byte[]> DecompressAsync(byte[] data, CancellationToken cancellationToken = default)
    {
        await Task.Delay(100, cancellationToken);
        return data.Concat(data).ToArray();
    }
}

public class EncryptionService : IEncryptionService
{
    public async Task<byte[]> EncryptAsync(byte[] data, CancellationToken cancellationToken = default)
    {
        await Task.Delay(200, cancellationToken);
        return data.Select(b => (byte)(b ^ 0xFF)).ToArray();
    }

    public async Task<byte[]> DecryptAsync(byte[] data, CancellationToken cancellationToken = default)
    {
        await Task.Delay(150, cancellationToken);
        return data.Select(b => (byte)(b ^ 0xFF)).ToArray();
    }
}

public class LoggerService : ILoggerService
{
    public void LogInfo(string message) => System.Diagnostics.Debug.WriteLine($"[INFO] {message}");
    public void LogWarning(string message) => System.Diagnostics.Debug.WriteLine($"[WARN] {message}");
    public void LogError(string message, Exception? ex = null) => System.Diagnostics.Debug.WriteLine($"[ERROR] {message}: {ex?.Message}");
}
