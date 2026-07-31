

namespace ContactManager.Application.DTOs.Contact
{
    public class ContactDto
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; }       = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? Company { get; set; }
        public string? Notes { get; set; }
        public string? JobTItle { get; set; }
        public string? Address { get; set; }
        //public string? PhotoUrl { get; set; }
    }
}
