using System;
using System.Collections.Generic;
using System.Text;

namespace MP.Common.DTO.Document;

public class PetDocumentFileDto
{
    public Guid Id { get; init; }
    public string FilePath { get; init; } = null!;
    public string ContentType { get; init; } = null!;
    public int OrderNumber { get; init; }
}
