using MP.DAL.Models.Audit;
using System;
using System.Collections.Generic;
using System.Text;

namespace MP.DAL.Models;

public class PetOwner : BaseAuditModel
{
    public Guid Id { get; set; }

    public Guid PetId { get; set; }
    public Pet Pet { get; set; } = null!;

    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public bool IsPrimaryOwner { get; set; } = false;

    public bool IsConfirmed { get; set; } = false;
}
