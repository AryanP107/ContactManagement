
using ContactManager.Application.Common;
using ContactManager.Application.DTOs.Contact;
using ContactManager.Application.Interfaces;
using ContactManager.Application.Interfaces.Services;
using ContactManager.Domain.Entities;
using ContactManager.Domain.Exceptions;

namespace ContactManager.Application.Services
{
    public class ContactService : IContactService
    {
        private readonly IUnitOfWork _unitOfWork;
        public ContactService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ContactResponseDto> CreateAsync(
            Guid userId,
            CreateContactDto request)
        {
            var contact = new Contact
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                Company = request.Company,
                JobTItle = request.JobTItle,
                Address = request.Address,
                Notes = request.Notes,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
            };
            
            await _unitOfWork.Contacts.AddAsync(contact);
            await _unitOfWork.SaveChangesAsync();

            return Map(contact);
        }

        public async Task<ContactResponseDto> GetByIdAsync(
            Guid userId,
            Guid contactId)
        {
            var contact = 
                await _unitOfWork.Contacts.GetUserContactAsync(contactId, userId);

            if (contact is null)
                throw new NotFoundException("Contact not found.");

            return Map(contact);
        }

        public async Task DeleteAsync(Guid userId, Guid contactId)
        {
            var contact =
                await _unitOfWork.Contacts.GetUserContactAsync(contactId, userId);

            if (contact is null)
                throw new NotFoundException("Contact not found.");

            _unitOfWork.Contacts.Delete(contact);

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<ContactResponseDto> UpdateAsync(
            Guid userId,
            UpdateContactDto request)
        {
            var contact =
                await _unitOfWork.Contacts.GetUserContactAsync(request.Id, userId);

            if (contact is null)
                throw new NotFoundException("Contact not found.");

            if(request.FirstName is not null)
                contact.FirstName = request.FirstName;
            
            if(request.LastName is not null)
                contact.LastName = request.LastName;

            if (request.Email is not null)
                contact.Email = request.Email;

            if (request.PhoneNumber is not null)
                contact.PhoneNumber = request.PhoneNumber;

            if (request.Address is not null)
                contact.Address = request.Address;

            if (request.Company is not null)
                contact.Company = request.Company;

            if (request.JobTItle is not null)
                contact.JobTItle = request.JobTItle;

            if (request.Notes is not null)
                contact.Notes = request.Notes;

            contact.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Contacts.Update(contact);

            await _unitOfWork.SaveChangesAsync();
            return Map(contact);
        }

        public async Task<PagedResult<ContactResponseDto>> GetAllAsync(Guid userId, ContactQueryParameters query)
        {
            var contacts =
                await _unitOfWork.Contacts.GetUserContactsAsync(userId);

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                contacts = contacts.Where(x => 
                    x.FirstName.Contains(query.Search,
                        StringComparison.OrdinalIgnoreCase)
                    ||
                    x.LastName.Contains(query.Search,
                        StringComparison.OrdinalIgnoreCase));
            }

            var totalRecords = contacts.Count();

            contacts = contacts
                .Skip((query.PageNumber - 1)
                    * query.PageSize)
                .Take(query.PageSize);

            return new PagedResult<ContactResponseDto>
            {
                PageNumber = query.PageNumber,
                PageSize = query.PageSize,
                TotalRecords = totalRecords,
                Items = contacts.Select(Map)
            };
        }

        private static ContactResponseDto Map(Contact contact)
        {
            return new ContactResponseDto
            {
                Id = contact.Id,
                FirstName = contact.FirstName,
                LastName = contact.LastName,
                Email = contact.Email,
                PhoneNumber = contact.PhoneNumber,
                Company = contact.Company,
                JobTItle = contact.JobTItle,
                Address = contact.Address,
                Notes = contact.Notes
            };
        }

    }
}
