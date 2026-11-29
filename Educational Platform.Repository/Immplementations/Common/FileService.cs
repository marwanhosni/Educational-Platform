using Educational_Platform.Core.Interface;
using Microsoft.AspNetCore.Hosting;

namespace Educational_Platform.Repository.Immplementations;

public class FileService : IFileService
{
    // To determine the workflow path on the automated server without using a hardcoded path.
    private readonly IWebHostEnvironment _env;

    public FileService(IWebHostEnvironment env)
    {
        _env = env;
    }

    public async Task<string> SaveFileAsync(Stream fileStream, string originalFileName, string subFolder)
    {
        var rootPath = _env.WebRootPath;
        if (string.IsNullOrEmpty(rootPath))
        {
            rootPath = Path.Combine(_env.ContentRootPath, "wwwroot");
        }

        var folderPath = Path.Combine(rootPath, subFolder);
        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
        }

        var extension = Path.GetExtension(originalFileName);
        var uniqueFileName = $"{Guid.NewGuid()}{extension}";
        var fullPath = Path.Combine(folderPath, uniqueFileName);

        using (var output = new FileStream(fullPath, FileMode.Create))
        {
            await fileStream.CopyToAsync(output);
        }

        return $"/{subFolder.Trim('/', '\\').Replace('\\', '/')}/{uniqueFileName}";
    }

    public bool DeleteFile(string relativePath)
    {
        var rootPath = _env.WebRootPath;
        if (string.IsNullOrEmpty(rootPath))
        {
            rootPath = Path.Combine(_env.ContentRootPath, "wwwroot");
        }

        var fullPath = Path.Combine(rootPath, relativePath.TrimStart('/', '\\'));
        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
            return true;
        }

        return false;
    }
}