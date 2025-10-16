using AthleteConnect.Domain.Entities.Contacts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AthleteConnect.Application.Handlers.ContactMessageHandlers
{
    public abstract class BaseContactHandler : IContactHandler
    {
        private IContactHandler _nextHandler;

        public IContactHandler SetNext(IContactHandler handler)
        {
            _nextHandler = handler;
            return handler;
        }

        public virtual async Task HandleAsync(ContactMessage message)
        {
            if (_nextHandler != null)
            {
                await _nextHandler.HandleAsync(message);
            }
        }
    }
}
