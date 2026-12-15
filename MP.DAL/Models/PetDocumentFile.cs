using MP.DAL.Models.Audit;
using System;
using System.Collections.Generic;
using System.Text;

namespace MP.DAL.Models;

public class PetDocumentFile : BaseAuditModel
{
    public Guid Id { get; set; }

    public Guid PetDocumentId { get; set; }
    public PetDocument PetDocument { get; set; } = null!;

    public string FilePath { get; set; } = null!;

    public string ContentType { get; set; } = null!;

    public int OrderNumber { get; set; }
}
