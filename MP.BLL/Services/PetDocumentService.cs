using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MP.BLL.Interfaces;
using MP.BLL.Mapping;
using MP.Common.DTO.Document;
using MP.DAL.Data;
using MP.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MP.BLL.Services;

public class PetDocumentService : IPetDocumentService
{
    private readonly MpDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly IFileStorageService _fileStorage;

    public PetDocumentService(
        MpDbContext context,
        ICurrentUserService currentUserService,
        IFileStorageService fileStorage)
    {
        _context = context;
        _currentUserService = currentUserService;
        _fileStorage = fileStorage;
    }

    public async Task<IEnumerable<PetDocumentDto>> GetByPetIdAsync(Guid petId)
    {
        await CheckPetAccessAsync(petId);

        var documents = await _context.PetDocuments
            .AsNoTracking()
            .Include(d => d.DocumentType)
            .Include(d => d.Files)
            .Where(d => d.PetId == petId)
            .OrderByDescending(d => d.DocumentDate)
            .ToListAsync();

        return documents.Select(PetDocumentMap.ToDto);
    }

    public async Task<PetDocumentDto> GetByIdAsync(Guid id)
    {
        var document = await _context.PetDocuments
            .AsNoTracking()
            .Include(d => d.DocumentType)
            .Include(d => d.Files)
            .FirstOrDefaultAsync(d => d.Id == id);

        if (document == null)
        {
            throw new KeyNotFoundException("Document not found.");
        }

        await CheckPetAccessAsync(document.PetId);

        return PetDocumentMap.ToDto(document);
    }

    public async Task<PetDocumentDto> AddAsync(AddPetDocumentDto dto)
    {
        ValidateDocumentMetadata(dto.Title, dto.Description, dto.DocumentDate);
        await CheckPetAccessAsync(dto.PetId);
        await EnsureDocumentTypeExistsAsync(dto.DocumentTypeId);

        var document = new PetDocument
        {
            Id = Guid.NewGuid(),
            PetId = dto.PetId,
            Title = dto.Title.Trim(),
            Description = dto.Description?.Trim(),
            DocumentDate = dto.DocumentDate.Date,
            DocumentTypeId = dto.DocumentTypeId,
            Files = new List<PetDocumentFile>()
        };

        var savedPaths = new List<string>();

        try
        {
            if (dto.Files != null && dto.Files.Any())
            {
                int order = 1;
                foreach (var formFile in dto.Files)
                {
                    if (formFile.Length == 0)
                    {
                        continue;
                    }

                    ValidateFile(formFile);

                    var savedPath = await _fileStorage.SaveFileAsync(formFile, "pet-documents");
                    savedPaths.Add(savedPath);

                    document.Files.Add(new PetDocumentFile
                    {
                        Id = Guid.NewGuid(),
                        FilePath = savedPath,
                        ContentType = formFile.ContentType,
                        OrderNumber = order
                    });

                    order++;
                }
            }

            await _context.PetDocuments.AddAsync(document);
            await _context.SaveChangesAsync();
        }
        catch (Exception)
        {
            foreach (var path in savedPaths)
            {
                await _fileStorage.DeleteFileAsync(path);
            }

            throw;
        }

        await _context.Entry(document).Reference(d => d.DocumentType).LoadAsync();

        return PetDocumentMap.ToDto(document);
    }

    public async Task UpdateAsync(Guid id, UpdatePetDocumentDto dto)
    {
        ValidateDocumentMetadata(dto.Title, dto.Description, dto.DocumentDate);

        var document = await _context.PetDocuments.FirstOrDefaultAsync(d => d.Id == id);

        if (document == null)
        {
            throw new KeyNotFoundException("Document not found.");
        }

        await CheckPetAccessAsync(document.PetId);

        if (document.DocumentTypeId != dto.DocumentTypeId)
        {
            await EnsureDocumentTypeExistsAsync(dto.DocumentTypeId);
        }

        document.Title = dto.Title.Trim();
        document.Description = dto.Description?.Trim();
        document.DocumentDate = dto.DocumentDate.Date;
        document.DocumentTypeId = dto.DocumentTypeId;

        _context.PetDocuments.Update(document);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var document = await _context.PetDocuments
            .Include(d => d.Files)
            .FirstOrDefaultAsync(d => d.Id == id);

        if (document == null)
        {
            throw new KeyNotFoundException("Document not found.");
        }

        await CheckPetAccessAsync(document.PetId);

        if (document.Files.Any())
        {
            _context.PetDocumentFiles.RemoveRange(document.Files);
        }

        _context.PetDocuments.Remove(document);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<PetDocumentFileDto>> AddFilesAsync(Guid documentId, List<IFormFile> files)
    {
        if (files == null || !files.Any())
        {
            throw new ArgumentException("No files provided.");
        }

        var document = await _context.PetDocuments
            .Include(d => d.Files)
            .FirstOrDefaultAsync(d => d.Id == documentId);

        if (document == null)
        {
            throw new KeyNotFoundException("Document not found.");
        }

        await CheckPetAccessAsync(document.PetId);

        int currentMaxOrder = document.Files.Any()
            ? document.Files.Max(f => f.OrderNumber)
            : 0;

        var newFiles = new List<PetDocumentFile>();
        var savedPaths = new List<string>();

        try
        {
            foreach (var formFile in files)
            {
                if (formFile.Length == 0)
                {
                    continue;
                }

                ValidateFile(formFile);

                currentMaxOrder++;
                var savedPath = await _fileStorage.SaveFileAsync(formFile, "pet-documents");
                savedPaths.Add(savedPath);

                var petDocumentFile = new PetDocumentFile
                {
                    Id = Guid.NewGuid(),
                    PetDocumentId = document.Id,
                    FilePath = savedPath,
                    ContentType = formFile.ContentType,
                    OrderNumber = currentMaxOrder
                };

                newFiles.Add(petDocumentFile);
            }

            if (newFiles.Any())
            {
                await _context.PetDocumentFiles.AddRangeAsync(newFiles);
                await _context.SaveChangesAsync();
            }
        }
        catch (Exception)
        {
            foreach (var path in savedPaths)
            {
                await _fileStorage.DeleteFileAsync(path);
            }

            throw;
        }

        return newFiles.Select(f => new PetDocumentFileDto
        {
            Id = f.Id,
            FilePath = f.FilePath,
            ContentType = f.ContentType,
            OrderNumber = f.OrderNumber
        }).ToList();
    }

    public async Task DeleteFileAsync(Guid documentId, Guid fileId)
    {
        var document = await _context.PetDocuments
            .Include(d => d.Files)
            .FirstOrDefaultAsync(d => d.Id == documentId);

        if (document == null)
        {
            throw new KeyNotFoundException("Document not found.");
        }

        await CheckPetAccessAsync(document.PetId);

        var fileToDelete = document.Files.FirstOrDefault(f => f.Id == fileId);

        if (fileToDelete == null)
        {
            throw new KeyNotFoundException("File not found in this document.");
        }

        _context.PetDocumentFiles.Remove(fileToDelete);

        await _context.SaveChangesAsync();
    }

    // --- Helpers ---

    private async Task CheckPetAccessAsync(Guid petId)
    {
        if (_currentUserService.IsAdmin)
        {
            return;
        }

        var isOwner = await _context.PetOwners
            .AnyAsync(po => po.PetId == petId && po.UserId == _currentUserService.UserId && po.IsConfirmed);

        if (!isOwner)
        {
            throw new UnauthorizedAccessException("You do not have access to this pet's documents.");
        }
    }

    private void ValidateDocumentMetadata(string title, string? description, DateTime documentDate)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Title cannot be empty.");
        }

        if (title.Length > 150)
        {
            throw new ArgumentException("Title cannot exceed 150 characters.");
        }

        if (description?.Length > 1000)
        {
            throw new ArgumentException("Description cannot exceed 1000 characters.");
        }

        if (documentDate.Date > DateTime.UtcNow.Date)
        {
            throw new ArgumentException("Document date cannot be in the future.");
        }
    }

    private async Task EnsureDocumentTypeExistsAsync(int documentTypeId)
    {
        var docTypeExists = await _context.DocumentTypes.AnyAsync(dt => dt.Id == documentTypeId);

        if (!docTypeExists)
        {
            throw new KeyNotFoundException("Document type not found.");
        }
    }

    private void ValidateFile(IFormFile file)
    {
        const long maxFileSize = 50 * 1024 * 1024;

        if (file.Length > maxFileSize)
        {
            throw new ArgumentException($"File '{file.FileName}' exceeds the 50 MB limit.");
        }

        var contentType = file.ContentType.ToLower();

        if (contentType.StartsWith("image/") || contentType.StartsWith("video/"))
        {
            return;
        }

        var allowedDocumentTypes = new[]
        {
            "application/pdf",
            "application/msword",
            "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            "application/vnd.ms-excel",
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
        };

        if (!allowedDocumentTypes.Contains(contentType))
        {
            throw new ArgumentException($"File type '{contentType}' is not allowed. Only images, videos, PDF, Word, and Excel files are supported.");
        }
    }
}
