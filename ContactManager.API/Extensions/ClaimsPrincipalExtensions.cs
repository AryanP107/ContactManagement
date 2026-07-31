using System.Security.Claims;

namespace ContactManager.API.Extensions
{
    public static class ClaimsPrincipalExtensions
    {
        public static Guid GetUserId(
            this ClaimsPrincipal user)
        {
            var claim =
                user.FindFirst(ClaimTypes.NameIdentifier)
                ??
                user.FindFirst("sub");

            return Guid.Parse(claim!.Value);
        }
    }
}
