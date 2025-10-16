using AthleteConnect.Application.Interfaces.Repositories;
using AthleteConnect.Application.Models.Messaging;
using AthleteConnect.Domain.Entities.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AthleteConnect.Application.Abstractions.Messaging.Handlers
{
    public class MessagePersistenceHandler : MessageHandlerBase
    {
        private readonly IMessageRepository _repository;

        public MessagePersistenceHandler(IMessageRepository repository)
        {
            _repository = repository;
        }

        public override async Task HandleAsync(SendMessageRequest request, CancellationToken cancellationToken = default)
        {
            var message = new Message
            {
                SenderId = request.SenderId,
                ReceiverId = request.ReceiverId,
                Content = request.Content,
                ConversationId = request.ConversationId,
                SentAt = DateTime.UtcNow
            };

            await _repository.SaveAsync(message);
            await base.HandleAsync(request, cancellationToken);
        }
    }
}
