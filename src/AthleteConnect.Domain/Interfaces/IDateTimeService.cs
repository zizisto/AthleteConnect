using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AthleteConnect.Domain.Interfaces
{
    public interface IDateTimeService
    {
        DateTimeOffset NowUtc { get; }
    }
}
