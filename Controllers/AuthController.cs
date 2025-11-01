using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SakilaBackend.API.Services;
using System.Threading.Tasks;

namespace SakilaBackend.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly JwtTokenService _jwtTokenService;

        public AuthController(
            UserManager<IdentityUser> userManager,
            SignInManager<IdentityUser> signInManager,
            JwtTokenService jwtTokenService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _jwtTokenService = jwtTokenService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(string username, string password)
        {
            var user = new IdentityUser { UserName = username };
            var result = await _userManager.CreateAsync(user, password);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok("User registered successfully!");
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(string username, string password)
        {
            var user = await _userManager.FindByNameAsync(username);
            if (user == null)
                return Unauthorized("Invalid username or password.");

            var check = await _signInManager.CheckPasswordSignInAsync(user, password, false);
            if (!check.Succeeded)
                return Unauthorized("Invalid username or password.");

            var token = await _jwtTokenService.CreateTokenAsync(user);
            return Ok(new { token });
        }
    }
}