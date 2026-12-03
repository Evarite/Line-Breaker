using System.Collections.ObjectModel;
using System.Windows;

namespace LineBreaker.Notifications;

public static class NotificationService
{
    public static ObservableCollection<Notification> Items { get; }= [];
    
    public static async void ShowError(string title, string message, int durationMs = 4000)
    {
        var notification = new Notification(title, message);

        Application.Current?.Dispatcher.Invoke(() => Items.Add(notification));

        await Task.Delay(durationMs);

        Application.Current?.Dispatcher.Invoke(() => Items.Remove(notification));
    }
}