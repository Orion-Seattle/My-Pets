using Microsoft.AspNetCore.Http;
using MP.BLL.Interfaces;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace MP.BLL.Services;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Guid UserId
    {
        get
        {
            var userIdClaim = _httpContextAccessor
                .HttpContext?
                .User?
                .FindFirst(ClaimTypes.NameIdentifier)?
                .Value;

            if (string.IsNullOrEmpty(userIdClaim))
            {
                throw new UnauthorizedAccessException("User is not authenticated.");
            }

            return Guid.Parse(userIdClaim);
        }
    }

    public bool IsAdmin
    {
        get
        {
            var roleClaim = _httpContextAccessor
                .HttpContext?
                .User?
                .FindFirst(ClaimTypes.Role)?
                .Value;

            return roleClaim == "Admin";
        }
    }
}
