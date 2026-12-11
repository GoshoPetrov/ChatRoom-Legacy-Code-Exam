using ChatRoom.Services.Models.ChatRoom;

namespace ChatRoom.Services.Contracts
{
    public interface IChatService
    {
        Task<bool> ChatRoomExistsAsync(int chatRoomId);

        Task<bool> IsMemberAsync(int chatRoomId, string userId);

        Task<bool> IsOwnerAsync(int chatRoomId, string userId);

        Task<ChatRoomDetailsModel?> GetChatDetailsAsync(int chatRoomId, string currentUserId);

        Task<ChatRoomModel?> GetChatRoomAsync(int chatRoomId);

        Task<int> CreateChatRoomAsync(string name, string ownerId);

        Task<bool> EditChatRoomAsync(int chatRoomId, string name);

        Task<bool> DeleteChatRoomAsync(int chatRoomId);
    }
}
