using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MP.BLL.Interfaces;
using MP.Common.DTO.PetOwner;

namespace MP.PL.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class PetOwnerController : ControllerBase
{
    private readonly IPetOwnerService _petOwnerService;

    public PetOwnerController(IPetOwnerService petOwnerService)
    {
        _petOwnerService = petOwnerService;
    }

    [HttpGet("pet/{petId:guid}")]
    public async Task<IActionResult> GetOwnersByPetId(Guid petId)
    {
        var owners = await _petOwnerService.GetOwnersByPetIdAsync(petId);
        return Ok(owners);
    }

    [HttpGet("invitations")]
    public async Task<IActionResult> GetMyPendingInvitations()
    {
        var invitations = await _petOwnerService.GetMyPendingInvitationsAsync();
        return Ok(invitations);
    }

    [HttpPost]
    public async Task<IActionResult> Add([FromBody] AddPetOwnerDto dto)
    {
        var owner = await _petOwnerService.AddAsync(dto);
        return Ok(owner);
    }

    [HttpPost("{id:guid}/accept")]
    public async Task<IActionResult> AcceptInvitation(Guid id)
    {
        await _petOwnerService.AcceptInvitationAsync(id);
        return Ok(new { message = "Invitation accepted successfully." });
    }

    [HttpPost("{id:guid}/decline")]
    public async Task<IActionResult> DeclineInvitation(Guid id)
    {
        await _petOwnerService.DeclineInvitationAsync(id);
        return Ok(new { message = "Invitation declined." });
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _petOwnerService.DeleteAsync(id);
        return Ok(new { message = "Owner removed successfully." });
    }

    [HttpPost("{id:guid}/transfer-ownership")]
    public async Task<IActionResult> TransferPrimaryOwnership(Guid id)
    {
        await _petOwnerService.TransferPrimaryOwnershipAsync(id);
        return Ok(new { message = "Primary ownership transferred successfully." });
    }
}
