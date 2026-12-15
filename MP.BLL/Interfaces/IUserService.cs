using MP.Common.DTO.User;
using System;
using System.Collections.Generic;
using System.Text;

namespace MP.BLL.Interfaces;

public interface IUserService
{
    Task<UserDto> GetProfileAsync();
    Task UpdateAsync(UpdateUserDto dto);
    Task DeleteAsync();
}
