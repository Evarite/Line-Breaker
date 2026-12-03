using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;

namespace LineBreaker.EventHandlers;

public static class DestinationButtonHandler
{
    private static string? s_saveDirectory;
    
    public static void OnDestinationButtonClick(object sender, RoutedEventArgs e,
        TextBox output)
    {
        var dialog = new OpenFolderDialog
        {
            Title = "Select save destination folder",
            InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
        };

        if (dialog.ShowDialog() == true)
        {
            s_saveDirectory = dialog.FolderName;
            output.Text = s_saveDirectory;
        }
    }
}