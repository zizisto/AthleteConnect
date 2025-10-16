
using AthleteConnect.Domain.Entities.AthleteConnect.Domain.Common;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace AthleteConnect.Infrastructure.Identity
{

    public class ApplicationUser : IdentityUser<Guid>, IAuditEntity
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? EmailVerificationToken { get; set; }
        public DateTime? EmailVerificationTokenExpiry { get; set; }
        public new string? PhoneNumber { get; set; }

        // Optional: link to domain-specific profiles later
        // public StudentAthleteProfile? StudentAthleteProfile { get; set; }
        // public RecruiterProfile? RecruiterProfile { get; set; }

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
