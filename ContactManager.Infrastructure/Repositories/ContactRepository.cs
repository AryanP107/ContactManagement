

using ContactManager.Application.Interfaces.Repositories;
using ContactManager.Domain.Entities;
using ContactManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ContactManager.Infrastructure.Repositories
{
    public class ContactRepository : GenericRepository<Contact>, IContactRepository
    {
        public ContactRepository(ApplicationDbContext context) : base(context)
        {
            
        }
        public async Task<IEnumerable<Contact>> GetUserContactsAsync(Guid userId)
        {
            return await _context.Contacts
                .Where(x => x.UserId == userId)
                .ToListAsync();
        }
        public async Task<Contact?> GetContactDetailsAsync(Guid contactId)
        {
            return await _context.Contacts
                .Include(x => x.ContactGroups)
                .FirstOrDefaultAsync(x => x.Id == contactId);
        }
        public async Task<Contact?> GetUserContactAsync(Guid contactId, Guid userId)
        {
            return await _context.Contacts
                .FirstOrDefaultAsync(x => 
                x.Id == contactId &&
                x.UserId == userId);
        }
    }
}
