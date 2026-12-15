using System.ComponentModel.DataAnnotations;

namespace ProjectTaskManagement.Services.DTOs.Projects;

public class AddProjectMemberRequestDto
{
    [Required]
    [Range(1, int.MaxValue)]
    public int UserId { get; set; }
}
