using System;
using System.Collections.Generic;
using System.Text;

namespace MP.Common.DTO.Pet;

public class PetDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = null!;
    public DateTime BirthDate { get; init; }
    public string? ChipNumber { get; init; }
    public string? PhotoPath { get; init; }
    public int? BreedId { get; init; }
    public string? BreedName { get; init; }
}
