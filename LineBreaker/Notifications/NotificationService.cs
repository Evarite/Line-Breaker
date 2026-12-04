using System.Collections.ObjectModel;
using System.Windows;

namespace LineBreaker.Notifications;

public static class NotificationService
{
    public static ObservableCollection<Notification> ErrorItems { get; }= [];
    public static ObservableCollection<Notification> SuccessItems { get; }= [];
    
    public static async Task ShowError(string title, string message, int durationMs = 4000)
    {
        var notification = new Notification(title, message);

        Application.Current?.Dispatcher.Invoke(() => ErrorItems.Add(notification));

        await Task.Delay(durationMs);

        Application.Current?.Dispatcher.Invoke(() => ErrorItems.Remove(notification));
    }

    public static async Task ShowSuccess(string title, string message, int durationMs = 4000)
    {
        var notification = new Notification(title, message);
        
        Application.Current?.Dispatcher.Invoke(() => SuccessItems.Add(notification));
        
        await Task.Delay(durationMs);
        
        Application.Current?.Dispatcher.Invoke(() => SuccessItems.Remove(notification));
    }
}