using MP.Common.DTO.BreedSpecies;
using MP.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MP.BLL.Mapping;

public static class BreedMap
{
    public static BreedDto ToDto(Breed breed)
    {
        if (breed == null)
        {
            return null!;
        }

        return new BreedDto
        {
            Id = breed.Id,
            Name = breed.Name,
            SpeciesId = breed.SpeciesId
        };
    }
}
