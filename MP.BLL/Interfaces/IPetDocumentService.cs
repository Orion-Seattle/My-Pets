using Microsoft.AspNetCore.Http;
using MP.Common.DTO.Document;
using System;
using System.Collections.Generic;
using System.Text;

namespace MP.BLL.Interfaces;

public interface IPetDocumentService
{
    Task<IEnumerable<PetDocumentDto>> GetByPetIdAsync(Guid petId);
    Task<PetDocumentDto> GetByIdAsync(Guid id);
    Task<PetDocumentDto> AddAsync(AddPetDocumentDto dto);
    Task UpdateAsync(Guid id, UpdatePetDocumentDto dto);
    Task DeleteAsync(Guid id);
    Task<IEnumerable<PetDocumentFileDto>> AddFilesAsync(Guid documentId, List<IFormFile> files);
    Task DeleteFileAsync(Guid documentId, Guid fileId);
}
