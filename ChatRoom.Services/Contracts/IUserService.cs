using ChatRoom.Services.Models.ChatRoom;

namespace ChatRoom.Services.Contracts
{
    public interface IUserService
    {
        Task<IEnumerable<UserModel>> GetUsersToAddAsync(int chatRoomId);

        Task<IEnumerable<UserModel>> GetUsersToRemoveAsync(int chatRoomId);

        Task<MembershipResult> AddUserToRoomAsync(int chatRoomId, string userId, string actingUserId);

        Task<MembershipResult> RemoveUserFromRoomAsync(int chatRoomId, string userId, string actingUserId);
    }
}
