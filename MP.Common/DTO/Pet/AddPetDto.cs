using System;
using System.Collections.Generic;
using System.Text;

namespace MP.Common.DTO.Pet;

public class AddPetDto
{
    public string Name { get; set; } = null!;
    public DateTime BirthDate { get; set; }
    public string? ChipNumber { get; set; }
    public int? BreedId { get; set; }
}
