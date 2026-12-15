using System;
using System.Collections.Generic;
using System.Text;

namespace MP.Common.DTO.BreedSpecies;

public class BreedDto
{
    public int Id { get; init; }
    public string Name { get; init; } = null!;
    public int SpeciesId { get; init; }
}
