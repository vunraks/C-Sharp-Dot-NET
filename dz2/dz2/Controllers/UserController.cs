using Microsoft.AspNetCore.Mvc;
using dz2.Models;
using dz2.Services;

namespace dz2.Controllers
{
    [ApiController]
    [Route("users")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public ActionResult<List<User>> GetUsers()
        {
            return Ok(_userService.GetUsers());
        }

        [HttpGet("name/{name}")]
        public ActionResult<User> GetByName(string name)
        {
            var user = _userService.GetByName(name);

            if (user == null)
            {
                return NotFound("User not found");
            }

            return Ok(user);
        }

        [HttpGet("email/{email}")]
        public ActionResult<User> GetByEmail(string email)
        {
            var user = _userService.GetByEmail(email);

            if (user == null)
            {
                return NotFound("User not found");
            }

            return Ok(user);
        }
    }
}