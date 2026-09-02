using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MP.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MP.DAL.Data.Config;

public class UserConfig : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> user)
    {
        user.HasKey(u => u.Id);

        user.Property(u => u.Lastname)
            .IsRequired()
            .HasMaxLength(50);

        user.Property(u => u.Firstname)
            .IsRequired()
            .HasMaxLength(50);

        user.Property(u => u.Middlename)
            .IsRequired()
            .HasMaxLength(50);

        user.Property(u => u.Username)
            .IsRequired()
            .HasMaxLength(50);

        user.Property(u => u.Email)
            .IsRequired()
            .HasMaxLength(255);

        user.Property(u => u.PasswordHash)
            .IsRequired()
            .HasMaxLength(255);

        user.Property(u => u.Role)
            .IsRequired();

        user.HasIndex(u => u.Email)
            .IsUnique();

        user.HasQueryFilter(u => !u.IsDeleted);
    }
}
