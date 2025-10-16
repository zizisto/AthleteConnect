using AthleteConnect.Application.Interfaces.Repositories;
using AthleteConnect.Application.Interfaces.SystemServices;
using AthleteConnect.Domain.Entities.Messaging;
using AthleteConnect.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AthleteConnect.Infrastructure.Repository.Messaging
{
    public class MessageRepository : BaseRepository<Message>, IMessageRepository
    {
        public MessageRepository(AppDbContext context, ICurrentUserService currentUserService) : base(context, currentUserService)
        {
        }


        public async Task SaveAsync(Message message)
        {
            _context.Messages.Add(message);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Message>> GetMessagesByUserAsync(Guid userId)
        {
            return await _context.Messages
                .Where(m => m.SenderId == userId || m.ReceiverId == userId)
                .OrderByDescending(m => m.SentAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Message>> GetConversationMessagesAsync(Guid conversationId)
        {
            return await _context.Messages
                .Where(m => m.ConversationId == conversationId)
                .OrderBy(m => m.SentAt)
                .ToListAsync();
        }
    }

}
