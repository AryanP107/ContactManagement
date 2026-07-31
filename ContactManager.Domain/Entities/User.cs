

using ContactManager.Domain.Common;

namespace ContactManager.Domain.Entities
{
    public class User : BaseEntity
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? ProfilePhotoUrl { get; set; }
        public ICollection<Contact> Contacts { get; set; }
            = new List<Contact>();
        public ICollection<Group> Groups { get; set; }
            = new List<Group>();
        public ICollection<RefreshToken> RefreshTokens { get; set; }
            = new List<RefreshToken>();

    }
}
