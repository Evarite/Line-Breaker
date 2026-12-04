#region

using System.Windows;
using LineBreaker.EventHandlers;
using LineBreaker.Notifications;

#endregion

namespace LineBreaker;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        ErrorNotificationContainer.ItemsSource = NotificationService.ErrorItems;
        SuccessNotificationContainer.ItemsSource = NotificationService.SuccessItems;
    }

    private void OnZoneDragEnter(object sender, DragEventArgs e) =>
        DropZoneHandler.OnZoneDragEnter(sender, e);

    private void OnZoneDragLeave(object sender, DragEventArgs e) =>
        DropZoneHandler.OnZoneDragLeave(sender, e);

    private void OnZoneDrop(object sender, DragEventArgs e) =>
        DropZoneHandler.OnZoneDrop(sender, e, LoadedFilesCount);

    private void OnReformatButtonClick(object sender, RoutedEventArgs e) =>
        ReformatButtonHandler.OnButtonClick(sender, e, CharactersLimit.Text);

    private void OnDestinationButtonClick(object sender, RoutedEventArgs e) =>
        DestinationButtonHandler.OnDestinationButtonClick(sender, e, SaveFolderName);

    private void OnClearFilesButtonClick(object sender, RoutedEventArgs e) =>
        ClearButtonHandler.OnClearButtonClick(sender, e, LoadedFilesCount);
}