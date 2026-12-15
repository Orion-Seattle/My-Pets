using System;
using System.Collections.Generic;
using System.Text;

namespace MP.Common.DTO.PetOwner;

public class PetOwnerDto
{
    public Guid Id { get; init; }
    public Guid PetId { get; init; }
    public Guid UserId { get; init; }
    public string Username { get; init; } = null!;
    public string UserFullName { get; init; } = null!;
    public bool IsPrimaryOwner { get; init; }
    public bool IsConfirmed { get; init; }
}
