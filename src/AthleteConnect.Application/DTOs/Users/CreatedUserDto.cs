using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AthleteConnect.Application.DTOs.Users
{
    public class CreatedUserDto
    {
        public string Email { get; set; }
        public Guid Id { get; set; }
        public string VerificationToken { get; set; }
        public DateTime VerificationTokenExpiry { get; set; }
    }

}
