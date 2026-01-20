using ArlebERP.Authentication.API.Mappers;
using ArlebERP.Authentication.API.Models.User;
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

        public UserController(UserService userService)
        {
            _userService = userService;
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

        }
    }
}
