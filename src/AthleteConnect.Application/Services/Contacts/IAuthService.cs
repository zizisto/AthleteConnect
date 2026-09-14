using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AthleteConnect.Application.Services.Contacts
{
    public interface IAuthService
    {
        Task<bool> LoginAsync(string username, string password);
    }

}
