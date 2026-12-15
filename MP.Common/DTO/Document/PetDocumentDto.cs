using System;
using System.Collections.Generic;
using System.Text;

namespace MP.Common.DTO.Document;

public class PetDocumentDto
{
    public Guid Id { get; init; }
    public string Title { get; init; } = null!;
    public string? Description { get; init; }
    public DateTime DocumentDate { get; init; }

    public int DocumentTypeId { get; init; }
    public string DocumentTypeName { get; init; } = null!;

    public Guid PetId { get; init; }

    public List<PetDocumentFileDto> Files { get; init; } = new();
}
