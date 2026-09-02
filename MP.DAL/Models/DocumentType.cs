using MP.DAL.Models.Audit;
using System;
using System.Collections.Generic;
using System.Text;

namespace MP.DAL.Models;

public class DocumentType : BaseAuditModel
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
}
