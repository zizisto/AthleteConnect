//using AthleteConnect.Application.Services.Contacts;
//using AthleteConnect.Infrastructure.Identity.LoginHandlers;

//namespace AthleteConnect.Mobile.Services.Auth
//{
//    public class AuthService : IAuthService
//    {
//        private readonly HttpClient _httpClient;

//        public AuthService()
//        {
//            _httpClient = new HttpClient();
//        }

//        public async Task<bool> LoginAsync(string username, string password)
//        {
//            var usernameHandler = new UsernameValidationHandler();
//            var passwordHandler = new PasswordValidationHandler();
//            var apiHandler = new ApiLoginHandler(_httpClient);

//            usernameHandler.SetNext(passwordHandler);
//            passwordHandler.SetNext(apiHandler);

//            return await usernameHandler.HandleAsync(username, password);
//        }
//    }
//}
