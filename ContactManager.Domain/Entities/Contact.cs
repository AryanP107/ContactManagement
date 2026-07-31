

using ContactManager.Domain.Common;

namespace ContactManager.Domain.Entities
{
    public class Contact : BaseEntity
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? Company { get; set; }
        public string? Notes { get; set; }
        public string? JobTItle { get; set; }
        public string? Address { get; set; }
        public string? PhotoUrl { get; set; }
        public Guid UserId { get; set; }
        public User User { get; set; } = null!;
        public ICollection<ContactGroup> ContactGroups { get; set; }
            = new List<ContactGroup>();

    }
}
