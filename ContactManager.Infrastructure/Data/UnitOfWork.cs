

using ContactManager.Application.Interfaces;
using ContactManager.Application.Interfaces.Repositories;

namespace ContactManager.Infrastructure.Data
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        public IUserRepository Users { get; }
        public IContactRepository Contacts { get; }
        public IGroupRepository Groups { get; }
        public IContactGroupRepository ContactGroups { get; }
        public IRefreshTokenRepository RefreshTokens { get; }

        public UnitOfWork(
            ApplicationDbContext context,
            IUserRepository users,
            IContactRepository contacts,
            IGroupRepository groups,
            IContactGroupRepository contactGroup,
            IRefreshTokenRepository refreshTokens)
        {
            _context = context;
            Users = users;
            Contacts = contacts;
            Groups = groups;
            ContactGroups = contactGroup;
            RefreshTokens = refreshTokens;
        }
        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

    }
}
