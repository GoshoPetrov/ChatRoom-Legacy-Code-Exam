using ChatRoom.Data;
using ChatRoom.Services;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models.ChatRoom;

using Microsoft.EntityFrameworkCore;

using NUnit.Framework;

namespace ChatRoom.Tests
{
    [TestFixture]
    public class ChatServiceTests : UnitTestsBase
    {
        private IChatService chatService = null!;

        [SetUp]
        public void SetUp()
        {
            this.chatService = new ChatService(this.dbContext);
        }

        [Test]
        public async Task Test_GetChatDetails_ReturnsCorrectInfo()
        {
            this.dbContext.Messages.Add(new Message
            {
                Content = "Hello there",
                ChatRoomId = this.testDb.LondonChatRoom.Id,
                OwnerId = this.testDb.GuestUser.Id,
            });
            await this.dbContext.SaveChangesAsync();

            ChatRoomDetailsModel? details =
                await this.chatService.GetChatDetailsAsync(
                    this.testDb.LondonChatRoom.Id,
                    this.testDb.GuestUser.Id);

            Assert.That(details, Is.Not.Null);
            Assert.Multiple(() =>
            {
                Assert.That(details!.Id, Is.EqualTo(this.testDb.LondonChatRoom.Id));
                Assert.That(details.OwnerId, Is.EqualTo(this.testDb.GuestUser.Id));
                Assert.That(details.CurrentUser, Is.EqualTo(this.testDb.GuestUser.UserName));
                Assert.That(
                    details.Members,
                    Is.EquivalentTo(new[]
                    {
                        this.testDb.GuestUser.UserName,
                        this.testDb.GuestUserTwo.UserName,
                    }));
                Assert.That(details.Messages, Has.Count.EqualTo(1));
                Assert.That(details.Messages.Single().Content, Is.EqualTo("Hello there"));
                Assert.That(details.Messages.Single().Owner, Is.EqualTo(this.testDb.GuestUser.UserName));
            });
        }

        [Test]
        public async Task Test_SaveChatRoom_AddsCorrectly()
        {
            int newRoomId = await this.chatService.CreateChatRoomAsync(
                "New Chat Room",
                this.testDb.UserMaria.Id);

            Data.ChatRoom? room = await this.dbContext.ChatRooms
                .Include(r => r.Members)
                .FirstOrDefaultAsync(r => r.Id == newRoomId);

            Assert.That(room, Is.Not.Null);
            Assert.Multiple(() =>
            {
                Assert.That(newRoomId, Is.GreaterThan(0));
                Assert.That(room!.Name, Is.EqualTo("New Chat Room"));
                Assert.That(room.OwnerId, Is.EqualTo(this.testDb.UserMaria.Id));
                Assert.That(
                    room.Members.Any(m => m.ChatUserId == this.testDb.UserMaria.Id),
                    Is.True);
            });
        }

        [Test]
        public async Task Test_DeleteChatRoom_RemovesCorrectly()
        {
            bool deleted = await this.chatService.DeleteChatRoomAsync(
                this.testDb.UniChatRoom.Id);

            bool stillExists = await this.dbContext.ChatRooms
                .AnyAsync(r => r.Id == this.testDb.UniChatRoom.Id);

            Assert.That(deleted, Is.True);
            Assert.That(stillExists, Is.False);
        }

        [Test]
        public async Task Test_EditChatRoom_ChangesCorrectly()
        {
            bool edited = await this.chatService.EditChatRoomAsync(
                this.testDb.LondonChatRoom.Id,
                "Updated Chat Room");

            Data.ChatRoom? room = await this.dbContext.ChatRooms
                .FindAsync(this.testDb.LondonChatRoom.Id);

            Assert.That(edited, Is.True);
            Assert.That(room, Is.Not.Null);
            Assert.That(room!.Name, Is.EqualTo("Updated Chat Room"));
        }

        [Test]
        public async Task Test_ChatRoomExists_ReturnsCorrectResult()
        {
            bool existing = await this.chatService.ChatRoomExistsAsync(
                this.testDb.LondonChatRoom.Id);
            bool missing = await this.chatService.ChatRoomExistsAsync(9999);

            Assert.That(existing, Is.True);
            Assert.That(missing, Is.False);
        }

        [Test]
        public async Task Test_IsMember_ReturnsCorrectResult()
        {
            bool isMember = await this.chatService.IsMemberAsync(
                this.testDb.LondonChatRoom.Id,
                this.testDb.GuestUser.Id);
            bool isNotMember = await this.chatService.IsMemberAsync(
                this.testDb.LondonChatRoom.Id,
                this.testDb.UserMaria.Id);

            Assert.That(isMember, Is.True);
            Assert.That(isNotMember, Is.False);
        }

        [Test]
        public async Task Test_IsOwner_ReturnsCorrectResult()
        {
            bool isOwner = await this.chatService.IsOwnerAsync(
                this.testDb.LondonChatRoom.Id,
                this.testDb.GuestUser.Id);
            bool isNotOwner = await this.chatService.IsOwnerAsync(
                this.testDb.LondonChatRoom.Id,
                this.testDb.GuestUserTwo.Id);

            Assert.That(isOwner, Is.True);
            Assert.That(isNotOwner, Is.False);
        }

        [Test]
        public async Task Test_GetChatRoom_ReturnsCorrectInfo()
        {
            ChatRoomModel? room = await this.chatService.GetChatRoomAsync(
                this.testDb.LondonChatRoom.Id);

            Assert.That(room, Is.Not.Null);
            Assert.Multiple(() =>
            {
                Assert.That(room!.Id, Is.EqualTo(this.testDb.LondonChatRoom.Id));
                Assert.That(room.Name, Is.EqualTo(this.testDb.LondonChatRoom.Name));
                Assert.That(room.Owner, Is.EqualTo(this.testDb.GuestUser.UserName));
            });
        }

        [Test]
        public async Task Test_EditAndDelete_ReturnFalseForMissingRoom()
        {
            bool edited = await this.chatService.EditChatRoomAsync(9999, "Missing");
            bool deleted = await this.chatService.DeleteChatRoomAsync(9999);

            Assert.That(edited, Is.False);
            Assert.That(deleted, Is.False);
        }
    }
}
