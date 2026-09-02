
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MP.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MP.DAL.Data.Config;

public class PetConfig : IEntityTypeConfiguration<Pet>
{
    public void Configure(EntityTypeBuilder<Pet> pet)
    {
        pet.HasKey(p => p.Id);

        pet.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(50);
        
        pet.Property(p => p.ChipNumber)
            .HasMaxLength(50);

        pet.Property(p => p.PhotoPath)
            .HasMaxLength(255);

        pet.Property(p => p.BirthDate)
            .IsRequired()
            .HasColumnType("date");

        pet.HasOne(p => p.User)
            .WithMany(u => u.Pets)
            .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        pet.HasOne(p => p.Breed)
            .WithMany(b => b.Pets)
            .HasForeignKey(p => p.BreedId)
            .OnDelete(DeleteBehavior.SetNull);

        pet.HasMany(p => p.Documents)
            .WithOne(d => d.Pet)
            .HasForeignKey(d => d.PetId)
            .OnDelete(DeleteBehavior.Cascade);

        pet.HasQueryFilter(p => !p.IsDeleted);
    }
}
