using System;
using System.Collections.Generic;
using System.Text;

namespace MP.BLL.Interfaces;

public interface ICurrentUserService
{
    Guid UserId { get; }
    bool IsAdmin { get; }
}
