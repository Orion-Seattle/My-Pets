using System;
using System.Collections.Generic;
using System.Text;

namespace MP.Common.DTO.Auth;

public class UserRegisterDto
{
    public string Username { get; init; } = null!;
    public string Lastname { get; init; } = null!;
    public string Firstname { get; init; } = null!;
    public string Middlename { get; init; } = null!;
    public string Email { get; init; } = null!;
    public string Password { get; init; } = null!;
}
