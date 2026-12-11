using ChatRoom.Data;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ChatRoom.Tests.Common
{
    public class TestDb
    {
        private readonly string uniqueDbName;

        public TestDb()
        {
            this.uniqueDbName = $"ChatRoom-TestDb-{Guid.NewGuid():N}";
            this.SeedDatabase();
        }

        public ChatUser GuestUser { get; private set; } = null!;

        public ChatUser GuestUserTwo { get; private set; } = null!;

        public ChatUser UserMaria { get; private set; } = null!;

        public Data.ChatRoom LondonChatRoom { get; private set; } = null!;

        public Data.ChatRoom UniChatRoom { get; private set; } = null!;

        public ApplicationDbContext CreateDbContext()
        {
            DbContextOptions<ApplicationDbContext> options =
                new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseInMemoryDatabase(this.uniqueDbName)
                    .Options;

            return new ApplicationDbContext(options, seedDb: false);
        }

        private void SeedDatabase()
        {
            using ApplicationDbContext dbContext = this.CreateDbContext();

            PasswordHasher<ChatUser> hasher = new PasswordHasher<ChatUser>();

            this.GuestUser = CreateUser("guest-user", "guest", "guest@mail.com", "guest", hasher);
            this.GuestUserTwo = CreateUser("guest2-user", "guest2", "guest2@mail.com", "guest2", hasher);
            this.UserMaria = CreateUser("maria-user", "maria", "maria@mail.com", "maria", hasher);

            this.LondonChatRoom = new Data.ChatRoom
            {
                Id = 1,
                Name = "Our Journey to London",
                OwnerId = this.GuestUser.Id,
            };

            this.UniChatRoom = new Data.ChatRoom
            {
                Id = 2,
                Name = "Informatics University Group",
                OwnerId = this.GuestUserTwo.Id,
            };

            dbContext.Users.AddRange(this.GuestUser, this.GuestUserTwo, this.UserMaria);
            dbContext.ChatRooms.AddRange(this.LondonChatRoom, this.UniChatRoom);
            dbContext.ChatRoomsUsers.AddRange(
                new ChatRoomUser
                {
                    ChatRoomId = this.LondonChatRoom.Id,
                    ChatUserId = this.GuestUser.Id,
                },
                new ChatRoomUser
                {
                    ChatRoomId = this.LondonChatRoom.Id,
                    ChatUserId = this.GuestUserTwo.Id,
                },
                new ChatRoomUser
                {
                    ChatRoomId = this.UniChatRoom.Id,
                    ChatUserId = this.GuestUser.Id,
                },
                new ChatRoomUser
                {
                    ChatRoomId = this.UniChatRoom.Id,
                    ChatUserId = this.GuestUserTwo.Id,
                });

            dbContext.SaveChanges();
        }

        private static ChatUser CreateUser(
            string id,
            string username,
            string email,
            string password,
            PasswordHasher<ChatUser> hasher)
        {
            ChatUser user = new ChatUser
            {
                Id = id,
                UserName = username,
                NormalizedUserName = username.ToUpperInvariant(),
                Email = email,
                NormalizedEmail = email.ToUpperInvariant(),
                EmailConfirmed = true,
                SecurityStamp = $"{id}-security-stamp",
                ConcurrencyStamp = $"{id}-concurrency-stamp",
            };

            user.PasswordHash = hasher.HashPassword(user, password);

            return user;
        }
    }
}
