using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MP.BLL.Interfaces;
using MP.Common.DTO.Document;

namespace MP.PL.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class PetDocumentsController : ControllerBase
{
    private readonly IPetDocumentService _petDocumentService;

    public PetDocumentsController(IPetDocumentService petDocumentService)
    {
        _petDocumentService = petDocumentService;
    }

    [HttpGet("pet/{petId:guid}")]
    public async Task<IActionResult> GetByPetId(Guid petId)
    {
        var documents = await _petDocumentService.GetByPetIdAsync(petId);
        return Ok(documents);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var document = await _petDocumentService.GetByIdAsync(id);
        return Ok(document);
    }

    [HttpPost]
    public async Task<IActionResult> Add([FromForm] AddPetDocumentDto dto)
    {
        var document = await _petDocumentService.AddAsync(dto);
        return Ok(document);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePetDocumentDto dto)
    {
        await _petDocumentService.UpdateAsync(id, dto);
        return Ok(new { message = "Document updated successfully." });
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _petDocumentService.DeleteAsync(id);
        return Ok(new { message = "Document removed successfully." });
    }

    [HttpPost("{id:guid}/files")]
    public async Task<IActionResult> AddFiles(Guid id, [FromForm] List<IFormFile> files)
    {
        var addedFiles = await _petDocumentService.AddFilesAsync(id, files);
        return Ok(addedFiles);
    }

    [HttpDelete("{id:guid}/files/{fileId:guid}")]
    public async Task<IActionResult> DeleteFile(Guid id, Guid fileId)
    {
        await _petDocumentService.DeleteFileAsync(id, fileId);
        return Ok(new { message = "File removed successfully." });
    }
}
