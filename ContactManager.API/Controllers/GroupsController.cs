using ContactManager.API.Extensions;
using ContactManager.Application.DTOs.Group;
using ContactManager.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ContactManager.API.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class GroupsController : ControllerBase
    {
        private readonly IGroupService _groupService;
        public GroupsController(IGroupService groupService)
        {
            _groupService = groupService;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateGroupDto request)
        {
            return Ok(await _groupService.CreateAsync(User.GetUserId(), request));
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _groupService.GetAllAsync(User.GetUserId()));
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateGroupDto request)
        {
            await _groupService.UpdateAsync(User.GetUserId(), request);

            return Ok("Group updated successfully.");
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _groupService.DeleteAsync(User.GetUserId(), id);

            return Ok("Group deleted successfully.");
        }

        [HttpPost("Assign-contact")]
        public async Task<IActionResult> AssignContact(AssignContactToGroupDto request)
        {
            await _groupService.AssignContactAsync(User.GetUserId(), request);

            return Ok("Contact assigned successfully.");
        }

        [HttpPost("remove-contact")]
        public async Task<IActionResult> RemoveContact(AssignContactToGroupDto request)
        {
            await _groupService.RemoveContactAsync(User.GetUserId(), request);

            return Ok("Contact removed successfully.");
        }
    }
}
