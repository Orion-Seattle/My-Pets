using Microsoft.EntityFrameworkCore;
using MP.BLL.Interfaces;
using MP.BLL.Mapping;
using MP.Common.DTO.BreedSpecies;
using MP.DAL.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace MP.BLL.Services;

public class BreedSpeciesService : IBreedSpeciesService
{
    private readonly MpDbContext _context;

    public BreedSpeciesService(MpDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<SpeciesDto>> GetAllSpeciesAsync()
    {
        var species = await _context.Species
            .AsNoTracking()
            .OrderBy(s => s.Name)
            .ToListAsync();

        return species.Select(SpeciesMap.ToDto);
    }

    public async Task<IEnumerable<BreedDto>> GetBreedsBySpeciesAsync(int speciesId)
    {
        var speciesExists = await _context.Species.AnyAsync(s => s.Id == speciesId);
        if (!speciesExists)
        {
            throw new KeyNotFoundException($"Species with ID {speciesId} was not found.");
        }

        var breeds = await _context.Breeds
            .AsNoTracking()
            .Where(b => b.SpeciesId == speciesId)
            .OrderBy(b => b.Name)
            .ToListAsync();

        return breeds.Select(BreedMap.ToDto);
    }

    public async Task<IEnumerable<BreedDto>> SearchBreedsAsync(int? speciesId, string? query)
    {
        var dbQuery = _context.Breeds.AsNoTracking().AsQueryable();

        if (speciesId.HasValue)
        {
            var speciesExists = await _context.Species.AnyAsync(s => s.Id == speciesId.Value);
            if (!speciesExists)
            {
                throw new KeyNotFoundException($"Species with ID {speciesId.Value} was not found.");
            }

            dbQuery = dbQuery.Where(b => b.SpeciesId == speciesId.Value);
        }

        if (!string.IsNullOrWhiteSpace(query))
        {
            var cleanQuery = query.Trim().ToLower();
            dbQuery = dbQuery.Where(b => b.Name.ToLower().Contains(cleanQuery));
        }

        var breeds = await dbQuery
            .OrderBy(b => b.Name)
            .Take(20)
            .ToListAsync();

        return breeds.Select(BreedMap.ToDto);
    }
}
