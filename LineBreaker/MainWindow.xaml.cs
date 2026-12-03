using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using LineBreaker.EventHandlers;
using LineBreaker.Notifications;

namespace LineBreaker;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        NotificationContainer.ItemsSource = NotificationService.Items;
    }

    private void OnZoneDragEnter(object sender, DragEventArgs e) =>
        DropZoneHandler.OnZoneDragEnter(sender, e);
    
    private void OnZoneDragLeave(object sender, DragEventArgs e) =>
        DropZoneHandler.OnZoneDragLeave(sender, e);
    
    private void OnZoneDrop(object sender, DragEventArgs e) =>
        DropZoneHandler.OnZoneDrop(sender, e);

    private void OnReformatButtonClick(object sender, RoutedEventArgs e) =>
        ReformatButtonHandler.OnButtonClick(sender, e);

    private void OnDestinationButtonClick(object sender, RoutedEventArgs e) =>
        DestinationButtonHandler.OnDestinationButtonClick(sender, e, SaveFolderName);
}