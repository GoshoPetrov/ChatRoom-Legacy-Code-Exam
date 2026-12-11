namespace ChatRoom.Services.Contracts
{
    public interface IMessageService
    {
        Task<bool> SaveMessageAsync(int chatRoomId, string content, string ownerId);
    }
}
