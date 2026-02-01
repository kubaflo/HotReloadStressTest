namespace HotReloadStressTest.Pages;

public partial class AnimationsPage : ContentPage
{
    private bool _isRunning;
    private int _frameCount;
    private DateTime _startTime;
    private readonly System.Timers.Timer _animationTimer;
    private float _rotationAngle;
    private float _pulsePhase;
    private float _bouncePhase;
    private float _colorHue;

    public AnimationsPage()
    {
        InitializeComponent();
        _animationTimer = new System.Timers.Timer(16); // ~60 FPS
        _animationTimer.Elapsed += OnAnimationTick;
    }

    private void OnStartAllClicked(object? sender, EventArgs e)
    {
        if (_isRunning) return;
        _isRunning = true;
        _frameCount = 0;
        _startTime = DateTime.Now;
        _animationTimer.Start();
        startButton.IsEnabled = false;
        stopButton.IsEnabled = true;
    }

    private void OnStopAllClicked(object? sender, EventArgs e)
    {
        _isRunning = false;
        _animationTimer.Stop();
        startButton.IsEnabled = true;
        stopButton.IsEnabled = false;
        MainThread.BeginInvokeOnMainThread(() =>
        {
            rotatingBox.Rotation = 0;
            pulsingCircle.Scale = 1;
            bouncingBall.TranslationY = 0;
        });
    }

    private void OnAnimationTick(object? sender, System.Timers.ElapsedEventArgs e)
    {
        if (!_isRunning) return;
        _frameCount++;
        _rotationAngle = (_rotationAngle + 3f) % 360;
        _pulsePhase += 0.08f;
        _bouncePhase += 0.1f;
        _colorHue = (_colorHue + 1f) % 360;
        MainThread.BeginInvokeOnMainThread(UpdateUI);
    }

    private void UpdateUI()
    {
        if (!_isRunning) return;
        
        rotatingBox.Rotation = _rotationAngle;
        rotationLabel.Text = $"Rotation: {_rotationAngle:F0}°";
        
        var scale = 1.0 + 0.3 * Math.Sin(_pulsePhase);
        pulsingCircle.Scale = scale;
        pulseLabel.Text = $"Scale: {scale:F2}";
        
        var bounceY = 30 + 30 * Math.Sin(_bouncePhase);
        bouncingBall.TranslationY = bounceY;
        bounceLabel.Text = $"Y: {bounceY:F0}";
        
        colorBox.Color = Color.FromHsla(_colorHue / 360.0, 0.8, 0.5);
        colorLabel.Text = $"Hue: {_colorHue:F0}°";
        
        var elapsed = (DateTime.Now - _startTime).TotalSeconds;
        var fps = elapsed > 0 ? _frameCount / elapsed : 0;
        frameCountLabel.Text = $"Frames: {_frameCount}";
        fpsLabel.Text = $"FPS: {fps:F1}";
        elapsedLabel.Text = $"Elapsed: {elapsed:F1}s";
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _isRunning = false;
        _animationTimer.Stop();
    }
}
