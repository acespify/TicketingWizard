using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;

namespace HospitalNavigationTool.Middleware
{
    public class DevelopmentAdminAuthMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IConfiguration _configuration;

        public DevelopmentAdminAuthMiddleware(RequestDelegate next, IConfiguration configuration)
        {
            _next = next;
            _configuration = configuration;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (context.User.Identity == null || !context.User.Identity.IsAuthenticated)
            {
                // Read the configured admin username. Thi key MUST match the one in Program.cs
                var adminUserName = _configuration["AdminSettings:AdminUserName"];

                // Only create a fake user if the name is actually configured.
                if (!string.IsNullOrEmpty(adminUserName))
                {
                    var claims = new List<Claim>
                    {
                        // User the username from the configuration file.
                        new Claim(ClaimTypes.Name, adminUserName)
                    };

                    var identity = new ClaimsIdentity(claims, "DevelopmentAuth");
                    var principal = new ClaimsPrincipal(identity);
                    context.User = principal;
                }

            }

            // Pass the request to the next middleware in the pipeline.
            await _next(context);
        }
    }
}
