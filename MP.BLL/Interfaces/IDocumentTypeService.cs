using MP.Common.DTO.Document;
using System;
using System.Collections.Generic;
using System.Text;

namespace MP.BLL.Interfaces;

public interface IDocumentTypeService
{
    Task<IEnumerable<DocumentTypeDto>> GetAllAsync();
}
