using AthleteConnect.Domain.Entities.Contacts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AthleteConnect.Application.Handlers.ContactMessageHandlers
{
    public interface IContactHandler
    {
        IContactHandler SetNext(IContactHandler handler);
        Task HandleAsync(ContactMessage message);
    }
}
