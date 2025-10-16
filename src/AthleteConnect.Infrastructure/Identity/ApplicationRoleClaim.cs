using AthleteConnect.Domain.Entities.AthleteConnect.Domain.Common;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AthleteConnect.Infrastructure.Identity
{
    public class ApplicationRoleClaim : IdentityRoleClaim<Guid>, IAuditEntity
    {
        [Required]
        public DateTime CreatedDate { get; set; }

        [Required]
        public Guid CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid UpdatedBy { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public string? IpAddress { get; set; }
    }
}
