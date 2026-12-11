# ChatRoom Legacy Code Exam

Refactored and extended version of the supplied ChatRoom ASP.NET Core
application. The solution has been upgraded to **.NET 10 LTS**, a service layer
has been extracted, asynchronous database access has been introduced, automated
tests have been implemented and room-owner membership management is complete.

Exam instructions: [`docs/examInstructions.md`](docs/examInstructions.md)
(the original Word document is also kept in `docs/`).

A detailed, file-by-file change log is available in
[`CHANGES.md`](CHANGES.md).

## Student information

- **Name:** _[add your name]_
- **Class:** _[add your class]_

## Required environment

- **.NET 10 SDK** (developed and verified with SDK `10.0.300`; any .NET 10 SDK
  with a compatible `10.0.x` runtime works).
- An IDE that supports .NET 10 (Visual Studio 2026 / Rider / VS Code), or the
  .NET CLI.
- SQL Server. The default connection string uses **SQL Server Express LocalDB**
  on Windows:
  `Server=(localdb)\mssqllocaldb;Database=ChatRoom;Trusted_Connection=True;MultipleActiveResultSets=true`.
  To use another instance, change `ConnectionStrings:DefaultConnection` in
  `ChatRoom.WebApp/appsettings.json` or override it with user secrets / an
  environment variable.

## Build, test and run

From the solution directory:

```text
dotnet restore ChatRoom.sln
dotnet build ChatRoom.sln
dotnet test ChatRoom.sln
dotnet run --project ChatRoom.WebApp
```

The application uses the launch profile URLs below by default:

- `https://localhost:13369`
- `http://localhost:13370`

The database is created and seeded automatically on startup
(`Database.EnsureCreatedAsync()`), so no manual migration step is required.

### Demonstration accounts

The username is also the password.

| Username | Password |
| --- | --- |
| guest | guest |
| guest2 | guest2 |
| maria | maria |

## What was changed

### Framework and package upgrade

- All five projects were upgraded from `net6.0` to `net10.0`.
- NuGet dependencies were aligned to compatible stable `10.0.16` versions:
  - `Microsoft.AspNetCore.Identity.EntityFrameworkCore`
  - `Microsoft.AspNetCore.Identity.UI`
  - `Microsoft.AspNetCore.Diagnostics.EntityFrameworkCore`
  - `Microsoft.EntityFrameworkCore` / `.SqlServer` / `.InMemory` / `.Tools`
- The obsolete `Microsoft.AspNetCore.Identity` 2.2.0 package, the unused
  `Microsoft.VisualStudio.Web.CodeGeneration.Design` and
  `Microsoft.AspNetCore.Mvc.Razor.RuntimeCompilation` packages were removed.
- Test dependencies were updated (`Microsoft.NET.Test.Sdk`, `NUnit`,
  `NUnit3TestAdapter`, analyzers, `coverlet.collector`); the unused `Moq`
  dependency was removed.

### Service layer extraction

- Added service models under `ChatRoom.Services/Models`.
- Implemented `IChatService`, `IHomeService`, `IMessageService` and
  `IUserService` with their implementations:
  - `ChatService` – room details, existence/membership/ownership checks,
    create, edit and delete.
  - `HomeService` – a user's chat rooms.
  - `MessageService` – message creation.
  - `UserService` – candidate users to add/remove, membership add/remove with
    server-side owner authorization.
- Registered all services with dependency injection in `Program.cs`.
- Controllers now use service interfaces only; they no longer query
  `ApplicationDbContext` directly.

### Asynchronous database access

- Database reads, inserts, updates and deletes now use EF Core async APIs
  (`ToListAsync`, `AnyAsync`, `FirstOrDefaultAsync`, `FindAsync`,
  `SaveChangesAsync`).
- Service contracts and controller actions propagate `Task`/`async`/`await`.
- Sync-over-async patterns (`.Wait()`) were removed from the test database
  setup.

### Room membership management

- **Add User** lists users who are not already members of the room and adds the
  selected user without creating duplicate memberships.
- **Remove User** lists removable members (the room owner is excluded) and
  removes the selected membership.
- Only the room owner may manage members; authorization is enforced in the
  service layer, not just in the UI.
- Invalid rooms, missing users, non-owner requests, duplicate additions and
  removal of non-members are handled without corrupting membership data.
- After a successful add/remove the user is redirected to the up-to-date room
  details page.

### Other bug fixes and good practices

- Fixed the `ChatRoomUser` composite key configuration.
- Added the missing `ChatRoom` navigation from a membership and configured the
  `Message.Owner` relationship explicitly.
- Made seed data deterministic by giving seeded users explicit IDs/stamps.
- Fixed the Delete and Edit forms by posting the room ID explicitly.
- Fixed the add/remove user form so the selected user ID is actually posted.
- Added anti-forgery validation to POST actions.
- Removed `EnsureCreated` from the `DbContext` constructor and moved database
  creation to application startup.
- Removed unused imports/packages and a stray invalid Razor namespace import.

## Automated tests

The `ChatRoom.Tests` project contains **24 NUnit tests** inheriting from
`UnitTestsBase` and using the isolated in-memory `TestDb` from
`ChatRoom.Tests.Common` (no SQL Server required).

Coverage includes:

- Chat room details, creation, deletion, editing, existence, membership and
  ownership checks.
- A user's rooms (including a user with no rooms).
- Message creation and creation against a missing room.
- Candidate users to add and remove.
- Successful membership addition/removal, duplicate addition, invalid room,
  missing user, removal of a non-member, and non-owner management attempts.

Run them with:

```text
dotnet test ChatRoom.sln
```

## Project structure

```text
ChatRoom.sln
├── ChatRoom.Data             # EF Core entities, DbContext, seed data
├── ChatRoom.Services         # Service contracts, models and implementations
├── ChatRoom.WebApp           # ASP.NET Core MVC application and views
├── ChatRoom.Tests.Common     # In-memory test database
└── ChatRoom.Tests            # NUnit service tests
```

## Submission notes

Do not commit build outputs (`bin`, `obj`), IDE caches (`.vs`, `.idea`),
database files (`.mdf`, `.ldf`, `.db`) or personal credentials. These are
covered by `.gitignore`.

## Source

Original teaching material: SoftUni / Software University, Software Engineering
course, Working with Legacy Code exam skeleton. The original ChatRoom project
is at <https://github.com/SoftUni/ChatRoom>. Existing third-party license files
are retained in `ChatRoom.WebApp/wwwroot/lib`.
