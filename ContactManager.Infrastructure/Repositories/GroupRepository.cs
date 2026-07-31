
using ContactManager.Application.Interfaces.Repositories;
using ContactManager.Domain.Entities;
using ContactManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ContactManager.Infrastructure.Repositories
{
    public class GroupRepository : GenericRepository<Group>, IGroupRepository
    {
        public GroupRepository(ApplicationDbContext context) : base(context)
        {
            
        }
        public async Task<IEnumerable<Group>> GetUserGroupsAsync(Guid userId)
        {
            return await _context.Groups
                .Where(g => g.UserId == userId)
                .ToListAsync();
        }

        public async Task<Group?> GetUserGroupAsync(
            Guid groupId, Guid userId)
        {
            return await _context.Groups
                .FirstOrDefaultAsync(
                    x=> x.Id == groupId && 
                        x.UserId == userId);
        }
    }
}
