using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoProject.Services.Utils;

namespace TodoProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class LoginController : ControllerBase
    {
        private readonly TokenGenerator _tokenGenerator;

        public LoginController(TokenGenerator tokenGenerator)
        {
            _tokenGenerator = tokenGenerator;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> ValidateUser(string userName,string password)
        {

            if(userName == "test" && password == "password")
            {
                var securityToken = _tokenGenerator.GenerateToken();

                return Ok(securityToken);
            }
            return BadRequest("You're credentials are not correct");
        }
    }
}
