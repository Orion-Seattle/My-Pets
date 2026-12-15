using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MP.BLL.Interfaces;

namespace MP.PL.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class BreedSpeciesController : ControllerBase
{
    private readonly IBreedSpeciesService _breedSpeciesService;

    public BreedSpeciesController(IBreedSpeciesService breedSpeciesService)
    {
        _breedSpeciesService = breedSpeciesService;
    }

    [HttpGet("species")]
    public async Task<IActionResult> GetAllSpecies()
    {
        var species = await _breedSpeciesService.GetAllSpeciesAsync();
        return Ok(species);
    }

    [HttpGet("species/{speciesId:int}/breeds")]
    public async Task<IActionResult> GetBreedsBySpecies(int speciesId)
    {
        var breeds = await _breedSpeciesService.GetBreedsBySpeciesAsync(speciesId);
        return Ok(breeds);
    }

    [HttpGet("breeds/search")]
    public async Task<IActionResult> SearchBreeds([FromQuery] int? speciesId, [FromQuery] string? query)
    {
        var breeds = await _breedSpeciesService.SearchBreedsAsync(speciesId, query);
        return Ok(breeds);
    }
}
