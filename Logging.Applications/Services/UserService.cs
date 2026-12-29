using Logging.Application;
using Logging.Domains;
using Logging.Infrastructure;
namespace Logging.Application
{
    public class UserService : IUserService
    {

        private readonly IUserRepository userRepository;
        public  UserService(IUserRepository _userRepo)
        {
            userRepository = _userRepo;
        }
        public List<User> GetUserService()
        {
            //Communicate repo to get user Details
            return userRepository.GetUsers();
        }
    }
}
