using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AthleteConnect.Infrastructure.Identity.LoginHandlers
{
    public class PasswordValidationHandler : LoginHandler
    {
        public override async Task<bool> HandleAsync(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                return false;

            return _next != null ? await _next.HandleAsync(username, password) : true;
        }
    }
}
