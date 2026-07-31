

using ContactManager.Application.Interfaces.Repositories;
using ContactManager.Domain.Entities;
using ContactManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ContactManager.Infrastructure.Repositories
{
    public class ContactGroupRepository : IContactGroupRepository
    {
        private readonly ApplicationDbContext _context;

        public ContactGroupRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<bool> ExistsAsync(Guid contactId, Guid groupId)
        {
            return await _context.ContactGroups
                .AnyAsync(x =>
                    x.ContactId == contactId &&
                    x.GroupId == groupId);
        }
        public async Task<ContactGroup?> GetAsync(Guid contactId, Guid groupId)
        {
            return await _context.ContactGroups
                .FirstOrDefaultAsync(x => 
                    x.ContactId == contactId &&
                    x.GroupId == groupId);
        }
        public async Task AddAsync(ContactGroup entity)
        {
            await _context.ContactGroups.AddAsync(entity);
        }
        public void Remove(ContactGroup entity)
        {
            _context.ContactGroups.Remove(entity);
        }
    }
}
