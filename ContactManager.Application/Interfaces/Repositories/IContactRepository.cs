using ContactManager.Domain.Entities;

namespace ContactManager.Application.Interfaces.Repositories
{
    public interface IContactRepository : IGenericRepository<Contact>
    {
        Task<IEnumerable<Contact>> GetUserContactsAsync(Guid userId);
        Task<Contact?> GetContactDetailsAsync(Guid contactId);
        Task<Contact?> GetUserContactAsync(Guid contactId, Guid userId);

    }
}
