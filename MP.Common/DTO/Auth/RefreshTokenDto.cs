using System;
using System.Collections.Generic;
using System.Text;

namespace MP.Common.DTO.Auth;

public class RefreshTokenDto
{
    public string AccessToken { get; init; } = null!;
    public string RefreshToken { get; init; } = null!;
}
