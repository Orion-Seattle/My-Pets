using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MP.BLL.Interfaces;
using MP.BLL.Services;

namespace MP.PL.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class DocTypeController : ControllerBase
{
    private readonly IDocumentTypeService _docTypeService;

    public DocTypeController(IDocumentTypeService docTypeService)
    {
        _docTypeService = docTypeService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var docTypes = await _docTypeService.GetAllAsync();
        return Ok(docTypes);
    }
}
