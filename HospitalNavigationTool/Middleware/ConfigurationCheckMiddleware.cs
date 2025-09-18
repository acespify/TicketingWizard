using HospitalNavigationTool.Services;
using HospitalNavigationTool.Settings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace HospitalNavigationTool.Middleware
{
    public class ConfigurationCheckMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IAuthorizationService _authorizationService;

        public ConfigurationCheckMiddleware(RequestDelegate next, IAuthorizationService authorizationService)
        {
            _next = next;
            _authorizationService = authorizationService;
        }

        // IOptions<WizardSettings> is  automatically injected here
        public async Task InvokeAsync(HttpContext context, IOptions<WizardSettings> wizardSettings, JsonFileWizardService wizardService)
        {
            var settings = wizardSettings.Value;
            var currentPath = context.Request.Path;

            // Check if the application is configured at all
            if (string.IsNullOrEmpty(settings.JsonFileName))
            {
                // if not configured, redirect to setup (unless already there).
                if (!currentPath.StartsWithSegments("/Setup"))
                {
                    context.Response.Redirect("/Setup");
                    return;
                }
            }
            // If it is configured, but the wizard is empty AND the user is an Admin...
            else if (!wizardService.GetQuestions().Any())
            {
                var authorizationResult = await _authorizationService.AuthorizeAsync(context.User, "AdminOnly");

                // If the policy check succeds...
                if (authorizationResult.Succeeded)
                {
                    // ...redirect to the admin dashboard to force them to add questions
                    // (unless they are already on teh setup or admin pages).
                    if (!currentPath.StartsWithSegments("/Admin") && !currentPath.StartsWithSegments("/Setup"))
                    {
                        context.Response.Redirect("/Admin");
                        return;
                    }
                }
               
            }

            // If the setting exists or we're on the setup page, continue to the next middleware
            await _next(context);
        }

    }
}
