using System.ComponentModel.DataAnnotations;

namespace ProjectTaskManagement.Services.DTOs.Comments;

public class CreateTaskCommentRequestDto
{
    [Required]
    [StringLength(2000, MinimumLength = 1)]
    public string Comment { get; set; } = string.Empty;
}
