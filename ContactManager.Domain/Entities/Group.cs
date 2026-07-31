

using ContactManager.Domain.Common;

namespace ContactManager.Domain.Entities
{
    public class Group : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public Guid UserId { get; set; }
        public User User { get; set; } = null!;
        public ICollection<ContactGroup> ContactGroups { get; set; }
            = new List<ContactGroup>();
    }
}
