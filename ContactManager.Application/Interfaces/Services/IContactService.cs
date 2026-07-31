

using ContactManager.Application.Common;
using ContactManager.Application.DTOs.Contact;

namespace ContactManager.Application.Interfaces.Services
{
    public interface IContactService
    {
        Task<ContactResponseDto> CreateAsync(Guid userId, CreateContactDto request);
        Task<ContactResponseDto> UpdateAsync(Guid contactId, UpdateContactDto request);
        Task DeleteAsync(Guid userId, Guid contactId);
        Task<ContactResponseDto> GetByIdAsync(Guid userId, Guid contactId);
        Task<PagedResult<ContactResponseDto>> GetAllAsync(Guid userId, ContactQueryParameters query);
    }
}
