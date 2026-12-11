using ChatRoom.Services;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models.ChatRoom;

using Microsoft.EntityFrameworkCore;

using NUnit.Framework;

namespace ChatRoom.Tests
{
    [TestFixture]
    public class UserServiceTests : UnitTestsBase
    {
        private IUserService userService = null!;

        [SetUp]
        public void SetUp()
        {
            this.userService = new UserService(this.dbContext);
        }

        [Test]
        public async Task Test_GetUsersToAdd_ReturnsCorrectUsers()
        {
            List<UserModel> users = (await this.userService
                .GetUsersToAddAsync(this.testDb.LondonChatRoom.Id))
                .ToList();

            Assert.That(users, Has.Count.EqualTo(1));
            Assert.That(users.Single().Id, Is.EqualTo(this.testDb.UserMaria.Id));
            Assert.That(users.Single().UserName, Is.EqualTo(this.testDb.UserMaria.UserName));
        }

        [Test]
        public async Task Test_AddUserToRoom_AddsCorrectly()
        {
            MembershipResult result = await this.userService.AddUserToRoomAsync(
                this.testDb.LondonChatRoom.Id,
                this.testDb.UserMaria.Id,
                this.testDb.GuestUser.Id);

            bool isMember = await this.dbContext.ChatRoomsUsers
                .AnyAsync(x =>
                    x.ChatRoomId == this.testDb.LondonChatRoom.Id &&
                    x.ChatUserId == this.testDb.UserMaria.Id);

            Assert.That(result, Is.EqualTo(MembershipResult.Success));
            Assert.That(isMember, Is.True);
        }

        [Test]
        public async Task Test_GetUsersToRemove_ReturnsCorrectUsers()
        {
            List<UserModel> users = (await this.userService
                .GetUsersToRemoveAsync(this.testDb.LondonChatRoom.Id))
                .ToList();

            Assert.That(users, Has.Count.EqualTo(1));
            Assert.That(users.Single().Id, Is.EqualTo(this.testDb.GuestUserTwo.Id));
            Assert.That(users.Single().UserName, Is.EqualTo(this.testDb.GuestUserTwo.UserName));
        }

        [Test]
        public async Task Test_RemoveUserFromRoom_RemovesCorrectly()
        {
            MembershipResult result = await this.userService.RemoveUserFromRoomAsync(
                this.testDb.LondonChatRoom.Id,
                this.testDb.GuestUserTwo.Id,
                this.testDb.GuestUser.Id);

            bool isMember = await this.dbContext.ChatRoomsUsers
                .AnyAsync(x =>
                    x.ChatRoomId == this.testDb.LondonChatRoom.Id &&
                    x.ChatUserId == this.testDb.GuestUserTwo.Id);

            Assert.That(result, Is.EqualTo(MembershipResult.Success));
            Assert.That(isMember, Is.False);
        }

        [Test]
        public async Task Test_AddUserToRoom_PreventsDuplicateMembership()
        {
            int membersBefore = await this.dbContext.ChatRoomsUsers
                .CountAsync(x => x.ChatRoomId == this.testDb.LondonChatRoom.Id);

            MembershipResult result = await this.userService.AddUserToRoomAsync(
                this.testDb.LondonChatRoom.Id,
                this.testDb.GuestUserTwo.Id,
                this.testDb.GuestUser.Id);

            int membersAfter = await this.dbContext.ChatRoomsUsers
                .CountAsync(x => x.ChatRoomId == this.testDb.LondonChatRoom.Id);

            Assert.That(result, Is.EqualTo(MembershipResult.AlreadyMember));
            Assert.That(membersAfter, Is.EqualTo(membersBefore));
        }

        [Test]
        public async Task Test_AddUserToRoom_NonOwnerCannotAdd()
        {
            MembershipResult result = await this.userService.AddUserToRoomAsync(
                this.testDb.LondonChatRoom.Id,
                this.testDb.UserMaria.Id,
                this.testDb.GuestUserTwo.Id);

            bool isMember = await this.dbContext.ChatRoomsUsers
                .AnyAsync(x =>
                    x.ChatRoomId == this.testDb.LondonChatRoom.Id &&
                    x.ChatUserId == this.testDb.UserMaria.Id);

            Assert.That(result, Is.EqualTo(MembershipResult.NotOwner));
            Assert.That(isMember, Is.False);
        }

        [Test]
        public async Task Test_RemoveUserFromRoom_NonOwnerCannotRemove()
        {
            MembershipResult result = await this.userService.RemoveUserFromRoomAsync(
                this.testDb.LondonChatRoom.Id,
                this.testDb.GuestUserTwo.Id,
                this.testDb.GuestUserTwo.Id);

            bool isMember = await this.dbContext.ChatRoomsUsers
                .AnyAsync(x =>
                    x.ChatRoomId == this.testDb.LondonChatRoom.Id &&
                    x.ChatUserId == this.testDb.GuestUserTwo.Id);

            Assert.That(result, Is.EqualTo(MembershipResult.NotOwner));
            Assert.That(isMember, Is.True);
        }

        [Test]
        public async Task Test_AddUserToRoom_ReturnsRoomNotFound()
        {
            MembershipResult result = await this.userService.AddUserToRoomAsync(
                9999,
                this.testDb.UserMaria.Id,
                this.testDb.GuestUser.Id);

            Assert.That(result, Is.EqualTo(MembershipResult.RoomNotFound));
        }

        [Test]
        public async Task Test_AddUserToRoom_ReturnsUserNotFound()
        {
            MembershipResult result = await this.userService.AddUserToRoomAsync(
                this.testDb.LondonChatRoom.Id,
                "missing-user",
                this.testDb.GuestUser.Id);

            Assert.That(result, Is.EqualTo(MembershipResult.UserNotFound));
        }

        [Test]
        public async Task Test_RemoveUserFromRoom_ReturnsUserNotFound()
        {
            MembershipResult result = await this.userService.RemoveUserFromRoomAsync(
                this.testDb.LondonChatRoom.Id,
                "missing-user",
                this.testDb.GuestUser.Id);

            Assert.That(result, Is.EqualTo(MembershipResult.UserNotFound));
        }

        [Test]
        public async Task Test_RemoveUserFromRoom_ReturnsNotMember()
        {
            MembershipResult result = await this.userService.RemoveUserFromRoomAsync(
                this.testDb.LondonChatRoom.Id,
                this.testDb.UserMaria.Id,
                this.testDb.GuestUser.Id);

            Assert.That(result, Is.EqualTo(MembershipResult.NotMember));
        }
    }
}
