using System;
using System.Collections.Generic;
using System.Text;

namespace MP.Common.DTO.PetOwner;

public class AddPetOwnerDto
{
    public Guid PetId { get; init; }
    public string UserIdentifier { get; init; } = null!;
}
