using MP.DAL.Models.Audit;
using System;
using System.Collections.Generic;
using System.Text;

namespace MP.DAL.Models;

public class PetDocument : BaseAuditModel
{
    public Guid Id { get; set; }
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public DateTime DocumentDate { get; set; }

    public int DocumentTypeId { get; set; }
    public DocumentType DocumentType { get; set; } = null!;

    public string FilePath { get; set; } = null!;
    public string FileName { get; set; } = null!;

    public Guid PetId { get; set; }
    public Pet Pet { get; set; } = null!;
}
