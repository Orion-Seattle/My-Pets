using MP.Common.DTO.User;
using MP.Common.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MP.BLL.Interfaces.Admin;

public interface IAdminUserService
{
    Task ChangeRoleAsync(Guid targetUserId, Role newRole);
    Task<IEnumerable<UserDto>> GetAllUsersAsync();
    Task<IEnumerable<UserDto>> SearchUsersAsync(string query);
    Task DeleteUserAsync(Guid targetUserId);
}
