using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AthleteConnect.Application.Interfaces.Repositories
{
    public interface IEventRepository
    {
        Task SaveInterestAsync(Domain.Entities.Events.EventInterest interest);
    }
}
