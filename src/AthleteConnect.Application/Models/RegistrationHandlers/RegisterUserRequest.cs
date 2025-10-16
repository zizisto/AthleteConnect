using AthleteConnect.Application.DTOs.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AthleteConnect.Application.Models.RegistrationHandlers
{
    public class RegisterUserRequest
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [MinLength(6)]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        public string CaptchaToken { get; set; } // for CAPTCHA verification

        public CreatedUserDto CreatedUser { get; set; } // or use a DTO if needed
    }


}
