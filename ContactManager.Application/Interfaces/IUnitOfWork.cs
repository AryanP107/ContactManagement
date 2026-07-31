

using ContactManager.Application.Interfaces.Repositories;

namespace ContactManager.Application.Interfaces
{
    public interface IUnitOfWork 
    {
        IUserRepository Users { get; }
        IContactRepository Contacts { get; }
        IGroupRepository Groups { get; }
        IContactGroupRepository ContactGroups { get; }
        IRefreshTokenRepository RefreshTokens { get; }
        Task<int> SaveChangesAsync();
    }
}
