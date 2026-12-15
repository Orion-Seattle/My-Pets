using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MP.BLL.Interfaces;
using MP.Common.DTO.Pet;

namespace MP.PL.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class PetController : ControllerBase
{
    private readonly IPetService _petService;

    public PetController(IPetService petService)
    {
        _petService = petService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var pets = await _petService.GetAllAsync();
        return Ok(pets);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var pet = await _petService.GetByIdAsync(id);
        return Ok(pet);
    }

    [HttpPost]
    public async Task<IActionResult> Add([FromBody] AddPetDto dto)
    {
        var pet = await _petService.AddAsync(dto);
        return Ok(pet);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePetDto dto)
    {
        await _petService.UpdateAsync(id, dto);
        return Ok(new { message = "Pet profile is updated." });
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _petService.DeleteAsync(id);
        return Ok(new { message = "Pet profile is deleted." });
    }

    [HttpPost("{id:guid}/photo")]
    public async Task<IActionResult> UploadPhoto(Guid id, IFormFile photo)
    {
        var photoPath = await _petService.UploadPhotoAsync(id, photo);

        return Ok(new
        {
            photoPath = photoPath,
            message = "Photo is uploaded successfully."
        });
    }

    [HttpDelete("{id:guid}/photo")]
    public async Task<IActionResult> DeletePhoto(Guid id)
    {
        await _petService.DeletePhotoAsync(id);
        return Ok(new { message = "Photo is deleted." });
    }
}
