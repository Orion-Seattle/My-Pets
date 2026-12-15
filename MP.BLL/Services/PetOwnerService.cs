using Microsoft.EntityFrameworkCore;
using MP.BLL.Interfaces;
using MP.BLL.Mapping;
using MP.Common.DTO.PetOwner;
using MP.Common.Templates;
using MP.DAL.Data;
using MP.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MP.BLL.Services;

public class PetOwnerService : IPetOwnerService
{
    private readonly MpDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly IEmailService _emailService;
    private readonly Guid _userId;

    public PetOwnerService(
        MpDbContext context,
        ICurrentUserService currentUserService,
        IEmailService emailService)
    {
        _context = context;
        _currentUserService = currentUserService;
        _emailService = emailService;

        _userId = _currentUserService.UserId;
    }

    public async Task<IEnumerable<PetOwnerDto>> GetOwnersByPetIdAsync(Guid petId)
    {
        await EnsureHasAccessAsync(petId);

        var owners = await _context.PetOwners
            .Include(po => po.User)
            .Where(po => po.PetId == petId)
            .AsNoTracking()
            .ToListAsync();

        return owners.Select(PetOwnerMap.ToDto);
    }

    public async Task<IEnumerable<PendingInvitationDto>> GetMyPendingInvitationsAsync()
    {
        var invitations = await _context.PetOwners
            .Include(po => po.Pet)
            .Where(po => po.UserId == _userId && !po.IsConfirmed)
            .AsNoTracking()
            .ToListAsync();

        return invitations.Select(PetOwnerMap.ToInvitationDto);
    }

    public async Task<PetOwnerDto> AddAsync(AddPetOwnerDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.UserIdentifier))
        {
            throw new ArgumentException("User identifier cannot be empty.");
        }

        var currentOwner = await GetPrimaryOwnerRecordAsync(dto.PetId);

        var cleanIdentifier = dto.UserIdentifier.Trim().ToLower();

        var targetUser = await _context.Users
            .FirstOrDefaultAsync(u => u.Email.ToLower() == cleanIdentifier 
                || u.Username.ToLower() == cleanIdentifier);

        if (targetUser == null)
        {
            throw new KeyNotFoundException($"User '{dto.UserIdentifier}' was not found.");
        }


        if (targetUser.Id == _userId)
        {
            throw new ArgumentException("You cannot invite yourself.");
        }

        var isAlreadyOwnerOrInvited = await _context.PetOwners
            .AnyAsync(po => po.PetId == dto.PetId && po.UserId == targetUser.Id);

        if (isAlreadyOwnerOrInvited)
        {
            throw new InvalidOperationException("This user is already an owner or has a pending invitation.");
        }

        var newOwner = new PetOwner
        {
            Id = Guid.NewGuid(),
            PetId = dto.PetId,
            UserId = targetUser.Id,
            IsPrimaryOwner = false,
            IsConfirmed = false
        };

        await _context.PetOwners.AddAsync(newOwner);
        await _context.SaveChangesAsync();

        await _context.Entry(newOwner).Reference(po => po.User).LoadAsync();

        var inviterName = currentOwner.User.Username;
        var petName = currentOwner.Pet.Name;

        var (subject, body) = PetOwnerEmails.GetInvitationReceived(targetUser.Username, inviterName, petName);
        await _emailService.SendEmailAsync(targetUser.Email, subject, body);

        return PetOwnerMap.ToDto(newOwner);
    }

    public async Task AcceptInvitationAsync(Guid id)
    {
        var invitation = await _context.PetOwners.FirstOrDefaultAsync(po => po.Id == id);

        if (invitation == null || invitation.UserId != _userId)
        {
            throw new KeyNotFoundException("Invitation not found.");
        }

        if (invitation.IsConfirmed)
        {
            throw new InvalidOperationException("Invitation is already accepted.");
        }

        invitation.IsConfirmed = true;

        _context.PetOwners.Update(invitation);
        await _context.SaveChangesAsync();
    }

    public async Task DeclineInvitationAsync(Guid id)
    {
        var invitation = await _context.PetOwners.FirstOrDefaultAsync(po => po.Id == id);

        if (invitation == null || invitation.UserId != _userId)
        {
            throw new KeyNotFoundException("Invitation not found.");
        }

        _context.PetOwners.Remove(invitation);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var targetRecord = await _context.PetOwners.FirstOrDefaultAsync(po => po.Id == id);

        if (targetRecord == null)
        {
            throw new KeyNotFoundException("Pet owner record not found.");
        }

        if (targetRecord.IsPrimaryOwner)
        {
            throw new InvalidOperationException("Cannot remove the primary owner. Transfer ownership first.");
        }

        if (targetRecord.UserId != _userId)
        {
            await GetPrimaryOwnerRecordAsync(targetRecord.PetId);
        }

        _context.PetOwners.Remove(targetRecord);
        await _context.SaveChangesAsync();
    }

    public async Task TransferPrimaryOwnershipAsync(Guid id)
    {
        var newPrimaryRecord = await _context.PetOwners
            .Include(po => po.User)
            .Include(po => po.Pet)
            .FirstOrDefaultAsync(po => po.Id == id);

        if (newPrimaryRecord == null)
        {
            throw new KeyNotFoundException("Pet owner record not found.");
        }

        if (!newPrimaryRecord.IsConfirmed)
        {
            throw new InvalidOperationException("Cannot transfer ownership to an unconfirmed user.");
        }

        if (newPrimaryRecord.IsPrimaryOwner)
        {
            throw new InvalidOperationException("This user is already the primary owner.");
        }

        var currentPrimaryRecord = await GetPrimaryOwnerRecordAsync(newPrimaryRecord.PetId);

        currentPrimaryRecord.IsPrimaryOwner = false;
        newPrimaryRecord.IsPrimaryOwner = true;

        await _context.SaveChangesAsync();

        var (subject, body) = PetOwnerEmails
            .GetPrimaryOwnershipTransferred(newPrimaryRecord.User.Username, newPrimaryRecord.Pet.Name);

        await _emailService.SendEmailAsync(newPrimaryRecord.User.Email, subject, body);
    }


    private async Task EnsureHasAccessAsync(Guid petId)
    {
        var hasAccess = await _context.PetOwners
            .AnyAsync(po => po.PetId == petId && po.UserId == _userId && po.IsConfirmed);

        if (!hasAccess)
        {
            throw new UnauthorizedAccessException("You do not have access to this pet.");
        }

    }

    private async Task<PetOwner> GetPrimaryOwnerRecordAsync(Guid petId)
    {
        var currentOwner = await _context.PetOwners
            .Include(po => po.User)
            .Include(po => po.Pet)
            .FirstOrDefaultAsync(po => po.PetId == petId && po.UserId == _userId && po.IsConfirmed);

        if (currentOwner == null)
        {
            throw new KeyNotFoundException("Pet not found or you do not have access.");
        }

        if (!currentOwner.IsPrimaryOwner)
        {
            throw new UnauthorizedAccessException("Only the primary owner can perform this action.");
        }

        return currentOwner;
    }
}
