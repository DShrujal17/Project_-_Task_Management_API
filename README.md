# Project & Task Management System

A full-stack web application for managing projects, team members, tasks,
deadlines, and progress. The system uses a .NET backend API and a Blazor
frontend, with JWT authentication and role-based access control.

## Project Goals

-   Create and manage projects.
-   Add project members.
-   Create, assign, and track tasks.
-   Let employees update their assigned task status and add comments.
-   Provide dashboards based on user role.
-   Protect APIs using JWT authentication and server-side authorization.

## Technology Stack

  ---------------------------------------------------------------------
  Area                               Technology
  ---------------------------------- ----------------------------------
  Backend                            ASP.NET Core Web API (.NET 10)

  Frontend                           Blazor WebAssembly

  Language                           C#

  Database                           SQL Server

  ORM                                Entity Framework Core

  Authentication                     JWT Bearer

  Password hashing                   ASP.NET Core Identity password
                                     hasher / approved password hashing

  Architecture                       Controller → Service → Repository
                                     → EF Core

  API documentation                  Swagger / OpenAPI

  Testing                            xUnit

  API testing                        Postman

  UI styling                         Bootstrap or the project's
                                     existing styling
  ---------------------------------------------------------------------

> Use the actual solution configuration if it differs from this intended
> stack. Do not assume every package or project is already installed.

## User Roles

### Admin

-   The initial Admin account is seeded automatically once during
    application initialization if it does not already exist.
-   Admin credentials are supplied through User Secrets/environment
    variables; no credentials are hardcoded or committed.
-   Create Manager and Employee accounts and assign their roles.
-   View system-wide projects and users.
-   Perform authorized administrative operations.

### Manager

-   Cannot create users or assign roles.
-   Create and manage projects they are authorized to own.
-   Add/remove project members.
-   Create tasks and assign tasks to project members.
-   Review task progress and completion.

### Employee

-   Cannot self-register or create other users.
-   View projects they are members of.
-   View tasks assigned to them.
-   Update permitted task status/details.
-   Add comments to tasks they can access.

All permissions must be enforced by the backend. Frontend route guards
and hidden buttons are not security controls.

## Core Functional Modules

1.  **Authentication:** Admin-seeded initial account, login, JWT
    issuance, current-user information, logout client state, and
    password change.
2.  **User Management:** Admin-only create, view, update,
    deactivate/delete users, and assign roles. Public registration is
    disabled.
3.  **First Login:** Admin creates a Manager/Employee with a temporary
    password; the user must change it on first login before using normal
    features.
4.  **Project Management:** Project CRUD, dates/status, manager/creator,
    membership.
5.  **Task Management:** Task CRUD, assignment, priority, due date,
    status.
6.  **Task Workflow:** To Do → In Progress → In Review → Completed.
7.  **Comments:** Task discussion by authorized project/task users.
8.  **Dashboards:** Role-aware summaries, project progress, assigned
    tasks, deadlines.
9.  **Validation and Error Handling:** Input validation, consistent API
    errors, logging.

## Suggested Data Model

-   **User:** Id, FullName, Email, PasswordHash, Role, IsActive,
    MustChangePassword, CreatedAt
-   **Project:** Id, Name, Description, StartDate, EndDate, Status,
    CreatedById
-   **ProjectMember:** Id, ProjectId, UserId, JoinedAt
-   **Task:** Id, Title, Description, ProjectId, AssignedToId,
    CreatedById, Priority, Status, DueDate, CreatedAt, UpdatedAt
-   **TaskComment:** Id, TaskId, UserId, Comment, CreatedAt
-   **Notification (optional later):** Id, UserId, Message, IsRead,
    CreatedAt

Names, properties, types, and enum values must match the implemented
code. `ProjectMember` represents the many-to-many relationship between
projects and users.

## Intended Architecture

``` text
Blazor WebAssembly
  ├── Pages / Components
  ├── Frontend API Services
  ├── Authentication State / JWT Handler
  └── HttpClient
          |
          v
ASP.NET Core Web API
  ├── Controllers (HTTP concerns)
  ├── Services (business rules)
  ├── Repositories (data access)
  ├── Core / Entities / DTOs
  └── Infrastructure / EF Core
          |
          v
       SQL Server
```

## Solution Structure (Intended)

``` text
ProjectTaskManagement/
├── ProjectTaskManagement.API/
│   ├── Controllers/
│   ├── Middleware/
│   ├── Program.cs
│   └── appsettings.json
├── ProjectTaskManagement.Core/
│   ├── Entities/
│   └── Interfaces/
├── ProjectTaskManagement.Services/
│   ├── DTOs/
│   ├── Interfaces/
│   ├── Implementations/
│   └── Mappings/
├── ProjectTaskManagement.Infrastructure/
│   ├── Data/
│   └── Repositories/
└── ProjectTaskManagement.Blazor/
    ├── Pages/
    ├── Components/
    └── Services/
```

This is a proposed structure. The actual repository layout is
authoritative.

## API Route Conventions (Proposed)

  Area                Example route
  ------------------- ------------------------------------------
  Login               `POST /api/auth/login`
  Change password     `POST /api/auth/change-password`
  Current user        `GET /api/auth/me`
  Admin user create   `POST /api/users` (Admin only)
  Users               `/api/users` (Admin only for management)
  Projects            `/api/projects`
  Project members     `/api/projects/{projectId}/members`
  Tasks               `/api/tasks`
  My tasks            `GET /api/tasks/my`
  Task status         `PATCH /api/tasks/{taskId}/status`
  Task comments       `/api/tasks/{taskId}/comments`

**Public registration (`POST /api/auth/register`) is intentionally not
part of this system.** The Admin account is seeded on first startup from
secure configuration; Admin creates Manager/Employee accounts with
temporary passwords. The user must change the temporary password on
first login. Check existing controllers before relying on route names;
these are planned conventions, not a claim that endpoints have already
been implemented.

## Local Setup

### Prerequisites

-   .NET 10 SDK
-   Visual Studio 2022 with ASP.NET and web development workload, or a
    compatible IDE
-   SQL Server (LocalDB, SQL Server Express, or full SQL Server)
-   Git
-   Postman (optional, for API testing)

### Configuration and Secrets

Configure the database connection string and JWT settings using **User
Secrets** for local development or environment variables for deployment.

Do not put actual credentials or signing keys in committed
`appsettings.json`.

Typical configuration keys (values are placeholders):

``` json
{
  "ConnectionStrings": {
    "DefaultConnection": "<your-local-sql-server-connection-string>"
  },
  "Jwt": {
    "Issuer": "<your-issuer>",
    "Audience": "<your-audience>",
    "Key": "<store-this-in-user-secrets-or-environment>"
  }
}
```

The key names must match the application's actual configuration code. Do
not copy placeholder values as production secrets.

### Build and Run

Commands below are examples; adjust project paths and names to the
actual solution.

``` bash
dotnet restore
dotnet build
dotnet test
```

Run the API project:

``` bash
dotnet run --project ProjectTaskManagement.API
```

Run the Blazor client in another terminal:

``` bash
dotnet run --project ProjectTaskManagement.Blazor
```

### EF Core Migrations

If EF Core tools are installed and the API/Infrastructure project
configuration supports them, use the repository's established migration
command. Example:

``` bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

Confirm the correct startup and migrations projects before running.
Never reset or drop a database without explicit approval.

## Account Provisioning and First Login

1.  On startup, seed the configured Admin account only if no matching
    Admin exists. The seed process must be repeatable without creating
    duplicates.
2.  Admin logs in using the configured Admin email/password.
3.  Admin creates Manager or Employee accounts and assigns their role.
    No public signup is available.
4.  Set `MustChangePassword = true` (or the equivalent persisted flag)
    for each new account and assign a temporary password.
5.  The user logs in using the email and temporary password. The login
    response indicates that a password change is required.
6.  Direct the user to a change-password page/API. Until the password is
    changed, backend authorization must block normal app endpoints.
7.  On successful password change, store the new password hash and clear
    the flag; the user can then access role-appropriate features.

Do not expose or log temporary passwords. Deliver credentials to users
out-of-band unless an approved secure delivery mechanism is added.

## Security Notes

-   Validate JWT signature, issuer, audience, and expiry.
-   Hash passwords; never store plaintext passwords.
-   Enforce role and resource-level permissions in the API.
-   Verify project membership and task assignment on reads and writes.
-   Do not trust client-supplied user IDs, roles, ownership, or project
    relationships.
-   Keep credentials and signing keys out of source control.
-   Browser storage for JWT is vulnerable to token theft if XSS occurs.
    For production, evaluate a BFF with secure HttpOnly cookies; the
    learning implementation should still avoid logging tokens and use
    appropriate XSS protections.
-   Use HTTPS outside local development.
-   Return safe error messages and log server-side details without
    secrets.

## Development Workflow

For each feature:

1.  Inspect relevant existing code and conventions.
2.  Define the API contract and validation.
3.  Implement entity/DTO changes, if needed.
4.  Implement repository and service behavior.
5.  Implement controller and server-side authorization.
6.  Add or update tests.
7.  Build and run relevant tests.
8.  Connect the Blazor frontend through its API service.
9.  Verify loading, empty, success, and error states.
10. Review the diff; keep the change focused.

## Roadmap

-   [ ] Solution and project setup
-   [ ] Database entities, relationships, and migrations
-   [ ] JWT authentication and role authorization
-   [ ] User management
-   [ ] Project management and membership
-   [ ] Task CRUD, assignment, and workflow
-   [ ] Task comments
-   [ ] Role-specific dashboards
-   [ ] Blazor API integration and authentication state
-   [ ] Unit/integration tests
-   [ ] Error handling, logging, and validation
-   [ ] Responsive UI and final verification
-   [ ] Deployment configuration

## Agent Guidance

The coding agent must read [`agent.md`](./agent.md) before making
changes. The agent instructions define the rules for security,
architecture, focused edits, token efficiency, tests, and reporting.
