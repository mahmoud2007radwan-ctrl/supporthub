# SupportHub

ASP.NET Core 8 MVC ticketing system. Layers: `Web → Business → Data → SQL Server`, plus `Shared`.

## First-time setup

```bash
# 1. SuperAdmin credentials (User Secrets, never in appsettings.json)
cd SupportHub.Web
dotnet user-secrets set "SuperAdmin:Email" "superadmin@supporthub.local"
dotnet user-secrets set "SuperAdmin:Password" "ChangeMe!12345"
dotnet user-secrets set "SuperAdmin:FullName" "Super Admin"

# 2. Create the initial migration (run from the solution folder)
cd ..
dotnet tool install --global dotnet-ef        # once
dotnet ef migrations add InitialCreate --project SupportHub.Data --startup-project SupportHub.Web

# 3. Create the database (or just run the app: it applies migrations on startup)
dotnet ef database update --project SupportHub.Data --startup-project SupportHub.Web

# 4. Run
dotnet run --project SupportHub.Web
```

On startup the app applies pending migrations and seeds: the 4 roles, 6 categories, and the SuperAdmin.

## Roles

| Role | Can do |
|---|---|
| SuperAdmin | Create Admins, list Admins. No ticket access. |
| Admin | Create Users/SupportAgents, see all tickets, assign agents, edit, close, delete, view comments. |
| User | Create tickets, see/edit own tickets (only while Open), comment on own tickets. |
| SupportAgent | See assigned tickets, Start work, Resolve, comment on assigned tickets. |

## Decisions where the spec was open

- **Workflow** (`Business/Rules/TicketWorkflow.cs`): Open → Assigned → InProgress → Resolved → Closed, nothing else.
- **Reassignment**: Admin may change the agent while the ticket is Open or Assigned (not after work started).
- **User editing**: a User can edit own ticket only while it is `Open`. Admin can edit until `Closed`.
- **Admin status actions**: Admin may also Start work / Resolve (on behalf of the agent) and is the only one who can Close.
- **Comments**: Admin reads only. Users/agents comment on own/assigned tickets until `Closed`. Authors and Admins can delete a comment (authors not on Closed tickets). Deleting a comment never touches the ticket; deleting a ticket cascades to its comments.
- **Permissions in one place**: `Business/Rules/TicketPermissions.cs` decides both enforcement and which buttons the views show.
- **Not-allowed vs not-found**: another person's ticket returns Access Denied (403); a missing id returns 404.
- **Enums** live in `SupportHub.Shared` (so DTOs can use them); stored as text in the database.
- **Seeding** runs in a hosted service (not `Program.cs`) so `dotnet ef` does not trigger it.
- **Bootstrap / jQuery** load from CDN.

## REST API (`SupportHub.Api`)

A JWT-secured Web API over the same Business and Data layers and the same database. Run the website once first so the database is migrated and seeded.

```bash
cd SupportHub.Api
dotnet user-secrets set "Jwt:Key" "<at least 32 random characters>"
dotnet run
```

Open `/swagger` to try it. Call `POST /api/auth/login` with an email and password, then send the returned token as `Authorization: Bearer <token>`. Wrong credentials return `401`.

Endpoints: `api/auth` (login, me), `api/tickets` (list, details, create, edit, assign, start, resolve, close, delete), `api/categories`, `api/tickets/{id}/comments` and `api/comments/{id}`, `api/admin` (users, agents), `api/superadmin` (admins).
