using ArlebERP.Authentication.API.Mappers;
using ArlebERP.Authentication.API.Models.User;
using ArlebERP.Authentication.API.Services;
using ArlebERP.Authentication.BLL.Services;
using ArlebERP.Authentication.DL.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ArlebERP.Authentication.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly UserService _userService;
        private readonly AuthService _authService;

        public UserController(UserService userService, AuthService authService)
        {
            _userService = userService;
            _authService = authService;
        }

        [HttpPost("register")]
        public ActionResult Register([FromBody] UserRegisterFormDTO form)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            _userService.Register(form.ToUser());

            return Created();
        }

        [HttpPost("login")]
        public ActionResult Login([FromBody] UserLoginFormDTO form)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            User user = _userService.Login(form.Login, form.Password);

            string token = _authService.GenerateToken(user);

            return Ok(new {token});
        }
    }
}
