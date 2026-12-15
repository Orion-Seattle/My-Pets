using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MP.BLL.Interfaces;
using MP.DAL.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace MP.BLL.BackgroundJobs;

public class CleanupDeletedDataService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<CleanupDeletedDataService> _logger;

    public CleanupDeletedDataService(
        IServiceScopeFactory scopeFactory,
        ILogger<CleanupDeletedDataService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await CleanupOldDataAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unhandled error occurred while cleaning up old deleted data.");
            }

            await Task.Delay(TimeSpan.FromDays(1), stoppingToken);
        }
    }

    private async Task CleanupOldDataAsync(CancellationToken stoppingToken)
    {
        using var scope = _scopeFactory.CreateScope();

        var context = scope.ServiceProvider.GetRequiredService<MpDbContext>();
        var fileStorage = scope.ServiceProvider.GetRequiredService<IFileStorageService>();

        var cutoffDate = DateTime.UtcNow.AddDays(-28);

        var documentFilesToDelete = await context.PetDocumentFiles
            .IgnoreQueryFilters()
            .Where(f => f.IsDeleted && f.DeletedAt <= cutoffDate)
            .Select(f => f.FilePath)
            .Where(path => !string.IsNullOrEmpty(path))
            .ToListAsync(stoppingToken);

        foreach (var filePath in documentFilesToDelete)
        {
            try
            {
                await fileStorage.DeleteFileAsync(filePath);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to delete document file from disk: {FilePath}", filePath);
            }
        }

        var petsPhotoToDelete = await context.Pets
            .IgnoreQueryFilters()
            .Where(p => p.IsDeleted && p.DeletedAt <= cutoffDate)
            .Select(p => p.PhotoPath)
            .Where(path => !string.IsNullOrEmpty(path))
            .ToListAsync(stoppingToken);

        foreach (var photoPath in petsPhotoToDelete)
        {
            try
            {
                await fileStorage.DeleteFileAsync(photoPath);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to delete pet photo from disk: {PhotoPath}", photoPath);
            }
        }

        await context.PetDocumentFiles
            .IgnoreQueryFilters()
            .Where(f => f.IsDeleted && f.DeletedAt <= cutoffDate)
            .ExecuteDeleteAsync(stoppingToken);

        await context.PetDocuments
            .IgnoreQueryFilters()
            .Where(d => d.IsDeleted && d.DeletedAt <= cutoffDate)
            .ExecuteDeleteAsync(stoppingToken);

        await context.PetOwners
            .IgnoreQueryFilters()
            .Where(po => po.IsDeleted && po.DeletedAt <= cutoffDate)
            .ExecuteDeleteAsync(stoppingToken);

        await context.Pets
            .IgnoreQueryFilters()
            .Where(p => p.IsDeleted && p.DeletedAt <= cutoffDate)
            .ExecuteDeleteAsync(stoppingToken);

        await context.Breeds
            .IgnoreQueryFilters()
            .Where(b => b.IsDeleted && b.DeletedAt <= cutoffDate)
            .ExecuteDeleteAsync(stoppingToken);

        await context.DocumentTypes
            .IgnoreQueryFilters()
            .Where(dt => dt.IsDeleted && dt.DeletedAt <= cutoffDate)
            .ExecuteDeleteAsync(stoppingToken);

        await context.Species
            .IgnoreQueryFilters()
            .Where(s => s.IsDeleted && s.DeletedAt <= cutoffDate)
            .ExecuteDeleteAsync(stoppingToken);

        await context.Users
            .IgnoreQueryFilters()
            .Where(u => u.IsDeleted && u.DeletedAt <= cutoffDate)
            .ExecuteDeleteAsync(stoppingToken);

        _logger.LogInformation("CleanupDeletedDataService successfully finished cleanup cycle.");
    }
}
