namespace LineBreaker.Exceptions;

public class FileExtensionException(string fileName, string extension) :
    FileException($"Unsupported file extension: {extension}", fileName)
{
    public string Extension { get; } = extension;
}