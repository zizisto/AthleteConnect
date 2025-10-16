using AthleteConnect.Domain.Entities.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AthleteConnect.Application.Interfaces.Repositories
{
    public interface IMessageRepository
    {
        Task SaveAsync(Message message);
        Task<IEnumerable<Message>> GetMessagesByUserAsync(Guid userId);
        Task<IEnumerable<Message>> GetConversationMessagesAsync(Guid conversationId);
    }

}
