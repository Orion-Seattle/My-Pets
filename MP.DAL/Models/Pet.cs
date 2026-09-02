using MP.DAL.Models.Audit;
using System;
using System.Collections.Generic;
using System.Text;

namespace MP.DAL.Models;

public class Pet : BaseAuditModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public DateTime BirthDate { get; set; }
    public string? ChipNumber { get; set; }
    public string? PhotoPath { get; set; }

    public int? BreedId { get; set; }
    public Breed? Breed { get; set; }

    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public ICollection<PetDocument> Documents { get; set; } = [];
}
