using Microsoft.AspNetCore.Http;

namespace SmaratHR.Application.Common.Interfaces;

public interface IFileStorageService
{
    Task<string> UploadAsync(
        IFormFile file,
        string folder,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(string filePath);

    Task<byte[]> DownloadAsync(string filePath);

    bool Exists(string filePath);
}