using Logging.Application;
using Logging.Domains;
using Microsoft.AspNetCore.Mvc;
using Logging.API.DTOs;

namespace Logging.API.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet("GetUsers")]
        public async Task<IActionResult> GetUers()
        {
            var UserData = _userService.GetUserService();

            //List<UserDTOs> usersDTOs = new List<UserDTOs>();

            //foreach(var user in UserData)
            //{
            //    var userDTOs = new UserDTOs()
            //    {
            //        Id = user.Id,
            //        FirstName = user.FirstName,
            //        LastName = user.LastName
            //    };
            //    usersDTOs.Add(userDTOs);
            //}

            return Ok(UserData);

        }
    }
}
