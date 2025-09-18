using HospitalNavigationTool.Services;
using HospitalNavigationTool.Models;
using Microsoft.AspNetCore.Authorization; // Required for the [Authorize] attribute
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HospitalNavigationTool.Controllers
{
    // This attribute locks down the entire controller.
    // Replace "YOURDOMAIN\\your-username" with the result of the 'whoami' command.
    // To authorize multiple users, separate them with a comma: [Authorize(Users = "DOMAIN\\user1, DOMAIN\\user2")]
    [Authorize(Policy = "AdminOnly")]
    public class AdminController : Controller
    {
        private readonly JsonFileWizardService _wizardService;

        public AdminController(JsonFileWizardService wizardService)
        {
            _wizardService = wizardService;
        }

        // GET: /Admin/AddQuestion
        // This method displays the form to create a new question.
        public IActionResult AddQuestion()
        {
            // We pass a new Question object to the view to avoid null reference errors.
            var model = new Question { Options = new List<Answer>() };
            return View(model);
        }

        // POST: /Admin/AddQuestion
        // This method receives the new question from the form and saves it.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddQuestion(Question newQuestion)
        {
            // The model binder might create a null Options list if no answers are added.
            if (newQuestion.Options == null)
            {
                newQuestion.Options = new List<Answer>();
            }

            if (ModelState.IsValid)
            {
                _wizardService.AddQuestion(newQuestion);
                return RedirectToAction("Index");
            }

            // If the model is not valid, show the form again.
            return View(newQuestion);
        }

        // GET: /Admin/EditQuestion/1
        // This method displays the form to edit a specific question.
        public IActionResult EditQuestion(int id)
        {
            var question = _wizardService.GetQuestions().FirstOrDefault(q => q.Id == id);
            if (question == null)
            {
                return NotFound();
            }
            return View(question);
        }

        // POST: /Admin/EditQuestion/1
        // This method receives the updated question from the form and saves it.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditQuestion(Question question)
        {
            if (ModelState.IsValid)
            {
                _wizardService.UpdateQuestion(question);
                return RedirectToAction("Index");
            }

            // If the model is not valid, show the form again.
            return View(question);
        }

        // POST: /Admin/DeleteQuestion/1
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteQuestion(int id)
        {
            _wizardService.DeleteQuestion(id);

            // Redirect back to the admin dashboard after deleting.
            return RedirectToAction("Index");
        }

        // GET: /Admin/EditRule?department=Biomedical
        // This method displays the form to edit a specific rule.
        public IActionResult EditRule(string department)
        {
            if (string.IsNullOrEmpty(department))
            {
                return BadRequest("Department name is required.");
            }

            var rule = _wizardService.GetRules().FirstOrDefault(r => r.Department == department);

            if (rule == null)
            {
                return NotFound($"Rule for department '{department}' not found.");
            }

            return View(rule);
        }


        // POST: /Admin/EditRule
        // This method receives the submitted form data and saves the changes.
        [HttpPost]
        public IActionResult EditRule(RedirectionRule updatedRule)
        {
            if (ModelState.IsValid)
            {
                _wizardService.UpdateRule(updatedRule);
                // Redirect back to the admin dashboard after saving.
                return RedirectToAction("Index");
            }

            // If the model is not valid, show the form again with the validation errors.
            return View(updatedRule);
        }

        // GET: /Admin/AddRule
        // This method displays the form to create a new rule.
        public IActionResult AddRule()
        {
            return View();
        }

        // POST: /Admin/AddRule
        // This method receives the new rule from the form and saves it.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddRule(RedirectionRule newRule)
        {
            if (ModelState.IsValid)
            {
                _wizardService.AddRule(newRule);
                // Redirect back to the admin dashboard after saving.
                return RedirectToAction("Index");
            }

            // If the model is not valid, show the form again with the validation errors.
            return View(newRule);
        }

        // POST: /Admin/DeleteRule/5
        [HttpPost]
        [ValidateAntiForgeryToken] // Helps prevent cross-site request forgery attacks
        public IActionResult DeleteRule(int id)
        {
            _wizardService.DeleteRule(id);

            // Redirect back to the admin dashboard after deleting.
            return RedirectToAction("Index");
        }

        // This action will be the main dashboard for the admin panel.
        public IActionResult Index()
        {
            // Get the current user's identity and all their associated claims (roles).
            var identity = (ClaimsIdentity)User.Identity;
            // We will create a simple ViewModel to pass all the data to the view.
            var viewModel = new AdminViewModel
            {
                Questions = _wizardService.GetQuestions(),
                Rules = _wizardService.GetRules(),

                // Debugging
                CurrentUserName = identity.Name,
                UserClaims = identity.Claims
            };

            return View(viewModel);
        }
    }
}
