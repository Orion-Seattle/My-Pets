using System;
using System.Collections.Generic;
using System.Text;

namespace MP.Common.DTO.Auth;

public class UserLoginDto
{
    public string Username { get; init; } = null!;
    public string Password { get; init; } = null!;
}
