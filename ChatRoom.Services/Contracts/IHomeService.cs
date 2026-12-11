using ChatRoom.Services.Models.ChatRoom;

namespace ChatRoom.Services.Contracts
{
    public interface IHomeService
    {
        Task<IEnumerable<ChatRoomModel>> GetUserRoomsAsync(string userId);
    }
}
