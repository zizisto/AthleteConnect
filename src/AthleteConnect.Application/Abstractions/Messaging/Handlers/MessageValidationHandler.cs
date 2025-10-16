using AthleteConnect.Application.Abstractions.Messaging;
using AthleteConnect.Application.Models.Messaging;

namespace AthleteConnect.Application.Abstractions.Messaging.Handlers
{
    public class MessageValidationHandler : MessageHandlerBase
    {
        public override async Task HandleAsync(SendMessageRequest request, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.Content))
                throw new ArgumentException("Message content cannot be empty.");

            // Add more validation as needed

            await base.HandleAsync(request, cancellationToken);
        }
    }
}