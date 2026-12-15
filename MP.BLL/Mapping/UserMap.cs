using MP.Common.DTO.User;
using MP.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace OQS.BLL.Mapping;

public static class UserMap
{
    public static UserDto ToDto(User user)
    {
        if (user == null)
        {
            return null!;
        }

        return new UserDto
        {
            Id = user.Id,
            Lastname = user.Lastname,
            Firstname = user.Firstname,
            Middlename = user.Middlename ?? string.Empty,
            Username = user.Username,
            Email = user.Email,
            Role = user.Role.ToString()
        };
    }
}
