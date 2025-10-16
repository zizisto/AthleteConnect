using AthleteConnect.Application.DTOs.Messaging;
using AthleteConnect.Application.Interfaces.Repositories;
using AthleteConnect.Application.Services;
using AthleteConnect.Domain.Interfaces;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace AthleteConnect.Application.Tests.Services
{
    public class MessageServiceTests
    {
        private readonly Mock<IMessageRepository> _repositoryMock;
        private readonly Mock<INotificationService> _notificationServiceMock;
        private readonly MessageService _service;

        public MessageServiceTests()
        {
            _repositoryMock = new Mock<IMessageRepository>();
            _notificationServiceMock = new Mock<INotificationService>();
            _service = new MessageService(_repositoryMock.Object, _notificationServiceMock.Object);
        }

        [Fact]
        public async Task SendMessageAsync_ReturnsSuccessResult()
        {
            // Arrange
            var request = new SendMessageRequest
            {
                SenderId = Guid.NewGuid(),
                ReceiverId = Guid.NewGuid(),
                Content = "Hello",
                ConversationId = Guid.NewGuid()
            };

            // Act
            var result = await _service.SendMessageAsync(request);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Value);
            Assert.Equal(request.SenderId, result.Value.SenderId);
            Assert.Equal(request.Content, result.Value.Content);
        }

        [Fact]
        public async Task GetConversationMessagesAsync_ReturnsMessages()
        {
            // Arrange
            var conversationId = Guid.NewGuid();
            var messages = new List<Message>
            {
                new Message { Id = Guid.NewGuid(), SenderId = Guid.NewGuid(), ReceiverId = Guid.NewGuid(), ConversationId = conversationId, Content = "Test", SentAt = DateTime.UtcNow }
            };
            _repositoryMock.Setup(r => r.GetConversationMessagesAsync(conversationId)).ReturnsAsync(messages);

            // Act
            var result = await _service.GetConversationMessagesAsync(conversationId);

            // Assert
            Assert.Single(result);
            Assert.Equal(messages[0].Content, result.First().Content);
        }

        [Fact]
        public async Task GetMessagesByUserAsync_ReturnsMessages()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var messages = new List<Message>
            {
                new Message { Id = Guid.NewGuid(), SenderId = userId, ReceiverId = Guid.NewGuid(), ConversationId = Guid.NewGuid(), Content = "Test", SentAt = DateTime.UtcNow }
            };
            _repositoryMock.Setup(r => r.GetMessagesByUserAsync(userId)).ReturnsAsync(messages);

            // Act
            var result = await _service.GetMessagesByUserAsync(userId);

            // Assert
            Assert.Single(result);
            Assert.Equal(messages[0].SenderId, result.First().SenderId);
        }
    }
}
