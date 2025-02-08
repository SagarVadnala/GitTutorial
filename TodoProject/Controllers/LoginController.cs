using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoProject.Services.Contracts;
using TodoProject.Services.Utils;

namespace TodoProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class LoginController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly TokenGenerator _tokenGenerator;

        public LoginController(
            IUserService userService,
            TokenGenerator tokenGenerator)
        {
            this._userService = userService;
            _tokenGenerator = tokenGenerator;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> ValidateUser(string userName, string password)
        {

            var userDetails = await _userService.GetUser(userName, password);

            var securityToken = _tokenGenerator.GenerateToken(userDetails);

            return Ok(securityToken);
        }
    }
}
