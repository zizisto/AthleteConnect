using AthleteConnect.Application.Models.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AthleteConnect.Application.Abstractions.Messaging
{
    public abstract class MessageHandlerBase : IMessageHandler
    {
        private IMessageHandler? _next;

        public IMessageHandler SetNext(IMessageHandler next)
        {
            _next = next;
            return next;
        }

        public virtual async Task HandleAsync(SendMessageRequest request, CancellationToken cancellationToken = default)
        {
            if (_next != null)
                await _next.HandleAsync(request, cancellationToken);
        }
    }
}
