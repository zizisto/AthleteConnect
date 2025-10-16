using AthleteConnect.Application.Models.ResendHandlers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AthleteConnect.Application.Handlers.ResendHandlers
{
    public interface IResendVerificationHandler
    {
        void SetNext(IResendVerificationHandler next);
        Task HandleAsync(ResendVerificationRequest request);
    }

    public abstract class BaseResendVerificationHandler : IResendVerificationHandler
    {
        private IResendVerificationHandler _next;

        public void SetNext(IResendVerificationHandler next) => _next = next;

        public virtual async Task HandleAsync(ResendVerificationRequest request)
        {
            if (_next != null)
                await _next.HandleAsync(request);
        }
    }

}
