using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MP.DAL.Models;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace MP.DAL.Data.Config;

public class PetOwnerConfig : IEntityTypeConfiguration<PetOwner>
{
    public void Configure(EntityTypeBuilder<PetOwner> petOwner)
    {
        petOwner.HasKey(po => po.Id);

        petOwner.HasIndex(po => new { po.PetId, po.UserId })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        petOwner.HasOne(po => po.Pet)
            .WithMany(p => p.PetOwners)
            .HasForeignKey(po => po.PetId)
            .OnDelete(DeleteBehavior.Cascade);

        petOwner.HasOne(po => po.User)
            .WithMany(p => p.PetOwners)
            .HasForeignKey(po => po.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        petOwner.HasQueryFilter(po => !po.IsDeleted);
    }
}
