using System;
using System.Collections.Generic;
using System.Text;

namespace MP.DAL.Models.Audit;

public abstract class BaseAuditModel : IAuditModel
{
    public Guid CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }

    public Guid? UpdatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public bool IsDeleted { get; set; } = false;
    public Guid? DeletedBy { get; set; }
    public DateTime? DeletedAt { get; set; }
}
