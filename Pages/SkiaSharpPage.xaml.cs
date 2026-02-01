using SkiaSharp;
using SkiaSharp.Views.Maui;

namespace HotReloadStressTest.Pages;

public partial class SkiaSharpPage : ContentPage
{
    private float _circleSize = 50;
    private float _rotation;

    public SkiaSharpPage()
    {
        InitializeComponent();
    }

    private void OnPaintSurface(object? sender, SKPaintSurfaceEventArgs e)
    {
        var canvas = e.Surface.Canvas;
        var info = e.Info;
        canvas.Clear(SKColors.White);

        var centerX = info.Width / 2f;
        var centerY = info.Height / 2f;

        canvas.Save();
        canvas.Translate(centerX, centerY);
        canvas.RotateDegrees(_rotation);

        using var paint = new SKPaint { IsAntialias = true };
        
        paint.Color = SKColors.Blue;
        canvas.DrawCircle(0, 0, _circleSize, paint);
        
        paint.Color = SKColors.Red;
        canvas.DrawCircle(0, 0, _circleSize * 0.6f, paint);
        
        paint.Color = SKColors.Yellow;
        canvas.DrawCircle(0, 0, _circleSize * 0.3f, paint);

        canvas.Restore();

        using var font = new SKFont { Size = 16 };
        using var textPaint = new SKPaint { Color = SKColors.Black, IsAntialias = true };
        canvas.DrawText("SkiaSharp Canvas", centerX, info.Height - 20, SKTextAlign.Center, font, textPaint);
    }

    private void OnSliderChanged(object? sender, ValueChangedEventArgs e)
    {
        if (sender == circleSlider)
            _circleSize = (float)e.NewValue;
        else if (sender == rotationSlider)
            _rotation = (float)e.NewValue;
        canvasView?.InvalidateSurface();
    }

    private void OnRedrawClicked(object? sender, EventArgs e)
    {
        canvasView?.InvalidateSurface();
    }
}
