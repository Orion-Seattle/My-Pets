using System;
using System.Collections.Generic;
using System.Text;

namespace MP.DAL.Models.Audit;

public interface IAuditModel
{
    Guid CreatedBy { get; set; }
    DateTime CreatedAt { get; set; }

    Guid? UpdatedBy { get; set; }
    DateTime? UpdatedAt { get; set; }

    bool IsDeleted { get; set; }
    Guid? DeletedBy { get; set; }
    DateTime? DeletedAt { get; set; }
}
