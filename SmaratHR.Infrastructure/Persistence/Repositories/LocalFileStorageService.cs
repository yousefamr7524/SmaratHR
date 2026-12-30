using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using SmaratHR.Application.Common.Interfaces;

namespace SmaratHR.Infrastructure.Services;

public class LocalFileStorageService : IFileStorageService
{
    private readonly IWebHostEnvironment _environment;

    public LocalFileStorageService(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    private string RootPath =>
        Path.Combine(_environment.ContentRootPath, "wwwroot");

    public async Task<string> UploadAsync(
        IFormFile file,
        string folder,
        CancellationToken cancellationToken = default)
    {
        if (file is null || file.Length == 0)
            throw new ArgumentException("File is empty.");

        if (!Directory.Exists(RootPath))
        {
            Directory.CreateDirectory(RootPath);
        }

        var uploadsFolder = Path.Combine(
            RootPath,
            "uploads",
            folder);

        if (!Directory.Exists(uploadsFolder))
        {
            Directory.CreateDirectory(uploadsFolder);
        }

        var extension = Path.GetExtension(file.FileName);

        var fileName = $"{Guid.NewGuid()}{extension}";

        var fullPath = Path.Combine(
            uploadsFolder,
            fileName);

        await using var stream = new FileStream(
            fullPath,
            FileMode.Create);

        await file.CopyToAsync(
            stream,
            cancellationToken);

        return $"/uploads/{folder}/{fileName}";
    }

    public Task DeleteAsync(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            return Task.CompletedTask;

        var physicalPath = Path.Combine(
            RootPath,
            filePath.TrimStart('/')
                .Replace('/', Path.DirectorySeparatorChar));

        if (File.Exists(physicalPath))
        {
            File.Delete(physicalPath);
        }

        return Task.CompletedTask;
    }

    public bool Exists(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            return false;

        var physicalPath = Path.Combine(
            RootPath,
            filePath.TrimStart('/')
                .Replace('/', Path.DirectorySeparatorChar));

        return File.Exists(physicalPath);
    }

    public async Task<byte[]> DownloadAsync(string filePath)
    {
        var physicalPath = Path.Combine(
            RootPath,
            filePath.TrimStart('/')
                .Replace('/', Path.DirectorySeparatorChar));

        if (!File.Exists(physicalPath))
            throw new FileNotFoundException("File not found.");

        return await File.ReadAllBytesAsync(physicalPath);
    }
}