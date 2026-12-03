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
        
        if (LimitValidator.Validate(charactersLimit, out int limit))
            _ = FilesHandler.HandleFilesAsync(limit, SaveDirectory);
    }
}