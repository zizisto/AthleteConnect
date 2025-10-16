using AthleteConnect.Domain.Entities.AthleteConnect.Domain.Common;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AthleteConnect.Infrastructure.Identity
{
    public class ApplicationRole : IdentityRole<Guid>, IDeleteEntity
    {
        public ApplicationRole(string name,  string description = null)
            : base(name)
        {
            Description = description;
            NormalizedName = name.ToUpperInvariant();
        }
        public virtual ICollection<ApplicationUserRole> UserRoles { get; set; } = default!;
        public string Description { get; set; }
        public bool IsDeleted { get; set; }
        public string? IpAddress { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid UpdatedBy { get; set; }
    }
}
