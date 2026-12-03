using LineBreaker.Exceptions;
using Path = System.IO.Path;

namespace LineBreaker.Validators;

public static class FileValidator
{
    private static readonly HashSet<string> SupportedExtensions = 
        [with(StringComparer.OrdinalIgnoreCase), ".txt"];
    
    public static void Validate(string file) => ValidateExtension(file);

    private static void ValidateExtension(string file)
    {
        string extension = Path.GetExtension(file);

        if (!SupportedExtensions.Contains(extension))
            throw new 
                FileExtensionException(Path.GetFileName(file), Path.GetExtension(file));
    }
}