using MP.Common.DTO.Auth;
using MP.Common.DTO.User;
using System;
using System.Collections.Generic;
using System.Text;

namespace MP.BLL.Interfaces;

public interface IAuthService
{
    Task<UserDto> RegisterAsync(UserRegisterDto dto);
    Task ConfirmEmailAsync(Guid userId, Guid token);
    Task ResendConfirmEmailAsync(ResendConfirmationDto dto);
    Task<TokenResponseDto> LoginAsync(UserLoginDto dto);
    Task<TokenResponseDto> RefreshTokenAsync(RefreshTokenDto dto);
    Task ChangePasswordAsync(ChangePasswordDto dto);
}
