using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MP.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MP.DAL.Data.Config;

public class SpeciesConfig : IEntityTypeConfiguration<Species>
{
    public void Configure(EntityTypeBuilder<Species> species)
    {

        species.HasKey(s => s.Id);

        species.Property(s => s.Name)
            .IsRequired()
            .HasMaxLength(50);

        species.HasQueryFilter(s => !s.IsDeleted);
    }
}
