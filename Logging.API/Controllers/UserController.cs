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

        private readonly ILogger<UserController> _logger;
        public UserController(IUserService userService, ILogger<UserController> logger)
        {
            _userService = userService;
            _logger = logger;
        }

        [HttpGet("GetUsers")]
        public async Task<IActionResult> GetUers()
        {
            var UserData = _userService.GetUserService();

            _logger.LogInformation("User Hit The Request to Get All User Details!!");

            //User hit the GetAllUsers
            _logger.LogInformation("User hit the GetAllUsers");

            _logger.LogInformation("HTTP Method: {Method}", HttpContext.Request.Method);

            _logger.LogInformation("Scheme: {Scheme}", HttpContext.Request.Scheme);

            _logger.LogInformation("Protocol: {Protocol}", HttpContext.Request.Protocol);

            _logger.LogInformation("Host: {Host}", HttpContext.Request.Host);

            _logger.LogInformation("Path: {Path}", HttpContext.Request.Path);

            _logger.LogInformation("Client IP: {IP}", HttpContext.Connection.RemoteIpAddress);

            _logger.LogInformation("User Agent: {UserAgent}", HttpContext.Request.Headers.UserAgent.ToString());

            //_logger.LogInformation("User Name: {UserName}", HttpContext.User.Identity?.Name);

            //_logger.LogInformation("Trace ID: {TraceId}", HttpContext.TraceIdentifier);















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
