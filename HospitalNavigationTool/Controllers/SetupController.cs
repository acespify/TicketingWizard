using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using System.Runtime.InteropServices.JavaScript;
using System.Text.Json;

namespace HospitalNavigationTool.Controllers
{
    public class SetupController : Controller
    {
        private readonly IWebHostEnvironment _hostingEnvironment;

        public SetupController(IWebHostEnvironment hostingEnvironment)
        {
            _hostingEnvironment = hostingEnvironment;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Save(string fileName, string setupType)
        {
            if (string.IsNullOrEmpty(fileName))
            {
                return RedirectToAction("Index");
            }

            // Determine the environment-specific filename (e.g., "appsettings.Development.json")
            string environment = _hostingEnvironment.EnvironmentName;
            string environmentAppSettings = $"appsettings.{environment}.json";

            // Get the full path to appsettings.json
            var appSettingsPath = Path.Combine(_hostingEnvironment.ContentRootPath, environmentAppSettings);

            // if the environment-specific file doesn't exist, fall back to the base file
            if (!System.IO.File.Exists(appSettingsPath))
            {
                appSettingsPath = Path.Combine(_hostingEnvironment.ContentRootPath, "appsettings.json");
            }

            // Lets read the existing JSON file
            var json = System.IO.File.ReadAllText(appSettingsPath);
            // Using Newtonsoft.json for easy modification
            var jsonObj = JObject.Parse(json);

            // Get the "WizardSettings" token
            var wizardSettingsToken = jsonObj["WizardSettings"] ?? new JObject();
            jsonObj["WizardSettings"] = wizardSettingsToken;

            // Update the value, which will create the property if it doesn't exist.
            wizardSettingsToken["JsonFileName"] = fileName;

            // Write to the updated JSON back to the file
            System.IO.File.WriteAllText(appSettingsPath, jsonObj.ToString());

            // Define the path where the data file should live.
            var dataDirectoryPath = Path.Combine(_hostingEnvironment.WebRootPath, "data");
           
            var newUserDataFilePath = Path.Combine(dataDirectoryPath, fileName);
            //var fullDataFilePath = Path.Combine(dataDirectoryPath, fileName);

            // Ensure the "data" directory exists
            Directory.CreateDirectory(dataDirectoryPath);

            if (setupType == "template")
            {
                // Logic for using the template
                var templateFilePath = Path.Combine(dataDirectoryPath, "wizard-data.template.json");
                string templateContent = System.IO.File.ReadAllText(templateFilePath);
                System.IO.File.WriteAllText(newUserDataFilePath, templateContent);
            }
            else
            {
                // Logic for starting from scratch
                var initialData = new { Questions = new List<object>(), Rules = new List<object>() };
                string initialJsonString = JsonSerializer.Serialize(initialData, new JsonSerializerOptions { WriteIndented = true });
                System.IO.File.WriteAllText(newUserDataFilePath, initialJsonString);
            }


            // The application will likely restart now, which is expected.
            // Redirect to the home page. After the restart, the middleware check will pass.
            //return RedirectToAction("Index", "Home");
            //return RedirectToAction("Index", "Admin");
            return RedirectToAction("Restarting");

        }

        [HttpGet]
        public IActionResult Restarting()
        {
            return View();
        }
    }
}
