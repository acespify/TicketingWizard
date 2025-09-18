using HospitalNavigationTool.Models;
using HospitalNavigationTool.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalNavigationTool.Controllers
{
    
    [Authorize]
    public class WizardController : Controller
    {
        // This data service will be injected by the framework.
        private readonly JsonFileWizardService _wizardService;

        public WizardController(JsonFileWizardService wizardService)
        {
            _wizardService = wizardService;
        }

        // This is the main action for the wizard.
        // It takes an optional 'id' which is the ID of the question to display.
        // If no ID is provided, it defaults to the first question (ID = 1).
        public IActionResult Index( int id = 1)
        {
            string currentUserName = User.Identity.Name;

            // you can use this for logging or display
            Console.WriteLine($"User '{currentUserName}' accessed the wizard.");

            // Get the specific question form the service.
            var question = _wizardService.GetQuestions().FirstOrDefault(q => q.Id == id);
            
            // If a question with the given ID doesn't exist, return a "Not Found" error.
            if (question == null)
            {
                return NotFound("Question not found.");
            }

            // Pass the question object to the View to be displayed.
            return View(question);
        }

        [HttpPost]
        public IActionResult ProcessAnswer(int questionId, int selectedAnswerId)
        {
            var question = _wizardService.GetQuestions().FirstOrDefault(q => q.Id == questionId);
            var selectedAnswer = question?.Options.FirstOrDefault(a => a.Id == selectedAnswerId);

            if (selectedAnswer == null)
            {
                return NotFound("Answer not found.");
            }

            // If the asnwer leads to another question, redirect to it.
            if (selectedAnswer.NextQuestionId > 0)
            {
                return RedirectToAction("Index", new { id = selectedAnswer.NextQuestionId });
            }
            // If it's a final answer, check if it has a department assigned
            else if (!string.IsNullOrEmpty(selectedAnswer.Department))
            {
                // Otherwise, find the redirection rule form the service.
                var rule = _wizardService.GetRules().FirstOrDefault(r => r.Department == selectedAnswer.Department);

                if (rule != null)
                {
                    // Redirect to the URL specified in the rule
                    return Redirect(rule.DestinationURL);
                }
                else
                {
                    return BadRequest($"Configuration error: Nor redirection rule found for department '{selectedAnswer.Department}'.");
                }
            }
            else
            {
                // This handles the edge case where an anser is marked as final (NextQuestionId=0)
                // but doesn't have a department assigned in the JSON.
                return BadRequest("Configuration error: Final answer is missing a department assignment.");
            }

        }
    }
}
