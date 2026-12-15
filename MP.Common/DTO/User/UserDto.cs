using System;
using System.Collections.Generic;
using System.Text;

namespace MP.Common.DTO.User;

public class UserDto
{
    public Guid Id {  get; init; }
    public string Username { get; init; } = null!;
    public string Lastname { get; init; } = null!;
    public string Firstname { get; init; } = null!;
    public string? Middlename { get; init; }
    public string Email { get; init; } = null!;
    public string Role { get; init;  } = null!;
}
