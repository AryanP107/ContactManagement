

using ContactManager.Application.DTOs.Group;

namespace ContactManager.Application.Interfaces.Services
{
    public interface IGroupService
    {
        Task<GroupResponseDto> CreateAsync(Guid userId, CreateGroupDto request);
        Task<IEnumerable<GroupResponseDto>> GetAllAsync(Guid userId);
        Task UpdateAsync(Guid userId, UpdateGroupDto request);
        Task DeleteAsync(Guid userId, Guid groupId);
        Task AssignContactAsync(Guid userId, AssignContactToGroupDto request);
        Task RemoveContactAsync(Guid userId, AssignContactToGroupDto request);
    }
}
