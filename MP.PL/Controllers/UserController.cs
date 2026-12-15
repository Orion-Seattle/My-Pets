using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MP.BLL.Interfaces;
using MP.Common.DTO.User;

namespace MP.PL.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet("my-profile")]
    public async Task<IActionResult> GetProfile()
    {
        var user = await _userService.GetProfileAsync();
        return Ok(user);
    }

    [HttpPut("my-profile")]
    public async Task<IActionResult> UpdateMyProfile([FromBody] UpdateUserDto dto)
    {
        await _userService.UpdateAsync(dto);
        return Ok(new { message = "Profile is updated." });
    }

    [HttpDelete("my-profile")]
    public async Task<IActionResult> DeleteMyProfile()
    {
        await _userService.DeleteAsync();
        return Ok(new { message = "Profile is deleted." });
    }
}
