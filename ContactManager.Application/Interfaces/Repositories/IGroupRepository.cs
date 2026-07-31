

using ContactManager.Domain.Entities;

namespace ContactManager.Application.Interfaces.Repositories
{
    public interface IGroupRepository : IGenericRepository<Group>
    {
        Task<IEnumerable<Group>> GetUserGroupsAsync(Guid userId);

        Task<Group?> GetUserGroupAsync(Guid groupId, Guid userId);
    }
}
