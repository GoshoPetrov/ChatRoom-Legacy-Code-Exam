using ChatRoom.Services.Contracts;
using ChatRoom.WebApp.Claims;
using ChatRoom.WebApp.Models.ChatRoom;
using ChatRoom.WebApp.Models.Home;

using Microsoft.AspNetCore.Mvc;

namespace ChatRoom.WebApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly IHomeService homeService;

        public HomeController(IHomeService homeService)
        {
            this.homeService = homeService ?? throw new ArgumentNullException(nameof(homeService));
        }

        public async Task<IActionResult> Index()
        {
            if (this.User.Identity?.IsAuthenticated != true)
            {
                return this.View();
            }

            string userId = this.User.Id();

            IEnumerable<ChatRoom.Services.Models.ChatRoom.ChatRoomModel> userChatRooms =
                await this.homeService.GetUserRoomsAsync(userId);

            HomeViewModel homeModel = new HomeViewModel
            {
                ChatRooms = userChatRooms
                    .Select(r => new ChatRoomModel
                    {
                        Id = r.Id,
                        Name = r.Name,
                        Owner = r.Owner,
                    })
                    .ToList(),
            };

            return this.View(homeModel);
        }

        public IActionResult Error401()
            => this.View();

        public IActionResult Error404()
            => this.View();
    }
}
