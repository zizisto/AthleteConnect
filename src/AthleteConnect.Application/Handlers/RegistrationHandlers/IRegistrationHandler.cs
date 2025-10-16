using AthleteConnect.Application.Models.RegistrationHandlers;

namespace AthleteConnect.Application.Handlers.RegistrationHandlers
{
    public interface IRegistrationHandler
    {
        void SetNext(IRegistrationHandler next);
        Task HandleAsync(RegisterUserRequest request);
    }

    public abstract class BaseRegistrationHandler : IRegistrationHandler
    {
        private IRegistrationHandler _next;

        public void SetNext(IRegistrationHandler next) => _next = next;

        public virtual async Task HandleAsync(RegisterUserRequest request)
        {
            if (_next != null)
                await _next.HandleAsync(request);
        }
    }

}
