

using ContactManager.Domain.Entities;

namespace ContactManager.Application.Interfaces.Repositories
{
    public interface IContactGroupRepository
    {
        Task<bool> ExistsAsync(Guid contactId, Guid groupId);
        Task AddAsync(ContactGroup entity);
        void Remove(ContactGroup entity);
        Task<ContactGroup?> GetAsync(Guid contactId, Guid groupId);
    }
}
