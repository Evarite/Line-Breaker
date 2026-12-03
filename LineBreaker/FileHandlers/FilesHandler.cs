#region

using System.Windows.Controls;

#endregion

namespace LineBreaker.FileHandlers;

public static class FilesHandler
{
    private static readonly List<string> s_files = [];

    public static string SaveDirectory { get; set; } = string.Empty;
    
    public static void HandleFiles()
    {
    }

    public static void AddFiles(List<string> files, TextBlock currentFilesCount)
    {
        s_files.AddRange(files);
        currentFilesCount.Text = s_files.Count.ToString();
    }

    public static void ClearFiles(TextBlock currentFilesCount)
    {
        s_files.Clear();
        currentFilesCount.Text = s_files.Count.ToString();
    }
}