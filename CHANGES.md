# Change Log — ChatRoom Legacy Code Exam

This file records every change made to the starter project while completing the
legacy-code exam. For setup, run instructions and the final project overview see
[`README.md`](README.md).

Verified on **.NET SDK `10.0.300`**:

| Check | Result |
| --- | --- |
| `dotnet restore ChatRoom.sln` | Succeeds |
| `dotnet build ChatRoom.sln` | Succeeds — 0 warnings, 0 errors |
| `dotnet test ChatRoom.sln` | 24/24 tests pass |
| `dotnet run --project ChatRoom.WebApp` | Starts; `/` and login page return HTTP 200 |

---

## 1. Framework and package upgrade

### Target framework

All five projects were upgraded from `net6.0` to `net10.0`:

- `ChatRoom.Data`
- `ChatRoom.Services`
- `ChatRoom.Tests.Common`
- `ChatRoom.Tests`
- `ChatRoom.WebApp`

### NuGet changes

| Package | Before | After |
| --- | --- | --- |
| `Microsoft.AspNetCore.Identity.EntityFrameworkCore` | 6.0.11 | 10.0.16 |
| `Microsoft.AspNetCore.Identity.UI` | 6.0.11 | 10.0.16 |
| `Microsoft.AspNetCore.Diagnostics.EntityFrameworkCore` | 6.0.11 | 10.0.16 |
| `Microsoft.EntityFrameworkCore` | 6.0.11 | 10.0.16 |
| `Microsoft.EntityFrameworkCore.SqlServer` | 6.0.11 | 10.0.16 |
| `Microsoft.EntityFrameworkCore.InMemory` | 7.0.0 | 10.0.16 |
| `Microsoft.EntityFrameworkCore.Tools` | 6.0.11 | 10.0.16 |
| `Microsoft.NET.Test.Sdk` | 17.1.0 | 17.14.1 |
| `NUnit` | 3.13.3 | 3.14.0 |
| `NUnit3TestAdapter` | 4.2.1 | 4.6.0 |
| `NUnit.Analyzers` | 3.3.0 | 3.10.0 |
| `coverlet.collector` | 3.1.2 | 6.0.4 |

Removed packages:

- `Microsoft.AspNetCore.Identity` 2.2.0 (obsolete legacy package)
- `Microsoft.VisualStudio.Web.CodeGeneration.Design` (unused)
- `Microsoft.AspNetCore.Mvc.Razor.RuntimeCompilation` (unused)
- `Moq` (unused)

Other project-file changes:

- Removed the unused `CopyRefAssembliesToPublishDirectory` property.
- Removed the manual `appsettings.json` `CopyToOutputDirectory` item.
- Fixed `UserSecretsId` from `aspnet-TaskBoard.WebApp-...` to
  `aspnet-ChatRoom.WebApp`.
- Enabled `ImplicitUsings` for consistency.
- Added direct project references:
  - `ChatRoom.WebApp` → `ChatRoom.Services`
  - `ChatRoom.Tests` → `ChatRoom.Services`

---

## 2. Data layer changes

### `ChatRoom.Data/ApplicationDbContext.cs`

- Removed `Database.EnsureCreated()` from the `DbContext` constructor
  (a bad practice that performed I/O during construction).
- Kept the `seedDb` flag but made it `readonly`.
- Fixed the `ChatRoomUser` composite key:
  - Before: `HasKey(cu => new { cu.ChatRoomId, UserId = cu.ChatUserId })`
  - After: `HasKey(cu => new { cu.ChatRoomId, cu.ChatUserId })`
- Added explicit `Message.Owner` relationship configuration
  (`WithMany(u => u.Messages)`, `DeleteBehavior.Restrict`).
- Added non-null initializers to `DbSet` properties.

### `ChatRoom.Data/ChatRoom.cs`

- Added non-null initialization for `Name`, `OwnerId` and `Owner`.

### `ChatRoom.Data/ChatRoomUser.cs`

- Added the missing `ChatRoom` navigation property.
- Added non-null initialization.

### `ChatRoom.Data/Message.cs`

- Kept non-null initializers; no functional changes beyond formatting.

### `ChatRoom.Data/ChatRoomSeed.cs`

- Seed data is now deterministic:
  - Seeded users have explicit IDs (`guest-user-0001`, `guest2-user-0002`,
    `maria-user-0003`).
  - Added explicit `SecurityStamp`, `ConcurrencyStamp` and `EmailConfirmed`.
  - Normalized username/email values are generated consistently.
- Extracted a `CreateUser` helper and reused the password hasher.

---

## 3. Service layer added

### New service models (`ChatRoom.Services/Models`)

- `Models/ChatRoom/ChatRoomModel.cs`
- `Models/ChatRoom/ChatRoomDetailsModel.cs`
- `Models/ChatRoom/UserModel.cs`
- `Models/ChatRoom/MembershipResult.cs`
- `Models/Message/MessageModel.cs`

### Interfaces implemented

`ChatRoom.Services/Contracts/IChatService.cs`

- `ChatRoomExistsAsync`
- `IsMemberAsync`
- `IsOwnerAsync`
- `GetChatDetailsAsync`
- `GetChatRoomAsync`
- `CreateChatRoomAsync`
- `EditChatRoomAsync`
- `DeleteChatRoomAsync`

`ChatRoom.Services/Contracts/IHomeService.cs`

- `GetUserRoomsAsync`

`ChatRoom.Services/Contracts/IMessageService.cs`

- `SaveMessageAsync`

`ChatRoom.Services/Contracts/IUserService.cs`

- `GetUsersToAddAsync`
- `GetUsersToRemoveAsync`
- `AddUserToRoomAsync`
- `RemoveUserFromRoomAsync`

### Implementations

`ChatRoom.Services/ChatService.cs`

- Room details (members + messages, ordered).
- Existence, membership and ownership checks.
- Create room and automatically add the owner as a member.
- Edit and delete room.
- All operations are asynchronous and use `AsNoTracking` for reads where
  appropriate.

`ChatRoom.Services/HomeService.cs`

- Returns the rooms a user is a member of, ordered by name.

`ChatRoom.Services/MessageService.cs`

- Saves a message after validating the room exists.

`ChatRoom.Services/UserService.cs`

- `GetUsersToAddAsync` — users not already members of the room.
- `GetUsersToRemoveAsync` — room members excluding the owner.
- `AddUserToRoomAsync` — owner-only, validates room/user, prevents duplicates.
- `RemoveUserFromRoomAsync` — owner-only, validates room/user/membership.
- Returns a `MembershipResult` (`Success`, `RoomNotFound`, `UserNotFound`,
  `NotOwner`, `AlreadyMember`, `NotMember`).

### Dependency injection

`ChatRoom.WebApp/Program.cs` now registers:

- `IChatService` → `ChatService`
- `IHomeService` → `HomeService`
- `IMessageService` → `MessageService`
- `IUserService` → `UserService`

Also in `Program.cs`:

- Database creation moved to async startup:
  `await dbContext.Database.EnsureCreatedAsync();`
- Added a clear error when the connection string is missing.
- Removed unused `AddHttpClient()`.

---

## 4. Controllers refactored

### `ChatRoom.WebApp/Controllers/HomeController.cs`

- Uses `IHomeService` instead of `ApplicationDbContext`.
- `Index` is asynchronous.
- Maps service models to web view models.
- Safely handles an unauthenticated user.

### `ChatRoom.WebApp/Controllers/ChatRoomController.cs`

- Uses `IChatService` and `IUserService`; no direct DB access.
- All DB-backed actions are asynchronous.
- Completed:
  - `Details`
  - `Create` (GET/POST)
  - `Delete` (GET/POST)
  - `Edit` (GET/POST)
  - `AddUser` (GET/POST)
  - `RemoveUser` (GET/POST)
- Added `[ValidateAntiForgeryToken]` to POST actions.
- Preserved authorization:
  - Only members can view room details.
  - Only owners can edit/delete rooms and manage members.
- Membership results are translated to appropriate HTTP responses.
- Successful add/remove redirects to the updated `Details` page.

### `ChatRoom.WebApp/Controllers/MessagesController.cs`

- Uses `IMessageService` instead of `ApplicationDbContext`.
- `Create` is asynchronous.
- Returns `404` if the room does not exist.
- Added `[ValidateAntiForgeryToken]`.

---

## 5. Web models and views

### Models

- `ChatRoomFormModel` — added `Id` so edit forms post the room ID.
- `ChatRoomModel` — changed `init` setters to normal setters for model binding.
- `UserFormModel` — now stores service `UserModel` objects and initializes
  `Users`.
- `HomeViewModel` — initializes `ChatRooms` to an empty list.

### Views

- `Views/_ViewImports.cshtml` — added a `UserModel` alias.
- `Views/ChatRoom/_ChatRoomFormPartial.cshtml` — added hidden `Id`.
- `Views/ChatRoom/Delete.cshtml` — added hidden `Id`.
- `Views/ChatRoom/_UserFormPartial.cshtml`:
  - Uses `UserModel`.
  - Posts the selected user via `<button name="userId" value="...">`.
  - Posts the room `Id` with a hidden field.
  - Avoids duplicate element IDs.
- Added `Views/ChatRoom/RemoveUser.cshtml`.
- `AddUser.cshtml` continues to use the shared user-selection partial.

---

## 6. Test infrastructure and tests

### `ChatRoom.Tests.Common/TestDb.cs`

- Removed `UserManager` and all sync-over-async `.Wait()` calls.
- Seeds users directly with `PasswordHasher<ChatUser>`.
- Uses unique in-memory database names per `TestDb` instance.
- Seeds deterministic user IDs and password hashes.
- `ApplicationDbContext` is created with `seedDb: false`.

### `ChatRoom.Tests/UnitTestsBase.cs`

- Added null-safe field initialization.
- Added `[TearDown]` to dispose the `DbContext`.

### Tests implemented (24 total)

`ChatServiceTests` (9)

- `Test_GetChatDetails_ReturnsCorrectInfo`
- `Test_SaveChatRoom_AddsCorrectly`
- `Test_DeleteChatRoom_RemovesCorrectly`
- `Test_EditChatRoom_ChangesCorrectly`
- `Test_ChatRoomExists_ReturnsCorrectResult`
- `Test_IsMember_ReturnsCorrectResult`
- `Test_IsOwner_ReturnsCorrectResult`
- `Test_GetChatRoom_ReturnsCorrectInfo`
- `Test_EditAndDelete_ReturnFalseForMissingRoom`

`HomeServiceTests` (2)

- `Test_GetUserRooms_ReturnsCorrectChatRooms`
- `Test_GetUserRooms_ReturnsEmptyForUserWithoutRooms`

`MessageServiceTests` (2)

- `Test_SaveComment_AddsCorrectly`
- `Test_SaveComment_ReturnsFalseForMissingRoom`

`UserServiceTests` (11)

- `Test_GetUsersToAdd_ReturnsCorrectUsers`
- `Test_AddUserToRoom_AddsCorrectly`
- `Test_GetUsersToRemove_ReturnsCorrectUsers`
- `Test_RemoveUserFromRoom_RemovesCorrectly`
- `Test_AddUserToRoom_PreventsDuplicateMembership`
- `Test_AddUserToRoom_NonOwnerCannotAdd`
- `Test_RemoveUserFromRoom_NonOwnerCannotRemove`
- `Test_AddUserToRoom_ReturnsRoomNotFound`
- `Test_AddUserToRoom_ReturnsUserNotFound`
- `Test_RemoveUserFromRoom_ReturnsUserNotFound`
- `Test_RemoveUserFromRoom_ReturnsNotMember`

All tests use isolated data from `TestDb` and the EF Core InMemory provider; no
SQL Server instance is required to run them.

---

## 7. Documentation and repository hygiene

- `README.md` updated with:
  - Student name/class placeholders.
  - Required .NET 10 SDK and database setup.
  - Build/test/run instructions.
  - Demo accounts.
  - Framework upgrade, refactoring and membership summary.
  - Test coverage and project structure.
- Added this `CHANGES.md` file.
- Confirmed `.gitignore` excludes `bin`, `obj`, `.vs`, `.idea`, test results,
  coverage files and local database files.
- No build outputs, IDE caches, database files or credentials were added.

---

## 8. Remaining manual step

Fill in the student information placeholders in `README.md`:

```md
- **Name:** _[add your name]_
- **Class:** _[add your class]_
```
