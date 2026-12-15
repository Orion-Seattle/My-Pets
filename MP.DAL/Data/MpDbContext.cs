using Microsoft.EntityFrameworkCore;
using MP.DAL.Models;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace MP.DAL.Data;

public class MpDbContext : DbContext
{
    public MpDbContext(DbContextOptions<MpDbContext> options) : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<Species> Species { get; set; }
    public DbSet<Breed> Breeds { get; set; }
    public DbSet<Pet> Pets { get; set; }
    public DbSet<PetOwner> PetOwners { get; set; }
    public DbSet<DocumentType> DocumentTypes { get; set; }
    public DbSet<PetDocument> PetDocuments { get; set; }
    public DbSet<PetDocumentFile> PetDocumentFiles { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        base.OnModelCreating(modelBuilder);
    }
}
