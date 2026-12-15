using System;
using System.Collections.Generic;
using System.Text;

namespace MP.Common.DTO.Auth;

public class ChangePasswordDto
{
    public string OldPassword { get; init; } = null!;
    public string NewPassword { get; init; } = null!;
}
