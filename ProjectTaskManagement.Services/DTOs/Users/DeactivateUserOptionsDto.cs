namespace ProjectTaskManagement.Services.DTOs.Users;

public class DeactivateUserOptionsDto
{
    public int? ReassignProjectsToUserId { get; set; }
    public bool RemoveOwnedProjects { get; set; }
    public int? ReassignTasksToUserId { get; set; }
    public bool UnassignTasks { get; set; }
    public bool DeleteAssignedTasks { get; set; }
}
