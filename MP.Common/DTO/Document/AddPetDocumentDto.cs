using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace MP.Common.DTO.Document;

public class AddPetDocumentDto
{
    public Guid PetId { get; init; }
    public string Title { get; init; } = null!;
    public string? Description { get; init; }
    public DateTime DocumentDate { get; init; }
    public int DocumentTypeId { get; init; }
    public List<IFormFile>? Files { get; init; }
}
