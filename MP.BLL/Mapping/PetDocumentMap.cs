using MP.Common.DTO.Document;
using MP.DAL.Models;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;

namespace MP.BLL.Mapping;

public static class PetDocumentMap
{
    public static PetDocumentDto ToDto(PetDocument document)
    {
        if (document == null)
        {
            return null!;
        }

        return new PetDocumentDto
        {
            Id = document.Id,
            Title = document.Title,
            Description = document.Description,
            DocumentDate = document.DocumentDate,
            DocumentTypeId = document.DocumentTypeId,
            DocumentTypeName = document.DocumentType?.Name ?? string.Empty,
            PetId = document.PetId,
            Files = document.Files?.OrderBy(f => f.OrderNumber).Select(ToFileDto).ToList() ?? new()
        };
    }

    private static PetDocumentFileDto ToFileDto(PetDocumentFile file)
    {
        if (file == null)
        {
            return null!;
        }

        return new PetDocumentFileDto
        {
            Id = file.Id,
            FilePath = file.FilePath,
            ContentType = file.ContentType,
            OrderNumber = file.OrderNumber
        };
    }
}
