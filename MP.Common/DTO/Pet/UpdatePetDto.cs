using System;
using System.Collections.Generic;
using System.Text;

namespace MP.Common.DTO.Pet;

public class UpdatePetDto
{
    public string Name { get; init; } = null!;
    public DateTime BirthDate { get; init; }
    public string? ChipNumber { get; init; }
    public int? BreedId { get; init; }
}
