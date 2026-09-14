using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AthleteConnect.Infrastructure.Identity.LoginHandlers
{
    public abstract class LoginHandler
    {
        protected LoginHandler _next;

        public void SetNext(LoginHandler next)
        {
            _next = next;
        }

        public abstract Task<bool> HandleAsync(string username, string password);
    }
}
