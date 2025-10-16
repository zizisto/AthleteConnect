using AthleteConnect.Application.Abstractions.Messaging.Handlers;
using AthleteConnect.Application.Interfaces.Repositories;
using AthleteConnect.Application.Interfaces.SystemServices;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AthleteConnect.Application.Abstractions.Messaging
{
    public class MessageHandlerChainBuilder
    {
        public static IMessageHandler BuildChain(IMessageRepository repo, INotificationService notifier)
        {
            var validation = new MessageValidationHandler();
            var persistence = new MessagePersistenceHandler(repo);
            var notification = new MessageNotificationHandler(notifier);

            validation.SetNext(persistence);
            persistence.SetNext(notification);

            return validation;
        }
    }

}
