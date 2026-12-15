using System;
using System.Collections.Generic;
using System.Text;

namespace MP.Common.DTO.Auth;

public class ResendConfirmationDto
{
    public string Email { get; init; } = null!;
}
