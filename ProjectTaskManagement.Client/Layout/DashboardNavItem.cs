using System.Security.Claims;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using ProjectTaskManagement.Client.Models;

namespace ProjectTaskManagement.Client.Layout;

public sealed record DashboardNavItem(
    string Href,
    string Label,
    string IconKind,
    bool MatchAll = false,
    string? RootAlias = null);
