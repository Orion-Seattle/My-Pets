using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MP.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MP.DAL.Data.Config;

public class BreedConfig : IEntityTypeConfiguration<Breed>
{
    public void Configure(EntityTypeBuilder<Breed> breed)
    {
        breed.HasKey(b => b.Id);

        breed.Property(b => b.Name)
            .IsRequired()
            .HasMaxLength(100);

        breed.HasOne(b => b.Species)
            .WithMany(s => s.Breeds)
            .HasForeignKey(b => b.SpeciesId)
            .OnDelete(DeleteBehavior.Restrict);

        breed.HasQueryFilter(b => !b.IsDeleted);
    }
}
