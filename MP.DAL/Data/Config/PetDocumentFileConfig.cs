using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MP.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MP.DAL.Data.Config;

public class PetDocumentFileConfig : IEntityTypeConfiguration<PetDocumentFile>
{
    public void Configure(EntityTypeBuilder<PetDocumentFile> file)
    {
        file.HasKey(f => f.Id);

        file.Property(f => f.FilePath)
            .IsRequired()
            .HasMaxLength(500);

        file.Property(f => f.ContentType)
            .IsRequired()
            .HasMaxLength(200);

        file.HasOne(x => x.PetDocument)
            .WithMany(pd => pd.Files)
            .HasForeignKey(x => x.PetDocumentId)
            .OnDelete(DeleteBehavior.Cascade);

        file.HasQueryFilter(d => !d.IsDeleted);
    }
}
