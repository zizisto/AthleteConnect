using AthleteConnect.Application.Models.RegistrationHandlers;
using AthleteConnect.Application.Models.ResendHandlers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AthleteConnect.Application.Interfaces.SystemServices
{


    public interface IUserService
    {
        /// <summary>
        /// Registers a new user using the registration chain.
        /// </summary>
        Task RegisterAsync(RegisterUserRequest request);

        /// <summary>
        /// Verifies a user's email using a token.
        /// </summary>
        Task<VerificationResult> VerifyEmailAsync(string token);

        /// <summary>
        /// Resends the verification email using the resend chain.
        /// </summary>
        Task ResendVerificationEmailAsync(string email);
    }

}
