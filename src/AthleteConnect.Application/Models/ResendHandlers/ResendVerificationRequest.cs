using AthleteConnect.Application.DTOs.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AthleteConnect.Application.Models.ResendHandlers
{
   
public class ResendVerificationRequest
{
    public string Email { get; set; }
    public ResendUserDto User { get; set; }
}

}
