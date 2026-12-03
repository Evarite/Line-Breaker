using LineBreaker.Exceptions;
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
        }
        catch (FileExtensionException exception)
        {
            string errorType = "File extension mismatch";
            
            NotificationService.ShowError(errorType, exception.Message);
            Log.Error(exception, errorType);
            return false;
        }

        return true;
    }

    private static void ValidateExtension(string file)
    {
        string extension = Path.GetExtension(file);

        if (!SupportedExtensions.Contains(extension))
            throw new 
                FileExtensionException(Path.GetFileName(file), Path.GetExtension(file));
    }
}