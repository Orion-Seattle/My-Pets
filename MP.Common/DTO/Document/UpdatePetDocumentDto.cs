using System;
using System.Collections.Generic;
using System.Text;

namespace MP.Common.DTO.Document;

public class UpdatePetDocumentDto
{
    public string Title { get; init; } = null!;
    public string? Description { get; init; }
    public DateTime DocumentDate { get; init; }
    public int DocumentTypeId { get; init; }
}
