using HospitalNavigationTool.Models;
using HospitalNavigationTool.Settings;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Options;
using System.Text.Json;
using System.IO;
using System.Collections.Generic;
using System.Linq;

namespace HospitalNavigationTool.Services
{
    /// <summary>
    /// This service manages reading, writing, and modifying the wizard's question and rule data.
    /// It uses a "lazy loading" pattern to avoid reading the data file until it's actually needed.
    /// </summary>
    public class JsonFileWizardService
    {
        // These fields hold the dependencies injected by the system.
        private readonly IWebHostEnvironment _webHostEnvironment; // Used to find file paths like wwwroot.
        private readonly WizardSettings _settings;                 // Holds the configured name of our JSON file.

        // This private property computes the full path to the data file on demand.
        private string JsonFileName => Path.Combine(_webHostEnvironment.WebRootPath, "data", _settings.JsonFileName);

        // These fields will hold the actual question and rule data in memory.
        // They are intentionally started as 'null' to act as a flag. If they are null,
        // it means we haven't loaded the data from the disk yet.
        private List<Question> _questions;
        private List<RedirectionRule> _rules;

        /// <summary>
        /// The constructor is kept simple on purpose. Its only job is to receive and store
        /// dependencies. It does NOT read the file, which prevents the application
        /// from crashing on startup if the configuration isn't complete yet.
        /// </summary>
        public JsonFileWizardService(IWebHostEnvironment webHostEnvironment, IOptions<WizardSettings> wizardSettings)
        {
            _webHostEnvironment = webHostEnvironment;
            _settings = wizardSettings.Value;
        }

        /// <summary>
        /// This is the core of the "lazy loading" pattern. It checks if the data has
        /// been loaded into memory and, if not, reads it from the JSON file.
        /// </summary>
        private void LoadDataIfNeeded()
        {
            // If _questions is not null, the data is already in memory, so we can exit.
            // This ensures we only read from the disk once per request.
            if (_questions != null)
            {
                return;
            }

            // A final safety check to ensure the file name has been configured in appsettings.json.
            if (string.IsNullOrEmpty(_settings.JsonFileName))
            {
                throw new InvalidOperationException("The JSON file name has not been configured.");
            }

            // Before reading, check if the file actually exists on the server.
            if (!File.Exists(JsonFileName))
            {
                throw new FileNotFoundException("The configured wizard data file was not found.", JsonFileName);
            }

            // Read the file and deserialize its JSON content into our data objects.
            using (var jsonFileStream = File.OpenRead(JsonFileName))
            {
                var wizardData = JsonSerializer.Deserialize<WizardDataRoot>(jsonFileStream,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                // If the file is empty or malformed, wizardData might be null.
                // The '??' operator provides a new empty list as a fallback.
                _questions = wizardData?.Questions ?? new List<Question>();
                _rules = wizardData?.Rules ?? new List<RedirectionRule>();
            }
        }

        
        // Every public method that works with the data must call LoadDataIfNeeded() first.
        public IEnumerable<Question> GetQuestions()
        {
            LoadDataIfNeeded(); // Ensures data is loaded before returning it.
            return _questions;
        }

        public IEnumerable<RedirectionRule> GetRules()
        {
            LoadDataIfNeeded(); // Ensures data is loaded before returning it.
            return _rules;
        }

        public void AddQuestion(Question newQuestion)
        {
            LoadDataIfNeeded(); // Ensures the question list exists before adding to it.

            var maxQuestionId = _questions.Any() ? _questions.Max(q => q.Id) : 0;
            newQuestion.Id = maxQuestionId + 1;

            int optionCounter = 1;
            foreach (var option in newQuestion.Options)
            {
                option.Id = (newQuestion.Id * 100) + optionCounter;
                optionCounter++;
            }

            _questions.Add(newQuestion);
            SaveChanges(); // Write the changes back to the file.
        }
        public void UpdateQuestion(Question updatedQuestion)
        {
            LoadDataIfNeeded();
            var questionToUpdate = _questions.FirstOrDefault(q => q.Id == updatedQuestion.Id);
            if (questionToUpdate != null)
            {
                questionToUpdate.Text = updatedQuestion.Text;
                questionToUpdate.ImageUrl = updatedQuestion.ImageUrl;
                questionToUpdate.Options = updatedQuestion.Options ?? new List<Answer>();
                SaveChanges();
            }
        }
        public void DeleteQuestion(int questionId)
        {
            LoadDataIfNeeded();
            var questionToDelete = _questions.FirstOrDefault(q => q.Id == questionId);
            if (questionToDelete != null)
            {
                _questions.Remove(questionToDelete);
                SaveChanges();
            }
        }

        public void AddRule(RedirectionRule newRule)
        {
            LoadDataIfNeeded();
            var maxRuleId = _rules.Any() ? _rules.Max(r => r.RuleID) : 0;
            newRule.RuleID = maxRuleId + 1;
            _rules.Add(newRule);
            SaveChanges();
        }

        public void UpdateRule(RedirectionRule updatedRule)
        {
            LoadDataIfNeeded();
            var ruleToUpdate = _rules.FirstOrDefault(r => r.RuleID == updatedRule.RuleID);
            if (ruleToUpdate != null)
            {
                ruleToUpdate.DestinationURL = updatedRule.DestinationURL;
                ruleToUpdate.Department = updatedRule.Department;
                SaveChanges();
            }
        }

        public void DeleteRule(int ruleId)
        {
            LoadDataIfNeeded();
            var ruleToDelete = _rules.FirstOrDefault(r => r.RuleID == ruleId);
            if (ruleToDelete != null)
            {
                _rules.Remove(ruleToDelete);
                SaveChanges();
            }
        }

        /// <summary>
        /// Writes the current in-memory data back to the JSON file on disk.
        /// </summary>
        private void SaveChanges()
        {
            if (_questions == null || _rules == null)
            {
                throw new InvalidOperationException("Cannot save data before it has been loaded.");
            }

            var wizardData = new WizardDataRoot
            {
                Questions = _questions,
                Rules = _rules
            };

            var options = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(wizardData, options);
            File.WriteAllText(JsonFileName, jsonString);
        }

        /// <summary>
        /// A private class that matches the root structure of the JSON file.
        /// </summary>
        private class WizardDataRoot
        {
            public List<Question> Questions { get; set; }
            public List<RedirectionRule> Rules { get; set; }
        }
    }
}