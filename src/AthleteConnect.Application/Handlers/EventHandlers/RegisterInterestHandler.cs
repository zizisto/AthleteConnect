using AthleteConnect.Application.Commands.Events;
using AthleteConnect.Application.Interfaces.Repositories;
using AthleteConnect.Domain.Entities.Events;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AthleteConnect.Application.Handlers.EventHandlers
{
    public class RegisterInterestHandler : IRequestHandler<RegisterInterestCommand, bool>
    {
        private readonly IEventRepository _eventRepo;

        public RegisterInterestHandler(IEventRepository eventRepo)
        {
            _eventRepo = eventRepo;
        }

        public async Task<bool> Handle(RegisterInterestCommand request, CancellationToken cancellationToken)
        {
            var interest = new EventInterest
            {
                EventId = request.EventId,
                UserId = request.UserId,
                InterestedOn = DateTime.UtcNow
            };

            await _eventRepo.SaveInterestAsync(interest);
            return true;
        }
    }
}
