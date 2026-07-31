using ContactManager.API.Extensions;
using ContactManager.Application.DTOs.Contact;
using ContactManager.Application.Interfaces.Services;
using ContactManager.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ContactManager.API.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class ContactsController : ControllerBase
    {
        private readonly IContactService _contactService;
        public ContactsController(IContactService contactService)
        {
            _contactService = contactService;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateContactDto request)
        {
            var userId = User.GetUserId();

            var result = 
                await _contactService.CreateAsync(userId, request);

            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery]
            ContactQueryParameters query)
        {
            var result =
                await _contactService.GetAllAsync(
                    User.GetUserId(),
                    query);

            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result =
                await _contactService.GetByIdAsync(
                    User.GetUserId(),
                    id);

            return Ok(result);
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateContactDto request)
        {
            var contact = 
                await _contactService.UpdateAsync(
                    User.GetUserId(),
                    request);

            return Ok(new { message = "Contact is updated successfully.", contact });
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _contactService.DeleteAsync(
                User.GetUserId(),
                id);

            return Ok("Contact deleted successfully.");
        }
    }
}
