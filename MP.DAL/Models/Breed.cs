using MP.DAL.Models.Audit;
using System;
using System.Collections.Generic;
using System.Text;

namespace MP.DAL.Models;

public class Breed : BaseAuditModel
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;

    public int SpeciesId { get; set; }
    public Species Species { get; set; } = null!;

    public ICollection<Pet> Pets { get; set; } = [];
}
