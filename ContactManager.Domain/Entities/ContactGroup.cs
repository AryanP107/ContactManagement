

namespace ContactManager.Domain.Entities
{
    public class ContactGroup
    {
        public Guid ContactId { get; set; }
        public Contact Contact { get; set; } = null!;
        public Guid GroupId { get; set; }
        public Group Group { get; set; } = null!;
    }
}
