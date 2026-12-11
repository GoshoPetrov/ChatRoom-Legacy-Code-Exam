using ChatRoom.Data;
using ChatRoom.Services;
using ChatRoom.Services.Contracts;

using Microsoft.EntityFrameworkCore;

using NUnit.Framework;

namespace ChatRoom.Tests
{
    [TestFixture]
    public class MessageServiceTests : UnitTestsBase
    {
        private IMessageService messageService = null!;

        [SetUp]
        public void SetUp()
        {
            this.messageService = new MessageService(this.dbContext);
        }

        [Test]
        public async Task Test_SaveComment_AddsCorrectly()
        {
            bool saved = await this.messageService.SaveMessageAsync(
                this.testDb.LondonChatRoom.Id,
                "A new message",
                this.testDb.GuestUser.Id);

            Message? message = await this.dbContext.Messages
                .FirstOrDefaultAsync(m =>
                    m.ChatRoomId == this.testDb.LondonChatRoom.Id &&
                    m.Content == "A new message");

            Assert.That(saved, Is.True);
            Assert.That(message, Is.Not.Null);
            Assert.Multiple(() =>
            {
                Assert.That(message!.ChatRoomId, Is.EqualTo(this.testDb.LondonChatRoom.Id));
                Assert.That(message.OwnerId, Is.EqualTo(this.testDb.GuestUser.Id));
                Assert.That(message.Content, Is.EqualTo("A new message"));
            });
        }

        [Test]
        public async Task Test_SaveComment_ReturnsFalseForMissingRoom()
        {
            bool saved = await this.messageService.SaveMessageAsync(
                9999,
                "A new message",
                this.testDb.GuestUser.Id);

            int messageCount = await this.dbContext.Messages.CountAsync();

            Assert.That(saved, Is.False);
            Assert.That(messageCount, Is.Zero);
        }
    }
}
