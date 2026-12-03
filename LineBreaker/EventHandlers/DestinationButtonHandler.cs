using System.Windows;
using System.Windows.Controls;
using LineBreaker.FileHandlers;
using Microsoft.Win32;

namespace LineBreaker.EventHandlers;

public static class DestinationButtonHandler
{
    public static void OnDestinationButtonClick(object sender, RoutedEventArgs e,
        TextBox output)
    {
        var dialog = new OpenFolderDialog
        {
            Title = "Select save destination folder",
            InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
        };

        if (dialog.ShowDialog() != true) 
            return;
        
        string saveDirectory = dialog.FolderName;
            
        ReformatButtonHandler.SaveDirectory = saveDirectory;
        output.Text = saveDirectory;
    }
}