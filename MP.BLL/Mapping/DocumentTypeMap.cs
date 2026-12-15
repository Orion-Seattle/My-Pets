using MP.Common.DTO.Document;
using MP.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MP.BLL.Mapping;

public static class DocumentTypeMap
{
    public static DocumentTypeDto ToDto(DocumentType docType)
    {
        if (docType == null)
        {
            return null!;
        }

        return new DocumentTypeDto
        {
            Id = docType.Id,
            Name = docType.Name
        };
    }
}
