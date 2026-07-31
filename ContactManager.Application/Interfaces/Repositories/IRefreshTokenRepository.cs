
using ContactManager.Domain.Entities;

namespace ContactManager.Application.Interfaces.Repositories
{
    public interface IRefreshTokenRepository : IGenericRepository<RefreshToken>
    {
        Task<RefreshToken?> GetTokenAsync(string token);
    }
}
