using System;
using System.Collections.Generic;
using System.Text;

namespace MP.Common.DTO.Auth;

public class TokenResponseDto
{
    public string AccessToken { get; init; } = null!;
    public string RefreshToken { get; set; } = null!;
}
