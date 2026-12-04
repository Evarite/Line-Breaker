#region

using System.Windows;
using LineBreaker.FileHandlers;
using LineBreaker.Notifications;
using LineBreaker.Validators;
using Serilog;

#endregion

namespace LineBreaker.EventHandlers;

public static class ReformatButtonHandler
{
    private static bool s_isFinished = true;
    
    public static string SaveDirectory { get; set; } = string.Empty;
    
    public static void OnButtonClick(object sender, RoutedEventArgs args,
        string charactersLimit)
    {
        if (SaveDirectory == string.Empty)
        {
            Log.Warning("SaveDirectory is empty");
            NotificationService.ShowError("Save directory is empty",
                "Save directory must be chosen");
        }
        
        if (LimitValidator.Validate(charactersLimit, out int limit) && s_isFinished)
        {
            s_isFinished = false;
            _ = HandleFilesAsync(limit, SaveDirectory);
        }
    }

    private static async Task HandleFilesAsync(int limit, string saveDirectory)
    {
        await FilesHandler.HandleFilesAsync(limit, SaveDirectory);
        _ = NotificationService.ShowSuccess($"Reformat finished",
            $"{FilesHandler.Files.Count} files successfully reformated");
        s_isFinished = true;
    }
}