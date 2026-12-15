using Microsoft.EntityFrameworkCore;
using MP.BLL.Interfaces;
using MP.BLL.Mapping;
using MP.Common.DTO.Document;
using MP.DAL.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace MP.BLL.Services;

public class DocumentTypeService : IDocumentTypeService
{
    private readonly MpDbContext _context;

    public DocumentTypeService(MpDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<DocumentTypeDto>> GetAllAsync()
    {
        var docTypes = await _context.DocumentTypes
            .AsNoTracking()
            .OrderBy(d => d.Name)
            .ToListAsync();

        return docTypes.Select(DocumentTypeMap.ToDto);
    }
}
