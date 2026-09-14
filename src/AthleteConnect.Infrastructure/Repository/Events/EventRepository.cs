using AthleteConnect.Application.Interfaces.Repositories;
using AthleteConnect.Application.Interfaces.SystemServices;
using AthleteConnect.Domain.Entities.Events;
using AthleteConnect.Domain.Entities.Messaging;
using AthleteConnect.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AthleteConnect.Infrastructure.Repository.Events
{
    public class EventRepository : BaseRepository<Message>, IEventRepository
    {
        public EventRepository(AppDbContext context, ICurrentUserService currentUserService) : base(context, currentUserService)
        {

        }

        public async Task SaveInterestAsync(EventInterest interest)
        {
            _context.EventInterests.Add(interest);
            await _context.SaveChangesAsync();
            
        }
    }
}
