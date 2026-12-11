using ChatRoom.Data;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models.ChatRoom;

using Microsoft.EntityFrameworkCore;

namespace ChatRoom.Services
{
    public class HomeService : IHomeService
    {
        private readonly ApplicationDbContext dbContext;

        public HomeService(ApplicationDbContext context)
        {
            this.dbContext = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<IEnumerable<ChatRoomModel>> GetUserRoomsAsync(string userId)
        {
            IQueryable<int> roomIds = this.dbContext.ChatRoomsUsers
                .Where(x => x.ChatUserId == userId)
                .Select(x => x.ChatRoomId);

            return await this.dbContext.ChatRooms
                .AsNoTracking()
                .Where(r => roomIds.Contains(r.Id))
                .OrderBy(r => r.Name)
                .Select(r => new ChatRoomModel
                {
                    Id = r.Id,
                    Name = r.Name,
                    Owner = r.Owner.UserName ?? string.Empty,
                })
                .ToListAsync();
        }
    }
}
