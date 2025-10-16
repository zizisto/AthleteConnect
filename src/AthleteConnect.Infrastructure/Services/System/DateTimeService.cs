using AthleteConnect.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AthleteConnect.Infrastructure.Services.System
{
    public class DateTimeService : IDateTimeService
    {
        public DateTimeOffset NowUtc => DateTimeOffset.UtcNow;
    }
}
