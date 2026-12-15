using MP.Common.DTO.BreedSpecies;
using MP.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MP.BLL.Mapping;

public static class SpeciesMap
{
    public static SpeciesDto ToDto(Species species)
    {
        if (species == null)
        {
            return null!;
        }

        return new SpeciesDto
        {
            Id = species.Id,
            Name = species.Name
        };
    }
}
