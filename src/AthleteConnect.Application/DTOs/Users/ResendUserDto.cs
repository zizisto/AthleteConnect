using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AthleteConnect.Application.DTOs.Users
{

    public class ResendUserDto
    {
        public Guid Id { get; set; }
        public string Email { get; set; }
        public bool EmailConfirmed { get; set; }
        public string EmailVerificationToken { get; set; }
        public DateTime EmailVerificationTokenExpiry { get; set; }

    }

}
