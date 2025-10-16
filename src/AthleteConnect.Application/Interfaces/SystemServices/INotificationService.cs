using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AthleteConnect.Application.Interfaces.SystemServices
{
    public interface INotificationService
    {
        Task SendNotificationAsync(Guid userId, string message);
        Task SendEmailAsync(string toEmail, string subject, string body);
    }

}
