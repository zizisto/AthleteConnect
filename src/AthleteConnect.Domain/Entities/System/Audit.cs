using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AthleteConnect.Domain.Entities.System
{
    [Table("Audit")]
    public class Audit
    {
        public int Id { get; set; }
        public Guid UserId { get; set; }
        public Guid IncidentId { get; set; }
        public Guid BodyId { get; set; }
        public string? Type { get; set; }
        public string? TableName { get; set; }
        public DateTime DateTime { get; set; }
        public string? OldValues { get; set; }
        public string? NewValues { get; set; }
        public string? AffectedColumns { get; set; }
        public string? PrimaryKey { get; set; }
        public DateTime? RevertDate { get; set; }
        public bool IsReverted { get; set; }
    }
}
