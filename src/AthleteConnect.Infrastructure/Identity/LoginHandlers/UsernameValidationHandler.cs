namespace AthleteConnect.Infrastructure.Identity.LoginHandlers
{
    public class UsernameValidationHandler : LoginHandler
    {
        public override async Task<bool> HandleAsync(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username))
                return false;

            return _next != null ? await _next.HandleAsync(username, password) : true;
        }
    }
}
