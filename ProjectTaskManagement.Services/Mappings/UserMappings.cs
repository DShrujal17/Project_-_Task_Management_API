using ProjectTaskManagement.Core.Entities;
using ProjectTaskManagement.Services.DTOs.Users;

namespace ProjectTaskManagement.Services.Mappings;

public static class UserMappings
{
    public static UserDto ToDto(this User user)
    {
        return new UserDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role,
            IsActive = user.IsActive,
            MustChangePassword = user.MustChangePassword,
            CreatedAt = user.CreatedAt
        };
    }
}
