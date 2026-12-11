using ChatRoom.Data;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models.ChatRoom;

using Microsoft.EntityFrameworkCore;

namespace ChatRoom.Services
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext dbContext;

        public UserService(ApplicationDbContext context)
        {
            this.dbContext = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<IEnumerable<UserModel>> GetUsersToAddAsync(int chatRoomId)
        {
            List<string> memberIds = await this.dbContext.ChatRoomsUsers
                .Where(x => x.ChatRoomId == chatRoomId)
                .Select(x => x.ChatUserId)
                .ToListAsync();

            return await this.dbContext.Users
                .AsNoTracking()
                .Where(u => !memberIds.Contains(u.Id))
                .OrderBy(u => u.UserName)
                .Select(u => new UserModel
                {
                    Id = u.Id,
                    UserName = u.UserName ?? string.Empty,
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<UserModel>> GetUsersToRemoveAsync(int chatRoomId)
        {
            string? ownerId = await this.dbContext.ChatRooms
                .Where(r => r.Id == chatRoomId)
                .Select(r => r.OwnerId)
                .FirstOrDefaultAsync();

            if (ownerId == null)
            {
                return Array.Empty<UserModel>();
            }

            return await this.dbContext.ChatRoomsUsers
                .AsNoTracking()
                .Where(x => x.ChatRoomId == chatRoomId && x.ChatUserId != ownerId)
                .OrderBy(x => x.ChatUser.UserName)
                .Select(x => new UserModel
                {
                    Id = x.ChatUserId,
                    UserName = x.ChatUser.UserName ?? string.Empty,
                })
                .ToListAsync();
        }

        public async Task<MembershipResult> AddUserToRoomAsync(
            int chatRoomId,
            string userId,
            string actingUserId)
        {
            Data.ChatRoom? room = await this.dbContext.ChatRooms
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == chatRoomId);

            if (room == null)
            {
                return MembershipResult.RoomNotFound;
            }

            if (room.OwnerId != actingUserId)
            {
                return MembershipResult.NotOwner;
            }

            bool userExists = await this.dbContext.Users
                .AnyAsync(u => u.Id == userId);

            if (!userExists)
            {
                return MembershipResult.UserNotFound;
            }

            bool isAlreadyMember = await this.dbContext.ChatRoomsUsers
                .AnyAsync(x => x.ChatRoomId == chatRoomId && x.ChatUserId == userId);

            if (isAlreadyMember)
            {
                return MembershipResult.AlreadyMember;
            }

            this.dbContext.ChatRoomsUsers.Add(new ChatRoomUser
            {
                ChatRoomId = chatRoomId,
                ChatUserId = userId,
            });

            await this.dbContext.SaveChangesAsync();

            return MembershipResult.Success;
        }

        public async Task<MembershipResult> RemoveUserFromRoomAsync(
            int chatRoomId,
            string userId,
            string actingUserId)
        {
            Data.ChatRoom? room = await this.dbContext.ChatRooms
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == chatRoomId);

            if (room == null)
            {
                return MembershipResult.RoomNotFound;
            }

            if (room.OwnerId != actingUserId)
            {
                return MembershipResult.NotOwner;
            }

            if (room.OwnerId == userId)
            {
                return MembershipResult.NotMember;
            }

            bool userExists = await this.dbContext.Users
                .AnyAsync(u => u.Id == userId);

            if (!userExists)
            {
                return MembershipResult.UserNotFound;
            }

            ChatRoomUser? membership = await this.dbContext.ChatRoomsUsers
                .FirstOrDefaultAsync(x => x.ChatRoomId == chatRoomId && x.ChatUserId == userId);

            if (membership == null)
            {
                return MembershipResult.NotMember;
            }

            this.dbContext.ChatRoomsUsers.Remove(membership);
            await this.dbContext.SaveChangesAsync();

            return MembershipResult.Success;
        }
    }
}
