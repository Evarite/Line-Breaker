namespace LineBreaker.Exceptions;

public class FileException(string message, string fileName) : Exception(message)
{
    public string FileName { get; } = fileName;
}