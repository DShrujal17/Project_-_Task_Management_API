using System.ComponentModel.DataAnnotations;

namespace ProjectTaskManagement.Core.Entities;

public class Project
{
    public int Id { get; set; }

    [Required]
    [StringLength(200, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Description { get; set; }

    [Required]
    public DateTime StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    [Required]
    [StringLength(50, MinimumLength = 2)]
    public string Status { get; set; } = "Active";

    [Range(1, int.MaxValue)]
    public int CreatedById { get; set; }

    public User CreatedBy { get; set; } = null!;
    public ICollection<ProjectMember> Members { get; set; } = new List<ProjectMember>();
    public ICollection<Task> Tasks { get; set; } = new List<Task>();
}
