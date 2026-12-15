using System;
using System.Collections.Generic;
using System.Text;

namespace MP.Common.DTO.PetOwner;

public class PendingInvitationDto
{
    public Guid Id { get; init; }
    public Guid PetId { get; init; }
    public string PetName { get; init; } = null!;
}
