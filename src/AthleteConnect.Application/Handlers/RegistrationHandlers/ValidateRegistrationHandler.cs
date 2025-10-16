using AthleteConnect.Application.Handlers.RegistrationHandlers;
using AthleteConnect.Application.Models.RegistrationHandlers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AthleteConnect.Application.Handlers.Users
{
    public class ValidateRegistrationHandler : BaseRegistrationHandler
    {
        public override async Task HandleAsync(RegisterUserRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
                throw new ArgumentException("Email and password are required.");

            await base.HandleAsync(request);
        }
    }

}
