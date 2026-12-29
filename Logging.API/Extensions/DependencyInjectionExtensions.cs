using Logging.Application;
using Logging.Infrastructure;

using System.Runtime.CompilerServices;

namespace Logging.API.Extensions
{
    public static class DependencyInjectionExtension
    {

        public static IServiceCollection DIExtensionsRepo(this IServiceCollection Services)
        {
            //Services.addscop
            Services.AddScoped<IUserRepository, UserRepository>();

            //Assume that in furture you have to inject many many many services 
            return Services;

        }
        //
        public static IServiceCollection DIExtensions(this IServiceCollection Services)
        {
            //Services.addscop
            Services.AddScoped<IUserService, UserService>();

            //Assume that in furture you have to inject many many many services 
            return Services;

        }


    }
}