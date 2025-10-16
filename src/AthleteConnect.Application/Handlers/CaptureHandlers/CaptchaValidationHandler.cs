using AthleteConnect.Application.Common.Exceptions;
using AthleteConnect.Application.Handlers.RegistrationHandlers;
using AthleteConnect.Application.Interfaces.SystemServices;
using AthleteConnect.Application.Models.RegistrationHandlers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AthleteConnect.Application.Handlers.CaptureHandlers
{
    public class CaptchaValidationHandler : IRegistrationHandler
    {
        private readonly ICaptchaService _captchaService;
        private IRegistrationHandler _next;

        public CaptchaValidationHandler(ICaptchaService captchaService)
        {
            _captchaService = captchaService;
        }

        public void SetNext(IRegistrationHandler next)
        {
            _next = next;
        }

        public async Task HandleAsync(RegisterUserRequest request)
        {
            var isHuman = await _captchaService.VerifyTokenAsync(request.CaptchaToken, "register");

            if (!isHuman)
                throw new ValidationException("reCAPTCHA verification failed.");

            if (_next != null)
                await _next.HandleAsync(request);
        }
    }

}
