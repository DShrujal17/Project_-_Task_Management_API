# Agent Instructions --- Project & Task Management System

> **Purpose:** Compact, authoritative rules for Gemini 4 Hydrogen
> working in Antigravity. Read this file before changing code. Follow
> the existing repository when it conflicts with assumptions.

## 1. Project Context

Build a secure Project & Task Management application.

-   **Backend:** ASP.NET Core Web API, .NET 10, C#
-   **Frontend:** Blazor WebAssembly (standalone client unless
    repository already uses another supported hosting model)
-   **Database:** SQL Server
-   **Data access:** Entity Framework Core
-   **Authentication:** JWT Bearer
-   **Architecture:** API Controller → Service → Repository → EF Core →
    SQL Server
-   **Roles:** `Admin`, `Manager`, `Employee`
-   **Testing:** xUnit; API checks with Swagger/Postman
-   **UI:** Bootstrap or the existing styling system
-   **Primary goal:** Maintainable, secure, working features---not
    unnecessary complexity.

## 2. Operating Rules (Important)

1.  **Inspect first.** Before editing, inspect the solution, relevant
    files, project references, current conventions, and existing
    implementation.
2.  **Small, focused changes.** Implement only what the current request
    requires. Avoid unrelated refactors and broad rewrites.
3.  **Reuse.** Prefer existing services, DTOs, components, helpers,
    patterns, and packages. Do not create duplicate abstractions.
4.  **No assumptions about files.** Do not claim a file, endpoint,
    package, test, or feature exists unless you verified it.
5.  **Preserve working behavior.** Do not rename public APIs, routes,
    entities, or folders without a clear requirement.
6.  **Build and test.** After code changes, run the most relevant
    build/tests. If unable, state exactly what was not run and why.
7.  **Fix root causes.** Avoid suppressing errors, disabling
    validation/security, or using `!`/broad catches just to make code
    compile.
8.  **Ask only when blocked.** If a requirement is ambiguous and a safe
    choice cannot be inferred, ask one concise question. Otherwise
    choose the simplest sensible approach and state it.
9.  **Do not fabricate results.** Report actual files changed, checks
    run, and outcomes.
10. **Keep responses concise.** Summarize changes, test status, and any
    necessary next action; do not repeat the entire implementation.

## 3. Token and Context Efficiency

-   Read this file and README first; then inspect only files relevant to
    the current task.
-   Use targeted searches and narrow file reads rather than dumping the
    whole repository.
-   Do not restate the project specification in every response.
-   Avoid generating long plans for small changes. For larger work, give
    a short checklist.
-   Do not create extra documentation, sample files, abstractions, or
    boilerplate unless requested or useful.
-   Prefer direct, clear code over overly generic frameworks, patterns,
    or excessive comments.
-   Keep comments for non-obvious reasoning; code should explain routine
    behavior.
-   Do not add dependencies without explaining why they are needed.
-   Reuse existing NuGet packages and frontend packages.
-   Avoid repeated builds; build once after a coherent change, then
    targeted tests as needed.

## 4. Architecture and Responsibilities

### API / Controllers

-   Controllers handle HTTP concerns: route, request binding,
    authorization attributes, status codes, and calling services.
-   Keep business rules and database access out of controllers.
-   Use DTOs for API input/output. Do not expose EF entities directly.
-   Use consistent REST routes and appropriate status codes.

### Services

-   Services implement business rules and orchestrate repositories.
-   Validate project membership, task assignment, manager ownership,
    status transitions, and other domain rules here.
-   Use async/await for I/O; propagate cancellation tokens where
    established in the codebase.

### Repositories / Infrastructure

-   Repositories own EF Core queries and persistence.
-   Avoid leaking `IQueryable` across layers unless the established
    design explicitly requires it.
-   Use `AsNoTracking()` for read-only queries where appropriate.
-   Avoid N+1 queries; use projection or suitable includes.
-   Do not call `SaveChanges` repeatedly within one logical operation
    without a reason.

### Blazor

-   Components focus on presentation and user interaction.
-   Put API calls in frontend services; avoid duplicating `HttpClient`
    logic in components.
-   Reuse shared layouts, components, validation, and state patterns.
-   UI role checks improve experience but **never replace backend
    authorization**.

## 5. Security Requirements --- Never Weaken

-   Protect endpoints by default; explicitly mark truly public endpoints
    with `[AllowAnonymous]`.
-   Validate JWT signature, issuer, audience, and expiry. Use the
    configured signing key from secure configuration.
-   Never hardcode passwords, signing keys, connection strings, or
    tokens in source code.
-   Never commit secrets or real personal data. Use User Secrets locally
    and environment variables/secret storage in deployment.
-   Hash passwords using ASP.NET Core Identity password hashing or an
    approved password hasher; never store plaintext or reversible
    passwords.
-   Use `[Authorize]` and role/policy checks on the server.
-   **Object-level authorization is mandatory:** users must not access
    another user's project/task by changing an ID in the URL.
-   Admin, Manager, and Employee permissions must be checked
    server-side, including project ownership/membership and task
    assignment.
-   Do not trust role, user ID, project ID, or ownership values supplied
    by the client. Derive identity from validated claims and verify
    relationships in the database.
-   Use DTO allow-lists; do not bind sensitive fields such as `Role`,
    `CreatedById`, `MustChangePassword`, or ownership from untrusted
    requests unless the operation is authorized and designed for it.
-   Public signup must remain disabled. Admin-only user creation,
    idempotent Admin seeding, and first-login temporary-password change
    are required product rules.
-   Validate inputs and enforce sensible length, range, and date
    constraints.
-   Return safe error messages; never expose stack traces, secrets, SQL
    details, or internal exception messages to clients.
-   Use HTTPS outside local development.
-   For browser-based JWT use, recognize that
    `localStorage`/`sessionStorage` can be exposed by XSS. Do not claim
    they are fully secure. Prefer a BFF with secure HttpOnly cookies for
    production if the architecture permits. If the project uses browser
    storage for learning, keep tokens short-lived, avoid logging them,
    and apply XSS protections.
-   Logout clears client token/state. If server-side revocation is
    implemented, use the existing design; do not claim JWT is revoked
    merely by deleting it from the browser.

## 6. Domain Rules

### Users, account creation, and roles --- Required product decision

-   **Public registration is disabled.** Do not implement an anonymous
    signup/register flow or expose a public user-creation endpoint.
-   **Seed exactly one initial Admin account** during application
    startup/initialization, only if the configured Admin does not
    already exist. Seeding must be idempotent; never create duplicates
    on later starts.
-   Admin credentials (email/password) must come from User Secrets or
    environment variables. Never hardcode them or commit them. Hash the
    password using the configured approved password hasher.
-   **Only Admin can create Manager and Employee accounts.** User
    creation endpoints must require `[Authorize(Roles = "Admin")]`.
-   Admin provides each newly created user their login email and a
    **temporary password** through an appropriate out-of-band method. Do
    not email or log passwords from the application unless a
    specifically approved secure delivery mechanism is implemented.
-   Newly created Manager/Employee accounts must have a
    `MustChangePassword` (or equivalent) flag set to `true`. Require the
    user to change the temporary password at first login before
    accessing normal application features. Implement and enforce this
    rule server-side; frontend redirection alone is insufficient.
-   Provide an authenticated change-password endpoint. It must verify
    the current/temporary password, validate the new password, hash it,
    and then clear the first-login flag. While the flag is true,
    restrict the user's JWT/API access to the password-change operation
    (and minimal identity endpoint if needed); do not permit normal
    project/task APIs.
-   No Manager or Employee can create users or assign roles. Role
    changes and account activation/deactivation are Admin-only.
-   Roles: `Admin`, `Manager`, `Employee`.
-   Admin manages users and has system-level oversight.
-   Manager creates/manages projects they own or are authorized to
    manage, adds project members, and creates/assigns tasks within those
    projects.
-   Employee sees projects they belong to and tasks assigned to them;
    employee can update permitted task fields/status and comment.
-   Enforce permissions on every API operation, not just page
    navigation.
-   Prevent accidental removal/deactivation of the seeded/last required
    Admin.

### Projects

-   A project has a name, description, dates, status, creator/manager,
    and members.
-   Validate start/end dates (end date must not precede start date).
-   Only authorized managers/admins can edit or delete project details.
-   Project member additions must verify that the user is active and
    eligible.

### Tasks

-   A task belongs to a project and has title, description, assignee,
    creator, priority, status, due date, and timestamps as defined by
    current entities.
-   Task assignment must verify that the assignee is a member of the
    project.
-   Employees may update only allowed fields on their own assigned
    tasks. They must not change project, assignee, creator, or priority
    unless explicitly authorized.
-   Suggested statuses: `ToDo`, `InProgress`, `InReview`, `Completed`;
    preserve the enum/string conventions already in the repository.
-   Suggested priorities: `Low`, `Medium`, `High`, `Critical`; preserve
    existing conventions.
-   Enforce valid status transitions where required.
-   Comments are allowed only for users authorized to access the task.

## 7. Coding Standards

### C# / .NET

-   Follow the repository's formatting and naming. If none exists:
    PascalCase for types/public members, camelCase for
    locals/parameters, interfaces start with `I`.
-   Use nullable reference types correctly; avoid suppressing
    nullability warnings without justification.
-   Prefer constructor injection.
-   Use async methods for database/API I/O.
-   Use `CancellationToken` when the surrounding code supports it.
-   Avoid static service locators and service resolution from
    `IServiceProvider` in application code.
-   Avoid magic strings/numbers; use constants/enums/configuration where
    appropriate.
-   Keep methods focused and classes cohesive.
-   Do not add AutoMapper or another mapping tool if manual mapping or
    an existing mapper is already the convention.

### API

-   Use consistent response shapes and status codes:
    -   `200 OK` for successful reads/updates with a body
    -   `201 Created` for successful creation, preferably with a
        resource location
    -   `204 No Content` for successful deletes or updates without a
        body
    -   `400 Bad Request` for validation failures
    -   `401 Unauthorized` for missing/invalid authentication
    -   `403 Forbidden` for authenticated users without permission
    -   `404 Not Found` for missing or inaccessible resources, following
        the security policy
    -   `409 Conflict` for conflicts where appropriate
-   Do not return `200 OK` for every outcome.
-   Use model validation and clear DTO validation attributes or
    validators.
-   Add pagination for potentially large collection endpoints when the
    feature scope calls for it.

### Blazor

-   Use `EditForm`, validation components, and DTOs for forms.
-   Show loading, empty, success, and error states.
-   Avoid blocking UI while API calls are running.
-   Handle `401`/`403` centrally where practical; do not silently
    swallow API failures.
-   Do not store secrets in frontend configuration; all client-side
    configuration is public.

### Database

-   Keep EF Core relationships, FK constraints, and indexes consistent
    with entity design.
-   Add migrations for schema changes; do not manually edit generated
    migration files unless necessary.
-   Never drop or reset a database to fix a migration issue without
    explicit approval.
-   Use transactions when a multi-step operation must be atomic.
-   Use unique constraints/indexes for unique fields such as email, as
    appropriate.

## 8. Tests and Definition of Done

For each feature: - Add/update unit tests for business logic and
authorization-relevant rules. - Add integration/API tests for important
endpoints where the test setup exists. - Cover success, validation
failure, unauthenticated access, unauthorized role, and object-level
access denial where relevant. - Do not modify tests merely to make
incorrect code pass. - Ensure formatting/build succeeds and relevant
tests pass.

**Definition of Done** - Requirement implemented end-to-end for the
requested scope. - No unrelated changes. - Validation and authorization
included. - Build/tests run and results reported. - No secrets or
sensitive data added. - README updated only if setup, commands,
configuration, or behavior changed.

## 9. Git and Change Safety

-   Do not run destructive commands (database reset, deleting folders,
    force push, hard reset, mass file replacement) without explicit
    approval.
-   Do not overwrite user changes. Inspect `git diff` before edits and
    before finalizing.
-   Do not commit unless the user explicitly asks.
-   Keep changes reviewable and focused.

## 10. Final Response Format

Respond with a short summary:

-   **Implemented:** concise list
-   **Files changed:** names/paths
-   **Checks:** commands and actual results
-   **Notes/blockers:** only if relevant

Do not provide lengthy tutorials unless the user asks.
