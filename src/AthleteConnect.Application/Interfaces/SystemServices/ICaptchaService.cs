using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AthleteConnect.Application.Interfaces.SystemServices
{

    public interface ICaptchaService
    {
        Task<bool> VerifyTokenAsync(string token, string action, float minimumScore = 0.5f);
    }

}
