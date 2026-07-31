
namespace ContactManager.Application.DTOs.Contact
{
    public class UpdateContactDto
    {
        public Guid Id { get; set; }
        public string? FirstName { get; set; } 
        public string? LastName { get; set; } 
        public string? Email { get; set; } 
        public string? PhoneNumber { get; set; } 
        public string? Company { get; set; }
        public string? Notes { get; set; }
        public string? JobTItle { get; set; }
        public string? Address { get; set; }
    }
}
