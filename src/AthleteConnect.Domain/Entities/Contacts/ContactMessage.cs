using AthleteConnect.Domain.Entities.AthleteConnect.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AthleteConnect.Domain.Entities.Contacts
{
    public class ContactMessage : AuditEntity<Guid>
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Message { get; set; }
        public DateTime SentAt { get; set; }

    }
}
