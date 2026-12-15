using Microsoft.AspNetCore.Http;
using MP.Common.DTO.Pet;
using System;
using System.Collections.Generic;
using System.Text;

namespace MP.BLL.Interfaces;

public interface IPetService
{
    Task<IEnumerable<PetDto>> GetAllAsync();
    Task<PetDto> GetByIdAsync(Guid id);
    Task<PetDto> AddAsync(AddPetDto dto);
    Task UpdateAsync(Guid id, UpdatePetDto dto);
    Task DeleteAsync(Guid id);

    Task<string> UploadPhotoAsync(Guid id, IFormFile photo);
    Task DeletePhotoAsync(Guid id);
}
