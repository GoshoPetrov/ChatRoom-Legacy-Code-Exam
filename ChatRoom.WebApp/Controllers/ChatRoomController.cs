using ChatRoom.Services.Contracts;
using ChatRoom.WebApp.Claims;
using ChatRoom.WebApp.Models.ChatRoom;
using ChatRoom.WebApp.Models.Message;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using ServiceChatRoomModel = ChatRoom.Services.Models.ChatRoom.ChatRoomModel;
using ServiceChatRoomDetailsModel = ChatRoom.Services.Models.ChatRoom.ChatRoomDetailsModel;
using ServiceMembershipResult = ChatRoom.Services.Models.ChatRoom.MembershipResult;
using ServiceUserModel = ChatRoom.Services.Models.ChatRoom.UserModel;

namespace ChatRoom.WebApp.Controllers
{
    [Authorize]
    public class ChatRoomController : Controller
    {
        private readonly IChatService chatService;
        private readonly IUserService userService;

        public ChatRoomController(
            IChatService chatService,
            IUserService userService)
        {
            this.chatService = chatService ?? throw new ArgumentNullException(nameof(chatService));
            this.userService = userService ?? throw new ArgumentNullException(nameof(userService));
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            if (!await this.chatService.ChatRoomExistsAsync(id))
            {
                return this.NotFound();
            }

            string currentUserId = this.User.Id();

            if (!await this.chatService.IsMemberAsync(id, currentUserId))
            {
                return this.Unauthorized();
            }

            ServiceChatRoomDetailsModel details =
                await this.chatService.GetChatDetailsAsync(id, currentUserId);

            if (details == null)
            {
                return this.NotFound();
            }

            ChatRoomViewModel model = new ChatRoomViewModel
            {
                Id = details.Id,
                CurrentUser = details.CurrentUser,
                OwnerId = details.OwnerId,
                Messages = details.Messages.Select(m => new MessageViewModel
                {
                    Content = m.Content,
                    Owner = m.Owner,
                }),
                Members = details.Members,
            };

            return this.View(model);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ChatRoomFormModel model = new ChatRoomFormModel();

            return this.View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ChatRoomFormModel model)
        {
            if (!this.ModelState.IsValid)
            {
                return this.View(model);
            }

            await this.chatService.CreateChatRoomAsync(model.Name, this.User.Id());

            return this.RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            string currentUserId = this.User.Id();

            if (!await this.chatService.ChatRoomExistsAsync(id))
            {
                return this.NotFound();
            }

            if (!await this.chatService.IsOwnerAsync(id, currentUserId))
            {
                return this.Unauthorized();
            }

            ServiceChatRoomModel room = await this.chatService.GetChatRoomAsync(id);

            if (room == null)
            {
                return this.NotFound();
            }

            ChatRoomModel model = new ChatRoomModel
            {
                Id = room.Id,
                Name = room.Name,
                Owner = room.Owner,
            };

            return this.View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(ChatRoomModel model)
        {
            string currentUserId = this.User.Id();

            if (!await this.chatService.ChatRoomExistsAsync(model.Id))
            {
                return this.NotFound();
            }

            if (!await this.chatService.IsOwnerAsync(model.Id, currentUserId))
            {
                return this.Unauthorized();
            }

            await this.chatService.DeleteChatRoomAsync(model.Id);

            return this.RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            string currentUserId = this.User.Id();

            if (!await this.chatService.ChatRoomExistsAsync(id))
            {
                return this.NotFound();
            }

            if (!await this.chatService.IsOwnerAsync(id, currentUserId))
            {
                return this.Unauthorized();
            }

            ServiceChatRoomModel room = await this.chatService.GetChatRoomAsync(id);

            if (room == null)
            {
                return this.NotFound();
            }

            ChatRoomFormModel model = new ChatRoomFormModel
            {
                Id = room.Id,
                Name = room.Name,
            };

            return this.View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ChatRoomFormModel model)
        {
            string currentUserId = this.User.Id();

            if (!await this.chatService.ChatRoomExistsAsync(model.Id))
            {
                return this.NotFound();
            }

            if (!await this.chatService.IsOwnerAsync(model.Id, currentUserId))
            {
                return this.Unauthorized();
            }

            if (!this.ModelState.IsValid)
            {
                return this.View(model);
            }

            await this.chatService.EditChatRoomAsync(model.Id, model.Name);

            return this.RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public async Task<IActionResult> AddUser(int chatRoomId)
        {
            string currentUserId = this.User.Id();

            if (!await this.chatService.ChatRoomExistsAsync(chatRoomId))
            {
                return this.NotFound();
            }

            if (!await this.chatService.IsOwnerAsync(chatRoomId, currentUserId))
            {
                return this.Unauthorized();
            }

            ServiceChatRoomModel room = await this.chatService.GetChatRoomAsync(chatRoomId);

            if (room == null)
            {
                return this.NotFound();
            }

            IEnumerable<ServiceUserModel> users =
                await this.userService.GetUsersToAddAsync(chatRoomId);

            UserFormModel model = new UserFormModel
            {
                Id = chatRoomId,
                RoomName = room.Name,
                Users = users.ToList(),
            };

            return this.View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddUser(string userId, UserFormModel model)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return this.BadRequest();
            }

            ServiceMembershipResult result = await this.userService.AddUserToRoomAsync(
                model.Id,
                userId,
                this.User.Id());

            return this.MembershipResultToActionResult(result, model.Id);
        }

        [HttpGet]
        public async Task<IActionResult> RemoveUser(int chatRoomId)
        {
            string currentUserId = this.User.Id();

            if (!await this.chatService.ChatRoomExistsAsync(chatRoomId))
            {
                return this.NotFound();
            }

            if (!await this.chatService.IsOwnerAsync(chatRoomId, currentUserId))
            {
                return this.Unauthorized();
            }

            ServiceChatRoomModel room = await this.chatService.GetChatRoomAsync(chatRoomId);

            if (room == null)
            {
                return this.NotFound();
            }

            IEnumerable<ServiceUserModel> users =
                await this.userService.GetUsersToRemoveAsync(chatRoomId);

            UserFormModel model = new UserFormModel
            {
                Id = chatRoomId,
                RoomName = room.Name,
                Users = users.ToList(),
            };

            return this.View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveUser(string userId, UserFormModel model)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return this.BadRequest();
            }

            ServiceMembershipResult result = await this.userService.RemoveUserFromRoomAsync(
                model.Id,
                userId,
                this.User.Id());

            return this.MembershipResultToActionResult(result, model.Id);
        }

        private IActionResult MembershipResultToActionResult(
            ServiceMembershipResult result,
            int chatRoomId)
        {
            return result switch
            {
                ServiceMembershipResult.Success =>
                    this.RedirectToAction(nameof(this.Details), new { id = chatRoomId }),
                ServiceMembershipResult.RoomNotFound => this.NotFound(),
                ServiceMembershipResult.UserNotFound => this.NotFound(),
                ServiceMembershipResult.NotOwner => this.Unauthorized(),
                ServiceMembershipResult.AlreadyMember => this.BadRequest(),
                ServiceMembershipResult.NotMember => this.BadRequest(),
                _ => this.BadRequest(),
            };
        }
    }
}
