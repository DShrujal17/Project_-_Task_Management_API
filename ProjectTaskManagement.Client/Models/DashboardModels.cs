namespace ProjectTaskManagement.Client.Models;

public class DashboardSummaryModel
{
    public int TotalProjects { get; set; }
    public int TotalTasks { get; set; }
    public int PendingTasks { get; set; }
    public int ToDoTasks { get; set; }
    public int InProgressTasks { get; set; }
    public int InReviewTasks { get; set; }
    public int CompletedTasks { get; set; }
    public int OverdueTasks { get; set; }
}
