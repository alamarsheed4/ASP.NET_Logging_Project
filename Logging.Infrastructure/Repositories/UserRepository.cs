using Logging.Domains;
using Logging.Infrastructure;


namespace Logging.Infrastructure
{
    public class UserRepository : IUserRepository
    {
        public List<User> GetUsers()
        {
            List<User> users = new List<User>()
            {
                new User
                {
                 Id = 1,
                 FirstName = "Arsheed",
                 LastName = "Alam",
                 Age = 34,
                 Email = "arsheed.muz@gmail.com"
                },
                 new User
                {
                 Id = 2,
                 FirstName = "Raman",
                 LastName = "Singh",
                 Age = 45,
                 Email = "raman.sin@gmail.com"
                },
                  new User
                {
                 Id = 3,
                 FirstName = "Navjot",
                 LastName = "Raj",
                 Age = 22,
                 Email = "navjot.rj@gmail.com"
                },

        };
            return users;

        }
    }
}
