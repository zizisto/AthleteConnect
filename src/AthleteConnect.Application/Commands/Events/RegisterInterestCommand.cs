using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AthleteConnect.Application.Commands.Events
{
    public class RegisterInterestCommand : IRequest<bool>
    {
        public Guid EventId { get; set; }
        public Guid UserId { get; set; }
    }
}
