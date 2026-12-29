using Logging.Application;
using Logging.Domains;
using Logging.Infrastructure;
using Microsoft.Extensions.Logging;
using System.Text.Json;
namespace Logging.Application
{
    public class UserService : IUserService
    {

        private readonly IUserRepository userRepository;

        private readonly ILogger<UserService> _logger;
        public  UserService(IUserRepository _userRepo, ILogger<UserService> logger)
        {
            userRepository = _userRepo;
            _logger = logger;
        }
        public List<User> GetUserService()
        {
            //Communicate repo to get user Details

            try
            {
                _logger.LogInformation("User Hit the services to get user");

                var data = userRepository.GetUsers();

                //Json to string
                string str = JsonSerializer.Serialize(data);

                _logger.LogInformation("All Data of the Users: {str}", str);

                return userRepository.GetUsers();

            }
            catch(Exception ex)
            {
                _logger.LogInformation("Something went wrong try again!!");

                return null;
            }
        }
    }
}
