using MP.Common.DTO.BreedSpecies;
using System;
using System.Collections.Generic;
using System.Text;

namespace MP.BLL.Interfaces;

public interface IBreedSpeciesService
{
    Task<IEnumerable<SpeciesDto>> GetAllSpeciesAsync();

    Task<IEnumerable<BreedDto>> GetBreedsBySpeciesAsync(int speciesId);

    Task<IEnumerable<BreedDto>> SearchBreedsAsync(int? speciesId, string? query);
}
