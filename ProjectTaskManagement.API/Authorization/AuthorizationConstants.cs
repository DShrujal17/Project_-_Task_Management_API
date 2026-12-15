using ProjectTaskManagement.Core.Enums;

namespace ProjectTaskManagement.API.Authorization;

public static class RoleNames
{
    public const string Admin = nameof(UserRole.Admin);
    public const string Manager = nameof(UserRole.Manager);
    public const string Employee = nameof(UserRole.Employee);
}

public static class AuthorizationPolicies
{
    public const string AdminOnly = "AdminOnly";
    public const string ManagerOrAdmin = "ManagerOrAdmin";
    public const string EmployeeOrAbove = "EmployeeOrAbove";
}
