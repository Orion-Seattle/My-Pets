using MP.Common.DTO.Pet;
using MP.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MP.BLL.Mapping;

public static class PetMap
{
    public static PetDto ToDto(Pet pet)
    {
        if (pet == null)
        {
            return null!;
        }

        return new PetDto
        {
            Id = pet.Id,
            Name = pet.Name,
            BirthDate = pet.BirthDate,
            ChipNumber = pet.ChipNumber,
            PhotoPath = pet.PhotoPath,
            BreedId = pet.BreedId,
            BreedName = pet.Breed?.Name
        };
    }
}
