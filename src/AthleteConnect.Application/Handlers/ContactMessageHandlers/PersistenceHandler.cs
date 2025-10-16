using AthleteConnect.Application.Interfaces.Repositories;
using AthleteConnect.Domain.Entities.Contacts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AthleteConnect.Application.Handlers.ContactMessageHandlers
{
    public class PersistenceHandler : BaseContactHandler
    {
        private readonly IContactMessageRepository _repository;

        public PersistenceHandler(IContactMessageRepository repository)
        {
            _repository = repository;
        }

        public override async Task HandleAsync(ContactMessage message)
        {
            message.SentAt = DateTime.UtcNow;
            await _repository.AddAsync(message);
            await base.HandleAsync(message);
        }
    }
}
