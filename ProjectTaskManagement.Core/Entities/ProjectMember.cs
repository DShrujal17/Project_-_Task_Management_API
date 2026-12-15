using System.ComponentModel.DataAnnotations;

namespace ProjectTaskManagement.Core.Entities;

public class ProjectMember
{
    public int Id { get; set; }

    [Range(1, int.MaxValue)]
    public int ProjectId { get; set; }

    [Range(1, int.MaxValue)]
    public int UserId { get; set; }

    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;

    public Project Project { get; set; } = null!;
    public User User { get; set; } = null!;
}
