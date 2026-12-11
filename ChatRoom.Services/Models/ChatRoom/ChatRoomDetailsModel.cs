using ChatRoom.Services.Models.Message;

namespace ChatRoom.Services.Models.ChatRoom
{
    public class ChatRoomDetailsModel
    {
        public int Id { get; init; }

        public string OwnerId { get; init; } = string.Empty;

        public string CurrentUser { get; init; } = string.Empty;

        public IReadOnlyCollection<MessageModel> Messages { get; init; } = Array.Empty<MessageModel>();

        public IReadOnlyCollection<string> Members { get; init; } = Array.Empty<string>();
    }
}
