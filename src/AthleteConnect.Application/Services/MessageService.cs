using AthleteConnect.Application.Abstractions.Messaging;
using AthleteConnect.Application.DTOs.Messaging;
using AthleteConnect.Application.Interfaces.Repositories;
using AthleteConnect.Application.Interfaces.SystemServices;
using AthleteConnect.Application.Models;
using AthleteConnect.Application.Models.Messaging;

namespace AthleteConnect.Application.Services
{
    public class MessageService : IMessageService
    {
        private readonly IMessageRepository _repository;
        private readonly INotificationService _notificationService;

        public MessageService(IMessageRepository repository, INotificationService notificationService)
        {
            _repository = repository;
            _notificationService = notificationService;
        }

        public async Task<ServiceResult<MessageDto>> SendMessageAsync(SendMessageRequest request)
        {
            var handlerChain = MessageHandlerChainBuilder.BuildChain(_repository, _notificationService);
            await handlerChain.HandleAsync(request);

            return ServiceResult<MessageDto>.SuccessResult(new MessageDto
            {
                SenderId = request.SenderId,
                Content = request.Content,
                SentAt = DateTime.UtcNow
            });
        }

        public async Task<IEnumerable<MessageDto>> GetConversationMessagesAsync(Guid conversationId)
        {
            var messages = await _repository.GetConversationMessagesAsync(conversationId);
            return messages.Select(m => new MessageDto
            {
                SenderId = m.SenderId,
                Content = m.Content,
                SentAt = m.SentAt
            });
        }

        public async Task<IEnumerable<MessageDto>> GetMessagesByUserAsync(Guid userId)
        {
            var messages = await _repository.GetMessagesByUserAsync(userId);
            return messages.Select(m => new MessageDto
            {
                SenderId = m.SenderId,
                Content = m.Content,
                SentAt = m.SentAt
            });
        }
    }

}
