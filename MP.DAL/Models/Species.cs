using MP.DAL.Models.Audit;
using System;
using System.Collections.Generic;
using System.Text;

namespace MP.DAL.Models;

public class Species : BaseAuditModel
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;

    public ICollection<Breed> Breeds { get; set; } = [];
}
