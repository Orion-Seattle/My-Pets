using Microsoft.EntityFrameworkCore;
using MP.BLL.Interfaces;
using MP.Common.DTO.User;
using MP.Common.Enums;
using MP.Common.Templates;
using MP.DAL.Data;
using MP.DAL.Models;
using OQS.BLL.Mapping;
using System;
using System.Collections.Generic;
using System.Text;

namespace MP.BLL.Services;

public class UserService : IUserService
{
    private readonly MpDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly IEmailService _emailService;

    public UserService(
        MpDbContext context,
        ICurrentUserService currentUserService,
        IEmailService emailService)
    {
        _context = context;
        _currentUserService = currentUserService;
        _emailService = emailService;
    }

    public async Task<UserDto> GetProfileAsync()
    {
        var userId = _currentUserService.UserId;
        var user = await GetUserEntityAsync(userId, trackChanges: false);
        return UserMap.ToDto(user);
    }

    public async Task UpdateAsync(UpdateUserDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Username))
        {
            throw new ArgumentException("Username cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(dto.Firstname)
            || string.IsNullOrWhiteSpace(dto.Lastname))
        {
            throw new ArgumentException("Name cannot be empty.");
        }

        var userId = _currentUserService.UserId;

        var trimUserName = dto.Username.Trim();
        var trimFirstName = dto.Firstname.Trim();
        var trimLastName = dto.Lastname.Trim();
        var trimMiddlename = dto.Middlename?.Trim() ?? string.Empty;

        var isExist = await _context.Users
            .AsNoTracking()
            .AnyAsync(u => u.Username == trimUserName && u.Id != userId);

        if (isExist)
        {
            throw new InvalidOperationException("That username is already taken.");
        }

        var user = await GetUserEntityAsync(userId, trackChanges: true);

        var oldUsername = user.Username;
        var oldFirstname = user.Firstname;
        var oldLastname = user.Lastname;
        var oldMiddlename = user.Middlename;

        user.Username = trimUserName;
        user.Lastname = trimLastName;
        user.Firstname = trimFirstName;
        user.Middlename = trimMiddlename;

        await _context.SaveChangesAsync();

        var changes = new List<string>();

        if (!string.Equals(oldUsername, user.Username, StringComparison.Ordinal))
        {
            changes.Add($"Username changed from <strong>{oldUsername}</strong> to <strong>{user.Username}</strong>");
        }
        if (!string.Equals(oldFirstname, user.Firstname, StringComparison.Ordinal))
        {
            changes.Add("First name updated");
        }
        if (!string.Equals(oldLastname, user.Lastname, StringComparison.Ordinal))
        {
            changes.Add("Last name updated");
        }
        if (!string.Equals(oldMiddlename, user.Middlename, StringComparison.Ordinal))
        {
            changes.Add("Middle name updated");
        }

        if (changes.Count > 0)
        {
            var (subject, body) = UserEmails.GetProfileUpdated(user.Username, changes);
            await _emailService.SendEmailAsync(user.Email, subject, body);
        }
    }

    public async Task DeleteAsync()
    {
        var userId = _currentUserService.UserId;
        var user = await GetUserEntityAsync(userId, trackChanges: false);

        if (user.Role == Role.Admin)
        {
            throw new InvalidOperationException("Admin cannot be deleted.");
        }

        var userEmail = user.Email;
        var userName = user.Username;

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();

        var (subject, body) = UserEmails.GetUserSelfDeleted(userName);
        await _emailService.SendEmailAsync(userEmail, subject, body);
    }

    private async Task<User> GetUserEntityAsync(Guid id, bool trackChanges = true)
    {
        var query = _context.Users.AsQueryable();

        if (!trackChanges)
        {
            query = query.AsNoTracking();
        }

        var user = await query.FirstOrDefaultAsync(u => u.Id == id);

        if (user == null)
        {
            throw new KeyNotFoundException("User not found.");
        }

        return user;
    }
}
