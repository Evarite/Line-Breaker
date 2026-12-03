using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using LineBreaker.Exceptions;
using LineBreaker.Validators;
using Serilog;

namespace LineBreaker.EventHandlers;

public static class DropZoneHandler
{
    private const int AnimationDuration = 200;
    
    private static readonly Color DefaultBgColor = (Color)ColorConverter.ConvertFromString("#2E2532");
    private static readonly Color ActiveBgColor  = (Color)ColorConverter.ConvertFromString("#4D2D46");

    public static void OnZoneDragEnter(object sender, DragEventArgs e)
    {
        if (e.Data.GetDataPresent(DataFormats.FileDrop) && sender is Border border)
            AnimateBackground(border, ActiveBgColor);
    }
    
    public static void OnZoneDragLeave(object sender, DragEventArgs e)
    {
        if(sender is Border border)
            AnimateBackground(border, DefaultBgColor);
    }
    
    public static void OnZoneDrop(object sender, DragEventArgs e)
    {
        if(sender is Border border)
            AnimateBackground(border, DefaultBgColor);

        if (!e.Data.GetDataPresent(DataFormats.FileDrop)) 
            return;

        Log.Information("Files dropped");

        try
        {
            string[] files =
                (string[]?)e.Data.GetData(DataFormats.FileDrop)
                ?? throw new InvalidOperationException("Dropped files are null");

            foreach (string file in files)
            {
                Console.WriteLine($"I have just eaten: {file}");
                FileValidator.Validate(file);
            }
        }
        catch (FileExtensionException exception)
        {
            Log.Error(exception, "File extension mismatch");
        }
        catch (Exception exception)
        {
            Log.Error(exception, "An unrecognized error occured during file drop");
        }
    }

    private static void AnimateBackground(Border border, Color targetColor)
    {
        if (border.Background is not SolidColorBrush brush || brush.IsFrozen) 
        {
            var currentColor = 
                (border.Background as SolidColorBrush)?.Color ?? DefaultBgColor;
            brush = new(currentColor);
            border.Background = brush;
        }
        
        var animation = new ColorAnimation
        {
            To = targetColor,
            Duration = TimeSpan.FromMilliseconds(AnimationDuration),
            EasingFunction = new SineEase { EasingMode = EasingMode.EaseInOut }
        };

        brush.BeginAnimation(SolidColorBrush.ColorProperty, animation);
    }
}