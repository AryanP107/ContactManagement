
using ContactManager.Application.DTOs.Group;
using ContactManager.Application.Interfaces;
using ContactManager.Application.Interfaces.Services;
using ContactManager.Domain.Entities;
using ContactManager.Domain.Exceptions;
//using System.Text.RegularExpressions;

namespace ContactManager.Application.Services
{
    public class GroupService : IGroupService
    {
        private readonly IUnitOfWork _unitOfWork;
        public GroupService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<GroupResponseDto> CreateAsync(Guid userId, CreateGroupDto request)
        {
            var group = new Group
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                UserId = userId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Groups.AddAsync(group);

            await _unitOfWork.SaveChangesAsync();

            return new GroupResponseDto
            {
                Id = group.Id,
                Name = group.Name
            };
        }
        public async Task<IEnumerable<GroupResponseDto>> GetAllAsync(Guid userId)
        {
            var groups =
                await _unitOfWork.Groups
                    .GetUserGroupsAsync(userId);

            return groups.Select(x =>
                new GroupResponseDto
                {
                    Id = x.Id,
                    Name = x.Name
                });
        }
        public async Task UpdateAsync(Guid userId, UpdateGroupDto request)
        {
            var group = 
                await _unitOfWork.Groups
                    .GetUserGroupAsync(request.Id, userId);

            if (group is null)
                throw new NotFoundException("Group not found.");

            group.Name = request.Name;
            group.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Groups.Update(group);
            await _unitOfWork.SaveChangesAsync();
        }
        public async Task DeleteAsync(Guid userId, Guid groupId)
        {
            var group = 
                await _unitOfWork.Groups
                    .GetUserGroupAsync (groupId, userId);

            if (group is null)
                throw new NotFoundException("Group not found.");

            _unitOfWork.Groups.Delete(group);
            await _unitOfWork.SaveChangesAsync();
        }
        public async Task AssignContactAsync(Guid userId, AssignContactToGroupDto request)
        {
            var contact = 
                await _unitOfWork.Contacts
                    .GetUserContactAsync(request.ContactId, userId);

            if (contact is null)
                throw new NotFoundException("Contact not found.");

            var group =
                await _unitOfWork.Groups
                    .GetUserGroupAsync(request.GroupId, userId);

            if (group is null)
                throw new NotFoundException("Group not found.");

            var exists = 
                await _unitOfWork.ContactGroups
                    .ExistsAsync(request.ContactId, request.GroupId);

            if (exists)
                return;

            await _unitOfWork.ContactGroups
                .AddAsync(new ContactGroup
                {
                    ContactId = request.ContactId,
                    GroupId = request.GroupId
                });

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task RemoveContactAsync(Guid userId, AssignContactToGroupDto request)
        {
            var item =
                await _unitOfWork.ContactGroups
                    .GetAsync(request.ContactId, request.GroupId);

            if (item is null)
                return;

            _unitOfWork.ContactGroups.Remove(item);

            await _unitOfWork.SaveChangesAsync();
        }
    }
}
