using AthleteConnect.Domain.Entities.AthleteConnect.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AthleteConnect.Domain.Entities.Events
{
    public class EventInterest : AuditEntity<Guid>
    {
        public Guid EventId { get; set; }
        public Guid UserId { get; set; }
        public DateTime InterestedOn { get; set; }

    }
}
