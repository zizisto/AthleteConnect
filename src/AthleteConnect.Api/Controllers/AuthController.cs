using AthleteConnect.Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AthleteConnect.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _users;
        private readonly SignInManager<ApplicationUser> _signIn;
        private readonly IJwtTokenService _jwt;

        public AuthController(
            UserManager<ApplicationUser> users,
            SignInManager<ApplicationUser> signIn,
            IJwtTokenService jwt)
        {
            _users = users;
            _signIn = signIn;
            _jwt = jwt;
        }

        public record RegisterRequest(string Email, string Password, string Role); // "StudentAthlete" | "Recruiter"
        public record LoginRequest(string Email, string Password);
        public record TokenResponse(string AccessToken);

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            var user = new ApplicationUser { UserName = request.Email, Email = request.Email };
            var result = await _users.CreateAsync(user, request.Password);
            if (!result.Succeeded)
                return BadRequest(result.Errors);

            if (!string.IsNullOrWhiteSpace(request.Role))
            {
                await _users.AddToRoleAsync(user, request.Role);
            }
            return Ok();
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<TokenResponse>> Login(LoginRequest request)
        {
            var user = await _users.FindByEmailAsync(request.Email);
            if (user is null) return Unauthorized();

            var result = await _signIn.CheckPasswordSignInAsync(user, request.Password, false);
            if (!result.Succeeded) return Unauthorized();

            var roles = await _users.GetRolesAsync(user);
            var token = _jwt.CreateToken(user.Id, user.UserName!, user.Email, roles);
            return new TokenResponse(token);
        }
    }
}
