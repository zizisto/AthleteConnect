using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AthleteConnect.Application.Interfaces.Recaptcha
{
    public interface IRecaptchaExtension
    {
        Task<bool> VerifyAsync(string token);
    }
}
