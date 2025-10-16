using AthleteConnect.Application.Models.Messaging;
using AthleteConnect.Application.DTOs.Messaging;
using AthleteConnect.Application.Models;

namespace AthleteConnect.Application.Interfaces.SystemServices
{
    public interface IMessageService
    {
        Task<ServiceResult<MessageDto>> SendMessageAsync(SendMessageRequest request);
        Task<IEnumerable<MessageDto>> GetConversationMessagesAsync(Guid conversationId);
        Task<IEnumerable<MessageDto>> GetMessagesByUserAsync(Guid userId);
    }
}
