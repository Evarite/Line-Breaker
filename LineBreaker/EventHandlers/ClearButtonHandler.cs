#region

using System.Windows;
using System.Windows.Controls;
using LineBreaker.FileHandlers;

#endregion

namespace LineBreaker.EventHandlers;

public static class ClearButtonHandler
{
    public static void OnClearButtonClick(object sender, RoutedEventArgs e,
        TextBlock currentFilesCount) => FilesHandler.ClearFiles(currentFilesCount);
}