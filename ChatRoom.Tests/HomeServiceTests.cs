using ChatRoom.Services;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models.ChatRoom;

using NUnit.Framework;

namespace ChatRoom.Tests
{
    [TestFixture]
    public class HomeServiceTests : UnitTestsBase
    {
        private IHomeService homeService = null!;

        [SetUp]
        public void SetUp()
        {
            this.homeService = new HomeService(this.dbContext);
        }

        [Test]
        public async Task Test_GetUserRooms_ReturnsCorrectChatRooms()
        {
            List<ChatRoomModel> rooms = (await this.homeService
                .GetUserRoomsAsync(this.testDb.GuestUser.Id))
                .ToList();

            Assert.That(rooms, Has.Count.EqualTo(2));
            Assert.That(
                rooms.Select(r => r.Id),
                Is.EquivalentTo(new[]
                {
                    this.testDb.LondonChatRoom.Id,
                    this.testDb.UniChatRoom.Id,
                }));

            ChatRoomModel londonRoom = rooms
                .Single(r => r.Id == this.testDb.LondonChatRoom.Id);

            Assert.Multiple(() =>
            {
                Assert.That(londonRoom.Name, Is.EqualTo(this.testDb.LondonChatRoom.Name));
                Assert.That(londonRoom.Owner, Is.EqualTo(this.testDb.GuestUser.UserName));
            });
        }

        [Test]
        public async Task Test_GetUserRooms_ReturnsEmptyForUserWithoutRooms()
        {
            IEnumerable<ChatRoomModel> rooms = await this.homeService
                .GetUserRoomsAsync(this.testDb.UserMaria.Id);

            Assert.That(rooms, Is.Empty);
        }
    }
}
