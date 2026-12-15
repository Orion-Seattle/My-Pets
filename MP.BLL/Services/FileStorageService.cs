using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using MP.BLL.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace MP.BLL.Services;

public class FileStorageService : IFileStorageService
{
    private readonly string _storageBasePath;

    public FileStorageService(IConfiguration configuration)
    {
        _storageBasePath = configuration["FileStorage:StoragePath"] ?? "wwwroot/uploads";
    }

    public async Task<string> SaveFileAsync(IFormFile file, string folderName, CancellationToken cancellationToken = default)
    {
        if (file == null || file.Length == 0)
        {
            throw new ArgumentException("File is empty or null.");
        }

        var uniqueFileName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";

        var fullFolderPath = Path.Combine(Directory.GetCurrentDirectory(), _storageBasePath, folderName);

        if (!Directory.Exists(fullFolderPath))
        {
            Directory.CreateDirectory(fullFolderPath);
        }

        var fullFilePath = Path.Combine(fullFolderPath, uniqueFileName);

        using (var stream = new FileStream(fullFilePath, FileMode.Create))
        {
            await file.CopyToAsync(stream, cancellationToken);
        }

        return Path.Combine(folderName, uniqueFileName).Replace("\\", "/");
    }

    public Task DeleteFileAsync(string relativePath)
    {
        if (string.IsNullOrEmpty(relativePath))
        {
            return Task.CompletedTask;
        }

        var fullPath = Path.Combine(Directory.GetCurrentDirectory(), _storageBasePath, relativePath);

        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }

        return Task.CompletedTask;
    }
}
