using Microsoft.AspNetCore.Authentication.Negotiate;
using HospitalNavigationTool.Services;
using HospitalNavigationTool.Settings;
using HospitalNavigationTool.Middleware;

internal class Program
{
    private static void Main(string[] args)
    {
        // This is used to configure and register all the services the application will need.
        WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

        // Bind the "WizardSettings" section of appsettings.json to the WizardSettings class
        builder.Services.Configure<WizardSettings>(builder.Configuration.GetSection("WizardSettings"));
        
        // Add services to the container.
        // This is for the MVC (Model-View-Controller) framework
        builder.Services.AddControllersWithViews();

        // Here I register the JsonFileWizardService as a Singleton.
        // Doing this will allow for only one instance of this service for the entire application's lifetime.
        //builder.Services.AddSingleton<JsonFileWizardService>();
        builder.Services.AddScoped<JsonFileWizardService>();

        // This adds and configures the Windows Authentication (Negotiate) service.
        // Telling the application how to understand the user's Windows identity.
        builder.Services.AddAuthentication(NegotiateDefaults.AuthenticationScheme).AddNegotiate();

        // Configure the Authorization service
        builder.Services.AddAuthorization(options =>
        {
            // --- Environment-Specific Authorization Policy ---
            // this block checks if the application is running in a the "Development" environment
            // i.e., local machine via Visual Studio/
            if (builder.Environment.IsDevelopment())
            {
                // Local Machine development
                // Read the admin username from the appsettings.Development.json file.
                string? devAdminUser = builder.Configuration["AdminSettings:AdminUserName"];

                if (!string.IsNullOrEmpty(devAdminUser))
                {
                    // if the "AdminUserName" setting exists in the JSON file, configure the policy
                    // to require that specific user. This is to test as ADMIN.
                    options.AddPolicy("AdminOnly", policy => policy.RequireUserName(devAdminUser));
                }
                else
                {
                    // if the setting is missing or commented out in the JSON file, configure the policy
                    // to require a fake user that will never exist. This ensures the policy check will
                    // always fail, allowing to test as a regular USER.
                    options.AddPolicy("AdminOnly", policy => policy.RequireUserName("FAKE_USER_WILL_NEVER_EXIST"));
                }
            }
            else
            {
                // When running on a production server:
                // The "AdminOnly" policy will grant access only to members of the 
                // specified Active Directory security group (e.g., "WizardAdmins").
                options.AddPolicy("AdminOnly", policy =>
                    policy.RequireUserName(@"YOUR_DOMAIN\WizardAdmins"));
            }
                 
        });

        // Takes all the configured services and creates the web application instance.
        WebApplication app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
            // tells the app to use the middleware ONLY in development mode.
            app.UseMiddleware<DevelopmentAdminAuthMiddleware>();
        }
        else
        {
            app.UseExceptionHandler("/Home/Error");
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            app.UseHsts();
        }

        // This redirects for HTTP requests to HTTPS for security
        app.UseHttpsRedirection();
        // Enable serving static files ( css, JavaScript, and images) from the wwwroot folder.
        app.UseStaticFiles();

        // Enable routing to determine which controller and action to execute based on the URL.
        app.UseRouting();

        

        // Enable the authentication middleware. This identifies the user based on the request.
        // Must come before UseAuthorization.
        app.UseAuthentication();
        // Enable the authorization middleware. This checks if the identified user has permission to access a resource.
        app.UseAuthorization();

        // Custom middleware 
        app.UseMiddleware<ConfigurationCheckMiddleware>();

        // Define the URL routing pattern.
        // This pattern means a URL like "/Admin/EditRule/5" will map to the AdminController,
        // The EditRule action, with 'id' parameter of 5.
        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}");

        // Runs the application.
        app.Run();
    }
}