using Microsoft.EntityFrameworkCore;
using MP.BLL.Interfaces;
using MP.Common.DTO.User;
using MP.Common.Enums;
using MP.Common.Templates;
using MP.DAL.Data;
using OQS.BLL.Mapping;
using System;
using System.Collections.Generic;
using System.Text;

namespace MP.BLL.Services.Admin;

public class AdminUserService
{
    private readonly MpDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly IEmailService _emailService;

    public AdminUserService(MpDbContext context, ICurrentUserService currentUserService, IEmailService emailService)
    {
        _context = context;
        _currentUserService = currentUserService;
        _emailService = emailService;
    }

    public async Task ChangeRoleAsync(Guid targetUserId, Role newRole)
    {
        if (!_currentUserService.IsAdmin)
        {
            throw new UnauthorizedAccessException("Only admin can change roles.");
        }

        var user = await _context.Users.FindAsync(targetUserId)
            ?? throw new KeyNotFoundException($"User with ID: {targetUserId} was not found.");

        if (user.Id == _currentUserService.UserId)
        {
            throw new InvalidOperationException("You cannot change your own role.");
        }

        user.Role = newRole;
        _context.Users.Update(user);
        await _context.SaveChangesAsync();

        var (subject, body) = AdminEmails.GetRoleChanged(user.Username, newRole.ToString());

        await _emailService.SendEmailAsync(user.Email, subject, body);
    }

    public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
    {
        if (!_currentUserService.IsAdmin)
        {
            throw new UnauthorizedAccessException("Only admin can view all users.");
        }

        var users = await _context.Users
            .AsNoTracking()
            .ToListAsync();

        return users
            .Select(UserMap.ToDto)
            .OrderBy(u => u.Username)
            .ToList();
    }

    public async Task<IEnumerable<UserDto>> SearchUsersAsync(string query)
    {
        if (!_currentUserService.IsAdmin)
        {
            throw new UnauthorizedAccessException("Only admin can search users.");
        }

        if (string.IsNullOrWhiteSpace(query))
        {
            return new List<UserDto>();
        }

        var users = await _context.Users
            .AsNoTracking()
            .Where(u => u.Username.Contains(query))
            .OrderBy(u => u.Username)
            .Take(20)
            .ToListAsync();

        return users.Select(UserMap.ToDto).ToList();
    }

    public async Task DeleteUserAsync(Guid targetUserId)
    {
        if (!_currentUserService.IsAdmin)
        {
            throw new UnauthorizedAccessException("Only admin can delete user.");
        }

        var user = await _context.Users.FindAsync(targetUserId)
            ?? throw new KeyNotFoundException($"User with ID: {targetUserId} was not found.");

        if (user.Role == Role.Admin || user.Id == _currentUserService.UserId)
        {
            throw new InvalidOperationException("Admin cannot be deleted.");
        }

        var userEmail = user.Email;
        var userName = user.Username;

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();

        var (subject, body) = AdminEmails.GetUserDeleted(userName);

        await _emailService.SendEmailAsync(userEmail, subject, body);
    }
}
