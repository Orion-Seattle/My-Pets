using MP.Common.DTO.PetOwner;
using MP.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MP.BLL.Mapping;

public static class PetOwnerMap
{
    public static PetOwnerDto ToDto(PetOwner petOwner)
    {
        if (petOwner == null)
        {
            return null!;
        }

        return new PetOwnerDto
        {
            Id = petOwner.Id,
            PetId = petOwner.PetId,
            UserId = petOwner.UserId,
            Username = petOwner.User?.Username ?? "Unknown",
            UserFullName = $"{petOwner.User?.Firstname} {petOwner.User?.Lastname}".Trim(),
            IsPrimaryOwner = petOwner.IsPrimaryOwner,
            IsConfirmed = petOwner.IsConfirmed
        };
    }

    public static PendingInvitationDto ToInvitationDto(PetOwner petOwner)
    {
        if (petOwner == null)
        {
            return null!;
        }

        return new PendingInvitationDto
        {
            Id = petOwner.Id,
            PetId = petOwner.PetId,
            PetName = petOwner.Pet?.Name ?? "Unknown Pet"
        };
    }
}
