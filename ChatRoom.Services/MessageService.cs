using ChatRoom.Data;
using ChatRoom.Services.Contracts;

using Microsoft.EntityFrameworkCore;

namespace ChatRoom.Services
{
    public class MessageService : IMessageService
    {
        private readonly ApplicationDbContext dbContext;

        public MessageService(ApplicationDbContext context)
        {
            this.dbContext = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<bool> SaveMessageAsync(int chatRoomId, string content, string ownerId)
        {
            bool chatRoomExists = await this.dbContext.ChatRooms
                .AnyAsync(r => r.Id == chatRoomId);

            if (!chatRoomExists)
            {
                return false;
            }

            Message message = new Message
            {
                Content = content,
                ChatRoomId = chatRoomId,
                OwnerId = ownerId,
            };

            this.dbContext.Messages.Add(message);
            await this.dbContext.SaveChangesAsync();

            return true;
        }
    }
}
