namespace ProjectTaskManagement.Services.DTOs.Projects;

public class ProjectProgressDto
{
    public int ProjectId { get; set; }
    public string ProjectName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int TotalTasks { get; set; }
    public int CompletedTasks { get; set; }
    public int InProgressTasks { get; set; }
    public int InReviewTasks { get; set; }
    public int ToDoTasks { get; set; }
    public double ProgressPercentage { get; set; }
}
