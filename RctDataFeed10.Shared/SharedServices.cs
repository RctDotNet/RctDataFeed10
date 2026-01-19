// ...existing code...

#if WINDOWS
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Http;
// Any other ASP.NET Core using statements
#endif

using Microsoft.Extensions.DependencyInjection;

namespace RctDataFeed10.Shared
{
    public class SharedServices
    {
#if WINDOWS
        // ASP.NET Core dependent code
        public void ConfigureAspNetCoreServices(IServiceCollection services)
        {
            // ASP.NET Core configuration
        }
#endif

        // Code that doesn't depend on ASP.NET Core
        public void ConfigureCommonServices(IServiceCollection services)
        {
            // Common service registration
        }
    }
}
