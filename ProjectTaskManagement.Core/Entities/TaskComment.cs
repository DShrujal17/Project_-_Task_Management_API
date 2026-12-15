using System.ComponentModel.DataAnnotations;

namespace ProjectTaskManagement.Core.Entities;

public class TaskComment
{
    public int Id { get; set; }

    [Range(1, int.MaxValue)]
    public int TaskId { get; set; }

    [Range(1, int.MaxValue)]
    public int UserId { get; set; }

    [Required]
    [StringLength(2000, MinimumLength = 1)]
    public string Comment { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Task Task { get; set; } = null!;
    public User User { get; set; } = null!;
}
