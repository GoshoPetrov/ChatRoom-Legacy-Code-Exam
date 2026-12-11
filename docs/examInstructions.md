ChatRoom Legacy Code Exam
Refactor and extend the supplied ChatRoom ASP.NET Core application. Upgrade the solution to .NET 10 LTS, extract a service layer, implement automated tests and complete room membership management.
Use the provided skeleton as your starting point. Preserve existing functionality while refactoring. Use the supplied in-memory database setup to test services without a real SQL Server database.
1 Getting the project
Starter repository: https://github.com/Nik-Sun/ChatRoom-Legacy-Code-Exam
Fork the starter repository to your own GitHub account, clone your fork and open ChatRoom.sln. Read README.md for the project structure, environment requirements and demonstration accounts.
The skeleton contains incomplete service interfaces, service classes and test methods. Complete the required model organization, project references and namespaces as part of extracting the service layer.
Review the controllers, data models, views and test database before making changes. Configure the local database connection for running the web application. Automated service tests must remain independent of SQL Server.
2 Upgrade to NET 10 LTS
Upgrade all five projects from net6.0 to net10.0. Use the .NET 10 SDK and an IDE that supports it. The framework upgrade is part of your solution and is not included in the starter repository.
Update NuGet dependencies to stable versions compatible with .NET 10. Align Entity Framework Core, SQL Server and InMemory packages to compatible versions. Resolve obsolete or conflicting dependencies and adapt affected APIs while preserving functionality.
Verify package restore, solution build, application startup and test execution after the upgrade. Record the SDK version, changed packages and any required configuration steps in your README.
3 Refactoring
Asynchronous database operations
Identify operations that retrieve, create, update or delete database records. Implement asynchronous database calls where appropriate and propagate asynchronous execution through service contracts and controller actions.
Await asynchronous operations. Do not replace database I/O with Task.Run or block asynchronous calls with Result or Wait. Methods that do no asynchronous work do not need to be made asynchronous.
Service layer
Extract business logic and database access from the controllers into the supplied service classes. Define the necessary methods in their interfaces, organize the required service models and register the services through dependency injection.
Controllers must use service interfaces instead of querying ApplicationDbContext directly. Keep request handling, model validation and HTTP responses in the controllers. Preserve existing authorization checks and application behavior.
Automated tests
Complete every provided test method and test each implemented service operation. Inherit from UnitTestsBase and use TestDb from ChatRoom.Tests.Common. Each test must contain meaningful assertions about returned data or persisted changes.
Cover room details, creation, deletion and editing; a user's rooms; message creation; users available to add or remove; and membership changes. Use isolated test data and await asynchronous service calls. All implemented tests must pass.
4 Room membership management
Complete the functionality that allows a room owner to add and remove users. Keep membership logic in services and enforce authorization on the server.
Only the owner of the selected room may manage its members. Check that the room and selected user exist and handle invalid requests without corrupting membership data.
Add User must display users who are not already members of the selected room. Implement the AddUser POST action so the selected user is added to that room without duplicate memberships.
Remove User must display members of the selected room. Complete the RemoveUser GET and POST actions and the required view so the selected membership can be removed.
The skeleton already includes the Add and Remove links, the AddUser GET action and reusable user-selection markup. Connect and complete the remaining actions, views and service methods.
After a successful addition or removal, show an up-to-date membership list. Preserve the existing chat room and message functionality.
Add tests for successful addition and removal, correct candidate lists, duplicate-add attempts and invalid room or user cases. Verify that a non-owner cannot manage another user's room.
5 Verification and submission
From a clean clone of your repository, verify that dotnet restore ChatRoom.sln, dotnet build ChatRoom.sln and dotnet test ChatRoom.sln complete successfully. Run the web application and check registration, login, room operations, messaging and membership management.
Update README.md with your name and class, the required .NET SDK, local database setup, instructions for running the application and tests, and a short description of the framework upgrade, refactoring and new functionality.
Commit and push the complete solution and tests to your own GitHub repository. Submit its repository URL to the teacher and ensure the teacher has access. A local folder, ZIP archive or link to the unchanged starter repository is not a completed submission.
Do not commit bin, obj, IDE caches, local database files or personal credentials. Do not remove tests or leave empty test bodies as a substitute for implementing them.