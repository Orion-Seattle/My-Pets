using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MP.BLL.Interfaces;
using MP.BLL.Mapping;
using MP.Common.DTO.Pet;
using MP.DAL.Data;
using MP.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MP.BLL.Services;

public class PetService : IPetService
{
    private readonly MpDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly IFileStorageService _fileStorage;
    private readonly Guid _userId;
    private readonly bool _isAdmin;

    public PetService(
        MpDbContext context,
        ICurrentUserService currentUserService,
        IFileStorageService fileStorage)
    {
        _context = context;
        _currentUserService = currentUserService;
        _fileStorage = fileStorage;

        _userId = _currentUserService.UserId;
        _isAdmin = _currentUserService.IsAdmin;
    }

    public async Task<IEnumerable<PetDto>> GetAllAsync()
    {
        var pets = await _context.Pets
            .AsNoTracking()
            .Include(p => p.Breed)
            .Where(p => p.PetOwners.Any(po => 
                po.UserId == _userId 
                && po.IsConfirmed)) 
            .OrderBy(p => p.Name)
            .ToListAsync();

        return pets.Select(PetMap.ToDto);
    }

    public async Task<PetDto> GetByIdAsync(Guid id)
    {
        var pet = await GetAndCheckAccessAsync(id, trackChanges: false);
        return PetMap.ToDto(pet);
    }

    public async Task<PetDto> AddAsync(AddPetDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            throw new ArgumentException("Pet name cannot be empty.");
        }

        if (dto.Name.Length > 50)
        {
            throw new ArgumentException("Pet name cannot exceed 50 characters.");
        }

        if (dto.BirthDate > DateTime.UtcNow)
        {
            throw new ArgumentException("Birth date cannot be in the future.");
        }

        string? cleanChipNumber = null;

        if (!string.IsNullOrWhiteSpace(dto.ChipNumber))
        {
            cleanChipNumber = dto.ChipNumber.Trim();

            if (cleanChipNumber.Length > 50)
            {
                throw new ArgumentException("Chip number cannot exceed 50 characters.");
            }

            var isChipTaken = await _context.Pets.AnyAsync(p => p.ChipNumber == cleanChipNumber);

            if (isChipTaken)
            {
                throw new ArgumentException($"Pet with chip number '{cleanChipNumber}' already exists.");
            }
        }

        if (dto.BreedId.HasValue)
        {
            var breedExists = await _context.Breeds.AnyAsync(b => b.Id == dto.BreedId.Value);

            if (!breedExists)
            {
                throw new KeyNotFoundException("Specified breed not found.");
            }
        }

        var pet = new Pet
        {
            Id = Guid.NewGuid(),
            Name = dto.Name.Trim(),
            BirthDate = dto.BirthDate,
            ChipNumber = cleanChipNumber,
            BreedId = dto.BreedId,
            PetOwners = new List<PetOwner>
            {
                new PetOwner 
                { 
                    UserId = _userId, 
                    IsPrimaryOwner = true, 
                    IsConfirmed = true 
                }
            }
        };

        await _context.Pets.AddAsync(pet);
        await _context.SaveChangesAsync();

        if (pet.BreedId.HasValue)
        {
            await _context.Entry(pet).Reference(p => p.Breed).LoadAsync();
        }

        return PetMap.ToDto(pet);
    }

    public async Task UpdateAsync(Guid id, UpdatePetDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            throw new ArgumentException("Pet name cannot be empty.");
        }

        if (dto.Name.Length > 50)
        {
            throw new ArgumentException("Pet name cannot exceed 50 characters.");
        }

        if (dto.BirthDate > DateTime.UtcNow)
        {
            throw new ArgumentException("Birth date cannot be in the future.");
        }

        string? cleanChipNumber = null;

        if (!string.IsNullOrWhiteSpace(dto.ChipNumber))
        {
            cleanChipNumber = dto.ChipNumber.Trim();

            if (cleanChipNumber.Length > 50)
            {
                throw new ArgumentException("Chip number cannot exceed 50 characters.");
            }

            var isChipTaken = await _context.Pets.AnyAsync(p => p.ChipNumber == cleanChipNumber && p.Id != id);

            if (isChipTaken)
            {
                throw new ArgumentException($"Pet with chip number '{cleanChipNumber}' already exists.");
            }
        }

        var pet = await GetAndCheckAccessAsync(id);

        if (dto.BreedId.HasValue && dto.BreedId != pet.BreedId)
        {
            var breedExists = await _context.Breeds.AnyAsync(b => b.Id == dto.BreedId.Value);

            if (!breedExists)
            {
                throw new KeyNotFoundException("Specified breed not found.");
            }
        }

        pet.Name = dto.Name.Trim();
        pet.BirthDate = dto.BirthDate;
        pet.ChipNumber = cleanChipNumber;
        pet.BreedId = dto.BreedId;

        _context.Pets.Update(pet);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var pet = await GetAndCheckAccessAsync(id);

        await _context.Entry(pet)
            .Collection(p => p.Documents)
            .Query()
            .Include(d => d.Files)
            .LoadAsync();

        if (pet.PetOwners.Any())
        {
            _context.PetOwners.RemoveRange(pet.PetOwners);
        }

        if (pet.Documents.Any())
        {
            foreach (var doc in pet.Documents)
            {
                if (doc.Files.Any())
                {
                    _context.PetDocumentFiles.RemoveRange(doc.Files);
                }
            }
            _context.PetDocuments.RemoveRange(pet.Documents);
        }

        _context.Pets.Remove(pet);

        await _context.SaveChangesAsync();
    }

    public async Task<string> UploadPhotoAsync(Guid id, IFormFile photo)
    {
        var pet = await GetAndCheckAccessAsync(id);

        if (photo == null || photo.Length == 0)
            throw new ArgumentException("Photo file is empty.");

        if (!string.IsNullOrEmpty(pet.PhotoPath))
        {
            await _fileStorage.DeleteFileAsync(pet.PhotoPath);
        }

        var savedPath = await _fileStorage.SaveFileAsync(photo, "pets");

        pet.PhotoPath = savedPath;
        await _context.SaveChangesAsync();

        return savedPath;
    }

    public async Task DeletePhotoAsync(Guid id)
    {
        var pet = await GetAndCheckAccessAsync(id);

        if (!string.IsNullOrEmpty(pet.PhotoPath))
        {
            await _fileStorage.DeleteFileAsync(pet.PhotoPath);
            pet.PhotoPath = null;
            await _context.SaveChangesAsync();
        }
    }

    private async Task<Pet> GetAndCheckAccessAsync(Guid id, bool trackChanges = true)
    {
        var query = _context.Pets
            .Include(p => p.Breed)
            .Include(p => p.PetOwners)
            .AsQueryable();

        if (!trackChanges)
        {
            query = query.AsNoTracking();
        }

        var pet = await query.FirstOrDefaultAsync(p => p.Id == id);

        if (pet == null)
        {
            throw new KeyNotFoundException("Pet not found.");
        }

        var isOwner = pet.PetOwners.Any(po => po.UserId == _userId && po.IsConfirmed);

        if (!_isAdmin && !isOwner)
        {
            throw new UnauthorizedAccessException("You do not have access to this pet.");
        }

        return pet;
    }
}
