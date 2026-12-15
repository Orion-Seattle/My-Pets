using MP.Common.DTO.PetOwner;
using System;
using System.Collections.Generic;
using System.Text;

namespace MP.BLL.Interfaces;

public interface IPetOwnerService
{
    Task<IEnumerable<PetOwnerDto>> GetOwnersByPetIdAsync(Guid petId);
    Task<IEnumerable<PendingInvitationDto>> GetMyPendingInvitationsAsync();

    Task<PetOwnerDto> AddAsync(AddPetOwnerDto dto);
    Task AcceptInvitationAsync(Guid id);
    Task DeclineInvitationAsync(Guid id);

    Task DeleteAsync(Guid id);
    Task TransferPrimaryOwnershipAsync(Guid id);
}
