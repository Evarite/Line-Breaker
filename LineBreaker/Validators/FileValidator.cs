using LineBreaker.Exceptions;
using LineBreaker.FileHandlers;
using LineBreaker.Notifications;
using Serilog;
using Path = System.IO.Path;

namespace LineBreaker.Validators;

public static class FileValidator
{
    private static readonly HashSet<string> SupportedExtensions = 
        [with(StringComparer.OrdinalIgnoreCase), ".txt"];

    public static bool Validate(string file)
    {
        try
        {
            ValidateExtension(file);
            ValidateUniqueness(file);
        }
        catch (FileExtensionException exception)
        {
            string errorType = "File extension mismatch";

            NotificationService.ShowError(errorType, exception.Message);
            Log.Error(exception, errorType);
            return false;
        }
        catch (ArgumentException exception)
        {
            string errorType = "File exists";
            
            NotificationService.ShowError(errorType, exception.Message);
            Log.Error(exception, errorType);
        }

        return true;
    }

    private static void ValidateExtension(string file)
    {
        string extension = Path.GetExtension(file);

        if (!SupportedExtensions.Contains(extension))
            throw new FileExtensionException(Path.GetFileName(file), Path.GetExtension(file));
    }

    private static void ValidateUniqueness(string file)
    {
        if (FilesHandler.Files.Contains(file))
            throw new ArgumentException($"File {Path.GetFileName(file)} is already added");
    }
}