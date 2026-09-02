using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MP.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MP.DAL.Data.Config;

public class PetDocumentConfig : IEntityTypeConfiguration<PetDocument>
{
    public void Configure(EntityTypeBuilder<PetDocument> doc)
    {
        doc.HasKey(d => d.Id);

        doc.Property(d => d.Title)
            .IsRequired()
            .HasMaxLength(150);

        doc.Property(d => d.Description)
            .HasMaxLength(1000);

        doc.Property(d => d.DocumentDate)
            .IsRequired()
            .HasColumnType("date");

        doc.Property(d => d.FilePath)
            .IsRequired()
            .HasMaxLength(500);

        doc.Property(d => d.FileName)
            .IsRequired()
            .HasMaxLength(255);

        doc.HasOne(d => d.DocumentType)
            .WithMany()
            .HasForeignKey(d => d.DocumentTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        doc.HasQueryFilter(d => !d.IsDeleted);
    }
}
