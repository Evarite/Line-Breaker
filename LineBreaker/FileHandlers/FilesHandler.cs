#region Usings

using System.IO;
using System.Text;
using System.Windows.Controls;
using LineBreaker.Notifications;
using Serilog;

#endregion

namespace LineBreaker.FileHandlers;

public static class FilesHandler
{
    private const string BreakTag = "<lf>";
    private const string PageTag = "<string>";
    private const string EndTag = "<string><END>";

    private static readonly HashSet<string> s_files = [];

    public static IReadOnlySet<string> Files => s_files;

    public static async Task HandleFilesAsync(int charLimit, string saveDirectory, int maxLinesPerPage = 8)
    {
        if (charLimit <= 0)
            throw new ArgumentOutOfRangeException(nameof(charLimit), 
                "Character limit must be greater than zero.");

        if (maxLinesPerPage <= 0)
            throw new ArgumentOutOfRangeException(nameof(maxLinesPerPage), 
                "Max lines per page must be greater than zero.");

        if (!string.IsNullOrWhiteSpace(saveDirectory))
            Directory.CreateDirectory(saveDirectory);

        var tasks = s_files
            .Select(file => HandleFileAsync(file, charLimit, maxLinesPerPage,
                saveDirectory))
            .ToList();

        await Task.WhenAll(tasks);
    }

    private static async Task HandleFileAsync(string filePath, int charLimit,
        int maxLinesPerPage, string saveDirectory)
    {
        try
        {
            string content;
            Encoding encoding;

            // Default to UTF-8 without BOM, but auto-switch if the file has a BOM (UTF-8, UTF-16 LE/BE, etc.)
            using (var reader = new StreamReader(filePath,
                       new UTF8Encoding(false),
                       true))
            {
                content = await reader.ReadToEndAsync();
                encoding = reader.CurrentEncoding;
            }

            string reformatted = ProcessFile(content, charLimit, maxLinesPerPage);

            string outputPath = string.IsNullOrWhiteSpace(saveDirectory)
                ? filePath
                : Path.Combine(saveDirectory, Path.GetFileName(filePath));

            await File.WriteAllTextAsync(outputPath, reformatted, encoding);
        }
        catch (FileNotFoundException e)
        {
            Log.Error(e, "File not found: {FilePath}", filePath);
            NotificationService.ShowError("File not found",
                $"{Path.GetFileName(filePath)} wasn't found");
        }
        catch (IOException e)
        {
            Log.Error(e, "IO error on {FilePath}", filePath);
            NotificationService.ShowError("Couldn't access the file",
                $"IO error while accessing {Path.GetFileName(filePath)}");
        }
    }

    private static string ProcessFile(string fileContent, int charLimit, 
        int maxLinesPerPage)
    {
        string lineEnding = fileContent.Contains("\r\n") ? "\r\n" : "\n";
        string[] rawPages = fileContent.Split('\n');
        var outputPages = new List<string>(rawPages.Length);

        foreach (string line in rawPages)
        {
            string rawPage = line.TrimEnd('\r');

            if (!rawPage.StartsWith(PageTag) || rawPage.Length == PageTag.Length 
                                             || rawPage == EndTag)
            {
                outputPages.Add(rawPage);
                continue;
            }

            string body = rawPage[PageTag.Length..];
            var wrappedLines = RewrapPage(body, charLimit);
            var splitPages = CreatePages(wrappedLines, maxLinesPerPage);

            outputPages.AddRange(splitPages);
        }

        return string.Join(lineEnding, outputPages);
    }

    private static List<string> RewrapPage(string body, int charLimit)
    {
        string[] rawLines = body.Split(BreakTag);
        var paragraphs = new List<string>();
        var currentParagraph = new StringBuilder();

        // Phase 1: Unwrap soft <lf> tags into logical paragraphs
        for (int i = 0; i < rawLines.Length; i++)
        {
            string line = rawLines[i].Trim();

            if (line.Length == 0)
            {
                if (currentParagraph.Length > 0)
                {
                    paragraphs.Add(currentParagraph.ToString());
                    currentParagraph.Clear();
                }

                paragraphs.Add(string.Empty);
                continue;
            }

            if (currentParagraph.Length > 0)
                currentParagraph.Append(' ');

            currentParagraph.Append(line);

            bool isLastLine = i == rawLines.Length - 1;
            bool isIntentionalBreak = !isLastLine && IsIntentionalBreak(line, 
                rawLines[i + 1].Trim(), charLimit);

            if (isIntentionalBreak || isLastLine)
            {
                paragraphs.Add(currentParagraph.ToString());
                currentParagraph.Clear();
            }
        }

        // Phase 2: Re-wrap each paragraph cleanly
        var wrappedLines = new List<string>();
        foreach (string paragraph in paragraphs)
        {
            if (paragraph.Length == 0)
            {
                wrappedLines.Add(string.Empty);
                continue;
            }

            WrapParagraph(paragraph, charLimit, wrappedLines);
        }

        return wrappedLines;
    }

    private static bool IsIntentionalBreak(string currentLine, string nextLine, 
        int charLimit)
    {
        if (nextLine.Length == 0)
            return true;

        if (StartsWithHeaderLabel(nextLine))
            return true;

        return currentLine.Length < charLimit * 0.6;
    }

    private static bool StartsWithHeaderLabel(string line)
    {
        int colonIndex = line.IndexOf(':');
        return colonIndex > 0
               && colonIndex + 1 < line.Length
               && line[colonIndex + 1] == ' '
               && line.AsSpan(0, colonIndex).IndexOf(' ') == -1;
    }

    private static void WrapParagraph(string text, int charLimit, List<string> outputLines)
    {
        string[] rawWords = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        // Glue en-dashes to the preceding word so a line never starts with "–"
        var words = new List<string>(rawWords.Length);
        foreach (string word in rawWords)
            if (word == "–" && words.Count > 0)
                words[^1] = words[^1] + " –";
            else
                words.Add(word);

        var currentLine = new StringBuilder(charLimit);
        foreach (string word in words)
        {
            int projectedLength = currentLine.Length == 0
                ? word.Length
                : currentLine.Length + 1 + word.Length;

            if (projectedLength > charLimit && currentLine.Length > 0)
            {
                outputLines.Add(currentLine.ToString());
                currentLine.Clear();
            }

            if (currentLine.Length > 0)
                currentLine.Append(' ');

            currentLine.Append(word);
        }

        if (currentLine.Length > 0)
            outputLines.Add(currentLine.ToString());
    }

    private static List<string> CreatePages(List<string> wrappedLines, int maxLinesPerPage)
    {
        var pages = new List<string>();
        int index = 0;

        while (index < wrappedLines.Count)
        {
            if (pages.Count > 0 && wrappedLines[index].Length == 0)
            {
                index++;
                continue;
            }

            int count = Math.Min(maxLinesPerPage, wrappedLines.Count - index);
            string pageBody = string.Join(BreakTag, wrappedLines.GetRange(index, count));
            pages.Add(PageTag + pageBody);

            index += count;
        }

        return pages;
    }

    public static void AddFiles(List<string> files, TextBlock currentFilesCount)
    {
        s_files.UnionWith(files);
        currentFilesCount.Text = s_files.Count.ToString();
    }

    public static void ClearFiles(TextBlock currentFilesCount)
    {
        s_files.Clear();
        currentFilesCount.Text = s_files.Count.ToString();
    }
}