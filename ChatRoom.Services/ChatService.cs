using ChatRoom.Data;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models.ChatRoom;
using ChatRoom.Services.Models.Message;

using Microsoft.EntityFrameworkCore;

namespace ChatRoom.Services
{
    public class ChatService : IChatService
    {
        private readonly ApplicationDbContext dbContext;

        public ChatService(ApplicationDbContext context)
        {
            this.dbContext = context ?? throw new ArgumentNullException(nameof(context));
        }

        public Task<bool> ChatRoomExistsAsync(int chatRoomId)
            => this.dbContext.ChatRooms.AnyAsync(r => r.Id == chatRoomId);

        public Task<bool> IsMemberAsync(int chatRoomId, string userId)
            => this.dbContext.ChatRoomsUsers
                .AnyAsync(x => x.ChatRoomId == chatRoomId && x.ChatUserId == userId);

        public Task<bool> IsOwnerAsync(int chatRoomId, string userId)
            => this.dbContext.ChatRooms
                .AnyAsync(r => r.Id == chatRoomId && r.OwnerId == userId);

        public async Task<ChatRoomDetailsModel?> GetChatDetailsAsync(int chatRoomId, string currentUserId)
        {
            Data.ChatRoom? room = await this.dbContext.ChatRooms
                .AsNoTracking()
                .Include(r => r.Members)
                    .ThenInclude(m => m.ChatUser)
                .Include(r => r.Messages)
                    .ThenInclude(m => m.Owner)
                .FirstOrDefaultAsync(r => r.Id == chatRoomId);

            if (room == null)
            {
                return null;
            }

            string currentUser = await this.dbContext.Users
                .Where(u => u.Id == currentUserId)
                .Select(u => u.UserName ?? string.Empty)
                .FirstOrDefaultAsync() ?? string.Empty;

            return new ChatRoomDetailsModel
            {
                Id = room.Id,
                OwnerId = room.OwnerId,
                CurrentUser = currentUser,
                Messages = room.Messages
                    .OrderBy(m => m.Id)
                    .Select(m => new MessageModel
                    {
                        Content = m.Content,
                        Owner = m.Owner.UserName ?? string.Empty,
                    })
                    .ToList(),
                Members = room.Members
                    .Select(m => m.ChatUser.UserName ?? string.Empty)
                    .OrderBy(name => name)
                    .ToList(),
            };
        }

        public async Task<ChatRoomModel?> GetChatRoomAsync(int chatRoomId)
            => await this.dbContext.ChatRooms
                .AsNoTracking()
                .Where(r => r.Id == chatRoomId)
                .Select(r => new ChatRoomModel
                {
                    Id = r.Id,
                    Name = r.Name,
                    Owner = r.Owner.UserName ?? string.Empty,
                })
                .FirstOrDefaultAsync();

        public async Task<int> CreateChatRoomAsync(string name, string ownerId)
        {
            Data.ChatRoom room = new Data.ChatRoom
            {
                Name = name,
                OwnerId = ownerId,
            };

            room.Members.Add(new ChatRoomUser
            {
                ChatUserId = ownerId,
            });

            this.dbContext.ChatRooms.Add(room);
            await this.dbContext.SaveChangesAsync();

            return room.Id;
        }

        public async Task<bool> EditChatRoomAsync(int chatRoomId, string name)
        {
            Data.ChatRoom? room = await this.dbContext.ChatRooms.FindAsync(chatRoomId);

            if (room == null)
            {
                return false;
            }

            room.Name = name;
            await this.dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteChatRoomAsync(int chatRoomId)
        {
            Data.ChatRoom? room = await this.dbContext.ChatRooms.FindAsync(chatRoomId);

            if (room == null)
            {
                return false;
            }

            this.dbContext.ChatRooms.Remove(room);
            await this.dbContext.SaveChangesAsync();

            return true;
        }
    }
}
