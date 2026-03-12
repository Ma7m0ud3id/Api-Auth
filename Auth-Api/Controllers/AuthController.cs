using Auth_Api.Data.Models;
using Auth_Api.Data.Settings;
using Auth_Api.DTOs;
using Auth_Api.DTOs.DEBUG;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Auth_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly JwtSettings _jwtSettings;

        public AuthController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, IOptions<JwtSettings> jwtSettings)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _jwtSettings = jwtSettings.Value;
        }

        [HttpPost]
        [Route("Register")]

        public async Task<IActionResult> Register(RegisterDto userRegisterDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new { Message = "Email already exists" });
            }
            var user = new ApplicationUser
            {
                UserName = userRegisterDto.Email,
                Email = userRegisterDto.Email,
                FirstName = userRegisterDto.FirstName,
                LastName = userRegisterDto.LastName
            };
            var result = await _userManager.CreateAsync(user, userRegisterDto.Password);
            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }
            return Ok(new { Message = "User registered successfully" });
        }

        [HttpPost]
        [Route("Login")]
        public async Task<IActionResult> Login(UserLoginDto userLoginDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new { Message = "Invalid login attempt" });
            }
            var user = await _userManager.FindByEmailAsync(userLoginDto.Email);
            if(user == null)
            {
                return BadRequest(new { Message = "Invalid Email or Password" });
            }
            //var result = await _signInManager.PasswordSignInAsync(userLoginDto.Email, userLoginDto.Password, false, false);
            var result = await _userManager.CheckPasswordAsync(user, userLoginDto.Password);
            if (!result)
            {
                return BadRequest(new { Message = "Invalid Email or Password" });
            }

            List<Claim> claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, $"{user.FirstName} {user.LastName}")
            };

            var GetToken= GeneratToken(claims);

            return Ok(new { Data= GetToken , Message = "User logged in successfully" });
        }


        private TokenDto GeneratToken(List<Claim> claims)
        {
            var keyInBytes = Convert.FromBase64String(_jwtSettings.SecretKey);
            var key = new SymmetricSecurityKey(keyInBytes);
            var signingCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expiryDateTime = DateTime.UtcNow.AddMinutes(_jwtSettings.DurationInMinutes);

            var jwt = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                signingCredentials: signingCredentials,
                expires: expiryDateTime
            );

            var token = new JwtSecurityTokenHandler().WriteToken(jwt);
            DebugTokenStorage.CurrentToken = token;
            return new TokenDto(token, _jwtSettings.DurationInMinutes);
        }


    }
}
