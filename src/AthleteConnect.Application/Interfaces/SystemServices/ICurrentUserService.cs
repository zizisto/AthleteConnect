using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AthleteConnect.Application.Interfaces.SystemServices
{

    public interface ICurrentUserService
    {
        Guid UserId { get; }
    }

}
