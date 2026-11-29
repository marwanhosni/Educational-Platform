namespace Educational_Platform.Core.Interface;

public interface IFileService
{
    Task<string> SaveFileAsync(Stream fileStream, string originalFileName, string subFolder);
    bool DeleteFile(string relativePath);
}