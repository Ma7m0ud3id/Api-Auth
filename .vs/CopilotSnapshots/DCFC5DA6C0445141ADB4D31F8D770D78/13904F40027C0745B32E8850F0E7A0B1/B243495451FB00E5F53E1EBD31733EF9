using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Auth_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestAuthController : ControllerBase
    {
        [HttpGet]
        [Route("Test")]
        [Authorize]
        public IActionResult Test()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            var name = User.FindFirst(ClaimTypes.Name)?.Value;

            return Ok(new 
            { 
                Message = "You are authorized to access this endpoint",
                UserId = userId,
                Email = email,
                Name = name,
                AllClaims = User.Claims.Select(c => new { c.Type, c.Value })
            });
        }

        [HttpGet]
        [Route("Anonymous")]
        public IActionResult Anonymous()
        {
            return Ok(new { Message = "This endpoint does not require authorization" });
        }
    }
}
