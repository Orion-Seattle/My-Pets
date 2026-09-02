using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MP.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MP.DAL.Data.Config;

public class DocumentTypeConfig : IEntityTypeConfiguration<DocumentType>
{
    public void Configure(EntityTypeBuilder<DocumentType> docType)
    {
        docType.HasKey(d => d.Id);

        docType.Property(d => d.Name)
            .IsRequired()
            .HasMaxLength(100);

        docType.HasQueryFilter(d => !d.IsDeleted);
    }
}
