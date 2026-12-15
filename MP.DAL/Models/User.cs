using MP.Common.Enums;
using MP.DAL.Models.Audit;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace MP.DAL.Models;

public class User : BaseAuditModel
{
    public Guid Id { get; set; }
    public string Lastname { get; set; } = null!;
    public string Firstname { get; set; } = null!;
    public string? Middlename { get; set; }
    public string Username { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public Role Role { get; set; } = Role.User;
    public bool IsEmailConfirmed { get; set; } = false;
    public Guid? EmailConfirmToken { get; set; }
    public DateTime? EmailConfirmTokenExpires { get; set; }
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiryTime { get; set; }

    public ICollection<PetOwner> PetOwners { get; set; } = [];
}
