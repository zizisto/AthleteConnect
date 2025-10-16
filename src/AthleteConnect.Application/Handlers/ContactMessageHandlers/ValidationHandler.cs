using AthleteConnect.Domain.Entities.Contacts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AthleteConnect.Application.Handlers.ContactMessageHandlers
{
    public class ValidationHandler : BaseContactHandler
    {
        public override async Task HandleAsync(ContactMessage message)
        {
            if (string.IsNullOrWhiteSpace(message.Name) ||
                string.IsNullOrWhiteSpace(message.Email) ||
                string.IsNullOrWhiteSpace(message.Message))
            {
                throw new ArgumentException("All fields are required.");
            }

            await base.HandleAsync(message);
        }
    }
}
