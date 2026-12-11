using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ChatRoom.Data
{
    public class ChatRoomSeed
    {
        public static void SeedDatabase(ModelBuilder builder)
        {
            ChatUser guestUser;
            ChatUser guestTwoUser;
            ChatUser mariaUser;
            ChatRoom londonChatRoom;
            ChatRoom uniChatRoom;

            SeedUsers();
            SeedChatRooms();
            builder.Entity<ChatUser>()
                .HasData(guestUser, guestTwoUser, mariaUser);

            builder
                .Entity<ChatRoom>()
                .HasData(londonChatRoom, uniChatRoom);

            builder
                .Entity<Message>()
                .HasData(new Message
                {
                    Id = 1,
                    Content = "Hello Guest Two",
                    OwnerId = guestUser.Id,
                    ChatRoomId = londonChatRoom.Id
                },
                new Message
                {
                    Id = 2,
                    Content = "Hello Guest!",
                    OwnerId = guestTwoUser.Id,
                    ChatRoomId = londonChatRoom.Id
                },
                new Message
                {
                    Id = 3,
                    Content = "We need to finish building this app!",
                    OwnerId = guestUser.Id,
                    ChatRoomId = uniChatRoom.Id
                });

            builder.Entity<ChatRoomUser>()
                .HasData(new ChatRoomUser
                {
                    ChatRoomId = londonChatRoom.Id,
                    ChatUserId = guestUser.Id,
                },
                new ChatRoomUser
                {
                    ChatRoomId = londonChatRoom.Id,
                    ChatUserId = guestTwoUser.Id,
                },
                new ChatRoomUser
                {
                    ChatRoomId = uniChatRoom.Id,
                    ChatUserId = guestUser.Id,
                },
                new ChatRoomUser
                {
                    ChatRoomId = uniChatRoom.Id,
                    ChatUserId = guestTwoUser.Id,
                });

            void SeedUsers()
            {
                PasswordHasher<ChatUser> hasher = new PasswordHasher<ChatUser>();

                guestUser = CreateUser("guest-user-0001", "guest", "guest@mail.com", "guest", hasher);
                guestTwoUser = CreateUser("guest2-user-0002", "guest2", "guest2@mail.com", "guest2", hasher);
                mariaUser = CreateUser("maria-user-0003", "maria", "maria@mail.com", "maria", hasher);
            }

            static ChatUser CreateUser(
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

            void SeedChatRooms()
            {
                londonChatRoom = new ChatRoom
                {
                    Id = 1,
                    Name = "Our Journey to London",
                    OwnerId = guestUser.Id,
                };

                uniChatRoom = new ChatRoom
                {
                    Id = 2,
                    Name = "Informatics University Group",
                    OwnerId = guestTwoUser.Id,
                };
            }
        }
    }
}
