using ContactManager.Application.Interfaces.Infrastructure;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace ContactManager.Infrastructure.Security
{
    public class CurrentUserService : ICurrentUserService         
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public Guid GetUserId()
        {
            var userId = _httpContextAccessor
                .HttpContext?
                .User
                .FindFirst(ClaimTypes.NameIdentifier)?.Value;

            return Guid.Parse(userId!);
        }
    }
}
